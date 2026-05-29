using GestionDeHotel.CapaDatos;
using GestionDeHotel.CapaEntidades;
using System;
using System.Data;

namespace GestionDeHotel.CapaNegocio
{
    public class ReservacionCN
    /// LÓGICA DE NEGOCIO PARA LA CLASE RESERVACION
    {
        /// ATRIBUTOS DE LA CLASE RESERVACIONCN
        ReservacionDAO dao = new ReservacionDAO();

        // DETALLE RESERVA
        public bool InsertarDetalle(int idReserva, int idHabitacion, decimal precio, int noches)
        {
            return dao.InsertarDetalle(idReserva, idHabitacion, precio, noches);
        }

        public void CambiarEstadoHabitacion(int idHabitacion)
        {
            dao.CambiarEstadoHabitacion(idHabitacion);
        }

        // INSERTAR
        public int Insertar(Reservacion r)
        {
            return dao.Insertar(r);
        }
        // EDITAR
        public bool Editar(Reservacion r)
        {
            return dao.Editar(r);
        }
        // CANCELAR
        public bool Cancelar(int idReserva)
        {
            return dao.Cancelar(idReserva);
        }

        // LISTAR
        public DataTable Listar()
        {
            return dao.Listar();
        }

        // CLIENTES
        public DataTable ListarClientes()
        {
            return dao.ListarClientes();
        }

        // HOTELES
        public DataTable ListarHoteles(int idCiudad)
        {
            return dao.ListarHoteles(idCiudad);
        }
        // PAISES
        public DataTable ListarPaises()
        {
            return dao.ListarPaises();
        }

        //CIUDADES
        public DataTable ListarCiudades(int idPais)
        {
            return dao.ListarCiudades(idPais);
        }
        // HABITACIONES
        public DataTable ListarHabitaciones(int idHotel)
        {
            return dao.ListarHabitaciones(idHotel);
        }

        public bool HabitacionDisponible(
            int idHabitacion,
            DateTime ingreso,
            DateTime salida)
        {
            return dao.HabitacionDisponible(
                idHabitacion,
                ingreso,
                salida);
        }



    }
}
