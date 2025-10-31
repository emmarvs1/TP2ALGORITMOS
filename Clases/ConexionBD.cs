using System;
using System.Data.OleDb;

namespace SistemaUsuarios.Clases
{
    public class ConexionBD
    {
        private static string rutaBaseDatos =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Usuarios.accdb");

        private static string cadenaConexion =
            $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaBaseDatos};Persist Security Info=False;";

        public static OleDbConnection ObtenerConexion()
        {
            return new OleDbConnection(cadenaConexion);
        }

        // MÉTODO DE PRUEBA
        public static void ProbarConexion()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    conexion.Open();
                    System.Windows.Forms.MessageBox.Show(
                        "¡Conexión exitosa a la base de datos Access!",
                        "Prueba de Conexión",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Information
                    );
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Error al conectar: " + ex.Message,
                    "Error de Conexión",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
            }
        }
    }
}