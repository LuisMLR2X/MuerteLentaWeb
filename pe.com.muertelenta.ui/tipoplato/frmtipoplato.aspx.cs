using pe.com.muertelenta.bal;
using pe.com.muertelenta.bo;
using pe.com.muertelenta.ui.util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmtipoplato : System.Web.UI.Page
    {
        //creamos un objeto de TipoPlatoBAL
        private TipoPlatoBAL bal = new TipoPlatoBAL();
        //creamos un objeto de TipoPlatoBO
        private TipoPlatoBO obj = new TipoPlatoBO();
        //declaramos variables
        private int cod = 0;
        private string nom = "";
        private bool est = false, res = false;

        //creamos un procedimiento para bloquear
        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNom.Enabled = false;
            chkEst.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        //creamos un procedimiento para desbloquear
        private void Desbloquear()
        {
            txtCod.Enabled = true;
            txtNom.Enabled = true;
            chkEst.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        //creamos un procedimiento de solo lectura
        private void SoleLectura()
        {
            txtCod.ReadOnly = true;
        }

        //creamos un procedimiento para limpiar
        private void Limpiar()
        {
            txtCod.Text = "";
            txtNom.Text = "";
            chkEst.Checked = false;
        }

        //creamos un procedimiento para cargar TipoPlato
        private void CargarTipoPlato()
        {
            //creamos una lista para almacenar los valores
            List<TipoPlatoBO> tipoplatos = bal.findAllCustom();
            //asignamos los valores al DataGridView
            gvTipoPlato.DataSource = tipoplatos;
            gvTipoPlato.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //bloqueamos los controles
                Bloquear();
                //hacemos las caja de solo lectura
                SoleLectura();
                //llamamos al procedimiento para cargar los tipos de platos
                CargarTipoPlato();
            }

        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            //llamamos al metodo para desbloquear
            Desbloquear();
            //llamamos al metodo para limpiar
            Limpiar();
            //bloqueamos el boton nuevo
            btnNuevo.Enabled = false;
            //mostramos el siguiente codigo del tipoplato
            txtCod.Text = bal.setCode().ToString();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            //controlamos los errores
            try
            {
                //validamos los controles
                if (txtNom.Text == "")
                {
                    //agregamos un mensaje
                    Util.MensajePersonalizado(this, "Ingrese el nombre");
                    //asignamos el cursor al control validado
                    txtNom.Focus();
                }
                else
                {
                    //se programa el funcionamiento del boton
                    //capturando valores
                    nom = txtNom.Text;
                    est = chkEst.Checked;
                    //emviamos los objetos a la clase
                    obj.nombre = nom;
                    obj.estado = est;
                    //ejecutamos la funcion
                    res = bal.add(obj);
                    //evaluamos el resultado
                    if (res == true)
                    {
                        //agregamos un mensaje
                        Util.MensajePersonalizado(this, "Se registro el Tipo de Plato");
                        //cargamos nuevamente los datos
                        CargarTipoPlato();
                        //limpiamos los controles
                        Limpiar();
                        //bloqueamos los controles
                        Bloquear();
                        //habilitamos el boton nuevo
                        btnNuevo.Enabled = true;
                    }
                    else
                    {
                        //agregamos un mensaje
                        Util.MensajePersonalizado(this, "No se registro el tipo de plato");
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

        protected void btnEliminar_Click(object sender, EventArgs e)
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

        protected void btnHabilitar_Click(object sender, EventArgs e)
        {
            Util.AbrirPagina("frmhabilitartipoplato.aspx");
        }

        protected void gvTipoPlato_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //cuando seleccionamos una fila de la tabla
            if (e.CommandName == "Seleccionar")
            {
                Desbloquear();
                btnRegistrar.Enabled = false;
                //capturamos el indice
                int index = Convert.ToInt32(e.CommandArgument);
                //fila seleccionada
                GridViewRow selectedRow = gvTipoPlato.Rows[index];
                //asignamos los valores a los controles
                txtCod.Text = selectedRow.Cells[0].Text;
                txtNom.Text = selectedRow.Cells[1].Text;
                //para el checkbox
                if ((selectedRow.Cells[2].Controls[0] as DataBoundLiteralControl).Text.Trim().Equals("Habilitado"))
                {
                    chkEst.Checked = true;
                }
                else
                {
                    chkEst.Checked = false;
                }
            }
        }
    }
}
