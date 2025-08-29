using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/// summary: sara Lopez 20240539

namespace Vistas
{
    public partial class frnLogin : UserControl
    {
        public frnLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            if (!(string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtClave.Text)))
            {
                string clave = txtClave.Text;
                string correo = txtCorreo.Text;

                Modelo.Usuario usuario = new Modelo.Usuario();
        
                if (usuario.VerificarLogin(correo, clave))
                {
                    MessageBox.Show("Inicio de sesión exitoso");
                  
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
           
                    Form parentForm = this.FindForm();
                    if (parentForm != null)
                    {
                        parentForm.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Datos incorrectos");
                }
            }
            else
            {
                MessageBox.Show("Por favor llena los campos requeridos");
            }
        }

        private void pnlRecuperarContra_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
