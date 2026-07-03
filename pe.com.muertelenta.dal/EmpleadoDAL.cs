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
    public class EmpleadoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<EmpleadoBO> findAll()
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleadoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };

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

        public List<EmpleadoBO> findAllCustom()
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleado";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };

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

        public bool add(EmpleadoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarEmpleado";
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
                cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@clave", obj.clave);
                cmd.Parameters.AddWithValue("@sueldo", obj.sueldo);
                cmd.Parameters.AddWithValue("@numhor", obj.numhoras);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codrol", obj.rol.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);
                cmd.Parameters.AddWithValue("@codestc", obj.estadocivil.codigo);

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

        public EmpleadoBO findById(int id)
        {
            EmpleadoBO obj = new EmpleadoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarEmpleadoXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };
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

        public bool update(EmpleadoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarEmpleado";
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
                cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@clave", obj.clave);
                cmd.Parameters.AddWithValue("@sueldo", obj.sueldo);
                cmd.Parameters.AddWithValue("@numhor", obj.numhoras);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codrol", obj.rol.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);
                cmd.Parameters.AddWithValue("@codestc", obj.estadocivil.codigo);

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
                cmd.CommandText = "SP_EliminarEmpleado";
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
                cmd.CommandText = "SP_HabilitarEmpleado";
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
                cmd.CommandText = "SP_CodigoEmpleado";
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


        public List<EmpleadoBO> login(string usuario, string clave)
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ValidarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();

                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    RolBO objrol = new RolBO();
                    objrol.codigo = Convert.ToInt32(dr["codrol"]);
                    objrol.nombre = dr["nomrol"].ToString();
                    obj.rol = objrol;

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


        //validar empleado
    }
}
