using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaDatos
{
    
    public class Conexion
    {
        /// ATRIBUTOS DE LA CLASE CONEXION
        private string BaseDeDatos;
        private string Servidor;

        private static Conexion con = null;
        // CONSTRUCTOR DE LA CLASE CONEXION
        private Conexion()
        {
            this.BaseDeDatos = "BD_Hotel";
            this.Servidor = "DESKTOP-RM7T802";

        }

        //METODO PARA GENERAR LA CADENA DE CONEXION 

        public SqlConnection CrearConexion()
        {
            SqlConnection cadConex = new SqlConnection();
            cadConex.ConnectionString = "Server=" + this.Servidor +
                ";Database=" + this.BaseDeDatos +
                "; integrated security = SSPI";

            return cadConex;
        }
        //METODO PARA OBTENER LA INSTANCIA DE LA CLASE CONEXION
        public static Conexion GetConexion()
        {
            if (con == null)
            {
                con = new Conexion();
            }
            return con;
        }

    }
}
