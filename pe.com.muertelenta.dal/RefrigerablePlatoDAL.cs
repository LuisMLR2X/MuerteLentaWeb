using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class RefrigerablePlatoDAL
    {
        //crear un objeto de la clase Conexion
        private ConexionDAL objconexion = new ConexionDAL();

        //objeto SqlCommand -> consultas SQL
        private SqlCommand cmd;

        //objeto de SqlDataReader -> resultados de una consulta
        private SqlDataReader dr;

        //creamos una variable para los resultados de la actualizacion de la BD
        private int res = 0;

        //creamos funciones para utilizar los procedimientos almacenados
        //funcion para mostrar todos los tipos de platos
        public List<RefrigerablePlatoBO> findAll()
        {
            //creamos una lista de tipo plato
            List<RefrigerablePlatoBO> lista = new List<RefrigerablePlatoBO>();

            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarRefrigerablePlatoTodo";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    RefrigerablePlatoBO obj = new RefrigerablePlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codrefp"]);
                    obj.nombre = dr["nomrefp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrefp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //funcion para mostrar todos los tipos de platos habilitados

        public List<RefrigerablePlatoBO> findAllCustom()
        {
            //creamos una lista de tipo plato
            List<RefrigerablePlatoBO> lista = new List<RefrigerablePlatoBO>();


            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarRefrigerablePlato";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    RefrigerablePlatoBO obj = new RefrigerablePlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codrefp"]);
                    obj.nombre = dr["nomrefp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrefp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para registrar tipo plato
        public bool add(RefrigerablePlatoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para buscar por codigo
        public RefrigerablePlatoBO findById(int id)
        {
            //creamos un objeto de tipo plato
            RefrigerablePlatoBO lista = new RefrigerablePlatoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarRefrigerablePlatoXCodigo";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.codigo = Convert.ToInt32(dr["codrefp"]);
                    lista.nombre = dr["nomrefp"].ToString();
                    lista.estado = Convert.ToBoolean(dr["estrefp"]);
                }

                return lista;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para actualizar tipo plato
        public bool update(RefrigerablePlatoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para eliminar tipo plato
        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para habilitar tipo plato
        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para que muestre el siguiente codigo
        public int setCode()
        {
            //creamos una variable para el codigo
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();

                //evaluamos el valor
                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }

                //devolvemos el codigo
                return code;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }
    }
}
