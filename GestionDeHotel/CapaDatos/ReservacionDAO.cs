using GestionDeHotel.CapaEntidades;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GestionDeHotel.CapaDatos
{
    public class ReservacionDAO
    {
        public ReservacionDAO() { }

        // GUARDAR RESERVACION
        public int Insertar(Reservacion r)
        {
            int idReserva = 0;
            // CREAR CONEXION
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA INSERTAR RESERVACION Y OBTENER EL ID GENERADO
                string query = @"INSERT INTO Reservaciones
                        (id_cliente, id_hotel, fecha_ingreso,
                         fecha_salida, costo_total, estado)
                         OUTPUT INSERTED.id_reserva
                         VALUES
                        (@cliente, @hotel, @ingreso,
                         @salida, @total, @estado)";
                // CREAR COMANDO SQL
                SqlCommand cmd = new SqlCommand(query, con);

                // AGREGAR PARAMETROS AL COMANDO
                cmd.Parameters.AddWithValue("@cliente", r.IdCliente);

                cmd.Parameters.AddWithValue("@hotel", r.IdHotel);

                cmd.Parameters.AddWithValue("@ingreso", r.FechaIngreso);

                cmd.Parameters.AddWithValue("@salida", r.FechaSalida);

                cmd.Parameters.AddWithValue("@total", r.CostoTotal);

                cmd.Parameters.AddWithValue("@estado", r.Estado);

                con.Open();

                idReserva = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return idReserva;
        }
        // EDITAR RESERVACION
        public bool Editar(Reservacion r)
        {
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA ACTUALIZAR RESERVACION
                string query = @"UPDATE Reservaciones
                        SET
                        id_cliente = @cliente,
                        id_hotel = @hotel,
                        fecha_ingreso = @ingreso,
                        fecha_salida = @salida,
                        costo_total = @total
                        WHERE id_reserva = @id";

                SqlCommand cmd = new SqlCommand(query, con);

                // AGREGAR PARAMETROS AL COMANDO
                cmd.Parameters.AddWithValue("@cliente", r.IdCliente);

                cmd.Parameters.AddWithValue("@hotel", r.IdHotel);

                cmd.Parameters.AddWithValue("@ingreso", r.FechaIngreso);

                cmd.Parameters.AddWithValue("@salida", r.FechaSalida);

                cmd.Parameters.AddWithValue("@total", r.CostoTotal);

                cmd.Parameters.AddWithValue("@id", r.IdReserva);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // CANCELAR RESERVACION
        public bool Cancelar(int idReserva)
        {
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA ACTUALIZAR EL ESTADO DE LA RESERVACION A "CANCELADA"
                string query = @"UPDATE Reservaciones
                         SET estado = 'Cancelada'
                         WHERE id_reserva = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                // AGREGAR PARAMETRO AL COMANDO
                cmd.Parameters.AddWithValue("@id", idReserva);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }


        // MOSTRAR RESERVACIONES
        public DataTable Listar()
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            // CREAR CONEXION Y EJECUTAR CONSULTA SQL PARA OBTENER LAS RESERVACIONES CON LOS NOMBRES DE CLIENTE Y HOTEL
            using (SqlConnection con =
                Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LAS RESERVACIONES CON LOS NOMBRES DE CLIENTE Y HOTEL
                string query = @"SELECT
                        r.id_reserva,
                        r.id_cliente,
                        r.id_hotel,
                        c.nombre AS Cliente,
                        h.nombre AS Hotel,
                        r.fecha_ingreso,
                        r.fecha_salida,
                        r.costo_total,
                        r.estado
                        FROM Reservaciones r
                        INNER JOIN Clientes c
                        ON r.id_cliente = c.id_cliente
                        INNER JOIN Hoteles h
                        ON r.id_hotel = h.id_hotel";

                // CREAR SqlDataAdapter PARA EJECUTAR LA CONSULTA Y LLENAR EL DataTable
                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.Fill(dt);
            }

            return dt;
        }

        // LISTAR CLIENTES
        public DataTable ListarClientes()
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LOS CLIENTES
                string query = "SELECT id_cliente, nombre FROM Clientes";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);
            }

            return dt;
        }

        // LISTAR HOTELES
        public DataTable ListarHoteles(int idCiudad)
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LOS HOTELES DE UNA CIUDAD ESPECIFICA
                string query = @"SELECT id_hotel, nombre
                         FROM Hoteles
                         WHERE id_ciudad = @idCiudad";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@idCiudad", idCiudad);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }
        // LISTAR PAISES
        public DataTable ListarPaises()
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LOS PAISES
                string query = "SELECT id_pais, nombre FROM Paises";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.Fill(dt);
            }

            return dt;
        }

        // LISTAR CIUDADES
        public DataTable ListarCiudades(int idPais)
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LAS CIUDADES DE UN PAIS ESPECIFICO
                string query = @"SELECT id_ciudad, nombre
                         FROM Ciudades
                         WHERE id_pais = @idPais";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@idPais", idPais);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        // LISTAR HABITACIONES
        public DataTable ListarHabitaciones(int idHotel)
        {
            // CREAR UN DataTable PARA ALMACENAR LOS RESULTADOS
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA OBTENER LAS HABITACIONES DISPONIBLES DE UN HOTEL ESPECIFICO
                string query = @"SELECT 
                         id_habitacion,
                         numero,
                         precio
                         FROM Habitaciones
                         WHERE id_hotel = @idHotel
                         AND estado = 'Disponible'";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@idHotel", idHotel);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
            }

            return dt;
        }

        // INSERTAR DETALLE DE RESERVACION
        public bool InsertarDetalle(int idReserva, int idHabitacion, decimal precio, int noches)
        {
            // CREAR CONEXION Y EJECUTAR CONSULTA SQL PARA INSERTAR UN DETALLE DE RESERVACION
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA INSERTAR UN DETALLE DE RESERVACION
                string query = @"INSERT INTO Detalle_Reserva
                        (id_reserva, id_habitacion, precio_noche, cantidad_noches)
                        VALUES
                        (@idReserva, @idHabitacion, @precio, @noches)";

                SqlCommand cmd = new SqlCommand(query, con);
                // AGREGAR PARAMETROS AL COMANDO
                cmd.Parameters.AddWithValue("@idReserva", idReserva);

                cmd.Parameters.AddWithValue("@idHabitacion", idHabitacion);

                cmd.Parameters.AddWithValue("@precio", precio);

                cmd.Parameters.AddWithValue("@noches", noches);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // CAMBIAR ESTADO DE HABITACION A "OCUPADA"
        public void CambiarEstadoHabitacion(int idHabitacion)
        {
            // CREAR CONEXION Y EJECUTAR CONSULTA SQL PARA ACTUALIZAR EL ESTADO DE LA HABITACION A "OCUPADA"
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA ACTUALIZAR EL ESTADO DE LA HABITACION A "OCUPADA"
                string query = @"UPDATE Habitaciones
                         SET estado = 'Ocupada'
                         WHERE id_habitacion = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                // AGREGAR PARAMETRO AL COMANDO
                cmd.Parameters.AddWithValue("@id", idHabitacion);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // VERIFICAR DISPONIBILIDAD DE HABITACION
        public bool HabitacionDisponible(int idHabitacion, DateTime ingreso, DateTime salida)
        {
            // CREAR CONEXION Y EJECUTAR CONSULTA SQL PARA VERIFICAR SI LA HABITACION ESTA DISPONIBLE EN LAS FECHAS SELECCIONADAS
            using (SqlConnection con = Conexion.GetConexion().CrearConexion())
            {
                // CONSULTA SQL PARA VERIFICAR SI LA HABITACION ESTA DISPONIBLE EN LAS FECHAS SELECCIONADAS
                string query = @"SELECT COUNT(*)
                          FROM Detalle_Reserva dr
                          INNER JOIN Reservaciones r
                          ON dr.id_reserva = r.id_reserva
                          WHERE dr.id_habitacion = @habitacion
                          AND (
                          @ingreso < r.fecha_salida AND
                          @salida > r.fecha_ingreso)";

                SqlCommand cmd = new SqlCommand(query, con);
                // AGREGAR PARAMETROS AL COMANDO
                cmd.Parameters.AddWithValue("@habitacion", idHabitacion);

                cmd.Parameters.AddWithValue("@ingreso", ingreso);

                cmd.Parameters.AddWithValue("@salida", salida);

                con.Open();

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                return cantidad == 0;
            }
        }
    }
}
