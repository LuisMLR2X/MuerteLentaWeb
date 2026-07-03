Directory structure:
└── MuerteLentaWeb/
    ├── ingest_project.ps1
    ├── MuerteLentaWeb.slnx
    ├── .gitingestignore
    ├── pe.com.muertelenta.bal/
    │   ├── ClienteBAL.cs
    │   ├── DistritoBAL.cs
    │   ├── EmpleadoBAL.cs
    │   ├── EstadoCivilBAL.cs
    │   ├── OrdenBAL.cs
    │   ├── PlatoBAL.cs
    │   ├── RefrigerablePlatoBAL.cs
    │   ├── RolBAL.cs
    │   ├── SexoBAL.cs
    │   ├── TipoDocumentoBAL.cs
    │   └── TipoPlatoBAL.cs
    ├── pe.com.muertelenta.bo/
    │   ├── ClienteBO.cs
    │   ├── DetalleOrdenBO.cs
    │   ├── DistritoBO.cs
    │   ├── EmpleadoBO.cs
    │   ├── EstadoCivilBO.cs
    │   ├── OrdenBO.cs
    │   ├── PlatoBO.cs
    │   ├── RefrigerablePlatoBO.cs
    │   ├── RolBO.cs
    │   ├── SexoBO.cs
    │   ├── TipoDocumentoBO.cs
    │   └── TipoPlatoBO.cs
    ├── pe.com.muertelenta.dal/
    │   ├── ClienteDAL.cs
    │   ├── ConexionDAL.cs
    │   ├── DistritoDAL.cs
    │   ├── EmpleadoDAL.cs
    │   ├── EstadoCivilDAL.cs
    │   ├── OrdenDAL.cs
    │   ├── PlatoDAL.cs
    │   ├── RefrigerablePlatoDAL.cs
    │   ├── RolDAL.cs
    │   ├── SexoDAL.cs
    │   ├── TipoDocumentoDAL.cs
    │   └── TipoPlatoDAL.cs
    ├── pe.com.muertelenta.inf/
    │   └── security/
    │       ├── Encryptor.cs
    │       └── PasswordHasher.cs
    └── pe.com.muertelenta.ui/
        ├── Global.asax
        ├── Global.asax.cs
        ├── index.aspx
        ├── index.aspx.cs
        ├── index.aspx.designer.cs
        ├── menuprincipal.aspx
        ├── menuprincipal.aspx.cs
        ├── menuprincipal.aspx.designer.cs
        ├── packages.config
        ├── Web.config
        ├── Web.Debug.config
        ├── Web.Release.config
        ├── cliente/
        │   ├── frmcliente.aspx
        │   ├── frmcliente.aspx.cs
        │   ├── frmcliente.aspx.designer.cs
        │   ├── frmhabilitarcliente.aspx
        │   ├── frmhabilitarcliente.aspx.cs
        │   └── frmhabilitarcliente.aspx.designer.cs
        ├── detalledeorden/
        │   ├── frmdetalledeorden.aspx
        │   ├── frmdetalledeorden.aspx.cs
        │   ├── frmdetalledeorden.aspx.designer.cs
        │   ├── frmhabilitardetalledeorden.aspx
        │   ├── frmhabilitardetalledeorden.aspx.cs
        │   └── frmhabilitardetalledeorden.aspx.designer.cs
        ├── distrito/
        │   ├── frmdistrito.aspx
        │   ├── frmdistrito.aspx.cs
        │   ├── frmdistrito.aspx.designer.cs
        │   ├── frmhabilitardistrito.aspx
        │   ├── frmhabilitardistrito.aspx.cs
        │   └── frmhabilitardistrito.aspx.designer.cs
        ├── empleado/
        │   ├── frmempleado.aspx
        │   ├── frmempleado.aspx.cs
        │   ├── frmempleado.aspx.designer.cs
        │   ├── frmhabilitarempleado.aspx
        │   ├── frmhabilitarempleado.aspx.cs
        │   └── frmhabilitarempleado.aspx.designer.cs
        ├── estadocivil/
        │   ├── frmestadocivil.aspx
        │   ├── frmestadocivil.aspx.cs
        │   ├── frmestadocivil.aspx.designer.cs
        │   ├── frmhabilitarestadocivil.aspx
        │   ├── frmhabilitarestadocivil.aspx.cs
        │   └── frmhabilitarestadocivil.aspx.designer.cs
        ├── orden/
        │   ├── frmbuscarcliente.aspx
        │   ├── frmbuscarcliente.aspx.cs
        │   ├── frmbuscarcliente.aspx.designer.cs
        │   ├── frmdetalleorden.aspx
        │   ├── frmdetalleorden.aspx.cs
        │   ├── frmdetalleorden.aspx.designer.cs
        │   ├── frmhabilitarorden.aspx
        │   ├── frmhabilitarorden.aspx.cs
        │   ├── frmhabilitarorden.aspx.designer.cs
        │   ├── frmlistarorden.aspx
        │   ├── frmlistarorden.aspx.cs
        │   ├── frmlistarorden.aspx.designer.cs
        │   ├── frmorden.aspx
        │   ├── frmorden.aspx.cs
        │   ├── frmorden.aspx.designer.cs
        │   ├── frmordendetalle.aspx
        │   ├── frmordendetalle.aspx.cs
        │   └── frmordendetalle.aspx.designer.cs
        ├── plato/
        │   ├── frmbuscarplato.aspx
        │   ├── frmbuscarplato.aspx.cs
        │   ├── frmbuscarplato.aspx.designer.cs
        │   ├── frmhabilitarplato.aspx
        │   ├── frmhabilitarplato.aspx.cs
        │   ├── frmhabilitarplato.aspx.designer.cs
        │   ├── frmplato.aspx
        │   ├── frmplato.aspx.cs
        │   └── frmplato.aspx.designer.cs
        ├── refrigerableplato/
        │   ├── frmbuscarrefrigerableplato.aspx
        │   ├── frmbuscarrefrigerableplato.aspx.cs
        │   ├── frmbuscarrefrigerableplato.aspx.designer.cs
        │   ├── frmhabilitarrefrigerableplato.aspx
        │   ├── frmhabilitarrefrigerableplato.aspx.cs
        │   ├── frmhabilitarrefrigerableplato.aspx.designer.cs
        │   ├── frmrefrigerableplato.aspx
        │   ├── frmrefrigerableplato.aspx.cs
        │   └── frmrefrigerableplato.aspx.designer.cs
        ├── rol/
        │   ├── frmhabilitarrol.aspx
        │   ├── frmhabilitarrol.aspx.cs
        │   ├── frmhabilitarrol.aspx.designer.cs
        │   ├── frmrol.aspx
        │   ├── frmrol.aspx.cs
        │   └── frmrol.aspx.designer.cs
        ├── sexo/
        │   ├── frmhabilitarsexo.aspx
        │   ├── frmhabilitarsexo.aspx.cs
        │   ├── frmhabilitarsexo.aspx.designer.cs
        │   ├── frmsexo.aspx
        │   ├── frmsexo.aspx.cs
        │   └── frmsexo.aspx.designer.cs
        ├── templates/
        │   ├── Plantilla.Master
        │   ├── Plantilla.Master.cs
        │   └── Plantilla.Master.designer.cs
        ├── tipodocumento/
        │   ├── frmhabilitartipodocumento.aspx
        │   ├── frmhabilitartipodocumento.aspx.cs
        │   ├── frmhabilitartipodocumento.aspx.designer.cs
        │   ├── frmtipodocumento.aspx
        │   ├── frmtipodocumento.aspx.cs
        │   └── frmtipodocumento.aspx.designer.cs
        ├── tipoplato/
        │   ├── frmbuscartipoplato.aspx
        │   ├── frmbuscartipoplato.aspx.cs
        │   ├── frmbuscartipoplato.aspx.designer.cs
        │   ├── frmhabilitartipoplato.aspx
        │   ├── frmhabilitartipoplato.aspx.cs
        │   ├── frmhabilitartipoplato.aspx.designer.cs
        │   ├── frmtipoplato.aspx
        │   ├── frmtipoplato.aspx.cs
        │   └── frmtipoplato.aspx.designer.cs
        └── util/
            └── Util.cs

================================================
FILE: ingest_project.ps1
================================================
# =========================================================================
# SCRIPT PARA COMPILAR PROYECTO .NET (.ASPX) PARA IA USANDO GITINGEST
# =========================================================================

# 1. Asegurar que gitingest esta instalado (vÃ­a mÃ³dulo de python)
# Intentamos llamarlo directamente con python para evitar problemas de PATH
python -m gitingest --version > $null 2>&1
if (-not ($?)) {
    Write-Host "GitIngest no detectado en Python. Intentando instalar..." -ForegroundColor Yellow
    pip install gitingest
}

# 2. Crear archivo .gitingestignore temporal para limpiar el proyecto de .NET
$ignoreContent = @"
# Carpetas de compilacion y entorno de Visual Studio
bin/
obj/
.vs/
packages/
Properties/

# Archivos de usuario y configuracion local
*.user
*.suo
*.sln
*.csproj
*.pubxml

# Multimedia o archivos pesados comunes
*.png
*.jpg
*.jpeg
*.gif
*.ico
*.pdf
"@

Write-Host "Configurando filtros para excluir binarios de .NET..." -ForegroundColor Cyan
Set-Content -Path ".gitingestignore" -Value $ignoreContent

# 3. Definir el nombre del archivo de salida
$outputFile = "proyecto_net_contexto.md"

# 4. Ejecutar GitIngest usando el intÃ©rprete de Python directamente
Write-Host "Ejecutando GitIngest para compilar codigo (.aspx, .aspx.cs, web.config)..." -ForegroundColor Green
python -m gitingest . -o $outputFile

# 5. Limpieza del archivo de configuracion temporal
if (Test-Path ".gitingestignore") {
    Remove-Item ".gitingestignore"
}

# 6. Resultado
if (Test-Path $outputFile) {
    Write-Host "`nListo! Tu proyecto se ha consolidado en: $outputFile" -ForegroundColor Green
    Write-Host "Copie el contenido de ese archivo y peguelo en su IA." -ForegroundColor Cyan
} else {
    Write-Host "`nHubo un problema al generar el archivo." -ForegroundColor Red
}


================================================
FILE: MuerteLentaWeb.slnx
================================================
<Solution>
  <Project Path="pe.com.muertelenta.bal/pe.com.muertelenta.bal.csproj" Id="9b9dc557-24c4-4ee5-b049-7be52c41b061" />
  <Project Path="pe.com.muertelenta.bo/pe.com.muertelenta.bo.csproj" Id="fcc52d38-2215-4a29-8c7f-787f34a78d8a" />
  <Project Path="pe.com.muertelenta.dal/pe.com.muertelenta.dal.csproj" Id="5ec55c96-de5f-44c8-865e-1d8e9dc45f38" />
  <Project Path="pe.com.muertelenta.inf/pe.com.muertelenta.inf.csproj" Id="2d6d44d2-666c-4899-9ad4-6f6be89f919b" />
  <Project Path="pe.com.muertelenta.ui/pe.com.muertelenta.ui.csproj" Id="efcd5b08-52cb-4200-999a-a96598d7e61b" />
</Solution>



================================================
FILE: .gitingestignore
================================================
# Carpetas de compilacion y entorno de Visual Studio
bin/
obj/
.vs/
packages/
Properties/

# Archivos de usuario y configuracion local
*.user
*.suo
*.sln
*.csproj
*.pubxml

# Multimedia o archivos pesados comunes
*.png
*.jpg
*.jpeg
*.gif
*.ico
*.pdf



================================================
FILE: pe.com.muertelenta.bal/ClienteBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class ClienteBAL
    {
        ClienteDAL dal = new ClienteDAL();

        public List<ClienteBO> findAll()
        {
            return dal.findAll();
        }

        public List<ClienteBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(ClienteBO obj)
        {
            return dal.add(obj);
        }

        public ClienteBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(ClienteBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/DistritoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class DistritoBAL
    {
        DistritoDAL dal = new DistritoDAL();

        public List<DistritoBO> FindAll()
        {
            return dal.findAll();
        }

        public List<DistritoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(DistritoBO obj)
        {
            return dal.add(obj);
        }

        public DistritoBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(DistritoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/EmpleadoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class EmpleadoBAL
    {
        private EmpleadoDAL dal = new EmpleadoDAL();

        public List<EmpleadoBO> findAll()
        {
            return dal.findAll();
        }

        public List<EmpleadoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(EmpleadoBO obj)
        {
            return dal.add(obj);
        }

        public EmpleadoBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(EmpleadoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }

        public List<EmpleadoBO> login(string usuario, string clave)
        {
            return dal.login(usuario, clave);
        }


    }
}



================================================
FILE: pe.com.muertelenta.bal/EstadoCivilBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class EstadoCivilBAL
    {
        EstadoCivilDAL dal = new EstadoCivilDAL();

        public List<EstadoCivilBO> findAll()
        {
            return dal.findAll();
        }

        public List<EstadoCivilBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(EstadoCivilBO obj)
        {
            return dal.add(obj);
        }

        public EstadoCivilBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(EstadoCivilBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/OrdenBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class OrdenBAL
    {
        private OrdenDAL dal = new OrdenDAL();
        public bool add(OrdenBO obj)
        {
            return dal.add(obj);
        }

        public int setCode()
        {
            return dal.setCode();
        }

        public List<OrdenBO> OrderDetails()
        {
            return dal.OrderDetails();
        }

        public bool disable(int id)
        {
            return dal.disable(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public List<OrdenBO> Order()
        {
            return dal.Order();
        }

        public List<DetalleOrdenBO> Details(int cod)
        {
            return dal.Details(cod);
        }

    }
}



================================================
FILE: pe.com.muertelenta.bal/PlatoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class PlatoBAL
    {
        //instanciamos el DAL
        private PlatoDAL objPlatoDAL = new PlatoDAL();

        //mostrar todos los platos
        public List<PlatoBO> findAll()
        {
            return objPlatoDAL.findAll();
        }

        //mostrar platos habilitados
        public List<PlatoBO> findAllCustom()
        {
            return objPlatoDAL.findAllCustom();
        }

        //registrar plato
        public bool add(PlatoBO obj)
        {
            return objPlatoDAL.add(obj);
        }

        //buscar plato por codigo
        public PlatoBO findById(int id)
        {
            return objPlatoDAL.findById(id);
        }

        //actualizar plato
        public bool update(PlatoBO obj, int id)
        {
            return objPlatoDAL.update(obj, id);
        }

        //eliminar plato
        public bool delete(int id)
        {
            return objPlatoDAL.delete(id);
        }

        //habilitar plato
        public bool enable(int id)
        {
            return objPlatoDAL.enable(id);
        }

        //mostrar siguiente codigo
        public int setCode()
        {
            return objPlatoDAL.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/RefrigerablePlatoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class RefrigerablePlatoBAL
    {
        RefrigerablePlatoDAL dalref = new RefrigerablePlatoDAL();

        public List<RefrigerablePlatoBO> findAll()
        {
            return dalref.findAll();
        }

        public List<RefrigerablePlatoBO> findAllCustom()
        {
            return dalref.findAllCustom();
        }

        public bool add(RefrigerablePlatoBO obj)
        {
            return dalref.add(obj);
        }

        public RefrigerablePlatoBO findById(int id)
        {
            return dalref.findById(id);
        }


        public bool update(RefrigerablePlatoBO obj, int id)
        {
            return dalref.update(obj, id);
        }

        public bool delete(int id)
        {
            return dalref.delete(id);
        }

        public bool enable(int id)
        {
            return dalref.enable(id);
        }

        public int setCode()
        {
            return dalref.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/RolBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class RolBAL
    {
        RolDAL dal = new RolDAL();

        public List<RolBO> findAll()
        {
            return dal.findAll();
        }

        public List<RolBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(RolBO obj)
        {
            return dal.add(obj);
        }

        public RolBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(RolBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/SexoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class SexoBAL
    {
        SexoDAL dal = new SexoDAL();

        public List<SexoBO> findAll()
        {
            return dal.findAll();
        }

        public List<SexoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(SexoBO obj)
        {
            return dal.add(obj);
        }

        public SexoBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(SexoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/TipoDocumentoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class TipoDocumentoBAL
    {
        TipoDocumentoDAL dal = new TipoDocumentoDAL();

        public List<TipoDocumentoBO> findAll()
        {
            return dal.findAll();
        }

        public List<TipoDocumentoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(TipoDocumentoBO obj)
        {
            return dal.add(obj);
        }

        public TipoDocumentoBO findById(int id)
        {
            return dal.findById(id);
        }

        public bool update(TipoDocumentoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bal/TipoPlatoBAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class TipoPlatoBAL
    {
        //creamos un objeto de TipoPlatoDAL
        TipoPlatoDAL dal = new TipoPlatoDAL();

        public List<TipoPlatoBO> findAll()
        {
            return dal.findAll();
        }

        public List<TipoPlatoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(TipoPlatoBO obj)
        {
            return dal.add(obj);
        }

        public TipoPlatoBO findById(int id)
        {
            return dal.findById(id);
        }


        public bool update(TipoPlatoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}



================================================
FILE: pe.com.muertelenta.bo/ClienteBO.cs
================================================
ï»¿using System;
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



================================================
FILE: pe.com.muertelenta.bo/DetalleOrdenBO.cs
================================================
ï»¿using System;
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



================================================
FILE: pe.com.muertelenta.bo/DistritoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class DistritoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/EmpleadoBO.cs
================================================
ï»¿using System;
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



================================================
FILE: pe.com.muertelenta.bo/EstadoCivilBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class EstadoCivilBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/OrdenBO.cs
================================================
ï»¿using System;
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



================================================
FILE: pe.com.muertelenta.bo/PlatoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class PlatoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public int cantidad { get; set; }
        public DateTime fechaingreso { get; set; }
        public DateTime fechacaducidad { get; set; }
        public bool estado { get; set; }

        //claves foraneas
        public TipoPlatoBO tipoplato { get; set; }
        public RefrigerablePlatoBO refrigerableplato { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/RefrigerablePlatoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class RefrigerablePlatoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/RolBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class RolBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/SexoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class SexoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/TipoDocumentoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class TipoDocumentoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.bo/TipoPlatoBO.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bo
{
    public class TipoPlatoBO
    {
        public int codigo { get; set; }
        public string nombre { get; set; }
        public bool estado { get; set; }
    }
}



================================================
FILE: pe.com.muertelenta.dal/ClienteDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class ClienteDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<ClienteBO> findAll()
        {
            List<ClienteBO> lista = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarClienteTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(MapearCliente(dr));
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<ClienteBO> findAllCustom()
        {
            List<ClienteBO> lista = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarCliente";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(MapearCliente(dr));
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool add(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public ClienteBO findById(int id)
        {
            ClienteBO obj = null;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarClienteXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj = MapearCliente(dr);
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool update(ClienteBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoCliente";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        private ClienteBO MapearCliente(SqlDataReader dr)
        {
            ClienteBO obj = new ClienteBO();
            obj.codigo = Convert.ToInt32(dr["codcli"]);
            obj.nombre = dr["nomcli"].ToString();
            obj.apepat = dr["apepcli"].ToString();
            obj.apemat = dr["apemcli"].ToString();
            obj.numdoc = dr["numdoc"].ToString();
            obj.fecha = Convert.ToDateTime(dr["feccli"]);
            obj.direccion = dr["dircli"].ToString();
            obj.telefono = dr["telcli"].ToString();
            obj.celular = dr["celcli"].ToString();
            obj.correo = dr["corcli"].ToString();
            obj.estado = Convert.ToBoolean(dr["estcli"]);

            obj.distrito = new DistritoBO
            {
                codigo = Convert.ToInt32(dr["coddis"]),
                nombre = dr["nomdis"].ToString()
            };
            obj.sexo = new SexoBO
            {
                codigo = Convert.ToInt32(dr["codsex"]),
                nombre = dr["nomsex"].ToString()
            };
            obj.tipodocumento = new TipoDocumentoBO
            {
                codigo = Convert.ToInt32(dr["codtipd"]),
                nombre = dr["nomtipd"].ToString()
            };

            return obj;
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/ConexionDAL.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class ConexionDAL
    {
        //cadena de conexion -> conectarte con el Servidor SQL Server
        //Tipos de Conxiones: Autentificacion de Windows y Autenficacion SQL
        //Autenticacion Windows
        //SQL Server Standard, Developer, Profesional o Enterprise
        //private string cadena = "Data Source=.; Initial Catalog=bdmuertelenta20261; Integrated Security=True; TrustServerCertificate=True;";
        //SQL Express
        //private string cadena = "Data Source=DESKTOP-SI1HCLT; Initial Catalog=bdmuertelenta20261; Integrated Security=True; TrustServerCertificate=True;";
        //Autenticacion SQL
        //SQL Server Standard, Developer, Profesional o Enterprise
        //private string cadena = "Data Source=.; Initial Catalog=bdmuertelenta20261; User ID=sa; Password=sql TrustServerCertificate=True;";
        //SQL Express
        //private string cadena = "Data Source=DESKTOP-SI1HCLT; Initial Catalog=bdmuertelenta20261; User ID=sa; Password=sql TrustServerCertificate=True;";

        //Data Source: es el nombre del servidor SQL
        //Initial Catalog: es el nombre de la base de datos a la cual nos vamos a conectar
        //Integrated Security: autenticacion que se realiza con las credenciales de Windows
        //User ID: es el usuario del SQL Server, previamente creado
        //Password: la clave del usuario SQL Server
        //TrustServerCertificate: es una opcion de seguridad donde se acepta o no el certificado de seguridad

        //Proveedores para poder conectarse con SQL Server mediante ADO.Net
        //System.Data.SqlClient: proveedor clasico
        //Microsoft.Data.SqlClient: el proveedor moderno y recomendado

        //cadena de conexion
        private string cadena = "Data Source=DESKTOP-UJSSBUO; Initial Catalog=bdmuertelenta20261; Integrated Security=True; TrustServerCertificate=True;";

        //creamos un objeto de tipo SqlConnection
        private SqlConnection xcon;

        //creamos una funcion para poder conectarnos
        public SqlConnection Conectar()
        {
            try
            {
                //instanciamos la cadena de conexion
                xcon = new SqlConnection(cadena);
                //abrimos la conexion
                xcon.Open();
                //devolvemos la conexion
                return xcon;
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex);
                return null;
            }
        }

        //creamos un procedimiento para cerrar la conexion
        public void CerrarConexion()
        {
            //cerramos la conexion
            xcon.Close();
            //liberamos los recursos
            xcon.Dispose();
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/DistritoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class DistritoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<DistritoBO> findAll()
        {
            List<DistritoBO> lista = new List<DistritoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDistritoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DistritoBO obj = new DistritoBO();
                    obj.codigo = Convert.ToInt32(dr["coddis"]);
                    obj.nombre = dr["nomdis"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estdis"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public List<DistritoBO> findAllCustom()
        {
            List<DistritoBO> lista = new List<DistritoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDistrito";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DistritoBO obj = new DistritoBO();
                    obj.codigo = Convert.ToInt32(dr["coddis"]);
                    obj.nombre = dr["nomdis"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estdis"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool add(DistritoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarDistrito";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public DistritoBO findById(int id)
        {
            DistritoBO obj = new DistritoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarDistritoXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["coddis"]);
                    obj.nombre = dr["nomdis"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estdis"]);
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool update(DistritoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarDistrito";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarDistrito";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarDistrito";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoDistrito";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/EmpleadoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class EmpleadoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<EmpleadoBO> findAll()
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleadoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };

                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public List<EmpleadoBO> findAllCustom()
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleado";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };

                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool add(EmpleadoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@clave", obj.clave);
                cmd.Parameters.AddWithValue("@sueldo", obj.sueldo);
                cmd.Parameters.AddWithValue("@numhor", obj.numhoras);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codrol", obj.rol.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);
                cmd.Parameters.AddWithValue("@codestc", obj.estadocivil.codigo);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public EmpleadoBO findById(int id)
        {
            EmpleadoBO obj = new EmpleadoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarEmpleadoXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.numdoc = dr["numdoc"].ToString();
                    obj.fecha = Convert.ToDateTime(dr["fecemp"]);
                    obj.direccion = dr["diremp"].ToString();
                    obj.telefono = dr["telemp"].ToString();
                    obj.celular = dr["celemp"].ToString();
                    obj.correo = dr["coremp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.clave = dr["claemp"].ToString();
                    obj.sueldo = Convert.ToDecimal(dr["sueemp"]);
                    obj.numhoras = Convert.ToInt32(dr["numhor"]);
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    obj.distrito = new DistritoBO { codigo = Convert.ToInt32(dr["coddis"]), nombre = dr["nomdis"].ToString() };
                    obj.rol = new RolBO { codigo = Convert.ToInt32(dr["codrol"]), nombre = dr["nomrol"].ToString() };
                    obj.sexo = new SexoBO { codigo = Convert.ToInt32(dr["codsex"]), nombre = dr["nomsex"].ToString() };
                    obj.tipodocumento = new TipoDocumentoBO { codigo = Convert.ToInt32(dr["codtipd"]), nombre = dr["nomtipd"].ToString() };
                    obj.estadocivil = new EstadoCivilBO { codigo = Convert.ToInt32(dr["codestc"]), nombre = dr["nomestc"].ToString() };
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool update(EmpleadoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@apepat", obj.apepat);
                cmd.Parameters.AddWithValue("@apemat", obj.apemat);
                cmd.Parameters.AddWithValue("@numdoc", obj.numdoc);
                cmd.Parameters.AddWithValue("@fecha", obj.fecha);
                cmd.Parameters.AddWithValue("@direccion", obj.direccion);
                cmd.Parameters.AddWithValue("@telefono", obj.telefono);
                cmd.Parameters.AddWithValue("@celular", obj.celular);
                cmd.Parameters.AddWithValue("@correo", obj.correo);
                cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@clave", obj.clave);
                cmd.Parameters.AddWithValue("@sueldo", obj.sueldo);
                cmd.Parameters.AddWithValue("@numhor", obj.numhoras);
                cmd.Parameters.AddWithValue("@estado", obj.estado);
                cmd.Parameters.AddWithValue("@coddis", obj.distrito.codigo);
                cmd.Parameters.AddWithValue("@codrol", obj.rol.codigo);
                cmd.Parameters.AddWithValue("@codsex", obj.sexo.codigo);
                cmd.Parameters.AddWithValue("@codtipd", obj.tipodocumento.codigo);
                cmd.Parameters.AddWithValue("@codestc", obj.estadocivil.codigo);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoEmpleado";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }


        public List<EmpleadoBO> login(string usuario, string clave)
        {
            List<EmpleadoBO> lista = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ValidarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();

                    obj.codigo = Convert.ToInt32(dr["codemp"]);
                    obj.nombre = dr["nomemp"].ToString();
                    obj.apepat = dr["apepemp"].ToString();
                    obj.apemat = dr["apememp"].ToString();
                    obj.usuario = dr["usuemp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estemp"]);

                    RolBO objrol = new RolBO();
                    objrol.codigo = Convert.ToInt32(dr["codrol"]);
                    objrol.nombre = dr["nomrol"].ToString();
                    obj.rol = objrol;

                    lista.Add(obj);

                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //validar empleado
    }
}



================================================
FILE: pe.com.muertelenta.dal/EstadoCivilDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class EstadoCivilDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();

        public List<EstadoCivilBO> findAll()
        {
            List<EstadoCivilBO> lista = new List<EstadoCivilBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarEstadoCivilTodo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                EstadoCivilBO obj = new EstadoCivilBO();
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public List<EstadoCivilBO> findAllCustom()
        {
            List<EstadoCivilBO> lista = new List<EstadoCivilBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                EstadoCivilBO obj = new EstadoCivilBO();
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool add(EstadoCivilBO obj)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_RegistrarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public EstadoCivilBO findById(int id)
        {
            EstadoCivilBO obj = new EstadoCivilBO();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_BuscarEstadoCivilXCodigo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                obj.codigo = Convert.ToInt32(dr["codestc"]);
                                obj.nombre = dr["nomestc"].ToString();
                                obj.estado = Convert.ToBoolean(dr["estestc"]);
                            }
                        }
                    }
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool update(EstadoCivilBO obj, int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_ActualizarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool delete(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_EliminarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool enable(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_HabilitarEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_CodigoEstadoCivil", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            code = Convert.ToInt32(result);
                        }
                    }
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/OrdenDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class OrdenDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public bool add(OrdenBO obj)
        {
            SqlConnection xcon = null;
            SqlTransaction transaccion = null;

            try
            {
                xcon = objconexion.Conectar();
                if (xcon == null)
                {
                    return false;
                }

                transaccion = xcon.BeginTransaction();

                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarOrden";
                cmd.Connection = xcon;
                cmd.Transaction = transaccion;

                cmd.Parameters.AddWithValue("@codcli", obj.cliente.codigo);
                cmd.Parameters.AddWithValue("@codemp", obj.empleado.codigo);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                SqlParameter parametrosalida = new SqlParameter("@nroord", SqlDbType.Int);
                parametrosalida.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(parametrosalida);
                cmd.ExecuteNonQuery();

                int codigoOrden = Convert.ToInt32(parametrosalida.Value);

                foreach (DetalleOrdenBO detalle in obj.detalles)
                {
                    SqlCommand cmddetalle = new SqlCommand("SP_RegistrarDetalleOrden", xcon, transaccion);
                    cmddetalle.CommandType = CommandType.StoredProcedure;
                    cmddetalle.Parameters.AddWithValue("@nroord", codigoOrden);
                    cmddetalle.Parameters.AddWithValue("@codplat", detalle.codigoplato);
                    cmddetalle.Parameters.AddWithValue("@cantidad", detalle.cantidad);
                    cmddetalle.Parameters.AddWithValue("@precio", detalle.precio);
                    cmddetalle.ExecuteNonQuery();
                }

                transaccion.Commit();
                return true;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                if (transaccion != null)
                {
                    try
                    {
                        transaccion.Rollback();
                    }
                    catch (Exception rollbackEx)
                    {
                        Debug.WriteLine(rollbackEx.Message);
                    }
                }
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoOrden";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }

                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<OrdenBO> OrderDetails()
        {
            List<OrdenBO> lista = new List<OrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarOrdenDetalle";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    OrdenBO obj = new OrdenBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.fecha = Convert.ToDateTime(dr["fechaord"]);
                    obj.estado = Convert.ToBoolean(dr["estord"]);

                    obj.cliente.nombre = dr["nomcli"].ToString();
                    obj.cliente.apepat = dr["apepcli"].ToString();
                    obj.cliente.apemat = dr["apemcli"].ToString();

                    obj.empleado.nombre = dr["nomemp"].ToString();
                    obj.empleado.apepat = dr["apepemp"].ToString();
                    obj.empleado.apemat = dr["apememp"].ToString();

                    obj.subtotal = Convert.ToDecimal(dr["Subtotal"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<OrdenBO> Order()
        {
            List<OrdenBO> lista = new List<OrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarOrden";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    OrdenBO obj = new OrdenBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.fecha = Convert.ToDateTime(dr["fechaord"]);
                    obj.estado = Convert.ToBoolean(dr["estord"]);

                    obj.cliente.nombre = dr["nomcli"].ToString();
                    obj.cliente.apepat = dr["apepcli"].ToString();
                    obj.cliente.apemat = dr["apemcli"].ToString();

                    obj.empleado.nombre = dr["nomemp"].ToString();
                    obj.empleado.apepat = dr["apepemp"].ToString();
                    obj.empleado.apemat = dr["apememp"].ToString();

                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public List<DetalleOrdenBO> Details(int cod)
        {
            List<DetalleOrdenBO> lista = new List<DetalleOrdenBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDetalle";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", cod);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DetalleOrdenBO obj = new DetalleOrdenBO();
                    PlatoBO objplat = new PlatoBO();

                    obj.numeroorden = Convert.ToInt32(dr["codord"]);
                    obj.cantidad = Convert.ToInt32(dr["cantidad"]);
                    obj.precio = Convert.ToDecimal(dr["precio"]);

                    objplat.codigo = Convert.ToInt32(dr["codplat"]);
                    objplat.nombre = dr["nomplat"].ToString();
                    obj.plato = objplat;

                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (dr != null) dr.Close();
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool disable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_AnularOrden";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarOrden";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/PlatoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class PlatoDAL
    {
        // crear objeto conexion
        private ConexionDAL objconexion = new ConexionDAL();

        // objeto SQL
        private SqlCommand cmd;

        // objeto DataReader
        private SqlDataReader dr;

        // resultado
        private int res = 0;

        public List<PlatoBO> findAll()
        {
            List<PlatoBO> lista = new List<PlatoBO>();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPlatoTodo";
                cmd.Connection = objconexion.Conectar();

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PlatoBO obj = new PlatoBO();

                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();

                    lista.Add(obj);
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public List<PlatoBO> findAllCustom()
        {
            List<PlatoBO> lista = new List<PlatoBO>();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPlato";
                cmd.Connection = objconexion.Conectar();

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    PlatoBO obj = new PlatoBO();

                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();

                    lista.Add(obj);
                }

                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool add(PlatoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@descripcion", obj.descripcion);
                cmd.Parameters.AddWithValue("@precio", obj.precio);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@fecha", obj.fechaingreso);
                cmd.Parameters.AddWithValue("@caducidad", obj.fechacaducidad);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                // claves foraneas
                cmd.Parameters.AddWithValue("@codtipp", obj.tipoplato.codigo);
                cmd.Parameters.AddWithValue("@codrefp", obj.refrigerableplato.codigo);

                res = cmd.ExecuteNonQuery();

                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public PlatoBO findById(int id)
        {
            PlatoBO obj = new PlatoBO();

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarPlatoXCodigo";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codplat"]);
                    obj.nombre = dr["nomplat"].ToString();
                    obj.descripcion = dr["desplat"].ToString();
                    obj.precio = Convert.ToDecimal(dr["preplat"]);
                    obj.cantidad = Convert.ToInt32(dr["canplat"]);
                    obj.fechaingreso = Convert.ToDateTime(dr["fecplat"]);
                    obj.fechacaducidad = Convert.ToDateTime(dr["cadplat"]);
                    obj.estado = Convert.ToBoolean(dr["estplat"]);

                    // tipo plato
                    obj.tipoplato = new TipoPlatoBO();
                    obj.tipoplato.nombre = dr["nomtipp"].ToString();

                    // refrigerable
                    obj.refrigerableplato = new RefrigerablePlatoBO();
                    obj.refrigerableplato.nombre = dr["nomrefp"].ToString();
                }

                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool update(PlatoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", obj.codigo);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@descripcion", obj.descripcion);
                cmd.Parameters.AddWithValue("@precio", obj.precio);
                cmd.Parameters.AddWithValue("@cantidad", obj.cantidad);
                cmd.Parameters.AddWithValue("@fecha", obj.fechaingreso);
                cmd.Parameters.AddWithValue("@caducidad", obj.fechacaducidad);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                // claves foraneas
                cmd.Parameters.AddWithValue("@codtipp", obj.tipoplato.codigo);
                cmd.Parameters.AddWithValue("@codrefp", obj.refrigerableplato.codigo);

                res = cmd.ExecuteNonQuery();

                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();

                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarPlato";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();

                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public int setCode()
        {
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoPlato";
                cmd.Connection = objconexion.Conectar();

                object res = cmd.ExecuteScalar();

                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }

                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/RefrigerablePlatoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class RefrigerablePlatoDAL
    {
        //crear un objeto de la clase Conexion
        private ConexionDAL objconexion = new ConexionDAL();

        //objeto SqlCommand -> consultas SQL
        private SqlCommand cmd;

        //objeto de SqlDataReader -> resultados de una consulta
        private SqlDataReader dr;

        //creamos una variable para los resultados de la actualizacion de la BD
        private int res = 0;

        //creamos funciones para utilizar los procedimientos almacenados
        //funcion para mostrar todos los tipos de platos
        public List<RefrigerablePlatoBO> findAll()
        {
            //creamos una lista de tipo plato
            List<RefrigerablePlatoBO> lista = new List<RefrigerablePlatoBO>();

            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarRefrigerablePlatoTodo";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    RefrigerablePlatoBO obj = new RefrigerablePlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codrefp"]);
                    obj.nombre = dr["nomrefp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrefp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //funcion para mostrar todos los tipos de platos habilitados

        public List<RefrigerablePlatoBO> findAllCustom()
        {
            //creamos una lista de tipo plato
            List<RefrigerablePlatoBO> lista = new List<RefrigerablePlatoBO>();


            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarRefrigerablePlato";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    RefrigerablePlatoBO obj = new RefrigerablePlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codrefp"]);
                    obj.nombre = dr["nomrefp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrefp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para registrar tipo plato
        public bool add(RefrigerablePlatoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para buscar por codigo
        public RefrigerablePlatoBO findById(int id)
        {
            //creamos un objeto de tipo plato
            RefrigerablePlatoBO lista = new RefrigerablePlatoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarRefrigerablePlatoXCodigo";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.codigo = Convert.ToInt32(dr["codrefp"]);
                    lista.nombre = dr["nomrefp"].ToString();
                    lista.estado = Convert.ToBoolean(dr["estrefp"]);
                }

                return lista;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para actualizar tipo plato
        public bool update(RefrigerablePlatoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para eliminar tipo plato
        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para habilitar tipo plato
        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para que muestre el siguiente codigo
        public int setCode()
        {
            //creamos una variable para el codigo
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoRefrigerablePlato";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();

                //evaluamos el valor
                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }

                //devolvemos el codigo
                return code;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/RolDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class RolDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<RolBO> findAll()
        {
            List<RolBO> lista = new List<RolBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarRolTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    RolBO obj = new RolBO();
                    obj.codigo = Convert.ToInt32(dr["codrol"]);
                    obj.nombre = dr["nomrol"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrol"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public List<RolBO> findAllCustom()
        {
            List<RolBO> lista = new List<RolBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarRol";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    RolBO obj = new RolBO();
                    obj.codigo = Convert.ToInt32(dr["codrol"]);
                    obj.nombre = dr["nomrol"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrol"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool add(RolBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarRol";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public RolBO findById(int id)
        {
            RolBO obj = new RolBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarRolXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codrol"]);
                    obj.nombre = dr["nomrol"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estrol"]);
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool update(RolBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarRol";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarRol";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarRol";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoRol";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/SexoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class SexoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        private int res = 0;

        public List<SexoBO> findAll()
        {
            List<SexoBO> lista = new List<SexoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarSexoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    SexoBO obj = new SexoBO();
                    obj.codigo = Convert.ToInt32(dr["codsex"]);
                    obj.nombre = dr["nomsex"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estsex"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public List<SexoBO> findAllCustom()
        {
            List<SexoBO> lista = new List<SexoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarSexo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    SexoBO obj = new SexoBO();
                    obj.codigo = Convert.ToInt32(dr["codsex"]);
                    obj.nombre = dr["nomsex"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estsex"]);
                    lista.Add(obj);
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool add(SexoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarSexo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public SexoBO findById(int id)
        {
            SexoBO obj = new SexoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarSexoXCodigo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    obj.codigo = Convert.ToInt32(dr["codsex"]);
                    obj.nombre = dr["nomsex"].ToString();
                    obj.estado = Convert.ToBoolean(dr["estsex"]);
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        public bool update(SexoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarSexo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarSexo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarSexo";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@codigo", id);

                res = cmd.ExecuteNonQuery();
                return res == 1;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoSexo";
                cmd.Connection = objconexion.Conectar();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    code = Convert.ToInt32(result);
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/TipoDocumentoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class TipoDocumentoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();

        public List<TipoDocumentoBO> findAll()
        {
            List<TipoDocumentoBO> lista = new List<TipoDocumentoBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarTipoDocumentoTodo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                TipoDocumentoBO obj = new TipoDocumentoBO();
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public List<TipoDocumentoBO> findAllCustom()
        {
            List<TipoDocumentoBO> lista = new List<TipoDocumentoBO>();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_MostrarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                TipoDocumentoBO obj = new TipoDocumentoBO();
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                                lista.Add(obj);
                            }
                        }
                    }
                }
                return lista;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool add(TipoDocumentoBO obj)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_RegistrarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public TipoDocumentoBO findById(int id)
        {
            TipoDocumentoBO obj = new TipoDocumentoBO();
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_BuscarTipoDocumentoXCodigo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                obj.codigo = Convert.ToInt32(dr["codtipd"]);
                                obj.nombre = dr["nomtipd"].ToString();
                                obj.estado = Convert.ToBoolean(dr["esttipd"]);
                            }
                        }
                    }
                }
                return obj;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return null;
            }
        }

        public bool update(TipoDocumentoBO obj, int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_ActualizarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);
                        cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                        cmd.Parameters.AddWithValue("@estado", obj.estado);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool delete(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_EliminarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool enable(int id)
        {
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_HabilitarTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@codigo", id);

                        int res = cmd.ExecuteNonQuery();
                        return res == 1;
                    }
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public int setCode()
        {
            int code = 0;
            try
            {
                using (SqlConnection con = objconexion.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand("SP_CodigoTipoDocumento", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            code = Convert.ToInt32(result);
                        }
                    }
                }
                return code;
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.dal/TipoPlatoDAL.cs
================================================
ï»¿using pe.com.muertelenta.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.dal
{
    public class TipoPlatoDAL
    {
        //crear un objeto de la clase Conexion
        private ConexionDAL objconexion = new ConexionDAL();

        //objeto SqlCommand -> consultas SQL
        private SqlCommand cmd;

        //objeto de SqlDataReader -> resultados de una consulta
        private SqlDataReader dr;

        //creamos una variable para los resultados de la actualizacion de la BD
        private int res = 0;

        //creamos funciones para utilizar los procedimientos almacenados
        //funcion para mostrar todos los tipos de platos
        public List<TipoPlatoBO> findAll()
        {
            //creamos una lista de tipo plato
            List<TipoPlatoBO> lista = new List<TipoPlatoBO>();

            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarTipoPlatoTodo";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    TipoPlatoBO obj = new TipoPlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codtipp"]);
                    obj.nombre = dr["nomtipp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["esttipp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //funcion para mostrar todos los tipos de platos habilitados
        public List<TipoPlatoBO> findAllCustom()
        {
            //creamos una lista de tipo plato
            List<TipoPlatoBO> lista = new List<TipoPlatoBO>();

            //manejemos los errores con try-catch
            try
            {
                //instanciamos el SqlCommnd
                cmd = new SqlCommand();

                //especificamos el tipo de SqlCommand -> Procedimientos almacenados
                cmd.CommandType = CommandType.StoredProcedure;

                //especifricamos el nombre del procedimiento almacenado
                cmd.CommandText = "SP_MostrarTipoPlato";

                //instanciamos la conexion
                cmd.Connection = objconexion.Conectar();

                //ejecutamos el procedimiento y guardamos los resultados
                dr = cmd.ExecuteReader();

                //cargamos los datos en la lista
                while (dr.Read())
                {
                    //creamos un objeto de tipo plato
                    TipoPlatoBO obj = new TipoPlatoBO();

                    //leemos los datos y los asignamos al objeto
                    obj.codigo = Convert.ToInt32(dr["codtipp"]);
                    obj.nombre = dr["nomtipp"].ToString();
                    obj.estado = Convert.ToBoolean(dr["esttipp"]);

                    //agregamos el objeto a la lista
                    lista.Add(obj);
                }

                //devolvemos la lista
                return lista;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                //cerramos la conexion
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para registrar tipo plato
        public bool add(TipoPlatoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarTipoPlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para buscar por codigo
        public TipoPlatoBO findById(int id)
        {
            //creamos un objeto de tipo plato
            TipoPlatoBO lista = new TipoPlatoBO();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_BuscarTipoPlatoXCodigo";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.codigo = Convert.ToInt32(dr["codtipp"]);
                    lista.nombre = dr["nomtipp"].ToString();
                    lista.estado = Convert.ToBoolean(dr["esttipp"]);
                }

                return lista;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para actualizar tipo plato
        public bool update(TipoPlatoBO obj, int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarTipoPlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);
                cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                cmd.Parameters.AddWithValue("@estado", obj.estado);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para eliminar tipo plato
        public bool delete(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarTipoPlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }


        //creamos una funcion para habilitar tipo plato
        public bool enable(int id)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_HabilitarTipoPlato";
                cmd.Connection = objconexion.Conectar();

                //pasamos los parametros con los datos a registrar
                cmd.Parameters.AddWithValue("@codigo", id);

                //ejecutamos el procedimiento almacenado
                res = cmd.ExecuteNonQuery();

                //devolvemos el valor
                return res == 1;

            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return false;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }

        //creamos una funcion para que muestre el siguiente codigo
        public int setCode()
        {
            //creamos una variable para el codigo
            int code = 0;

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoTipoPlato";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();

                //evaluamos el valor
                if (res != null)
                {
                    code = Convert.ToInt32(res);
                }

                //devolvemos el codigo
                return code;
            }
            catch (SqlException ex)
            {

                Debug.WriteLine(ex.Message);
                return 0;
            }
            finally
            {
                if (objconexion != null) objconexion.CerrarConexion();
                if (dr != null) dr.Close();
            }
        }
    }
}



================================================
FILE: pe.com.muertelenta.inf/security/Encryptor.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.inf.security
{
    public static class Encryptor
    {
        //agregamos un metodo para cifrar un texto plano y convertirloa Base64
        public static string Encrypt(string plaintext)
        {
            //convertimos el texto a un arreglo de bytes usando UTF8
            byte[] data = Encoding.UTF8.GetBytes(plaintext);
            //transformamos los bytes a una cadena Base64
            return Convert.ToBase64String(data);
        }

        //agregamos un metodo para descifrar el texto convertido a base 64
        public static string Decrypt(string ciphertext)
        {
            //convertimos la cadena Base64 a un arreglo de bytes
            byte[] data = Convert.FromBase64String(ciphertext);
            //transformamos los bytes nuevamente a texto usando UTF8
            return Encoding.UTF8.GetString(data);
        }
    }
}



================================================
FILE: pe.com.muertelenta.inf/security/PasswordHasher.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.inf.security
{
    public static class PasswordHasher
    {
        //generamos una funcion que permita un hash seguro de la contraseÃ±a usando algoritmo
        //SAH256, esto ideal para almacenar contraseÃ±as en una base e datos
        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                //convertimos la contraseÃ±a a bytes usando UTF8
                var bytes = Encoding.UTF8.GetBytes(password);
                //calculamos el hash de los bytes
                var hash = sha.ComputeHash(bytes);
                //convertimos el hash en una cadena hexadecimal en minusculas
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        //creamos una funcion para verificar si una contraseÃ±a ingresada coincide con el hash
        //almacenado, se vuelve a hashear la contraseÃ±a ingresada
        public static bool VerifyPassword(string password, string hash)
        {
            //generamos el hash de la contraseÃ±a ingresada
            string newhash = HashPassword(password);
            //comparamos el hash generado con el has almacenado
            return newhash == hash;
        }
    }
}



================================================
FILE: pe.com.muertelenta.ui/Global.asax
================================================
ï»¿<%@ Application Codebehind="Global.asax.cs" Inherits="pe.com.muertelenta.ui.Global" Language="C#" %>



================================================
FILE: pe.com.muertelenta.ui/Global.asax.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace pe.com.muertelenta.ui
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/index.aspx
================================================
ï»¿<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="pe.com.muertelenta.ui.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Muerte Lenta | Ingreso al Sistema</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous" />
    <style>
        body {
            background: linear-gradient(to bottom,#5805C0,#680DD4,#951DC5,#CB65ED,#FFFFFF);
        }
    </style>
</head>
<body>
    <%--inicio del contenedor--%>
    <div class="container d-flex justify-content-center align-items-center vh-100">
        <%--iniciamos el login--%>
        <div class="p-5 rounded-5 shadow-lg" style="max-width: 400px; background-color: white;">
            <h1 class="text-center">Ingreso al Sistema</h1>
            <%--inicio del formulario--%>
            <form id="form1" runat="server" class="g-3 needs-validation" novalidate>
                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" Text="Usuario:" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="txtUsu" runat="server" CssClass="form-control" required placeholder="Ingresa el usuario"></asp:TextBox>
                    <div class="invalid-feedback">
                        Ingrese el usuario
                    </div>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label2" runat="server" Text="Clave:" CssClass="form-label"></asp:Label>
                    <asp:TextBox ID="txtCla" runat="server" CssClass="form-control" TextMode="Password" required placeholder="Ingresa la clave"></asp:TextBox>
                    <div class="invalid-feedback">
                        Ingrese la clave
                    </div>
                </div>

                <div class="d-flex justify-content-center">
                    <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-primary w-50" />
                    <asp:HyperLink ID="HyperLink1" runat="server" CssClass="btn btn-dark w-50" NavigateUrl="~/menuprincipal.aspx">Ir al Menu</asp:HyperLink>
                </div>
            </form>
            <%--fin del formulario--%>
        </div>
        <%--fin del login--%>
    </div>
    <%--fin del contenedor--%>

    <%--agregamos el script de validacion--%>
    <script>
        // Example starter JavaScript for disabling form submissions if there are invalid fields
        (() => {
            'use strict'

            // Fetch all the forms we want to apply custom Bootstrap validation styles to
            const forms = document.querySelectorAll('.needs-validation')

            // Loop over them and prevent submission
            Array.from(forms).forEach(form => {
                form.addEventListener('submit', event => {
                    if (!form.checkValidity()) {
                        event.preventDefault()
                        event.stopPropagation()
                    }

                    form.classList.add('was-validated')
                }, false)
            })
        })()
    </script>
    <%--fin del script de validacion--%>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>
</body>
</html>



================================================
FILE: pe.com.muertelenta.ui/index.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/index.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated. 
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui
{


    public partial class index
    {

        /// <summary>
        /// form1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.HtmlControls.HtmlForm form1;

        /// <summary>
        /// Label1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Label Label1;

        /// <summary>
        /// txtUsu control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.TextBox txtUsu;

        /// <summary>
        /// Label2 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Label Label2;

        /// <summary>
        /// txtCla control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.TextBox txtCla;

        /// <summary>
        /// btnIngresar control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnIngresar;

        /// <summary>
        /// HyperLink1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.HyperLink HyperLink1;
    }
}



================================================
FILE: pe.com.muertelenta.ui/menuprincipal.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="menuprincipal.aspx.cs" Inherits="pe.com.muertelenta.ui.menuprincipal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/menuprincipal.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui
{
    public partial class menuprincipal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/menuprincipal.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui
{


    public partial class menuprincipal
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/packages.config
================================================
ï»¿<?xml version="1.0" encoding="utf-8"?>
<packages>
  <package id="Microsoft.CodeDom.Providers.DotNetCompilerPlatform" version="2.0.1" targetFramework="net481" />
</packages>


================================================
FILE: pe.com.muertelenta.ui/Web.config
================================================
ï»¿<?xml version="1.0" encoding="utf-8"?>
<!--
  For more information on how to configure your ASP.NET application, please visit
  https://go.microsoft.com/fwlink/?LinkId=169433
  -->
<configuration>
  <system.web>
    <compilation debug="true" targetFramework="4.8.1" />
    <httpRuntime targetFramework="4.8.1" />
  </system.web>
  <system.codedom>
    <compilers>
      <compiler language="c#;cs;csharp" extension=".cs" type="Microsoft.CodeDom.Providers.DotNetCompilerPlatform.CSharpCodeProvider, Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Version=2.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" warningLevel="4" compilerOptions="/langversion:default /nowarn:1659;1699;1701" />
      <compiler language="vb;vbs;visualbasic;vbscript" extension=".vb" type="Microsoft.CodeDom.Providers.DotNetCompilerPlatform.VBCodeProvider, Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Version=2.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" warningLevel="4" compilerOptions="/langversion:default /nowarn:41008 /define:_MYTYPE=\&quot;Web\&quot; /optionInfer+" />
    </compilers>
  </system.codedom>
</configuration>


================================================
FILE: pe.com.muertelenta.ui/Web.Debug.config
================================================
<?xml version="1.0" encoding="utf-8"?>

<!-- For more information on using web.config transformation visit https://go.microsoft.com/fwlink/?LinkId=125889 -->

<configuration xmlns:xdt="http://schemas.microsoft.com/XML-Document-Transform">
  <!--
    In the example below, the "SetAttributes" transform will change the value of 
    "connectionString" to use "ReleaseSQLServer" only when the "Match" locator 
    finds an attribute "name" that has a value of "MyDB".
    
    <connectionStrings>
      <add name="MyDB" 
        connectionString="Data Source=ReleaseSQLServer;Initial Catalog=MyReleaseDB;Integrated Security=True" 
        xdt:Transform="SetAttributes" xdt:Locator="Match(name)"/>
    </connectionStrings>
  -->
  <system.web>
    <!--
      In the example below, the "Replace" transform will replace the entire 
      <customErrors> section of your web.config file.
      Note that because there is only one customErrors section under the 
      <system.web> node, there is no need to use the "xdt:Locator" attribute.
      
      <customErrors defaultRedirect="GenericError.htm"
        mode="RemoteOnly" xdt:Transform="Replace">
        <error statusCode="500" redirect="InternalError.htm"/>
      </customErrors>
    -->
  </system.web>
</configuration>


================================================
FILE: pe.com.muertelenta.ui/Web.Release.config
================================================
<?xml version="1.0" encoding="utf-8"?>

<!-- For more information on using web.config transformation visit https://go.microsoft.com/fwlink/?LinkId=125889 -->

<configuration xmlns:xdt="http://schemas.microsoft.com/XML-Document-Transform">
  <!--
    In the example below, the "SetAttributes" transform will change the value of 
    "connectionString" to use "ReleaseSQLServer" only when the "Match" locator 
    finds an attribute "name" that has a value of "MyDB".
    
    <connectionStrings>
      <add name="MyDB" 
        connectionString="Data Source=ReleaseSQLServer;Initial Catalog=MyReleaseDB;Integrated Security=True" 
        xdt:Transform="SetAttributes" xdt:Locator="Match(name)"/>
    </connectionStrings>
  -->
  <system.web>
    <compilation xdt:Transform="RemoveAttributes(debug)" />
    <!--
      In the example below, the "Replace" transform will replace the entire 
      <customErrors> section of your web.config file.
      Note that because there is only one customErrors section under the 
      <system.web> node, there is no need to use the "xdt:Locator" attribute.
      
      <customErrors defaultRedirect="GenericError.htm"
        mode="RemoteOnly" xdt:Transform="Replace">
        <error statusCode="500" redirect="InternalError.htm"/>
      </customErrors>
    -->
  </system.web>
</configuration>


================================================
FILE: pe.com.muertelenta.ui/cliente/frmcliente.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmcliente.aspx.cs" Inherits="pe.com.muertelenta.ui.cliente.frmcliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/cliente/frmcliente.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.cliente
{
    public partial class frmcliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/cliente/frmcliente.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.cliente
{


    public partial class frmcliente
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/cliente/frmhabilitarcliente.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarcliente.aspx.cs" Inherits="pe.com.muertelenta.ui.cliente.frmhabilitarcliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/cliente/frmhabilitarcliente.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.cliente
{
    public partial class frmhabilitarcliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/cliente/frmhabilitarcliente.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.cliente
{


    public partial class frmhabilitarcliente
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmdetalledeorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmdetalledeorden.aspx.cs" Inherits="pe.com.muertelenta.ui.detalledeorden.frmdetalledeorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmdetalledeorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.detalledeorden
{
    public partial class frmdetalledeorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmdetalledeorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.detalledeorden
{


    public partial class frmdetalledeorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmhabilitardetalledeorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitardetalledeorden.aspx.cs" Inherits="pe.com.muertelenta.ui.detalledeorden.frmhabilitardetalledeorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmhabilitardetalledeorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.detalledeorden
{
    public partial class frmhabilitardetalledeorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/detalledeorden/frmhabilitardetalledeorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.detalledeorden
{


    public partial class frmhabilitardetalledeorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/distrito/frmdistrito.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmdistrito.aspx.cs" Inherits="pe.com.muertelenta.ui.distrito.frmdistrito" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/distrito/frmdistrito.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.distrito
{
    public partial class frmdistrito : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/distrito/frmdistrito.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.distrito
{


    public partial class frmdistrito
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/distrito/frmhabilitardistrito.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitardistrito.aspx.cs" Inherits="pe.com.muertelenta.ui.distrito.frmhabilitardistrito" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/distrito/frmhabilitardistrito.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.distrito
{
    public partial class frmhabilitardistrito : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/distrito/frmhabilitardistrito.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.distrito
{


    public partial class frmhabilitardistrito
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/empleado/frmempleado.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmempleado.aspx.cs" Inherits="pe.com.muertelenta.ui.empleado.frmempleado" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/empleado/frmempleado.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.empleado
{
    public partial class frmempleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/empleado/frmempleado.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.empleado
{


    public partial class frmempleado
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/empleado/frmhabilitarempleado.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarempleado.aspx.cs" Inherits="pe.com.muertelenta.ui.empleado.frmhabilitarempleado" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/empleado/frmhabilitarempleado.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.empleado
{
    public partial class frmhabilitarempleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/empleado/frmhabilitarempleado.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.empleado
{


    public partial class frmhabilitarempleado
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmestadocivil.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmestadocivil.aspx.cs" Inherits="pe.com.muertelenta.ui.estadocivil.frmestadocivil" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmestadocivil.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.estadocivil
{
    public partial class frmestadocivil : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmestadocivil.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.estadocivil
{


    public partial class frmestadocivil
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmhabilitarestadocivil.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarestadocivil.aspx.cs" Inherits="pe.com.muertelenta.ui.estadocivil.frmhabilitarestadocivil" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmhabilitarestadocivil.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.estadocivil
{
    public partial class frmhabilitarestadocivil : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/estadocivil/frmhabilitarestadocivil.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.estadocivil
{


    public partial class frmhabilitarestadocivil
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmbuscarcliente.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmbuscarcliente.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmbuscarcliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmbuscarcliente.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmbuscarcliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmbuscarcliente.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmbuscarcliente
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmdetalleorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmdetalleorden.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmdetalleorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmdetalleorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmdetalleorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmdetalleorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmdetalleorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmhabilitarorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarorden.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmhabilitarorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmhabilitarorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmhabilitarorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmhabilitarorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmhabilitarorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmlistarorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmlistarorden.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmlistarorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmlistarorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmlistarorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmlistarorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmlistarorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmorden.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmorden.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmorden" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmorden.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmorden : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmorden.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmorden
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/orden/frmordendetalle.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmordendetalle.aspx.cs" Inherits="pe.com.muertelenta.ui.orden.frmordendetalle" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/orden/frmordendetalle.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.orden
{
    public partial class frmordendetalle : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/orden/frmordendetalle.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.orden
{


    public partial class frmordendetalle
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/plato/frmbuscarplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmbuscarplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmbuscarplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/plato/frmbuscarplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmbuscarplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/plato/frmbuscarplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.plato
{


    public partial class frmbuscarplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/plato/frmhabilitarplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmhabilitarplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/plato/frmhabilitarplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmhabilitarplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/plato/frmhabilitarplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.plato
{


    public partial class frmhabilitarplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/plato/frmplato.aspx
================================================
ï»¿<%@ Page Title="Muerte Lenta | Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/plato/frmplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.plato
{
    public partial class frmplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/plato/frmplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.plato
{


    public partial class frmplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmbuscarrefrigerableplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmbuscarrefrigerableplato.aspx.cs" Inherits="pe.com.muertelenta.ui.refrigerableplato.frmbuscarrefrigerableplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmbuscarrefrigerableplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmbuscarrefrigerableplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmbuscarrefrigerableplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.refrigerableplato
{


    public partial class frmbuscarrefrigerableplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmhabilitarrefrigerableplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarrefrigerableplato.aspx.cs" Inherits="pe.com.muertelenta.ui.refrigerableplato.frmhabilitarrefrigerableplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmhabilitarrefrigerableplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmhabilitarrefrigerableplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmhabilitarrefrigerableplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.refrigerableplato
{


    public partial class frmhabilitarrefrigerableplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmrefrigerableplato.aspx
================================================
ï»¿<%@ Page Title="Muerte Lenta | Refrigerable Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmrefrigerableplato.aspx.cs" Inherits="pe.com.muertelenta.ui.refrigerableplato.frmrefrigerableplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmrefrigerableplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.refrigerableplato
{
    public partial class frmrefrigerableplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/refrigerableplato/frmrefrigerableplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.refrigerableplato
{


    public partial class frmrefrigerableplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/rol/frmhabilitarrol.aspx
================================================
ï»¿<%@ Page Title="Muerte Lenta | Menu Principal" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="menuprincipal.aspx.cs" Inherits="pe.com.muertelenta.ui.menuprincipal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/rol/frmhabilitarrol.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.rol
{
    public partial class frmhabilitarrol : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/rol/frmhabilitarrol.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated. 
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui
{


    public partial class menuprincipal
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/rol/frmrol.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmrol.aspx.cs" Inherits="pe.com.muertelenta.ui.rol.frmrol" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/rol/frmrol.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.rol
{
    public partial class frmrol : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/rol/frmrol.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.rol
{


    public partial class frmrol
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/sexo/frmhabilitarsexo.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarsexo.aspx.cs" Inherits="pe.com.muertelenta.ui.sexo.frmhabilitarsexo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/sexo/frmhabilitarsexo.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.sexo
{
    public partial class frmhabilitarsexo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/sexo/frmhabilitarsexo.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.sexo
{


    public partial class frmhabilitarsexo
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/sexo/frmsexo.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmsexo.aspx.cs" Inherits="pe.com.muertelenta.ui.sexo.frmsexo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/sexo/frmsexo.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.sexo
{
    public partial class frmsexo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/sexo/frmsexo.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.sexo
{


    public partial class frmsexo
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/templates/Plantilla.Master
================================================
ï»¿<%@ Master Language="C#" AutoEventWireup="true" CodeBehind="Plantilla.master.cs" Inherits="pe.com.muertelenta.ui.templates.Plantilla" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title><%= Page.Title %></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-sRIl4kxILFvY47J16cr9ZwB07vP4J8+LH7qKQnuqkuIAvNWLzeN8tE5YBujZqJLB" crossorigin="anonymous" />
    <asp:ContentPlaceHolder ID="head" runat="server">
    </asp:ContentPlaceHolder>
</head>
<body>
    <%--inicio del contenedor--%>
    <div class="container">
        <form id="form1" runat="server">
            <%--inicio del menu principal--%>
            <nav class="navbar bg-dark navbar-expand-lg bg-body-tertiary" data-bs-theme="dark">
                <div class="container-fluid">
                    <a class="navbar-brand" href="#">Muerte Lenta</a>
                    <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNavDropdown" aria-controls="navbarNavDropdown" aria-expanded="false" aria-label="Toggle navigation">
                        <span class="navbar-toggler-icon"></span>
                    </button>
                    <div class="collapse navbar-collapse" id="navbarNavDropdown">
                        <ul class="navbar-nav">
                            <li class="nav-item">
                                <asp:HyperLink ID="HyperLink1" runat="server" CssClass="nav-link active" aria-current="page">Inicio</asp:HyperLink>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" href="#">Quienes Somos</a>
                            </li>
                            <li class="nav-item dropdown">
                                <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">Mantenimiento Simple
                                </a>
                                <ul class="dropdown-menu">
                                    <li>
                                        <asp:HyperLink ID="HyperLink2" runat="server" CssClass="dropdown-item" NavigateUrl="~/tipoplato/frmtipoplato.aspx">
                                            Tipo de Plato
                                        </asp:HyperLink>
                                    </li>
                                    <li>
                                        <asp:HyperLink ID="HyperLink3" runat="server" CssClass="dropdown-item" NavigateUrl="~/refrigerableplato/frmrefrigerableplato.aspx">
                                            Refrigerable Plato
                                        </asp:HyperLink>
                                    </li>
                                    <li><a class="dropdown-item" href="#">Distrito</a></li>
                                </ul>
                            </li>
                            <li class="nav-item dropdown">
                                <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">Mantenimiento Cruzado
                                </a>
                                <ul class="dropdown-menu">
                                    <li>
                                        <asp:HyperLink ID="HyperLink4" runat="server" CssClass="dropdown-item" NavigateUrl="~/plato/frmplato.aspx">
                                            Plato
                                        </asp:HyperLink>
                                    </li>
                                    <li><a class="dropdown-item" href="#">Cliente</a></li>
                                    <li><a class="dropdown-item" href="#">Empleado</a></li>
                                </ul>
                            </li>
                        </ul>
                    </div>
                </div>
            </nav>
            <%--fin de menu principal--%>
            <div>
                <asp:ContentPlaceHolder ID="ContentPlaceHolder1" runat="server">
                </asp:ContentPlaceHolder>
            </div>
        </form>

    </div>
    <%--fin del contenedor--%>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.8/dist/js/bootstrap.bundle.min.js" integrity="sha384-FKyoEForCGlyvwx9Hj09JcYn3nv7wiPVlz7YYwJrWVcXK/BmnVDxM+D2scQbITxI" crossorigin="anonymous"></script>
</body>
</html>



================================================
FILE: pe.com.muertelenta.ui/templates/Plantilla.Master.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.templates
{
    public partial class Plantilla : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/templates/Plantilla.Master.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated. 
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.templates
{


    public partial class Plantilla
    {

        /// <summary>
        /// head control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.ContentPlaceHolder head;

        /// <summary>
        /// form1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.HtmlControls.HtmlForm form1;

        /// <summary>
        /// HyperLink1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.HyperLink HyperLink1;

        /// <summary>
        /// HyperLink2 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.HyperLink HyperLink2;

        /// <summary>
        /// HyperLink3 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.HyperLink HyperLink3;

        /// <summary>
        /// HyperLink4 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.HyperLink HyperLink4;

        /// <summary>
        /// ContentPlaceHolder1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.ContentPlaceHolder ContentPlaceHolder1;
    }
}



================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmhabilitartipodocumento.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitartipodocumento.aspx.cs" Inherits="pe.com.muertelenta.ui.tipodocumento.frmhabilitartipodocumento" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmhabilitartipodocumento.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipodocumento
{
    public partial class frmhabilitartipodocumento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmhabilitartipodocumento.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.tipodocumento
{


    public partial class frmhabilitartipodocumento
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmtipodocumento.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmtipodocumento.aspx.cs" Inherits="pe.com.muertelenta.ui.tipodocumento.frmtipodocumento" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmtipodocumento.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipodocumento
{
    public partial class frmtipodocumento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/tipodocumento/frmtipodocumento.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.tipodocumento
{


    public partial class frmtipodocumento
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmbuscartipoplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmbuscartipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmbuscartipoplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmbuscartipoplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmbuscartipoplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmbuscartipoplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.tipoplato
{


    public partial class frmbuscartipoplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmhabilitartipoplato.aspx
================================================
ï»¿<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitartipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmhabilitartipoplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmhabilitartipoplato.aspx.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pe.com.muertelenta.ui.tipoplato
{
    public partial class frmhabilitartipoplato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}


================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmhabilitartipoplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.tipoplato
{


    public partial class frmhabilitartipoplato
    {
    }
}



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmtipoplato.aspx
================================================
ï»¿<%@ Page Title="Muerte Lenta | Tipo de Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmtipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmtipoplato" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label3" runat="server" Text="Codigo::"></asp:Label>
    <asp:TextBox ID="txtCod" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label1" runat="server" Text="Nombre:"></asp:Label>
    <asp:TextBox ID="txtNom" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label2" runat="server" Text="Estado:"></asp:Label>
    <asp:CheckBox ID="chkEst" runat="server" Text="Habilitado"/>
    <br />
    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('Â¿Quieres eleminar el plato?');" />
    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" />
    <br />
    <asp:GridView ID="gvTipoPlato" runat="server" OnRowCommand="gvTipoPlato_RowCommand" AutoGenerateColumns="false">
        <%--agregamos columnas--%>
        <Columns>
            <%--por cada columna de la tabla se agrega un BoundField--%>
            <%--DataField es valor que se va agregar y viene del BO--%>
            <%--HeaderText es el valor que se va a mostrar en la tabla--%>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <%--estado trabaja con TemplateField--%>
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado"))?"Habilitado":"Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <%--fin de los BoundField--%>
            <%--agregamos un boton para seleccionar--%>
            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" />
        </Columns>
        <%--fin de las columnas--%>
    </asp:GridView>
</asp:Content>



================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmtipoplato.aspx.cs
================================================
ï»¿// FILE: frmtipoplato.aspx.cs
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
            gvTipoPlato.DataSource = null;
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


================================================
FILE: pe.com.muertelenta.ui/tipoplato/frmtipoplato.aspx.designer.cs
================================================
ï»¿//------------------------------------------------------------------------------
// <auto-generated>
//     This code was generated by a tool.
//
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated. 
// </auto-generated>
//------------------------------------------------------------------------------

namespace pe.com.muertelenta.ui.tipoplato
{


    public partial class frmtipoplato
    {

        /// <summary>
        /// Label3 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Label Label3;

        /// <summary>
        /// txtCod control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.TextBox txtCod;

        /// <summary>
        /// Label1 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Label Label1;

        /// <summary>
        /// txtNom control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.TextBox txtNom;

        /// <summary>
        /// Label2 control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Label Label2;

        /// <summary>
        /// chkEst control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.CheckBox chkEst;

        /// <summary>
        /// btnNuevo control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnNuevo;

        /// <summary>
        /// btnRegistrar control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnRegistrar;

        /// <summary>
        /// btnActualizar control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnActualizar;

        /// <summary>
        /// btnEliminar control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnEliminar;

        /// <summary>
        /// btnHabilitar control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.Button btnHabilitar;

        /// <summary>
        /// gvTipoPlato control.
        /// </summary>
        /// <remarks>
        /// Auto-generated field.
        /// To modify move field declaration from designer file to code-behind file.
        /// </remarks>
        protected global::System.Web.UI.WebControls.GridView gvTipoPlato;
    }
}



================================================
FILE: pe.com.muertelenta.ui/util/Util.cs
================================================
ï»¿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace pe.com.muertelenta.ui.util
{
    public class Util
    {
        public static void MensajePersonalizado(Page page, string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            page.ClientScript.RegisterStartupScript(page.GetType(), "Mensaje",
                script, true);
        }
        /// <summary>
        /// Redirige a otra pagina dentro de la aplicacion
        /// </summary>
        public static void AbrirPagina(string url)
        {
            HttpContext.Current.Response.Redirect(url, true);
        }
    }
}



