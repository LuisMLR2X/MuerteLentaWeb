using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;

namespace pe.com.muertelenta.ui.empleado
{
    public partial class frmbuscarempleado : System.Web.UI.Page
    {
        private EmpleadoBAL bal = new EmpleadoBAL();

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
            EmpleadoBO obj = bal.findById(cod);

            if (obj != null && obj.codigo != 0)
            {
                List<EmpleadoBO> lista = new List<EmpleadoBO> { obj };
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
            Util.AbrirPagina("frmempleado.aspx");
        }
    }
}