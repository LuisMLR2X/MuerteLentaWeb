using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmtipoplato : System.Web.UI.Page
    {
        private TipoPlatoBAL bal = new TipoPlatoBAL();
        private TipoPlatoBO obj = new TipoPlatoBO();
        private int cod = 0;
        private string nom = "";
        private bool est = false, res = false;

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

        private void SoloLectura()
        {
            txtCod.ReadOnly = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            chkEst.Checked = false;
            txtNom.Focus();
        }

        private void CargarTipoPlato()
        {
            List<TipoPlatoBO> tipoplatos = bal.findAllCustom();
            gvTipoPlato.DataSource = tipoplatos;
            gvTipoPlato.DataBind();
            lblCantidad.Text = "Total de Registros: " + tipoplatos.Count.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            chkEst.InputAttributes["class"] = "form-check-input";
            chkEst.InputAttributes["role"] = "switch";

            if (!IsPostBack)
            {
                Bloquear();
                SoloLectura();
                CargarTipoPlato();
                chkEst.Checked = true;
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
            try
            {
                if (txtNom.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese el nombre");
                    txtNom.Focus();
                    return;
                }

                nom = txtNom.Text;
                est = chkEst.Checked;
                obj.nombre = nom;
                obj.estado = est;
                res = bal.add(obj);

                if (res == true)
                {
                    Util.MensajePersonalizado(this, "Se registro el Tipo de Plato");
                    CargarTipoPlato();
                    Limpiar();
                    Bloquear();
                    btnNuevo.Enabled = true;
                }
                else
                {
                    Util.MensajePersonalizado(this, "No se registro el tipo de plato");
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
                if (txtNom.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese el nombre");
                    txtNom.Focus();
                    return;
                }

                cod = Convert.ToInt32(txtCod.Text);
                nom = txtNom.Text;
                est = chkEst.Checked;
                obj.codigo = cod;
                obj.nombre = nom;
                obj.estado = est;
                res = bal.update(obj, cod);

                if (res == true)
                {
                    Util.MensajePersonalizado(this, "Se actualizo el Tipo de Plato");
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
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                cod = Convert.ToInt32(txtCod.Text);
                obj.codigo = cod;
                res = bal.delete(cod);

                if (res == true)
                {
                    Util.MensajePersonalizado(this, "Se elimino el Tipo de Plato");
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
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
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
                try
                {
                    Desbloquear();
                    btnRegistrar.Enabled = false;
                    int index = Convert.ToInt32(e.CommandArgument);

                    int cod = Convert.ToInt32(gvTipoPlato.Rows[index].Cells[0].Text);
                    TipoPlatoBO tp = bal.findById(cod);

                    if (tp != null)
                    {
                        txtCod.Text = tp.codigo.ToString();
                        txtNom.Text = tp.nombre;
                        chkEst.Checked = tp.estado;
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