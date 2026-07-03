using pe.com.muertelenta.bo;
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
