using pe.com.muertelenta.bo;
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
