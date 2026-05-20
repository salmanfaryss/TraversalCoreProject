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
    public class Feature2Manager : IFeature2Service
    {

        IFeature2Dal _feature2Dal;

        public Feature2Manager(IFeature2Dal feature2Dal)
        {
            _feature2Dal = feature2Dal;
        }

        public void TDelete(Feature2 p)
        {
           _feature2Dal.Delete(p);
        }

        public Feature2 TGetById(int id)
        {
          return _feature2Dal.GetById(id);
        }

        public List<Feature2> TGetList()
        {
            return _feature2Dal.GetList();
        }

        public void TInsert(Feature2 p)
        {
          _feature2Dal.Insert(p);
        }

        public void TUpdate(Feature2 p)
        {
            _feature2Dal.Update(p);
        }
    }
}
