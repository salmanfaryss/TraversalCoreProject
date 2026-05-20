using Bussiness.Abstract;
using DataAcces.Abstract;
using DataAcces.Concrete;
using DataAcces.EntityFramework;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Concrete
{
    public class TestimonialManager : ITestimonialService
    {
        ITestimonialDal _testimonial;

        public TestimonialManager(ITestimonialDal testimonial)
        {
            _testimonial = testimonial;
        }

        public void TDelete(Testimonial p)
        {
            _testimonial.Delete(p);
        }

        public int TestimonialCount()
        {
            TraversalDbContext c = new TraversalDbContext();
            return c.testimonials.Count();
        }

        public Testimonial TGetById(int id)
        {
            return _testimonial.GetById(id);
        }

        public List<Testimonial> TGetList()
        {
          return _testimonial.GetList();
        }

        public void TInsert(Testimonial p)
        {
            _testimonial.Insert(p);
        }

        public void TUpdate(Testimonial p)
        {
            _testimonial.Update(p);
        }
    }
}
