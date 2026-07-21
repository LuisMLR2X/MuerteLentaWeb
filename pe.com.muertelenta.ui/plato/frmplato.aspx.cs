using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Diagnostics;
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
            ddlTipoPlato.SelectedIndex = 0;
            ddlRefPlato.SelectedIndex = 0;
            chkEst.Checked = false;
            txtNom.Focus();
        }

        private void CargarCombos()
        {
            var tipoplatos = new TipoPlatoBAL().findAllCustom();
            tipoplatos.Insert(0, new TipoPlatoBO { codigo = 0, nombre = "Seleccione un tipo de plato", estado = true });
            ddlTipoPlato.DataSource = tipoplatos;
            ddlTipoPlato.DataTextField = "nombre";
            ddlTipoPlato.DataValueField = "codigo";
            ddlTipoPlato.DataBind();

            var refrigerables = new RefrigerablePlatoBAL().findAllCustom();
            refrigerables.Insert(0, new RefrigerablePlatoBO { codigo = 0, nombre = "Seleccione un estado de refrigeracion", estado = true });
            ddlRefPlato.DataSource = refrigerables;
            ddlRefPlato.DataTextField = "nombre";
            ddlRefPlato.DataValueField = "codigo";
            ddlRefPlato.DataBind();
        }

        private void CargarDatos()
        {
            gvPlato.DataSource = bal.findAllCustom();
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
            Limpiar();
            Desbloquear();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.setCode().ToString();
        }

        private bool Validar()
        {
            if (txtNom.Text == "") { Util.MensajePersonalizado(this, "Ingrese el nombre"); txtNom.Focus(); return false; }
            if (txtDesc.Text == "") { Util.MensajePersonalizado(this, "Ingrese la descripcion"); txtDesc.Focus(); return false; }
            if (txtPre.Text == "") { Util.MensajePersonalizado(this, "Ingrese el precio"); txtPre.Focus(); return false; }
            if (txtCan.Text == "") { Util.MensajePersonalizado(this, "Ingrese la cantidad"); txtCan.Focus(); return false; }
            if (txtFecIng.Text == "") { Util.MensajePersonalizado(this, "Ingrese la fecha de ingreso"); txtFecIng.Focus(); return false; }
            if (txtFecCad.Text == "") { Util.MensajePersonalizado(this, "Ingrese la fecha de caducidad"); txtFecCad.Focus(); return false; }
            if (ddlTipoPlato.SelectedIndex == 0) { Util.MensajePersonalizado(this, "Seleccione un tipo de plato"); ddlTipoPlato.Focus(); return false; }
            if (ddlRefPlato.SelectedIndex == 0) { Util.MensajePersonalizado(this, "Seleccione un estado de refrigeracion"); ddlRefPlato.Focus(); return false; }
            return true;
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
            try
            {
                if (!Validar()) return;
                LlenarObjeto();

                if (bal.add(obj))
                {
                    Util.MensajePersonalizado(this, "Se registró el plato");
                    CargarDatos();
                    Limpiar();
                    Bloquear();
                    btnNuevo.Enabled = true;
                }
                else
                {
                    Util.MensajePersonalizado(this, "No se pudo registrar el plato");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Validar()) return;
                obj.codigo = Convert.ToInt32(txtCod.Text);
                LlenarObjeto();

                if (bal.update(obj, obj.codigo))
                {
                    Util.MensajePersonalizado(this, "Se actualizó el plato");
                    CargarDatos();
                    Limpiar();
                    Bloquear();
                    btnNuevo.Enabled = true;
                }
                else
                {
                    Util.MensajePersonalizado(this, "No se pudo actualizar el plato");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int cod = Convert.ToInt32(txtCod.Text);

                if (bal.delete(cod))
                {
                    Util.MensajePersonalizado(this, "Se eliminó el plato");
                    CargarDatos();
                    Limpiar();
                    Bloquear();
                    btnNuevo.Enabled = true;
                }
                else
                {
                    Util.MensajePersonalizado(this, "No se pudo eliminar el plato");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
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
                try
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
                        var itemTP = ddlTipoPlato.Items.FindByText(plat.tipoplato.nombre);
                        if (itemTP != null) itemTP.Selected = true;

                        ddlRefPlato.ClearSelection();
                        var itemRP = ddlRefPlato.Items.FindByText(plat.refrigerableplato.nombre);
                        if (itemRP != null) itemRP.Selected = true;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }
            }
        }
    }
}