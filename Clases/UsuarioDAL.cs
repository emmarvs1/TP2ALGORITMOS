using SistemaUsuarios.Clases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SistemaUsuarios.Clases
{
    public static class UsuarioDAL
    {
        // Obtener todos los usuarios de la base de datos
        public static DataTable ObtenerTodos()
        {
            DataTable dt = new DataTable();

            using (OleDbConnection con = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM Usuarios";
                OleDbDataAdapter da = new OleDbDataAdapter(query, con);
                da.Fill(dt);
            }

            return dt;
        }

        // Agregar un nuevo usuario
        public static bool AgregarUsuario(Usuario usuario)
        {
            using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
            {
                string query = @"INSERT INTO Usuarios 
                         (Usuario, Nombre, Apellido, CorreoElectronico, Contraseña, Rol, Activo) 
                         VALUES (?, ?, ?, ?, ?, ?, ?)";

                using (OleDbCommand comando = new OleDbCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("?", usuario.UsuarioNombre);
                    comando.Parameters.AddWithValue("?", usuario.Nombre);
                    comando.Parameters.AddWithValue("?", usuario.Apellido);
                    comando.Parameters.AddWithValue("?", usuario.CorreoElectronico);
                    comando.Parameters.AddWithValue("?", usuario.Contraseña);
                    comando.Parameters.AddWithValue("?", usuario.Rol);
                    comando.Parameters.AddWithValue("?", usuario.Activo);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al agregar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }

        // Modificar un usuario existente
        public static bool ModificarUsuario(Usuario usuario)
        {
            try
            {
                using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    string query = "UPDATE Usuarios SET Usuario = ?, Nombre = ?, Apellido = ?, CorreoElectronico = ?, Contraseña = ?, Rol = ?, Activo = ? WHERE ID = ?";
                    using (OleDbCommand comando = new OleDbCommand(query, conexion))
                    {
                        // Asignar parámetros, evitando null
                        comando.Parameters.AddWithValue("?", usuario.UsuarioNombre ?? "");
                        comando.Parameters.AddWithValue("?", usuario.Nombre ?? "");
                        comando.Parameters.AddWithValue("?", usuario.Apellido ?? "");
                        comando.Parameters.AddWithValue("?", usuario.CorreoElectronico ?? "");
                        comando.Parameters.AddWithValue("?", usuario.Contraseña ?? "");
                        comando.Parameters.AddWithValue("?", usuario.Rol ?? "");
                        comando.Parameters.AddWithValue("?", usuario.Activo); // bool, no necesita ??
                        comando.Parameters.AddWithValue("?", usuario.ID);     // int, no necesita ??

                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Obtener un usuario por nombre
        public static DataRow ObtenerUsuarioPorNombre(string nombreUsuario)
        {
            DataTable dt = new DataTable();
            using (OleDbConnection con = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM Usuarios WHERE Usuario=@Usuario AND Activo=True";
                using (OleDbCommand cmd = new OleDbCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Usuario", nombreUsuario);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            if (dt.Rows.Count == 1)
                return dt.Rows[0];
            else
                return null;
        }

        // Obtener un usuario por correo
        public static DataRow ObtenerUsuarioPorCorreo(string correo)
        {
            using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM Usuarios WHERE CorreoElectronico = ?";
                OleDbCommand comando = new OleDbCommand(query, conexion);
                comando.Parameters.AddWithValue("?", correo);

                OleDbDataAdapter adaptador = new OleDbDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                return (tabla.Rows.Count > 0) ? tabla.Rows[0] : null;
            }
        }

        // Actualizar contraseña
        public static bool ActualizarContraseña(int id, string nuevaContraseña)
        {
            using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
            {
                string query = "UPDATE Usuarios SET Contraseña = ? WHERE ID = ?";
                OleDbCommand comando = new OleDbCommand(query, conexion);
                comando.Parameters.AddWithValue("?", nuevaContraseña);
                comando.Parameters.AddWithValue("?", id);
                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }

        // Obtener usuario por ID
        public static Usuario ObtenerUsuarioPorID(int id)
        {
            Usuario usuario = null;

            using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string query = "SELECT * FROM Usuarios WHERE ID = ?";
                OleDbCommand comando = new OleDbCommand(query, conexion);
                comando.Parameters.AddWithValue("?", id);

                using (OleDbDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        usuario = new Usuario
                        {
                            ID = Convert.ToInt32(lector["ID"]),
                            UsuarioNombre = lector["Usuario"].ToString(),
                            Nombre = lector["Nombre"].ToString(),
                            Apellido = lector["Apellido"].ToString(),
                            CorreoElectronico = lector["CorreoElectronico"].ToString(),
                            Contraseña = lector["Contraseña"].ToString(),
                            Rol = lector["Rol"].ToString(),
                            Activo = Convert.ToBoolean(lector["Activo"])
                        };
                    }
                }
            }

            return usuario;
        }
        public static List<Usuario> ObtenerTodosList()
        {
            List<Usuario> lista = new List<Usuario>();
            using (OleDbConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                string query = "SELECT * FROM Usuarios";
                using (OleDbCommand comando = new OleDbCommand(query, conexion))
                using (OleDbDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new Usuario
                        {
                            ID = Convert.ToInt32(lector["ID"]),
                            UsuarioNombre = lector["Usuario"].ToString(),
                            Nombre = lector["Nombre"].ToString(),
                            Apellido = lector["Apellido"].ToString(),
                            CorreoElectronico = lector["CorreoElectronico"].ToString(),
                            Contraseña = lector["Contraseña"].ToString(),
                            Rol = lector["Rol"].ToString(),
                            Activo = Convert.ToBoolean(lector["Activo"])
                        });
                    }
                }
            }
            return lista;
        }
    }
}