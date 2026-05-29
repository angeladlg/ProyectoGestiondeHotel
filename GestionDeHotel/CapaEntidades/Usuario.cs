using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaEntidades
{
    public class Usuario
    {
        /// ATRIBUTOS DE LA CLASE USUARIO
        public int IdUsuario { get; set; }

            public string Nombre { get; set; }

            public string Correo { get; set; }

            public string Contrasena { get; set; }

            public int IdRol { get; set; }

            public bool Estado { get; set; }

            //CONSTRUCTOR VACIO
            public Usuario() { }

            //CONSTRUCTOR CON PARAMETROS 
            public Usuario(string nombre, string correo, string contrasena, int idRol, bool estado)
            {
                Nombre = nombre;
                Correo = correo;
                Contrasena = contrasena;
                IdRol = idRol;
                Estado = estado;
            }
        }
    }

