using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionDeHotel.CapaEntidades
{
    
    public class DetalleReserva
    {
        /// ATRIBUTOS DE LA CLASE DETALLERESERVA
        public int IdDetalle { get; set; }

        public int IdReserva { get; set; }

        public int IdHabitacion { get; set; }

        public decimal PrecioNoche { get; set; }

        public int CantidadNoches { get; set; }
    }
}
