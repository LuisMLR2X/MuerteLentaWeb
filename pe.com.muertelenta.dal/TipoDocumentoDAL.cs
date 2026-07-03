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
    public class TipoDocumentoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();

        public List<TipoDocumentoBO> findAll()
        {
            List<TipoDocumentoBO> lista = new List<TipoDocumentoBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarTipoDocumentoTodo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                TipoDocumentoBO obj = new TipoDocumentoBO();
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public List<TipoDocumentoBO> findAllCustom()
        {
            List<TipoDocumentoBO> lista = new List<TipoDocumentoBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                TipoDocumentoBO obj = new TipoDocumentoBO();
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool add(TipoDocumentoBO obj)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_RegistrarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public TipoDocumentoBO findById(int id)
        {
            TipoDocumentoBO obj = new TipoDocumentoBO();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_BuscarTipoDocumentoXCodigo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                            }
                        }
                    }
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool update(TipoDocumentoBO obj, int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_ActualizarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool delete(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_EliminarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool enable(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_HabilitarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_CodigoTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            code = Convert.ToInt32(result);
                        }
                    }
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
