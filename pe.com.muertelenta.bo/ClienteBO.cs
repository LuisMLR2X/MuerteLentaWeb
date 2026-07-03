using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class ClienteBO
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
        public bool estado { get; set; }

        //claves foraneas
        public DistritoBO distrito { get; set; }
        public SexoBO sexo { get; set; }
        public TipoDocumentoBO tipodocumento { get; set; }
    }
}
