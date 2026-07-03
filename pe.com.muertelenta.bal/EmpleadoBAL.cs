using pe.com.muertelenta.bo;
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
