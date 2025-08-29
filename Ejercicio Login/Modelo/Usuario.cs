using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelo
{
    public class Usuario
    {
        private int id;
        private string nombre;
        private string email;
        private string clave;
        private int rolId;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Clave { get => clave; set => clave = value; }
        public int RolId { get => rolId; set => rolId = value; }

        public bool RegistrarUsuario()
        {
            try
            {
                SqlConnection conn = ConexionDB.Conectar();
                string queryhas = "INSERT INTO Usuarios (Nombre, Email, clave, RolId) VALUES (@Nombre, @Email, @clave, @RolId)";

                SqlCommand insertar = new SqlCommand(queryhas, conn);
                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@Email", email);
                insertar.Parameters.AddWithValue("@clave", clave);
                insertar.Parameters.AddWithValue("@RolId", RolId);

                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Este Usuario ya existe, utilice otro correo electrónico");
                return false;
            }
        }

        public bool VerificarLogin(string correo, string clave)
        {
            // La variable hash sirve para guardar y recuperar la contraseña
            // y poder comparar con lo que estoy escribiendo en el textbox
            string hashEnBaseDeDatos = "";

            SqlConnection conn = ConexionDB.Conectar();
            string query = "SELECT clave FROM Usuarios WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Email", correo);

            // EjecutarScalar es el método que ejecuta el servidor la petición query y devuelve un valor
            // En este caso devolverá el valor de la contraseña según el correo que mandé
            // Puedes agregar esto si quieres debuggear
            // MessageBox.Show("ejecutaescala: " + cmd.ExecuteScalar());

            if (cmd.ExecuteScalar() == null)
            {
                return false;
            }
            else
            {
                // Aquí lo que se hace es lo siguiente:
                // La variable toma el valor que trae la petición que hice a la base de datos
                // ToString() me ayuda a convertirlo al tipo de dato
                hashEnBaseDeDatos = cmd.ExecuteScalar().ToString();

                // BCrypt.Net.BCrypt.Verify() - esta función es de la librería que descargamos
                // compara el valor del texto que se escribió en el form
                // con el valor que está guardado en la base de datos
                // por eso este método pide 2 argumentos: correo y clave
                // y devuelve true si la contraseña coincide o false si no
                return BCrypt.Net.BCrypt.Verify(clave, hashEnBaseDeDatos);
            }
        }

        public static DataTable cargarRoles()
        {
            SqlConnection conn = ConexionDB.Conectar();
            string querycargar = "select Id_rol,Nombre from Roles;";
            SqlDataAdapter dt = new SqlDataAdapter (querycargar, conn);
            DataTable tabla = new DataTable();
            dt.Fill (tabla);
            return tabla;
        }
    }
}
