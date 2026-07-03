using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmbuscarrefrigerableplato : System.Web.UI.Page
    {
        private RefrigerablePlatoBAL bal = new RefrigerablePlatoBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigo.Text))
            {
                Util.MensajePersonalizado(this, "Ingrese un código válido.");
                return;
            }

            int cod = Convert.ToInt32(txtCodigo.Text);
            RefrigerablePlatoBO obj = bal.findById(cod);

            if (obj != null && obj.codigo != 0)
            {
                List<RefrigerablePlatoBO> lista = new List<RefrigerablePlatoBO> { obj };
                gvResultado.DataSource = lista;
                gvResultado.DataBind();
            }
            else
            {
                gvResultado.DataSource = null;
                gvResultado.DataBind();
                Util.MensajePersonalizado(this, "No se encontró el registro.");
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmrefrigerableplato.aspx");
        }
    }
}