using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsuario.data
{
    internal class Connection
    {
        public static MySqlConnection connMaster { get; private set; }

        public static string server = "localhost";
        // Nombre correcto de la base de datos (según tu esquema: `interfacesform`)
        public static string DataBase = "interfacesform";
        public static string User = "root";
        public static string password = "Admin1234";

        private static string GetConnectionString()
        {
            return $"server={server};database={DataBase};user={User};password={password};";
        }


        

        public static void connOpen()
        {
            try
            {
                if (connMaster == null || connMaster.State == ConnectionState.Closed)
                {
                    connMaster = new MySqlConnection(GetConnectionString());
                    connMaster.Open();
                    Console.WriteLine("Conexión abierta correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la conexión: " + ex.Message);
            }
        }

        

        public static void connClose()
        {
            try
            {
                if (connMaster != null && connMaster.State == ConnectionState.Open)
                {
                    connMaster.Close();
                    Console.WriteLine("Conexión cerrada correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar la conexión: " + ex.Message);
            }
        }
    }
}


 
