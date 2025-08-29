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
    public partial class frmPrincipalRegistro : Form
    {

        
        frmRegistrarUsuario frmRegistarUsuario = new frmRegistrarUsuario();
        frnLogin frmLogin = new frnLogin();
        public frmPrincipalRegistro()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frmRegistarUsuario);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
           
            pnlPrincipal.Controls.Add(frmLogin);
        }

        private void frmPrincipalRegistro_Load(object sender, EventArgs e)
        {
            pnlPrincipal.Controls.Clear();
            pnlPrincipal.Controls.Add(frmLogin);
        }
    }
}
