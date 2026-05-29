using GestionDeHotel.CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaDatos

{
    public class UsuarioDAO
    {
        
        public UsuarioDAO() { }
        // Método para validar el login de un usuario
        public int Login(string correo, string password)
        {
            int idRol = 0;
            // Consulta SQL para verificar el correo, contraseña y estado del usuario
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // Se utiliza un parámetro para evitar inyecciones SQL
                string query = @"SELECT id_rol 
                         FROM Usuarios 
                         WHERE correo=@correo 
                         AND contrasena=@password
                         AND estado = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                // Se agregan los parámetros con los valores proporcionados
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@password", password);

                con.Open();
                // Se ejecuta la consulta y se obtiene el resultado
                SqlDataReader reader = cmd.ExecuteReader();
                // Si se encuentra un usuario que coincide con el correo, contraseña y estado, se obtiene su id_rol
                if (reader.Read())
                {
                    idRol = Convert.ToInt32(reader["id_rol"]);
                }
            
            reader.Close();
        }
            return idRol;
        }
        // Método para insertar un nuevo usuario en la base de datos
        public bool Insertar(Usuario u)
        {
            // Se utiliza un bloque try-catch para manejar posibles excepciones al interactuar con la base de datos
            try
            {
                // Se establece una conexión con la base de datos utilizando la clase Conexion
                using (SqlConnection con = Conexion.GetConexion().CrearConexion())
                {
                    // Se define la consulta SQL para insertar un nuevo usuario, utilizando parámetros para evitar inyecciones SQL
                    string query = @"INSERT INTO Usuarios
                            (nombre, correo, contrasena, id_rol, estado)
                             VALUES
                            (@nombre, @correo, @contrasena, @rol, @estado)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    // Se agregan los parámetros con los valores del objeto Usuario proporcionado
                    cmd.Parameters.AddWithValue("@nombre", u.Nombre);
                    cmd.Parameters.AddWithValue("@correo", u.Correo);
                    cmd.Parameters.AddWithValue("@contrasena", u.Contrasena);
                    cmd.Parameters.AddWithValue("@rol", u.IdRol);
                    cmd.Parameters.AddWithValue("@estado", u.Estado);

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }// Se captura la excepción SqlException para manejar errores específicos relacionados con la base de datos
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("El correo ya existe");
                }
                else
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

                return false;
            }
        }
        // Método para actualizar la información de un usuario existente en la base de datos
        public bool Actualizar(Usuario u)
        {
            // Se establece una conexión con la base de datos utilizando la clase Conexion
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // Se define la consulta SQL para actualizar un usuario, utilizando parámetros para evitar inyecciones SQL
                string query = @"UPDATE Usuarios 
                         SET nombre=@nombre, correo=@correo, contrasena=@contrasena, id_rol=@rol, estado=@estado
                         WHERE id_usuario=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                // Se agregan los parámetros con los valores del objeto Usuario proporcionado, incluyendo el id_usuario para identificar qué usuario actualizar
                cmd.Parameters.AddWithValue("@nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@correo", u.Correo);
                cmd.Parameters.AddWithValue("@contrasena", u.Contrasena);
                cmd.Parameters.AddWithValue("@rol", u.IdRol);
                cmd.Parameters.AddWithValue("@estado", u.Estado);
                cmd.Parameters.AddWithValue("@id", u.IdUsuario);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        //Listar usuarios
        public DataTable Listar() { DataTable dt = new DataTable();
            // Se establece una conexión con la base de datos utilizando la clase Conexion
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
        { string query = "SELECT * FROM Usuarios";
        SqlDataAdapter da = new SqlDataAdapter(query, con); da.Fill(dt); 
            } 
            return dt; }

        // Listar roles
        public DataTable ListarRoles()
        {
            DataTable dt = new DataTable();
            // Se establece una conexión con la base de datos utilizando la clase Conexion
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                string query = "SELECT id_rol, nombre FROM Roles";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);
            }

            return dt;
        }

        //Eliminar usuario
        public bool Eliminar(int id)
        {
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // Se define la consulta SQL para eliminar un usuario, utilizando un parámetro para evitar inyecciones SQL
                string query = "DELETE FROM Usuarios WHERE id_usuario=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open(); return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}
