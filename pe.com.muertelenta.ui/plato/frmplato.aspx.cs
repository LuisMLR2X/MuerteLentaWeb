using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Web.UI;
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

        protected void btnBuscar_Click(object sender, EventArgs e)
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
                GridViewRow row = gvPlato.Rows[index];

                txtCod.Text = row.Cells[0].Text;
                txtNom.Text = row.Cells[1].Text;
                txtDesc.Text = row.Cells[2].Text;
                txtPre.Text = row.Cells[3].Text;
                txtCan.Text = row.Cells[4].Text;
                txtFecIng.Text = Convert.ToDateTime(row.Cells[5].Text).ToString("yyyy-MM-dd");
                txtFecCad.Text = Convert.ToDateTime(row.Cells[6].Text).ToString("yyyy-MM-dd");

                string nomTipoPlato = (row.Cells[7].Controls[0] as DataBoundLiteralControl)?.Text.Trim() ?? row.Cells[7].Text.Trim();
                ddlTipoPlato.ClearSelection();
                if (ddlTipoPlato.Items.FindByText(nomTipoPlato) != null)
                    ddlTipoPlato.Items.FindByText(nomTipoPlato).Selected = true;

                string nomRefPlato = (row.Cells[8].Controls[0] as DataBoundLiteralControl)?.Text.Trim() ?? row.Cells[8].Text.Trim();
                ddlRefPlato.ClearSelection();
                if (ddlRefPlato.Items.FindByText(nomRefPlato) != null)
                    ddlRefPlato.Items.FindByText(nomRefPlato).Selected = true;

                chkEst.Checked = (row.Cells[9].Controls[0] as DataBoundLiteralControl).Text.Trim() == "Habilitado";
            }
        }
    }
}