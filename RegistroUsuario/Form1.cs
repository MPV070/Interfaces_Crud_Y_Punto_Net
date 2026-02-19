using MySql.Data.MySqlClient;
using System.Security.Cryptography;
using System.Text;
using RegistroUsuario.data;

namespace RegistroUsuario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string correo = textBox1.Text;
            string password = textBox2.Text;

            if (correo == "" || password == "")
            {
                MessageBox.Show("Debes introducir correo y contraseña");
                return;
            }

            try
            {
                Connection.connOpen();
                string hashedPassword = HashPassword(password);

                // IMPORTANTE: usar la tabla y columnas reales de la BD
                string query = "SELECT * FROM `usuarios` WHERE `correo` = @correo AND `contraseña` = @pass LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(query, Connection.connMaster);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@pass", hashedPassword);

                bool loginCorrecto = false;
                string userCorreo = null;

                // Asegurarse de cerrar el DataReader antes de abrir otro comando/connection en otra ventana
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        loginCorrecto = true;
                        userCorreo = reader["correo"].ToString();
                    }
                }

                if (loginCorrecto)
                {
                    MessageBox.Show("Inicio de sesión correcto");

                    // Cerrar la conexión actual para que Form3 la abra de forma independiente
                    Connection.connClose();

                    this.Hide();
                    Form3 f3 = new Form3(userCorreo); // PASAMOS EL correo
                    f3.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Correo o contraseña incorrectos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Connection.connClose();

            }

        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (Form2 f2 = new Form2(""))
            {
                this.Hide();
                f2.ShowDialog();
                this.Show();
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private void textContraseña_Click(object sender, EventArgs e)
        {

        }
    }
}
