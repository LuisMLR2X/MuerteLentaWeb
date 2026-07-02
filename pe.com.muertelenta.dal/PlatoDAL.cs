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
    public class PlatoDAL
    {
        // crear objeto conexion
        private ConexionDAL objconexion = new ConexionDAL();

        // objeto SQL
        private SqlCommand cmd;

        // objeto DataReader
        private SqlDataReader dr;

        // resultado
        private int res = 0;

        public List<PlatoBO> findAll()
        {
            List<PlatoBO> lista = new List<PlatoBO>();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPlatoTodo";
                cmd.Connection = objconexion.Conectar();

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PlatoBO obj = new PlatoBO();

                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();

                    lista.Add(obj);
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

        public List<PlatoBO> findAllCustom()
        {
            List<PlatoBO> lista = new List<PlatoBO>();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPlato";
                cmd.Connection = objconexion.Conectar();

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PlatoBO obj = new PlatoBO();

                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();

                    lista.Add(obj);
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

        public bool add(PlatoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@descripcion", obj.descripcion);
                cmd.Parameters.AddWithValue("@precio", obj.precio);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@fecha", obj.fechaingreso);
                cmd.Parameters.AddWithValue("@caducidad", obj.fechacaducidad);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                // claves foraneas
                cmd.Parameters.AddWithValue("@codtipp", obj.tipoplato.codigo);
                cmd.Parameters.AddWithValue("@codrefp", obj.refrigerableplato.codigo);

                res = cmd.ExecuteNonQuery();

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

        public PlatoBO findById(int id)
        {
            PlatoBO obj = new PlatoBO();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarPlatoXCodigo";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();
                }

                return obj;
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

        public bool update(PlatoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", obj.codigo);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@descripcion", obj.descripcion);
                cmd.Parameters.AddWithValue("@precio", obj.precio);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@fecha", obj.fechaingreso);
                cmd.Parameters.AddWithValue("@caducidad", obj.fechacaducidad);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                // claves foraneas
                cmd.Parameters.AddWithValue("@codtipp", obj.tipoplato.codigo);
                cmd.Parameters.AddWithValue("@codrefp", obj.refrigerableplato.codigo);

                res = cmd.ExecuteNonQuery();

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

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();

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

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();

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

        public int setCode()
        {
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoPlato";
                cmd.Connection = objconexion.Conectar();

                object res = cmd.ExecuteScalar();

                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }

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
