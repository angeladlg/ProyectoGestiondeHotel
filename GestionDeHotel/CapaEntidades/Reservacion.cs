using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaEntidades
    {
        public class Reservacion
        {
        /// ATRIBUTOS DE LA CLASE RESERVACION
        public int IdReserva { get; set; }

            public int IdCliente { get; set; }

            public int IdHotel { get; set; }

            public DateTime FechaIngreso { get; set; }

            public DateTime FechaSalida { get; set; }

            public decimal CostoTotal { get; set; }

            public string Estado { get; set; }
        }
    }

