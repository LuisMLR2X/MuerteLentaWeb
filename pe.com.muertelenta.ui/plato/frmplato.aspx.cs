using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Web;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmplato : System.Web.UI.Page
    {
        private PlatoBAL bal = new PlatoBAL();
        private PlatoBO obj = new PlatoBO();

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            txtDesc.Enabled = false;
            txtPre.Enabled = false;
            txtCan.Enabled = false;
            txtFecIng.Enabled = false;
            txtFecCad.Enabled = false;
            ddlTipoPlato.Enabled = false;
            ddlRefPlato.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            txtDesc.Enabled = true;
            txtPre.Enabled = true;
            txtCan.Enabled = true;
            txtFecIng.Enabled = true;
            txtFecCad.Enabled = true;
            ddlTipoPlato.Enabled = true;
            ddlRefPlato.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            txtDesc.Text = "";
            txtPre.Text = "";
            txtCan.Text = "";
            txtFecIng.Text = "";
            txtFecCad.Text = "";
            ddlTipoPlato.ClearSelection();
            ddlRefPlato.ClearSelection();
            chkEst.Checked = false;
        }

        private void CargarCombos()
        {
            ddlTipoPlato.DataSource = new TipoPlatoBAL().findAllCustom();
            ddlTipoPlato.DataTextField = "nombre";
            ddlTipoPlato.DataValueField = "codigo";
            ddlTipoPlato.DataBind();

            ddlRefPlato.DataSource = new RefrigerablePlatoBAL().findAllCustom();
            ddlRefPlato.DataTextField = "nombre";
            ddlRefPlato.DataValueField = "codigo";
            ddlRefPlato.DataBind();
        }

        private void CargarDatos()
        {
            gvPlato.DataSource = bal.findAll();
            gvPlato.DataBind();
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
            obj.descripcion = txtDesc.Text;
            obj.precio = Convert.ToDecimal(txtPre.Text);
            obj.cantidad = Convert.ToInt32(txtCan.Text);
            obj.fechaingreso = Convert.ToDateTime(txtFecIng.Text);
            obj.fechacaducidad = Convert.ToDateTime(txtFecCad.Text);
            obj.estado = chkEst.Checked;
            obj.tipoplato = new TipoPlatoBO { codigo = Convert.ToInt32(ddlTipoPlato.SelectedValue) };
            obj.refrigerableplato = new RefrigerablePlatoBO { codigo = Convert.ToInt32(ddlRefPlato.SelectedValue) };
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
            Util.AbrirPagina("frmhabilitarplato.aspx");
        }

        protected void btnIrBuscar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmbuscarplato.aspx");
        }

        protected void gvPlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                int cod = Convert.ToInt32(gvPlato.Rows[index].Cells[0].Text);

                PlatoBO plat = bal.findById(cod);
                if (plat != null)
                {
                    txtCod.Text = plat.codigo.ToString();
                    txtNom.Text = HttpUtility.HtmlDecode(plat.nombre);
                    txtDesc.Text = HttpUtility.HtmlDecode(plat.descripcion);
                    txtPre.Text = plat.precio.ToString();
                    txtCan.Text = plat.cantidad.ToString();
                    txtFecIng.Text = plat.fechaingreso.ToString("yyyy-MM-dd");
                    txtFecCad.Text = plat.fechacaducidad.ToString("yyyy-MM-dd");
                    chkEst.Checked = plat.estado;

                    ddlTipoPlato.ClearSelection();
                    if (ddlTipoPlato.Items.FindByText(plat.tipoplato.nombre) != null)
                        ddlTipoPlato.Items.FindByText(plat.tipoplato.nombre).Selected = true;

                    ddlRefPlato.ClearSelection();
                    if (ddlRefPlato.Items.FindByText(plat.refrigerableplato.nombre) != null)
                        ddlRefPlato.Items.FindByText(plat.refrigerableplato.nombre).Selected = true;
                }
            }
        }
    }
}