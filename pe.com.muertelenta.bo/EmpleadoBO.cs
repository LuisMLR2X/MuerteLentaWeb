using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class EmpleadoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public string apepat { get; set; }
        public string apemat { get; set; }
        public string numdoc { get; set; }
        public DateTime fecha { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string celular { get; set; }
        public string correo { get; set; }
        public string usuario { get; set; }
        public string clave { get; set; }
        public decimal sueldo { get; set; }
        public int numhoras { get; set; }
        public bool estado { get; set; }

        public DistritoBO distrito { get; set; }
        public RolBO rol { get; set; }
        public SexoBO sexo { get; set; }
        public TipoDocumentoBO tipodocumento { get; set; }
        public EstadoCivilBO estadocivil { get; set; }
    }
}
