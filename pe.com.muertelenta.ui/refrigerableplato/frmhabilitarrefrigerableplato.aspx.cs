using pe.com.muertelenta.bal;
using pe.com.muertelenta.ui.util;
using System;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmhabilitarrefrigerableplato : System.Web.UI.Page
    {
        private RefrigerablePlatoBAL bal = new RefrigerablePlatoBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        private void CargarDatos()
        {
            gvRefrigerablePlato.DataSource = bal.findAll();
            gvRefrigerablePlato.DataBind();
        }

        protected void gvRefrigerablePlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Habilitar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvRefrigerablePlato.Rows[index];
                int cod = Convert.ToInt32(row.Cells[0].Text);

                if (bal.enable(cod))
                {
                    Util.MensajePersonalizado(this, "Registro habilitado correctamente.");
                    CargarDatos();
                }
                else
                {
                    Util.MensajePersonalizado(this, "Error al habilitar el registro.");
                }
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmrefrigerableplato.aspx");
        }
    }
}