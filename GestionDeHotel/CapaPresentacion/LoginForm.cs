using GestionDeHotel.CapaNegocio;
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
    //LLAMADA DE REFERENCIAS NECESARIAS PARA EL FUNCIONAMIENTO DEL LOGIN
    using GestionDeHotel.CapaNegocio;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement;
    using System.Diagnostics;
    using GestionDeHotel.Utilidades;

    public partial class LoginForm : Form

    {
        //VARIABLE PARA CONTROLAR LOS INTENTOS DE LOGIN
        int intentos = 0;
        public LoginForm()
        {
            InitializeComponent();
            TemaForm.AplicarTema(this);

        }

        //BOTÓN PARA INGRESAR AL SISTEMA CON CONTROL DE INTENTOS Y BLOQUEO TEMPORAL
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            //CREACIÓN DE OBJETO DE LA CAPA NEGOCIO PARA REALIZAR EL LOGIN
            UsuarioCN cn = new UsuarioCN();
            //LLAMADA AL MÉTODO DE LOGIN QUE DEVUELVE EL ROL DEL USUARIO SI LAS CREDENCIALES SON CORRECTAS
            int rol = cn.Login(txtCorreo.Text, txtPassword.Text);
            //SI EL ROL ES MAYOR A 0, SIGNIFICA QUE EL LOGIN FUE EXITOSO
            if (rol > 0)
            {
                intentos = 0;

                MessageBox.Show("Bienvenido");

                MenuPrincipal frm = new MenuPrincipal(rol);
                frm.Show();

                this.Hide();
            }
            //SI EL ROL ES 0 O MENOR, SIGNIFICA QUE LAS CREDENCIALES SON INCORRECTAS
            else
            {
                intentos++;

                MessageBox.Show("Correo o contraseña incorrectos");

                if (intentos >= 3)
                {
                    MessageBox.Show("Demasiados intentos fallidos, puedes intentar despues de 15 segundos");

                    btnIngresar.Enabled = false;

                    timer1.Start();
                }
            }
        }
        //EVENTO DEL TIMER PARA HABILITAR EL BOTÓN DE INGRESAR DESPUÉS DE 15 SEGUNDOS
        private void timer1_Tick(object sender, EventArgs e)
        {
            //HABILITAR EL BOTÓN DE INGRESAR Y REINICIAR LOS INTENTOS
            btnIngresar.Enabled = true;
            
            intentos = 0;
            
            timer1.Stop();

            MessageBox.Show("Ya puedes intentar nuevamente");
        }
        //BOTÓN PARA SALIR DE LA APLICACIÓN
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
