using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeHotel.CapaPresentacion
{
    //LLAMADA DE REFERENCIAS NECESARIAS PARA EL FUNCIONAMIENTO DEL PROYECTO
    using HOTEL.CapaPresentacion;
    using GestionDeHotel.CapaPresentacion;
    using ModuloClientesHotel;
    using HOTEL.CapaPresentacion.Reportes;
    using GestionDeHotel.Utilidades;

    public partial class MenuPrincipal : Form
    {
        /// ATRIBUTO PARA CONTROLAR EL ROL DEL USUARIO
        private int rolUsuario;

        // CONSTRUCTOR DEL FORMULARIO PRINCIPAL QUE RECIBE EL ROL DEL USUARIO PARA CONTROLAR EL ACCESO A LAS FUNCIONALIDADES
        public MenuPrincipal(int rol)
        {
            
            InitializeComponent();
            // ASIGNACIÓN DEL ROL DEL USUARIO AL ATRIBUTO PARA SU USO EN LOS MÉTODOS DE CONTROL DE ACCESO
            rolUsuario = rol;
            TemaForm.AplicarTema(this);
        }

        // CARGA DE LOS REPORTES DISPONIBLES EN EL GesCOMBOBOX AL CARGAR EL FORMULARIO PRINCIPAL
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            cmbReportes.Items.Add("Reporte Usuarios");

            cmbReportes.Items.Add("Reporte Hoteles");

            cmbReportes.Items.Add("Reporte Disponibilidad");

            cmbReportes.Items.Add("Reporte Reservaciones");

        }

        // BOTÓN PARA CERRAR SESIÓN Y VOLVER AL FORMULARIO DE LOGIN
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            LoginForm frm = new LoginForm();
            frm.Show();

            this.Close();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE USUARIOS, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");
                return;
            }
            UsuariosForm frm = new UsuariosForm(rolUsuario);
            frm.ShowDialog();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE CLIENTES, DISPONIBLE PARA TODOS LOS USUARIOS
        private void btnClientes_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.ShowDialog();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE RESERVACIONES, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnReservacion_Click(object sender, EventArgs e)
        {
            ReservacionesForm frm = new ReservacionesForm(rolUsuario);
            frm.ShowDialog();
        }
        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE HABITACIONES, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnHoteles_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");
                return;
            }

            FrmHotel frm = new FrmHotel();

            frm.ShowDialog();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE PAÍSES Y CIUDADES, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnPais_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");
                return;
            }

            FrmPaisCiudad frm = new FrmPaisCiudad();

            frm.ShowDialog();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE PRUEBA DE CONEXIÓN A LA API, DISPONIBLE PARA TODOS LOS USUARIOS
        private void btnApi_Click(object sender, EventArgs e)
        {
            FrmAPI frm = new FrmAPI();

            frm.ShowDialog();
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE DASHBOARD CON GRÁFICOS Y ESTADÍSTICAS, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnDash_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");
                return;
            }

            FrmDashboard frm = new FrmDashboard();

            frm.ShowDialog();

        }
        // EVENTO PARA ABRIR LOS DIFERENTES REPORTES SEGÚN LA SELECCIÓN EN EL COMBOBOX, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES

        private void cmbReportes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");

                return;
            }

            // OBTIENE LA OPCIÓN SELECCIONADA EN EL COMBOBOX PARA DETERMINAR QUÉ REPORTE ABRIR
            string opcion = cmbReportes.SelectedItem.ToString();

            if (opcion == "Reporte Usuarios")
            {
                FrmReporteUsuarios frm =
                    new FrmReporteUsuarios();

                frm.ShowDialog();
            }
            // SI LA OPCIÓN SELECCIONADA ES "Reporte Hoteles", ABRE EL FORMULARIO DE REPORTE DE HOTELES
            else if (opcion == "Reporte Hoteles")
            {
                FrmReporteHoteles frm =
                    new FrmReporteHoteles();

                frm.ShowDialog();
            }
            // SI LA OPCIÓN SELECCIONADA ES "Reporte Disponibilidad", ABRE EL FORMULARIO DE REPORTE DE DISPONIBILIDAD
            else if (opcion == "Reporte Disponibilidad")
            {
                FrmReporteDisponibilidad frm =
                    new FrmReporteDisponibilidad();

                frm.ShowDialog();
            }
            // SI LA OPCIÓN SELECCIONADA ES "Reporte Reservaciones", ABRE EL FORMULARIO DE REPORTE DE RESERVACIONES
            else if (opcion == "Reporte Reservaciones")
            {
                FrmReporteReservaciones frm =
                    new FrmReporteReservaciones();

                frm.ShowDialog();
            }
        }

        // BOTÓN PARA ABRIR EL FORMULARIO DE GESTIÓN DE HABITACIONES, CON CONTROL DE ACCESO PARA SOLO ADMINISTRADORES
        private void btnHabitaciones_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 2)
            {
                MessageBox.Show("Solo administradores pueden acceder");
                return;
            }

            FrmHabitacion frm = new FrmHabitacion();

            frm.ShowDialog();

        }
    }
}
