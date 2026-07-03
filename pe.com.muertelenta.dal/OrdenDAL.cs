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
    public class OrdenDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public bool add(OrdenBO obj)
        {
            SqlConnection xcon = null;
            SqlTransaction transaccion = null;

            try
            {
                xcon = objconexion.Conectar();
                if (xcon == null)
                {
                    return false;
                }

                transaccion = xcon.BeginTransaction();

                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarOrden";
                cmd.Connection = xcon;
                cmd.Transaction = transaccion;

                cmd.Parameters.AddWithValue("@codcli", obj.cliente.codigo);
                cmd.Parameters.AddWithValue("@codemp", obj.empleado.codigo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                SqlParameter parametrosalida = new SqlParameter("@nroord", SqlDbType.Int);
                parametrosalida.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(parametrosalida);
                cmd.ExecuteNonQuery();

                int codigoOrden = Convert.ToInt32(parametrosalida.Value);

                foreach (DetalleOrdenBO detalle in obj.detalles)
                {
                    SqlCommand cmddetalle = new SqlCommand("SP_RegistrarDetalleOrden", xcon, transaccion);
                    cmddetalle.CommandType = CommandType.StoredProcedure;
                    cmddetalle.Parameters.AddWithValue("@nroord", codigoOrden);
                    cmddetalle.Parameters.AddWithValue("@codplat", detalle.codigoplato);
                    cmddetalle.Parameters.AddWithValue("@cantidad", detalle.cantidad);
                    cmddetalle.Parameters.AddWithValue("@precio", detalle.precio);
                    cmddetalle.ExecuteNonQuery();
                }

                transaccion.Commit();
                return true;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                if (transaccion != null)
                {
                    try
                    {
                        transaccion.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        Debug.WriteLine(rollbackEx.Message);
                    }
                }
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoOrden";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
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
            }
        }

        public List<OrdenBO> OrderDetails()
        {
            List<OrdenBO> lista = new List<OrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarOrdenDetalle";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    OrdenBO obj = new OrdenBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.fecha = Convert.ToDateTime(dr["fechaord"]);
                    obj.estado = Convert.ToBoolean(dr["estord"]);

                    obj.cliente.nombre = dr["nomcli"].ToString();
                    obj.cliente.apepat = dr["apepcli"].ToString();
                    obj.cliente.apemat = dr["apemcli"].ToString();

                    obj.empleado.nombre = dr["nomemp"].ToString();
                    obj.empleado.apepat = dr["apepemp"].ToString();
                    obj.empleado.apemat = dr["apememp"].ToString();

                    obj.subtotal = Convert.ToDecimal(dr["Subtotal"]);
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
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<OrdenBO> Order()
        {
            List<OrdenBO> lista = new List<OrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarOrden";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    OrdenBO obj = new OrdenBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.fecha = Convert.ToDateTime(dr["fechaord"]);
                    obj.estado = Convert.ToBoolean(dr["estord"]);

                    obj.cliente.nombre = dr["nomcli"].ToString();
                    obj.cliente.apepat = dr["apepcli"].ToString();
                    obj.cliente.apemat = dr["apemcli"].ToString();

                    obj.empleado.nombre = dr["nomemp"].ToString();
                    obj.empleado.apepat = dr["apepemp"].ToString();
                    obj.empleado.apemat = dr["apememp"].ToString();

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
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<DetalleOrdenBO> Details(int cod)
        {
            List<DetalleOrdenBO> lista = new List<DetalleOrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDetalle";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", cod);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DetalleOrdenBO obj = new DetalleOrdenBO();
                    PlatoBO objplat = new PlatoBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.cantidad = Convert.ToInt32(dr["cantidad"]);
                    obj.precio = Convert.ToDecimal(dr["precio"]);

                    objplat.codigo = Convert.ToInt32(dr["codplat"]);
                    objplat.nombre = dr["nomplat"].ToString();
                    obj.plato = objplat;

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
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool disable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_AnularOrden";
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
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarOrden";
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
            }
        }
    }
}
