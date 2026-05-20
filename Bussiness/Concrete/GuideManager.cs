using Bussiness.Abstract;
using DataAcces.Abstract;
using DataAcces.Concrete;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Concrete
{
    public class GuideManager : IGuideService
    {
        IGuideDal _guidDal;

        public GuideManager(IGuideDal guidDal)
        {
            _guidDal = guidDal;
        }

        public List<Guide> Get4FirstGuideList()
        {
            TraversalDbContext c = new TraversalDbContext();
            return c.Guides.OrderBy(x => x.GuideID).Take(4).ToList();
        }

        public void TDelete(Guide p)
        {
           _guidDal.Delete(p);
        }

        public Guide TGetById(int id)
        {
            return _guidDal.GetById(id);
        }

        public List<Guide> TGetList()
        {
            return _guidDal.GetList();
        }

        public int TGuideTotalCount()
        {
          return _guidDal.GuideTotalCount();
        }

        public void TInsert(Guide p)
        {
           _guidDal.Insert(p);
        }

        public void TUpdate(Guide p)
        {
          _guidDal.Update(p);
        }
    }
}
