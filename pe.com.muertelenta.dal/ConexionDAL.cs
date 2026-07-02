using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class ConexionDAL
    {
        //cadena de conexion
        private string cadena = "Data Source=DESKTOP-SI1HCLT; Initial Catalog=bdmuertelenta20261; Integrated Security=True; TrustServerCertificate=True;";

        //creamos un objeto de tipo SqlConnection
        private SqlConnection xcon;

        //creamos una funcion para poder conectarnos
        public SqlConnection Conectar()
        {
            try
            {
                //instanciamos la cadena de conexion
                xcon = new SqlConnection(cadena);
                //abrimos la conexion
                xcon.Open();
                //devolvemos la conexion
                return xcon;
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex);
                return null;
            }
        }

        //creamos un procedimiento para cerrar la conexion
        public void CerrarConexion()
        {
            //cerramos la conexion
            xcon.Close();
            //liberamos los recursos
            xcon.Dispose();
        }
    }
}
