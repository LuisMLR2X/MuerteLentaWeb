using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Web;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.empleado
{
    public partial class frmempleado : System.Web.UI.Page
    {
        private EmpleadoBAL bal = new EmpleadoBAL();
        private EmpleadoBO obj = new EmpleadoBO();

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            txtApePat.Enabled = false;
            txtApeMat.Enabled = false;
            txtNumDoc.Enabled = false;
            txtFec.Enabled = false;
            txtDir.Enabled = false;
            txtTel.Enabled = false;
            txtCel.Enabled = false;
            txtCor.Enabled = false;
            txtUsu.Enabled = false;
            txtCla.Enabled = false;
            txtSue.Enabled = false;
            txtNumHor.Enabled = false;
            ddlDistrito.Enabled = false;
            ddlRol.Enabled = false;
            ddlSexo.Enabled = false;
            ddlTipoDoc.Enabled = false;
            ddlEstadoCivil.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            txtApePat.Enabled = true;
            txtApeMat.Enabled = true;
            txtNumDoc.Enabled = true;
            txtFec.Enabled = true;
            txtDir.Enabled = true;
            txtTel.Enabled = true;
            txtCel.Enabled = true;
            txtCor.Enabled = true;
            txtUsu.Enabled = true;
            txtCla.Enabled = true;
            txtSue.Enabled = true;
            txtNumHor.Enabled = true;
            ddlDistrito.Enabled = true;
            ddlRol.Enabled = true;
            ddlSexo.Enabled = true;
            ddlTipoDoc.Enabled = true;
            ddlEstadoCivil.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            txtApePat.Text = "";
            txtApeMat.Text = "";
            txtNumDoc.Text = "";
            txtFec.Text = "";
            txtDir.Text = "";
            txtTel.Text = "";
            txtCel.Text = "";
            txtCor.Text = "";
            txtUsu.Text = "";
            txtCla.Text = "";
            txtSue.Text = "";
            txtNumHor.Text = "";
            ddlDistrito.ClearSelection();
            ddlRol.ClearSelection();
            ddlSexo.ClearSelection();
            ddlTipoDoc.ClearSelection();
            ddlEstadoCivil.ClearSelection();
            chkEst.Checked = false;
        }

        private void CargarCombos()
        {
            ddlDistrito.DataSource = new DistritoBAL().findAllCustom();
            ddlDistrito.DataTextField = "nombre";
            ddlDistrito.DataValueField = "codigo";
            ddlDistrito.DataBind();

            ddlRol.DataSource = new RolBAL().findAllCustom();
            ddlRol.DataTextField = "nombre";
            ddlRol.DataValueField = "codigo";
            ddlRol.DataBind();

            ddlSexo.DataSource = new SexoBAL().findAllCustom();
            ddlSexo.DataTextField = "nombre";
            ddlSexo.DataValueField = "codigo";
            ddlSexo.DataBind();

            ddlTipoDoc.DataSource = new TipoDocumentoBAL().findAllCustom();
            ddlTipoDoc.DataTextField = "nombre";
            ddlTipoDoc.DataValueField = "codigo";
            ddlTipoDoc.DataBind();

            ddlEstadoCivil.DataSource = new EstadoCivilBAL().findAllCustom();
            ddlEstadoCivil.DataTextField = "nombre";
            ddlEstadoCivil.DataValueField = "codigo";
            ddlEstadoCivil.DataBind();
        }

        private void CargarDatos()
        {
            gvEmpleado.DataSource = bal.findAll();
            gvEmpleado.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCombos();
                Bloquear();
                txtCod.ReadOnly = true;
                CargarDatos();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            Limpiar();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.setCode().ToString();
        }

        private void LlenarObjeto()
        {
            obj.nombre = txtNom.Text;
            obj.apepat = txtApePat.Text;
            obj.apemat = txtApeMat.Text;
            obj.numdoc = txtNumDoc.Text;
            obj.fecha = Convert.ToDateTime(txtFec.Text);
            obj.direccion = txtDir.Text;
            obj.telefono = txtTel.Text;
            obj.celular = txtCel.Text;
            obj.correo = txtCor.Text;
            obj.usuario = txtUsu.Text;
            obj.clave = txtCla.Text;
            obj.sueldo = Convert.ToDecimal(txtSue.Text);
            obj.numhoras = Convert.ToInt32(txtNumHor.Text);
            obj.estado = chkEst.Checked;
            obj.distrito = new DistritoBO { codigo = Convert.ToInt32(ddlDistrito.SelectedValue) };
            obj.rol = new RolBO { codigo = Convert.ToInt32(ddlRol.SelectedValue) };
            obj.sexo = new SexoBO { codigo = Convert.ToInt32(ddlSexo.SelectedValue) };
            obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(ddlTipoDoc.SelectedValue) };
            obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(ddlEstadoCivil.SelectedValue) };
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNom.Text))
            {
                Util.MensajePersonalizado(this, "Ingrese el nombre");
                return;
            }
            LlenarObjeto();
            if (bal.add(obj))
            {
                Util.MensajePersonalizado(this, "Se registró correctamente");
                CargarDatos();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "Error al registrar");
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            obj.codigo = Convert.ToInt32(txtCod.Text);
            LlenarObjeto();
            if (bal.update(obj, obj.codigo))
            {
                Util.MensajePersonalizado(this, "Se actualizó correctamente");
                CargarDatos();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "Error al actualizar");
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int cod = Convert.ToInt32(txtCod.Text);
            if (bal.delete(cod))
            {
                Util.MensajePersonalizado(this, "Se eliminó correctamente");
                CargarDatos();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "Error al eliminar");
            }
        }

        protected void btnHabilitar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmhabilitarempleado.aspx");
        }

        protected void btnIrBuscar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmbuscarempleado.aspx");
        }

        protected void gvEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                int cod = Convert.ToInt32(gvEmpleado.Rows[index].Cells[0].Text);

                EmpleadoBO emp = bal.findById(cod);
                if (emp != null)
                {
                    txtCod.Text = emp.codigo.ToString();
                    txtNom.Text = HttpUtility.HtmlDecode(emp.nombre);
                    txtApePat.Text = HttpUtility.HtmlDecode(emp.apepat);
                    txtApeMat.Text = HttpUtility.HtmlDecode(emp.apemat);
                    txtNumDoc.Text = HttpUtility.HtmlDecode(emp.numdoc);
                    txtFec.Text = emp.fecha.ToString("yyyy-MM-dd");
                    txtDir.Text = HttpUtility.HtmlDecode(emp.direccion);
                    txtTel.Text = HttpUtility.HtmlDecode(emp.telefono);
                    txtCel.Text = HttpUtility.HtmlDecode(emp.celular);
                    txtCor.Text = HttpUtility.HtmlDecode(emp.correo);
                    txtUsu.Text = HttpUtility.HtmlDecode(emp.usuario);
                    txtCla.Text = HttpUtility.HtmlDecode(emp.clave);
                    txtSue.Text = emp.sueldo.ToString();
                    txtNumHor.Text = emp.numhoras.ToString();
                    chkEst.Checked = emp.estado;

                    ddlDistrito.ClearSelection();
                    if (ddlDistrito.Items.FindByValue(emp.distrito.codigo.ToString()) != null)
                        ddlDistrito.SelectedValue = emp.distrito.codigo.ToString();

                    ddlRol.ClearSelection();
                    if (ddlRol.Items.FindByValue(emp.rol.codigo.ToString()) != null)
                        ddlRol.SelectedValue = emp.rol.codigo.ToString();

                    ddlSexo.ClearSelection();
                    if (ddlSexo.Items.FindByValue(emp.sexo.codigo.ToString()) != null)
                        ddlSexo.SelectedValue = emp.sexo.codigo.ToString();

                    ddlTipoDoc.ClearSelection();
                    if (ddlTipoDoc.Items.FindByValue(emp.tipodocumento.codigo.ToString()) != null)
                        ddlTipoDoc.SelectedValue = emp.tipodocumento.codigo.ToString();

                    ddlEstadoCivil.ClearSelection();
                    if (ddlEstadoCivil.Items.FindByValue(emp.estadocivil.codigo.ToString()) != null)
                        ddlEstadoCivil.SelectedValue = emp.estadocivil.codigo.ToString();
                }
            }
        }
    }
}