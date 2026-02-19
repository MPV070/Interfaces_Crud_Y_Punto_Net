using MySql.Data.MySqlClient;
using RegistroUsuario.data;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace RegistroUsuario
{
    public partial class Form3 : Form
    {
        private string correoUsuario; // Almacena el correo del usuario logueado
        private DataTable datosUsuario;

        public Form3()
        {
            InitializeComponent();
            // Constructor vacío para el diseñador. No cargamos datos aquí porque
            // no tenemos el email del usuario.
        }

        // Constructor usado al iniciar sesión: se le pasa el correo del usuario.
        public Form3(string correo)
        {
            InitializeComponent();
            correoUsuario = correo;
            CargarDatosUsuario();
        }

        // Método para cargar los datos del usuario desde la BD
        private void CargarDatosUsuario()
        {
            try
            {
                Connection.connOpen();

                string query = "SELECT * FROM `usuarios` WHERE `correo` = @correo LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, Connection.connMaster);
                cmd.Parameters.AddWithValue("@correo", correoUsuario);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                datosUsuario = new DataTable();
                adapter.Fill(datosUsuario);

                if (datosUsuario.Rows.Count > 0)
                {
                    DataRow row = datosUsuario.Rows[0];

                    // Asignar valores a los TextBox (deben existir en tu Form3)
                    textNombre.Text = row["nombre"].ToString();
                    textPrimerApellido.Text = row["primer_apellido"].ToString();
                    textSegundoApellido.Text = row["segundo_apellido"].ToString();
                    textDNI.Text = row["dni"].ToString();
                    textCorreo.Text = row["correo"].ToString();
                    textTelefono.Text = row["telefono"].ToString();
                    textDireccion.Text = row["direccion"].ToString();

                    // La contraseña no se muestra por seguridad
                    // textContraseña.Visible = false; // Si tienes este campo, mejor ocultarlo
                }
                else
                {
                    MessageBox.Show("No se encontraron datos del usuario");
                    this.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
            finally
            {
                Connection.connClose();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarse_Click_Click(object sender, EventArgs e)
        {
            //este es editar

            // Validar campos obligatorios (todos son NOT NULL en tu BD)
            if (textNombre.Text == "" || textPrimerApellido.Text == "" ||
                textSegundoApellido.Text == "" || textDNI.Text == "" ||
                textCorreo.Text == "" || textDireccion.Text == "" ||
                textTelefono.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios",
                               "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar teléfono
            if (!int.TryParse(textTelefono.Text, out int telefono))
            {
                MessageBox.Show("El teléfono debe ser un número válido", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirmar edición
            DialogResult result = MessageBox.Show("¿Estás seguro de guardar los cambios?",
                                                 "Confirmar edición",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            try
            {
                Connection.connOpen();

                // Si cambió el correo, verificar que no exista ya
                if (textCorreo.Text != correoUsuario)
                {
                    string checkQuery = "SELECT COUNT(*) FROM `usuarios` WHERE `correo` = @nuevoCorreo AND `correo` != @correoOriginal";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, Connection.connMaster);
                    checkCmd.Parameters.AddWithValue("@nuevoCorreo", textCorreo.Text);
                    checkCmd.Parameters.AddWithValue("@correoOriginal", correoUsuario);

                    int correoExists = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (correoExists > 0)
                    {
                        MessageBox.Show("Este correo ya está siendo usado por otro usuario",
                                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Actualizar todos los campos (excepto password por seguridad)
                // Usar el mismo nombre de parámetro (@correoOriginal) que se añade más abajo
                string query = @"UPDATE `usuarios` SET 
                                `nombre` = @nombre, 
                                `primer_apellido` = @apellido1, 
                                `segundo_apellido` = @apellido2, 
                                `dni` = @dni, 
                                `correo` = @correo, 
                                `direccion` = @direccion, 
                                `telefono` = @telefono
                                WHERE `correo` = @correoOriginal";

                MySqlCommand cmd = new MySqlCommand(query, Connection.connMaster);
                cmd.Parameters.AddWithValue("@nombre", textNombre.Text);
                cmd.Parameters.AddWithValue("@apellido1", textPrimerApellido.Text);
                cmd.Parameters.AddWithValue("@apellido2", textSegundoApellido.Text);
                cmd.Parameters.AddWithValue("@dni", textDNI.Text);
                cmd.Parameters.AddWithValue("@correo", textCorreo.Text);
                cmd.Parameters.AddWithValue("@direccion", textDireccion.Text);
                // Usar el entero validado 'telefono' en lugar del texto
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@correoOriginal", correoUsuario);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Datos actualizados correctamente");

                    // Actualizar la variable si cambió el email
                    correoUsuario = textCorreo.Text;
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el usuario");
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) // Correo duplicado
            {
                MessageBox.Show("Este correo ya está registrado", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
            finally
            {
                Connection.connClose();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //este es borrar
            // Confirmar baja
            DialogResult result = MessageBox.Show("¿Estás seguro de dar de baja tu cuenta?\nEsta acción no se puede deshacer.",
                                                 "Confirmar baja",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            try
            {
                Connection.connOpen();

                string query = "DELETE FROM `usuarios` WHERE `correo` = @correo";
                MySqlCommand cmd = new MySqlCommand(query, Connection.connMaster);
                cmd.Parameters.AddWithValue("@correo", correoUsuario);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Usuario dado de baja correctamente");

                    // Cerrar sesión y volver al login
                    this.Close();

                    // Mostrar Form1 nuevamente
                    Form1 form1 = Application.OpenForms["Form1"] as Form1;
                    if (form1 != null)
                    {
                        form1.Show();
                    }
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el usuario");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al dar de baja: " + ex.Message);
            }
            finally
            {
                Connection.connClose();
            }
        }
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Cerrar sesión?",
                                                 "Confirmar",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();

                // Mostrar Form1
                Form1 form1 = Application.OpenForms["Form1"] as Form1;
                if (form1 != null)
                {
                    form1.Show();
                }
            }
        }
    }

}
    
