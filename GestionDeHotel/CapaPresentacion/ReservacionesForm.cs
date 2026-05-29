using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeHotel.CapaEntidad;
using GestionDeHotel.CapaEntidades;
using GestionDeHotel.CapaNegocio;

namespace GestionDeHotel.CapaPresentacion
{
    using GestionDeHotel.Utilidades;
    public partial class ReservacionesForm : Form
    {
        /// INSTANCIAS Y ATRIBUTOS DE LA CLASE RESERVACIONESFORM
        /// Instancia de la clase ReservacionCN para acceder a la capa de negocio
        ReservacionCN cn = new ReservacionCN();
        int idReserva =0;

        /// Cola de espera para clientes cuando no hay habitaciones disponibles
        Queue<string> colaEspera = new Queue<string>();

        /// Variable para almacenar el rol del usuario actual
        private int rolUsuario;
        public ReservacionesForm(int rol)
        {
            InitializeComponent();
            rolUsuario = rol;
            TemaForm.AplicarTema(this);
        }

        /// EVENTOS DE LOS CONTROLES DEL FORMULARIO
        private void ReservacionesForm_Load(object sender, EventArgs e)
        {
            // LLAMADA DE METODOS PARA CARGAR LOS COMBOBOX Y MOSTRAR LAS RESERVACIONES AL CARGAR EL FORMULARIO
            CargarPaises();

            CargarClientes();

            MostrarReservaciones();

        }

        // METODOS PARA CARGAR LOS COMBOBOX Y MOSTRAR LAS RESERVACIONES
        private void CargarPaises()
        {
            cmbPais.DataSource = cn.ListarPaises();

            cmbPais.DisplayMember = "nombre";

            cmbPais.ValueMember = "id_pais";
        }

        // METODO PARA CARGAR LOS CLIENTES EN EL COMBOBOX
        private void CargarClientes()
        {
            cmbClientes.DataSource = cn.ListarClientes();

            cmbClientes.DisplayMember = "nombre";

            cmbClientes.ValueMember = "id_cliente";
        }

        // METODO PARA CARGAR LAS HABITACIONES DISPONIBLES EN EL COMBOBOX SEGUN EL HOTEL SELECCIONADO
        private void CargarHabitaciones(int idHotel)
        {
            cmbHabitacion.DataSource = cn.ListarHabitaciones(idHotel);

            cmbHabitacion.DisplayMember = "numero";

            cmbHabitacion.ValueMember = "id_habitacion";
        }

        // METODO PARA MOSTRAR LAS RESERVACIONES EN EL DATAGRIDVIEW
        private void MostrarReservaciones()
        {
            // LLAMADA AL MÉTODO DE LA CAPA DE NEGOCIO PARA OBTENER LA LISTA DE RESERVACIONES Y ASIGNARLA COMO FUENTE DE DATOS DEL DATAGRIDVIEW
            dataGridViewReservaciones.DataSource = cn.Listar();
        }

        // METODO PARA CALCULAR EL TOTAL DE LA RESERVACIÓN EN BASE AL PRECIO DE LA HABITACIÓN Y EL NÚMERO DE NOCHES
        private void CalcularTotal()
        {
            // VALIDACIÓN PARA ASEGURAR QUE EL PRECIO INGRESADO ES UN NÚMERO VÁLIDO ANTES DE REALIZAR EL CÁLCULO
            if (decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                int noches = (dtpSalida.Value - dtpIngreso.Value).Days;

                if (noches <= 0)
                {
                    txtTotal.Text = "0";
                    return;
                }
                // CÁLCULO DEL TOTAL MULTIPLICANDO EL PRECIO POR EL NÚMERO DE NOCHES
                decimal total = precio * noches;

                txtTotal.Text = total.ToString();
            }
        }

        // EVENTO DEL BOTÓN GUARDAR PARA CREAR UNA NUEVA RESERVACIÓN, CON VALIDACIONES DE LOS CAMPOS Y CONTROL DE DISPONIBILIDAD DE HABITACIONES
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIONES PARA ASEGURAR QUE LOS CAMPOS REQUERIDOS ESTÁN SELECCIONADOS O INGRESADOS CORRECTAMENTE ANTES DE GUARDAR LA RESERVACIÓN
            if (cmbClientes.SelectedValue == null)
            {
                // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UN CLIENTE ANTES DE GUARDAR LA RESERVACIÓN
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE CLIENTES ES UN NÚMERO ENTERO VÁLIDO
            if (!int.TryParse(cmbClientes.SelectedValue.ToString(), out int idCliente))
            {
                // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE CLIENTES ES UN NÚMERO ENTERO VÁLIDO
                MessageBox.Show("Seleccione un cliente válido");
                return;
            }

            // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UN HOTEL ANTES DE GUARDAR LA RESERVACIÓN
            if (cmbHotel.SelectedValue == null)
            {
                // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UN HOTEL ANTES DE GUARDAR LA RESERVACIÓN
                MessageBox.Show("Seleccione un hotel");
                return;
            }
            // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE HOTELES ES UN NÚMERO ENTERO VÁLIDO
            if (!int.TryParse(cmbHotel.SelectedValue.ToString(), out int idHotel))
            {
                // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE HOTELES ES UN NÚMERO ENTERO VÁLIDO
                MessageBox.Show("Seleccione un hotel válido");
                return;
            }

            decimal total;

            // VALIDACIÓN PARA ASEGURAR QUE EL TOTAL INGRESADO ES UN NÚMERO DECIMAL VÁLIDO ANTES DE GUARDAR LA RESERVACIÓN
            if (!decimal.TryParse(txtTotal.Text, out total))
            {
                MessageBox.Show("Ingrese un total válido");
                return;
            }

            // CREACIÓN DE UN OBJETO DE LA CLASE Reservacion Y ASIGNACIÓN DE SUS PROPIEDADES CON LOS VALORES INGRESADOS EN LOS CONTROLES DEL FORMULARIO
            Reservacion r = new Reservacion();

            // ASIGNACIÓN DE LAS PROPIEDADES DEL OBJETO Reservacion CON LOS VALORES SELECCIONADOS O INGRESADOS EN LOS CONTROLES DEL FORMULARIO
            r.IdCliente = idCliente;

            r.IdHotel = idHotel;

            r.FechaIngreso = dtpIngreso.Value;

            r.FechaSalida = dtpSalida.Value;

            r.CostoTotal = total;

            r.Estado = "Activa";
            // VALIDACIÓN PARA VERIFICAR SI LA HABITACIÓN SELECCIONADA ESTÁ DISPONIBLE EN LAS FECHAS SELECCIONADAS ANTES DE GUARDAR LA RESERVACIÓN
            int idHabitacion =Convert.ToInt32(cmbHabitacion.SelectedValue);
            // LLAMADA AL MÉTODO DE LA CAPA DE NEGOCIO PARA VERIFICAR LA DISPONIBILIDAD DE LA HABITACIÓN EN LAS FECHAS SELECCIONADAS
            if (!cn.HabitacionDisponible(
                idHabitacion,
                dtpIngreso.Value,
                dtpSalida.Value))
            {
                // SI LA HABITACIÓN NO ESTÁ DISPONIBLE, SE AGREGA EL CLIENTE A LA COLA DE ESPERA CON LOS DATOS DEL CLIENTE, HABITACIÓN Y FECHA DE INGRESO
                string cliente = cmbClientes.Text;

                string habitacion = cmbHabitacion.Text;
                // CREACIÓN DE UNA CADENA DE TEXTO CON LOS DATOS DEL CLIENTE, HABITACIÓN Y FECHA DE INGRESO PARA AGREGAR A LA COLA DE ESPERA
                string datos =
                    cliente + " - Habitación " +
                    habitacion + " - " +
                    dtpIngreso.Value.ToShortDateString();

                colaEspera.Enqueue(datos);
                //MENSAJAE DE ALERTA RESERVACION NO DISPONIBLE
                MessageBox.Show(
                    "Habitación ocupada.\n" +
                    "Cliente agregado a cola de espera");

                return;
            }
            // LLAMADA AL MÉTODO DE LA CAPA DE NEGOCIO PARA INSERTAR LA RESERVACIÓN Y OBTENER EL ID DE LA RESERVACIÓN CREADA
            int idReserva = cn.Insertar(r);

            if (idReserva > 0)
            {
                // SI LA RESERVACIÓN SE GUARDA CORRECTAMENTE, SE LLAMA AL MÉTODO DE LA CAPA DE NEGOCIO PARA INSERTAR EL DETALLE DE LA RESERVACIÓN CON LOS DATOS DE LA HABITACIÓN, PRECIO Y NOCHES
                decimal precio =
                    Convert.ToDecimal(txtPrecio.Text);

                int noches =
                    (dtpSalida.Value - dtpIngreso.Value).Days;

                // LLAMADA AL MÉTODO DE LA CAPA DE NEGOCIO PARA INSERTAR EL DETALLE DE LA RESERVACIÓN CON LOS DATOS DE LA HABITACIÓN, PRECIO Y NOCHES
                cn.InsertarDetalle(
                    idReserva,
                    idHabitacion,
                    precio,
                    noches
                );

                //cn.CambiarEstadoHabitacion(idHabitacion);
                // MENSAJE DE CONFIRMACIÓN DE QUE LA RESERVACIÓN SE HA GUARDADO CORRECTAMENTE
                MessageBox.Show("Reservación guardada");

                MostrarReservaciones();
            }
            // SI HAY UN ERROR AL GUARDAR LA RESERVACIÓN, SE MUESTRA UN MENSAJE DE ERROR
            else
            {
                MessageBox.Show("Error al guardar");
            }
        }
        // EVENTOS DE LOS COMBOBOX PARA CARGAR LOS DATOS DEPENDIENDO DE LA SELECCIÓN REALIZADA EN CADA UNO
        private void cmbPais_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE PAÍSES ES UN NÚMERO ENTERO VÁLIDO ANTES DE CARGAR LAS CIUDADES
            if (cmbPais.SelectedValue != null &&
      int.TryParse(cmbPais.SelectedValue.ToString(), out int idPais))
            {
                cmbCiudad.DataSource = cn.ListarCiudades(idPais);

                cmbCiudad.DisplayMember = "nombre";

                cmbCiudad.ValueMember = "id_ciudad";
            }
        }
        // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE CIUDADES ES UN NÚMERO ENTERO VÁLIDO ANTES DE CARGAR LOS HOTELES
        private void cmbCiudad_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE CIUDADES ES UN NÚMERO ENTERO VÁLIDO ANTES DE CARGAR LOS HOTELES
            if (cmbCiudad.SelectedValue != null &&
       int.TryParse(cmbCiudad.SelectedValue.ToString(), out int idCiudad))
            {
                DataTable dt = cn.ListarHoteles(idCiudad);

                cmbHotel.DataSource = dt;

                cmbHotel.DisplayMember = "nombre";

                cmbHotel.ValueMember = "id_hotel";
            }
        }

        // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE HOTELES ES UN NÚMERO ENTERO VÁLIDO ANTES DE CARGAR LAS HABITACIONES DISPONIBLES
        private void cmbHotel_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // VALIDACIÓN PARA ASEGURAR QUE EL VALOR SELECCIONADO EN EL COMBOBOX DE HOTELES ES UN NÚMERO ENTERO VÁLIDO ANTES DE CARGAR LAS HABITACIONES DISPONIBLES
            if (cmbHotel.SelectedValue != null &&
        int.TryParse(cmbHotel.SelectedValue.ToString(), out int idHotel))
            {
                CargarHabitaciones(idHotel);
            }
        }

        // EVENTO PARA ACTUALIZAR EL PRECIO DE LA HABITACIÓN Y CALCULAR EL TOTAL CUANDO SE SELECCIONA UNA HABITACIÓN EN EL COMBOBOX
        private void cmbHabitacion_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView fila = cmbHabitacion.SelectedItem as DataRowView;

            // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UNA HABITACIÓN VÁLIDA ANTES DE ACTUALIZAR EL PRECIO Y CALCULAR EL TOTAL
            if (fila != null)
            {
                txtPrecio.Text = fila["precio"].ToString();

                CalcularTotal();
            }
        }

        // EVENTOS DE LOS DATETIMEPICKER PARA CALCULAR EL TOTAL CUANDO SE CAMBIAN LAS FECHAS DE INGRESO O SALIDA
        private void dtpIngreso_ValueChanged(object sender, EventArgs e)
        {
            CalcularTotal();    
        }

        // EVENTO PARA CALCULAR EL TOTAL CUANDO SE CAMBIA LA FECHA DE SALIDA
        private void dtpSalida_ValueChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        // EVENTO DE DOBLE CLICK EN EL DATAGRIDVIEW PARA CARGAR LOS DATOS DE LA RESERVACIÓN SELECCIONADA EN LOS CONTROLES DEL FORMULARIO PARA PODER EDITARLA O CANCELARLA
        private void dataGridViewReservaciones_DoubleClick(
     object sender,
     EventArgs e)
        {
            // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UNA FILA VÁLIDA EN EL DATAGRIDVIEW ANTES DE CARGAR LOS DATOS DE LA RESERVACIÓN EN LOS CONTROLES DEL FORMULARIO
            if (dataGridViewReservaciones.CurrentRow != null)
            {
                DataGridViewRow fila =
                    dataGridViewReservaciones.CurrentRow;

                idReserva =
                    Convert.ToInt32(fila.Cells["id_reserva"].Value);

                txtTotal.Text =
                    fila.Cells["costo_total"].Value.ToString();

                dtpIngreso.Value =
                    Convert.ToDateTime(
                        fila.Cells["fecha_ingreso"].Value);

                dtpSalida.Value =
                    Convert.ToDateTime(
                        fila.Cells["fecha_salida"].Value);

                cmbClientes.SelectedValue =
                    fila.Cells["id_cliente"].Value;

                cmbHotel.SelectedValue =
                    fila.Cells["id_hotel"].Value;
            }
        }

        // EVENTO DEL BOTÓN EDITAR PARA GUARDAR LOS CAMBIOS REALIZADOS EN LA RESERVACIÓN SELECCIONADA, CON VALIDACIONES DE LOS CAMPOS Y CONTROL DE DISPONIBILIDAD DE HABITACIONES
        private void btnEditar_Click(object sender,EventArgs e)
        {
            // VALIDACIONES PARA ASEGURAR QUE LOS CAMPOS REQUERIDOS ESTÁN SELECCIONADOS O INGRESADOS CORRECTAMENTE ANTES DE EDITAR LA RESERVACIÓN
            if (idReserva == 0)
            {
                MessageBox.Show(
                    "Seleccione una reservación");

                return;
            }
            // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UN CLIENTE ANTES DE EDITAR LA RESERVACIÓN

            if (!decimal.TryParse(txtTotal.Text,
                out decimal total))
            {
                MessageBox.Show(
                    "Total inválido");

                return;
            }
            // VALIDACIÓN PARA ASEGURAR QUE SE HA SELECCIONADO UN HOTEL ANTES DE EDITAR LA RESERVACIÓN
            Reservacion r = new Reservacion();

            r.IdReserva = idReserva;

            r.IdCliente =
                Convert.ToInt32(cmbClientes.SelectedValue);

            r.IdHotel =
                Convert.ToInt32(cmbHotel.SelectedValue);

            r.FechaIngreso = dtpIngreso.Value;

            r.FechaSalida = dtpSalida.Value;

            r.CostoTotal = total;
            // VALIDACIÓN PARA VERIFICAR SI LA HABITACIÓN SELECCIONADA ESTÁ DISPONIBLE EN LAS FECHAS SELECCIONADAS ANTES DE EDITAR LA RESERVACIÓN
            if (cn.Editar(r))
            {
                MessageBox.Show(
                    "Reservación editada");

                MostrarReservaciones();
            }
            // SI HAY UN ERROR AL EDITAR LA RESERVACIÓN, SE MUESTRA UN MENSAJE DE ERROR
            else
            {
                MessageBox.Show(
                    "Error al editar");
            }
        }
        // EVENTO DEL BOTÓN CANCELAR PARA CANCELAR LA RESERVACIÓN SELECCIONADA, CON CONFIRMACIÓN ANTES DE REALIZAR LA CANCELACIÓN
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (idReserva == 0)
            {
                MessageBox.Show(
                    "Seleccione una reservación");

                return;
            }

            //MENSAJE DE VALIDACION PARA CONFIRMAR LA CANCELACIÓN DE LA RESERVACIÓN SELECCIONADA ANTES DE REALIZAR LA ACCIÓN
            DialogResult r = MessageBox.Show(
                "¿Cancelar reservación?",
                "Confirmar",
                MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                if (cn.Cancelar(idReserva))
                {
                    MessageBox.Show(
                        "Reservación cancelada");

                    MostrarReservaciones();
                }
            }
        }
        // EVENTO DEL BOTÓN VER COLA PARA MOSTRAR LOS CLIENTES EN ESPERA CUANDO NO HAY HABITACIONES DISPONIBLES, CON VALIDACIÓN PARA MOSTRAR UN MENSAJE SI LA COLA DE ESPERA ESTÁ VACÍA
        private void btnVerCola_Click(object sender, EventArgs e)
        {
            if (colaEspera.Count == 0)
            {
                MessageBox.Show(
                    "No hay clientes en espera");

                return;
            }

            string cola = "";

            foreach (string c in colaEspera)
            {
                cola += c + "\n";
            }

            MessageBox.Show(cola);
        }
        // EVENTO DEL BOTÓN REGRESAR PARA CERRAR EL FORMULARIO DE RESERVACIONES Y REGRESAR AL MENÚ PRINCIPAL
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
