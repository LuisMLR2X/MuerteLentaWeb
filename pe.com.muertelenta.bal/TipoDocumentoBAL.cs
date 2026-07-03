using pe.com.muertelenta.bo;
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
