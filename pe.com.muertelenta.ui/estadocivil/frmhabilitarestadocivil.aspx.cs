using pe.com.muertelenta.bal;
using pe.com.muertelenta.ui.util;
using System;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.estadocivil
{
    public partial class frmhabilitarestadocivil : System.Web.UI.Page
    {
        private EstadoCivilBAL bal = new EstadoCivilBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        private void CargarDatos()
        {
            gvEstadoCivil.DataSource = bal.findAll();
            gvEstadoCivil.DataBind();
        }

        protected void gvEstadoCivil_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Habilitar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvEstadoCivil.Rows[index];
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
            Util.AbrirPagina("frmestadocivil.aspx");
        }
    }
}