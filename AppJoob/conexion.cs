using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace joob
{
    internal class conexion
    {
       
        private static String cadenaConexion = "Server=localhost;Database=joob;Uid=root;Pwd=root;";
               MySqlConnection conectar = new MySqlConnection(cadenaConexion);

        public int RegistrarUsuario(string nombre, string correo, string password)
        {
                 int filas = 0;
            try
            {
                  conectar.Open();

                string query = "INSERT INTO usuarios VALUES(0, @nom, @cor, @pass)";
                        MySqlCommand cmd = new MySqlCommand(query, conectar);

                      cmd.Parameters.AddWithValue("@nom", nombre);
                  cmd.Parameters.AddWithValue("@cor", correo);
                   cmd.Parameters.AddWithValue("@pass", password);

                filas = cmd.ExecuteNonQuery();
            }
               catch (Exception ex)
               {
                    MessageBox.Show("Error: " + ex.Message);
                }
            
                conectar.Close();
            
            return filas;
        }
        public int ExisteUsuario(string correo)
        {
            int contador = 0;
            try
            {
                conectar.Open();

                string query = "SELECT COUNT(*) FROM usuarios WHERE correo = @cor";
                MySqlCommand cmd = new MySqlCommand(query, conectar);
                cmd.Parameters.AddWithValue("@cor", correo);

                contador = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            conectar.Close();

            return contador;
        }
    }
}
