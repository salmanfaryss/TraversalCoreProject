using Bussiness.Abstract;
using DataAcces.Abstract;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Concrete
{
    public class DestinationManager : IDestinationService
    {
        IDestinationDal _destinationDal;

        public DestinationManager(IDestinationDal destinationDal)
        {
            _destinationDal = destinationDal;
        }

        public void TDelete(Destination p)
        {
            _destinationDal.Delete(p);
        }

        public Destination TGetById(int id)
        {
            return _destinationDal.GetById(id);
        }

        public List<Destination> TGetList()
        {
           return _destinationDal.GetList();
        }

        public void TInsert(Destination p)
        {
           _destinationDal.Insert(p);
        }

        public void TUpdate(Destination p)
        {
            _destinationDal.Update(p);
        }
    }
}
