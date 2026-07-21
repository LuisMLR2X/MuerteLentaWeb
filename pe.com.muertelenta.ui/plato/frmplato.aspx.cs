using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmplato : System.Web.UI.Page
    {
        private PlatoBAL bal = new PlatoBAL();
        private TipoPlatoBAL baltp = new TipoPlatoBAL();
        private RefrigerablePlatoBAL balref = new RefrigerablePlatoBAL();
        private PlatoBO obj = new PlatoBO();
        private TipoPlatoBO objtp = new TipoPlatoBO();
        private RefrigerablePlatoBO objref = new RefrigerablePlatoBO();
        private int cod = 0, can = 0, codtp = 0, codref = 0;
        private string nom = "", des = "";
        private decimal pre = 0;
        private DateTime fecpre, feccad;
        private bool est = false, res = false;

        private void CargarCombos()
        {
            List<TipoPlatoBO> tipoplatos = baltp.findAllCustom();
            List<RefrigerablePlatoBO> refrigerables = balref.findAllCustom();

            tipoplatos.Insert(0, new TipoPlatoBO { codigo = 0, nombre = "Seleccione un tipo de plato", estado = true });
            refrigerables.Insert(0, new RefrigerablePlatoBO { codigo = 0, nombre = "Seleccione un estado de refrigeracion", estado = true });

            cboTipoPlato.DataSource = tipoplatos;
            cboTipoPlato.DataTextField = "nombre";
            cboTipoPlato.DataValueField = "codigo";
            cboTipoPlato.DataBind();

            cboRefrigerable.DataSource = refrigerables;
            cboRefrigerable.DataTextField = "nombre";
            cboRefrigerable.DataValueField = "codigo";
            cboRefrigerable.DataBind();
        }

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            txtDes.Enabled = false;
            txtPre.Enabled = false;
            txtCan.Enabled = false;
            txtFecPre.Enabled = false;
            txtFecCad.Enabled = false;
            cboTipoPlato.Enabled = false;
            cboRefrigerable.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            txtDes.Enabled = true;
            txtPre.Enabled = true;
            txtCan.Enabled = true;
            txtFecPre.Enabled = true;
            txtFecCad.Enabled = true;
            cboTipoPlato.Enabled = true;
            cboRefrigerable.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            txtDes.Text = "";
            txtPre.Text = "";
            txtCan.Text = "";
            txtFecPre.Text = "";
            txtFecCad.Text = "";
            cboTipoPlato.SelectedIndex = 0;
            cboRefrigerable.SelectedIndex = 0;
            chkEst.Checked = false;
            txtNom.Focus();
        }

        private void SoloLectura()
        {
            txtCod.ReadOnly = true;
        }

        private void CargarPlato()
        {
            List<PlatoBO> platos = bal.findAllCustom();
            gvPlato.DataSource = platos;
            gvPlato.DataBind();
            lblCantidad.Text = "Total de Registros: " + platos.Count.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            chkEst.InputAttributes["class"] = "form-check-input";
            chkEst.InputAttributes["role"] = "switch";
            if (!IsPostBack)
            {
                CargarPlato();
                CargarCombos();
                Bloquear();
                SoloLectura();
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            Desbloquear();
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
                }
                else if (txtDes.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese la descripcion");
                    txtDes.Focus();
                }
                else if (txtPre.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese el precio");
                    txtPre.Focus();
                }
                else if (txtCan.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese la cantidad");
                    txtCan.Focus();
                }
                else if (txtFecPre.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese la fecha de preparacion");
                    txtFecPre.Focus();
                }
                else if (txtFecCad.Text == "")
                {
                    Util.MensajePersonalizado(this, "Ingrese la fecha de caducidad");
                    txtFecCad.Focus();
                }
                else if (cboTipoPlato.SelectedIndex == 0)
                {
                    Util.MensajePersonalizado(this, "Seleccione un tipo de plato");
                    cboTipoPlato.Focus();
                }
                else if (cboRefrigerable.SelectedIndex == 0)
                {
                    Util.MensajePersonalizado(this, "Seleccione un estado de refrigeracion");
                    cboRefrigerable.Focus();
                }
                else
                {
                    nom = txtNom.Text;
                    des = txtDes.Text;
                    pre = Convert.ToDecimal(txtPre.Text);
                    can = Convert.ToInt32(txtCan.Text);
                    fecpre = Convert.ToDateTime(txtFecPre.Text);
                    feccad = Convert.ToDateTime(txtFecCad.Text);
                    codtp = Convert.ToInt32(cboTipoPlato.SelectedValue);
                    codref = Convert.ToInt32(cboRefrigerable.SelectedValue);
                    est = chkEst.Checked;

                    obj.nombre = nom;
                    obj.descripcion = des;
                    obj.precio = pre;
                    obj.cantidad = can;
                    obj.fechaingreso = fecpre;
                    obj.fechacaducidad = feccad;

                    objtp.codigo = codtp;
                    obj.tipoplato = objtp;

                    objref.codigo = codref;
                    obj.refrigerableplato = objref;

                    obj.estado = est;

                    res = bal.add(obj);

                    if (res == true)
                    {
                        Util.MensajePersonalizado(this, "Se registro el plato");
                        CargarPlato();
                        Limpiar();
                        Bloquear();
                        btnNuevo.Enabled = true;
                    }
                    else
                    {
                        Util.MensajePersonalizado(this, "No se pudo registrar el plato");
                    }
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
                cod = Convert.ToInt32(txtCod.Text);
                nom = txtNom.Text;
                des = txtDes.Text;
                pre = Convert.ToDecimal(txtPre.Text);
                can = Convert.ToInt32(txtCan.Text);
                fecpre = Convert.ToDateTime(txtFecPre.Text);
                feccad = Convert.ToDateTime(txtFecCad.Text);
                codtp = Convert.ToInt32(cboTipoPlato.SelectedValue);
                codref = Convert.ToInt32(cboRefrigerable.SelectedValue);
                est = chkEst.Checked;

                obj.codigo = cod;
                obj.nombre = nom;
                obj.descripcion = des;
                obj.precio = pre;
                obj.cantidad = can;
                obj.fechaingreso = fecpre;
                obj.fechacaducidad = feccad;

                objtp.codigo = codtp;
                obj.tipoplato = objtp;

                objref.codigo = codref;
                obj.refrigerableplato = objref;

                obj.estado = est;

                res = bal.update(obj, cod);

                if (res == true)
                {
                    Util.MensajePersonalizado(this, "Se actualizo el plato");
                    CargarPlato();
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
                cod = Convert.ToInt32(txtCod.Text);
                obj.codigo = cod;
                res = bal.delete(cod);
                if (res == true)
                {
                    Util.MensajePersonalizado(this, "Se elimino el plato");
                    CargarPlato();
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

        protected void gvTipoPlato_RowCommand(object sender, GridViewCommandEventArgs e)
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
                        txtDes.Text = HttpUtility.HtmlDecode(plat.descripcion);
                        txtPre.Text = plat.precio.ToString();
                        txtCan.Text = plat.cantidad.ToString();
                        txtFecPre.Text = plat.fechaingreso.ToString("yyyy-MM-dd");
                        txtFecCad.Text = plat.fechacaducidad.ToString("yyyy-MM-dd");
                        chkEst.Checked = plat.estado;

                        cboTipoPlato.ClearSelection();
                        var itemTP = cboTipoPlato.Items.FindByText(plat.tipoplato.nombre);
                        if (itemTP != null) itemTP.Selected = true;

                        cboRefrigerable.ClearSelection();
                        var itemRP = cboRefrigerable.Items.FindByText(plat.refrigerableplato.nombre);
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