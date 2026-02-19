using MySql.Data.MySqlClient;
using RegistroUsuario.data;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;

namespace RegistroUsuario
{
    public partial class Form2 : Form
    {
        public Form2(string nombre)
        {
            InitializeComponent();
            // Solo cambiar el texto si se proporcionó un nombre válido.
            if (!string.IsNullOrWhiteSpace(nombre))
            {
                label1.Text = "Bienvenido, " + nombre;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textNombre.Text == "" || textPrimerApellido.Text == "" || textSegundoApellido.Text == "" ||
            textDNI.Text == "" || textCorreo.Text == "" || textCorreo2.Text == "" ||
            textTelefono.Text == "" || textDireccion.Text == "")
            {
                MessageBox.Show("Tienes que rellenar todos los campos", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textCorreo.Text != textCorreo2.Text)
            {
                MessageBox.Show("El correo no coincide", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Connection.connOpen();

                // Capturar datos del formulario
                string nombre = textNombre.Text;
                string apellido = textPrimerApellido.Text;
                string apellido2 = textSegundoApellido.Text;
                string dni = textDNI.Text;
                int telefono;
                string correo = textCorreo.Text;
                string repetirCorreo = textCorreo2.Text;
                string direccion = textDireccion.Text;

                // Verificar si el email ya existe (por el UNIQUE)
                string checkQuery = "SELECT COUNT(*) FROM `usuarios` WHERE `correo` = @correo";

                MySqlCommand checkCmd = new MySqlCommand(checkQuery, Connection.connMaster);
                checkCmd.Parameters.AddWithValue("@correo", correo);

                int emailExists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (emailExists > 0)
                {
                    MessageBox.Show("Este email ya está registrado", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Generar contraseña aleatoria
                string passwordPlana = GenerarPasswordPro(10);
                string passwordHash = HashPassword(passwordPlana);

                // Consulta SQL con los nombres exactos de tus columnas
                string query = @"INSERT INTO `usuarios` 
                                (`nombre`, `primer_apellido`, `segundo_apellido`, `dni`, `correo`, `direccion`, `telefono`, `contraseña`) 
                                VALUES 
                                (@nombre, @apellido1, @apellido2, @dni, @correo, @direccion, @telefono, @password)";


                // Preparar comando de inserción con parámetros
                MySqlCommand cmd = new MySqlCommand(query, Connection.connMaster);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido1", apellido);
                cmd.Parameters.AddWithValue("@apellido2", apellido2);
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@direccion", direccion);
                if (!int.TryParse(textTelefono.Text, out int telefonoInt))
                {
                    MessageBox.Show("El teléfono debe ser numérico", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                cmd.Parameters.AddWithValue("@telefono", telefonoInt);
                cmd.Parameters.AddWithValue("@password", passwordHash);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {

                    try
                    {
                        Correo newEmail = new Correo();
                        newEmail.EnviarCorreo(correo, "Alta en ITP", nombre, passwordPlana);
                    }
                    catch (Exception exCorreo)
                    {
                        MessageBox.Show("Usuario registrado pero hubo error al enviar correo: " + exCorreo.Message);
                    }

                    MessageBox.Show("¡Registro exitoso! Revisa tu correo para obtener la contraseña.");
                    this.Close();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {

                MessageBox.Show("Este email ya está registrado en el sistema", "Error de registro",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de BD ({ex.Number}): {ex.Message}", "Error MySQL",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                Connection.connClose();
            }
        }





        private string GenerarPasswordPro(int longitud = 10)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%";
            StringBuilder resultado = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < longitud; i++)
            {
                resultado.Append(caracteres[random.Next(caracteres.Length)]);
            }

            return resultado.ToString();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string hash = HashPassword("AQUÍ_LA_CONTRASEÑA_DEL_CORREO");
            MessageBox.Show(hash);
        }
    }
}
