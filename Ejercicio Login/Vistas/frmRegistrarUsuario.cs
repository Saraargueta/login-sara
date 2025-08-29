using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas
{
    public partial class frmRegistrarUsuario : UserControl
    {
        public frmRegistrarUsuario()
        {
            InitializeComponent();
        }

        private void frmRegistrarUsuario_Load(object sender, EventArgs e)
        {
            cargarRoles();
        }

        private void cargarRoles()
        {
            cmbRoles.DataSource = null;
            cmbRoles.DataSource = Usuario.cargarRoles();
            cmbRoles.DisplayMember = "Nombre";
            cmbRoles.ValueMember = "Id_rol";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Usuario user = new Usuario();
            user.Nombre = txtNombre.Text;
            user.Email = txtCorreo.Text;
            user.Clave = BCrypt.Net.BCrypt.HashPassword(txtClave.Text);
            user.RolId = Convert.ToInt32(cmbRoles.SelectedValue);
            if (user.RegistrarUsuario() == true)
            {
                MessageBox.Show("Usuario registrado:Bienvenido " + user.Nombre);
            }
        }
    }
}
