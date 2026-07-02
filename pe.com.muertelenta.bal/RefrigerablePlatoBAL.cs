using pe.com.muertelenta.bo;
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
