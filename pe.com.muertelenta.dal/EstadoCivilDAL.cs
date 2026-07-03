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
    public class EstadoCivilDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();

        public List<EstadoCivilBO> findAll()
        {
            List<EstadoCivilBO> lista = new List<EstadoCivilBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarEstadoCivilTodo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                EstadoCivilBO obj = new EstadoCivilBO();
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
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

        public List<EstadoCivilBO> findAllCustom()
        {
            List<EstadoCivilBO> lista = new List<EstadoCivilBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                EstadoCivilBO obj = new EstadoCivilBO();
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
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

        public bool add(EstadoCivilBO obj)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_RegistrarEstadoCivil", con))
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

        public EstadoCivilBO findById(int id)
        {
            EstadoCivilBO obj = new EstadoCivilBO();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_BuscarEstadoCivilXCodigo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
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

        public bool update(EstadoCivilBO obj, int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_ActualizarEstadoCivil", con))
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
                    using (SqlCommand cmd = new SqlCommand("SP_EliminarEstadoCivil", con))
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
                    using (SqlCommand cmd = new SqlCommand("SP_HabilitarEstadoCivil", con))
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
                    using (SqlCommand cmd = new SqlCommand("SP_CodigoEstadoCivil", con))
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
