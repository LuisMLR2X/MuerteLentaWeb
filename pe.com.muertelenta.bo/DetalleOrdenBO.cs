using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class DetalleOrdenBO
    {
        public int numerodetalle { get; set; }
        public int cantidad { get; set; }
        public decimal precio { get; set; }
        public int numeroorden { get; set; }
        public int codigoplato { get; set; }

        public PlatoBO plato { get; set; }

    }
}
