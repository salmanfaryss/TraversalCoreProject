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
    public class FeatureManager : IFeatureService
    {
        IFeatureDal _featureDal;

        public FeatureManager(IFeatureDal featureDal)
        {
            _featureDal = featureDal;
        }

        public void TDelete(Feature p)
        {
            _featureDal.Delete(p);
        }

        public Feature TGetById(int id)
        {
           return _featureDal.GetById(id);
        }

        public List<Feature> TGetList()
        {
           return _featureDal.GetList();
        }

        public void TInsert(Feature p)
        {
           _featureDal.Insert(p);
        }

        public void TUpdate(Feature p)
        {
           _featureDal.Update(p);
        }
    }
}
