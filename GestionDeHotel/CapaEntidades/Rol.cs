using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaEntidad
{
    public class Rol
    {
        /// ATRIBUTOS DE LA CLASE ROL
        public int IdRol { get; set; }

        public string Nombre { get; set; }

        public Rol() { }

        public Rol(string nombre)
        {
            Nombre = nombre;
        }
    }
}
