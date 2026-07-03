using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmrefrigerableplato : System.Web.UI.Page
    {
        private RefrigerablePlatoBAL bal = new RefrigerablePlatoBAL();
        private RefrigerablePlatoBO obj = new RefrigerablePlatoBO();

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

        private void CargarDatos()
        {
            gvRefrigerablePlato.DataSource = bal.findAll();
            gvRefrigerablePlato.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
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
            obj.nombre = txtNom.Text;
            obj.estado = chkEst.Checked;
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
            Util.AbrirPagina("frmhabilitarrefrigerableplato.aspx");
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmbuscarrefrigerableplato.aspx");
        }

        protected void gvRefrigerablePlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvRefrigerablePlato.Rows[index];
                txtCod.Text = row.Cells[0].Text;
                txtNom.Text = row.Cells[1].Text;
                chkEst.Checked = (row.Cells[2].Controls[0] as DataBoundLiteralControl).Text.Trim() == "Habilitado";
            }
        }
    }
}