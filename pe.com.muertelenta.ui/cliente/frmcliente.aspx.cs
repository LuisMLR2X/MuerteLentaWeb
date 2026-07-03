using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Web;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.cliente
{
    public partial class frmcliente : System.Web.UI.Page
    {
        private ClienteBAL bal = new ClienteBAL();
        private ClienteBO obj = new ClienteBO();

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
            ddlDistrito.Enabled = false;
            ddlSexo.Enabled = false;
            ddlTipoDoc.Enabled = false;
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
            ddlDistrito.Enabled = true;
            ddlSexo.Enabled = true;
            ddlTipoDoc.Enabled = true;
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
            ddlDistrito.ClearSelection();
            ddlSexo.ClearSelection();
            ddlTipoDoc.ClearSelection();
            chkEst.Checked = false;
        }

        private void CargarCombos()
        {
            ddlDistrito.DataSource = new DistritoBAL().findAllCustom();
            ddlDistrito.DataTextField = "nombre";
            ddlDistrito.DataValueField = "codigo";
            ddlDistrito.DataBind();

            ddlSexo.DataSource = new SexoBAL().findAllCustom();
            ddlSexo.DataTextField = "nombre";
            ddlSexo.DataValueField = "codigo";
            ddlSexo.DataBind();

            ddlTipoDoc.DataSource = new TipoDocumentoBAL().findAllCustom();
            ddlTipoDoc.DataTextField = "nombre";
            ddlTipoDoc.DataValueField = "codigo";
            ddlTipoDoc.DataBind();
        }

        private void CargarDatos()
        {
            gvCliente.DataSource = bal.findAll();
            gvCliente.DataBind();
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
            obj.estado = chkEst.Checked;
            obj.distrito = new DistritoBO { codigo = Convert.ToInt32(ddlDistrito.SelectedValue) };
            obj.sexo = new SexoBO { codigo = Convert.ToInt32(ddlSexo.SelectedValue) };
            obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(ddlTipoDoc.SelectedValue) };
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
            Util.AbrirPagina("frmhabilitarcliente.aspx");
        }

        protected void btnIrBuscar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmbuscarcliente.aspx");
        }

        protected void gvCliente_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                int cod = Convert.ToInt32(gvCliente.Rows[index].Cells[0].Text);

                ClienteBO cli = bal.findById(cod);
                if (cli != null)
                {
                    txtCod.Text = cli.codigo.ToString();
                    txtNom.Text = HttpUtility.HtmlDecode(cli.nombre);
                    txtApePat.Text = HttpUtility.HtmlDecode(cli.apepat);
                    txtApeMat.Text = HttpUtility.HtmlDecode(cli.apemat);
                    txtNumDoc.Text = HttpUtility.HtmlDecode(cli.numdoc);
                    txtFec.Text = cli.fecha.ToString("yyyy-MM-dd");
                    txtDir.Text = HttpUtility.HtmlDecode(cli.direccion);
                    txtTel.Text = HttpUtility.HtmlDecode(cli.telefono);
                    txtCel.Text = HttpUtility.HtmlDecode(cli.celular);
                    txtCor.Text = HttpUtility.HtmlDecode(cli.correo);
                    chkEst.Checked = cli.estado;

                    ddlDistrito.ClearSelection();
                    if (ddlDistrito.Items.FindByValue(cli.distrito.codigo.ToString()) != null)
                    {
                        ddlDistrito.SelectedValue = cli.distrito.codigo.ToString();
                    }

                    ddlSexo.ClearSelection();
                    if (ddlSexo.Items.FindByValue(cli.sexo.codigo.ToString()) != null)
                    {
                        ddlSexo.SelectedValue = cli.sexo.codigo.ToString();
                    }

                    ddlTipoDoc.ClearSelection();
                    if (ddlTipoDoc.Items.FindByValue(cli.tipodocumento.codigo.ToString()) != null)
                    {
                        ddlTipoDoc.SelectedValue = cli.tipodocumento.codigo.ToString();
                    }
                }
            }
        }
    }
}