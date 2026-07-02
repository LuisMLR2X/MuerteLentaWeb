using pe.com.muertelenta.bo;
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
