using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmtipoplato : System.Web.UI.Page
    {
        private TipoPlatoBAL bal = new TipoPlatoBAL();
        private TipoPlatoBO obj = new TipoPlatoBO();

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            chkEst.Checked = false;
        }

        private void CargarTipoPlato()
        {
            gvTipoPlato.DataSource = bal.findAll();
            gvTipoPlato.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bloquear();
                txtCod.ReadOnly = true;
                CargarTipoPlato();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            Limpiar();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.setCode().ToString();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNom.Text))
            {
                Util.MensajePersonalizado(this, "Ingrese el nombre");
                return;
            }
            obj.nombre = txtNom.Text;
            obj.estado = chkEst.Checked;
            if (bal.add(obj))
            {
                Util.MensajePersonalizado(this, "Se registró el Tipo de Plato");
                CargarTipoPlato();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "No se registró el tipo de plato");
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            obj.codigo = Convert.ToInt32(txtCod.Text);
            obj.nombre = txtNom.Text;
            obj.estado = chkEst.Checked;
            if (bal.update(obj, obj.codigo))
            {
                Util.MensajePersonalizado(this, "Se actualizó el Tipo de Plato");
                CargarTipoPlato();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "No se pudo actualizar el Tipo de Plato");
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int cod = Convert.ToInt32(txtCod.Text);
            if (bal.delete(cod))
            {
                Util.MensajePersonalizado(this, "Se eliminó el Tipo de Plato");
                CargarTipoPlato();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
            else
            {
                Util.MensajePersonalizado(this, "No se pudo eliminar el Tipo de Plato");
            }
        }

        protected void btnHabilitar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmhabilitartipoplato.aspx");
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmbuscartipoplato.aspx");
        }

        protected void gvTipoPlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvTipoPlato.Rows[index];
                txtCod.Text = row.Cells[0].Text;
                txtNom.Text = row.Cells[1].Text;
                chkEst.Checked = (row.Cells[2].Controls[0] as DataBoundLiteralControl).Text.Trim() == "Habilitado";
            }
        }
    }
}