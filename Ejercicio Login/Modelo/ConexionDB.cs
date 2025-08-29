using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelo
    /// sara lopez 20240539
{
    public class ConexionDB
    {
        private static string servidor = "LAB02-DS-EQ04\\SQLEXPRESS";
        private static string dbdata = "usuariosencrypt";

        public static SqlConnection Conectar()
        {
            try
            {
                string cadena = $"Data Source={servidor};Initial Catalog={dbdata};Integrated Security=true;";
                SqlConnection conexion = new SqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar al servidor" + ex, "Error de Conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
