using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using GestionDeHotel.Utilidades;

namespace ModuloClientesHotel
{ 
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            TemaForm.AplicarTema(this);
        }
        //Evento para guardar un nuevo cliente en la base de datos
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            {
                //Crea una conexión a la base de datos utilizando la cadena de conexión adecuada
                SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=BD_HOTEL;Integrated Security=True");

                string query = "INSERT INTO Clientes (nombre, apellido, correo, telefono, direccion) VALUES (@nombre, @apellido, @correo, @telefono, @direccion)";

                SqlCommand cmd = new SqlCommand(query, conn);
                //Agrega los parámetros con los valores de los campos de texto
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@apellido", txtApellido.Text);
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Cliente guardado");

        }

        //Evento para buscar un cliente por correo electrónico y mostrar su información en los campos de texto
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            //Crea una conexión a la base de datos utilizando la cadena de conexión adecuada
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=BD_HOTEL;Integrated Security=True");

            string query = "SELECT * FROM Clientes WHERE correo = @correo";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

            conn.Open();

            //Ejecuta la consulta y obtiene un SqlDataReader para leer los resultados
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                //Llena los campos de texto con la información del cliente encontrado
                txtNombre.Text = reader["nombre"].ToString();
                txtApellido.Text = reader["apellido"].ToString();
                txtTelefono.Text = reader["telefono"].ToString();
                txtDireccion.Text = reader["direccion"].ToString();

                MessageBox.Show("Cliente encontrado");
            }
            else
            {
                MessageBox.Show("Cliente no encontrado");
            }

            conn.Close();
        }
        //  Evento para editar la información de un cliente existente en la base de datos
        private void btnEditar_Click(object sender, EventArgs e)
        {
            //Crea una conexión a la base de datos utilizando la cadena de conexión adecuada
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=BD_HOTEL;Integrated Security=True");

            string query = "UPDATE Clientes SET nombre=@nombre, apellido=@apellido, telefono=@telefono, direccion=@direccion WHERE correo=@correo";

            SqlCommand cmd = new SqlCommand(query, conn);
            //Agrega los parámetros con los valores de los campos de texto
            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@apellido", txtApellido.Text);
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            //Muestra un mensaje de confirmación después de actualizar la información del cliente
            MessageBox.Show("Cliente actualizado");
        }

        //Evento para eliminar un cliente de la base de datos utilizando su correo electrónico como identificador
        private void btnEliminar_Click(object sender, EventArgs e)
        {
                if (txtCorreo.Text == "")
                {
                    MessageBox.Show("Ingrese el correo del cliente que desea eliminar");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro que desea eliminar este cliente?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                try
                {
                    SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=BD_HOTEL;Integrated Security=True");

                    conn.Open();

                    // Primero se busca el id_cliente usando el correo
                    string buscarCliente = "SELECT id_cliente FROM Clientes WHERE correo = @correo";

                    SqlCommand cmdBuscar = new SqlCommand(buscarCliente, conn);
                    cmdBuscar.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());

                    object resultado = cmdBuscar.ExecuteScalar();

                    if (resultado == null)
                    {
                        MessageBox.Show("No se encontró ningún cliente con ese correo");
                        conn.Close();
                        return;
                    }

                    int idCliente = Convert.ToInt32(resultado);

                    // Luego se verifica si el cliente tiene reservaciones
                    string verificarReservaciones = "SELECT COUNT(*) FROM Reservaciones WHERE id_cliente = @id_cliente";

                    SqlCommand cmdVerificar = new SqlCommand(verificarReservaciones, conn);
                    cmdVerificar.Parameters.AddWithValue("@id_cliente", idCliente);

                    int cantidadReservaciones = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                    if (cantidadReservaciones > 0)
                    {
                        MessageBox.Show(
                            "No se puede eliminar este cliente porque tiene reservaciones registradas.\n\n" +
                            "Lo correcto es conservar el cliente en el historial.",
                            "Cliente con historial",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        conn.Close();
                        return;
                    }

                    // Si no tiene reservaciones, sí se puede eliminar
                    string eliminarCliente = "DELETE FROM Clientes WHERE id_cliente = @id_cliente";

                    SqlCommand cmdEliminar = new SqlCommand(eliminarCliente, conn);
                    cmdEliminar.Parameters.AddWithValue("@id_cliente", idCliente);

                    int filasAfectadas = cmdEliminar.ExecuteNonQuery();

                    conn.Close();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Cliente eliminado correctamente");

                        txtNombre.Clear();
                        txtApellido.Clear();
                        txtCorreo.Clear();
                        txtTelefono.Clear();
                        txtDireccion.Clear();

                        btnHistorial_Click(null, null);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el cliente");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el cliente:\n\n" + ex.Message);
                }
            }
        

        //Evento para cargar el historial de clientes en un DataGridView
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            //Crea una conexión a la base de datos utilizando la cadena de conexión adecuada
            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=BD_HOTEL;Integrated Security=True");

            string query = "SELECT * FROM Clientes";
            //Utiliza un SqlDataAdapter para ejecutar la consulta y llenar un DataTable con los resultados
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            //Llena el DataTable con los datos obtenidos de la consulta
            da.Fill(dt);
            //Asigna el DataTable como fuente de datos del DataGridView para mostrar el historial de clientes
            dgvHistorial.DataSource = dt;
        }
        //Evento para cerrar el formulario y regresar al menu principal
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
