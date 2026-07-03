using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class OrdenBO
    {
        public int numeroorden { get; set; }
        public DateTime fecha { get; set; }
        public bool estado { get; set; }

        public EmpleadoBO empleado { get; set; }
        public ClienteBO cliente { get; set; }

        public List<DetalleOrdenBO> detalles { get; set; }

        public OrdenBO()
        {
            cliente = new ClienteBO();
            empleado = new EmpleadoBO();
            detalles = new List<DetalleOrdenBO>();
        }

        public decimal subtotal { get; set; }

    }
}
