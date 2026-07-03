using pe.com.muertelenta.bal;
using pe.com.muertelenta.ui.util;
using System;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.empleado
{
    public partial class frmhabilitarempleado : System.Web.UI.Page
    {
        private EmpleadoBAL bal = new EmpleadoBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        private void CargarDatos()
        {
            gvEmpleado.DataSource = bal.findAll();
            gvEmpleado.DataBind();
        }

        protected void gvEmpleado_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Habilitar")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int cod = Convert.ToInt32(gvEmpleado.Rows[index].Cells[0].Text);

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
            Util.AbrirPagina("frmempleado.aspx");
        }
    }
}