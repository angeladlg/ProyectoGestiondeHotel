using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeHotel.CapaDatos;
using GestionDeHotel.CapaEntidades;

namespace GestionDeHotel.CapaNegocio
{
    //METODOS DE LA CLASE USUARIOCN
    public class UsuarioCN
    {
        /// ATRIBUTOS DE LA CLASE USUARIOCN
        private UsuarioDAO dao = new UsuarioDAO();

        //LOGIN
        public int Login(string correo, string password)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
                return 0;

            return dao.Login(correo, password);
        }

        //INSERTAR
        public bool Guardar(Usuario u)
        {
            //VALIDAR
            if (string.IsNullOrEmpty(u.Nombre))
                return false;

            if (string.IsNullOrEmpty(u.Correo))
                return false;

            if (string.IsNullOrEmpty(u.Contrasena))
                return false;

            if (u.IdRol <= 0)
                return false;

            return dao.Insertar(u);
        }

        //LISTAR
        public DataTable Listar()
        {
            return dao.Listar();
        }

        //ACTUALIZAR
        public bool Editar(Usuario u)
        {
            if (u.IdUsuario <= 0)
                return false;

            return dao.Actualizar(u);
        }

        //ELIMINAR
        public bool Eliminar(int id)
        {
            if (id <= 0)
                return false;

            return dao.Eliminar(id);
        }
        //LISTAR ROLES
        public DataTable ListarRoles()
        {
            return dao.ListarRoles();
        }
    }
}
