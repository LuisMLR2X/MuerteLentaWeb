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
    public class ClienteDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<ClienteBO> findAll()
        {
            List<ClienteBO> lista = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarClienteTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(MapearCliente(dr));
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

        public List<ClienteBO> findAllCustom()
        {
            List<ClienteBO> lista = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarCliente";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(MapearCliente(dr));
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

        public bool add(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);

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

        public ClienteBO findById(int id)
        {
            ClienteBO obj = null;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarClienteXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = MapearCliente(dr);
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
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool update(ClienteBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);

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

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarCliente";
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
                cmd.CommandText = "SP_HabilitarCliente";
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

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoCliente";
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

        private ClienteBO MapearCliente(SqlDataReader dr)
        {
            ClienteBO obj = new ClienteBO();
            obj.codigo = Convert.ToInt32(dr["codcli"]);
            obj.nombre = dr["nomcli"].ToString();
            obj.apepat = dr["apepcli"].ToString();
            obj.apemat = dr["apemcli"].ToString();
            obj.numdoc = dr["numdoc"].ToString();
            obj.fecha = Convert.ToDateTime(dr["feccli"]);
            obj.direccion = dr["dircli"].ToString();
            obj.telefono = dr["telcli"].ToString();
            obj.celular = dr["celcli"].ToString();
            obj.correo = dr["corcli"].ToString();
            obj.estado = Convert.ToBoolean(dr["estcli"]);

            obj.distrito = new DistritoBO
            {
                codigo = Convert.ToInt32(dr["coddis"]),
                nombre = dr["nomdis"].ToString()
            };
            obj.sexo = new SexoBO
            {
                codigo = Convert.ToInt32(dr["codsex"]),
                nombre = dr["nomsex"].ToString()
            };
            obj.tipodocumento = new TipoDocumentoBO
            {
                codigo = Convert.ToInt32(dr["codtipd"]),
                nombre = dr["nomtipd"].ToString()
            };

            return obj;
        }
    }
}
