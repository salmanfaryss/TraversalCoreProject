using DataAcces.Abstract;
using DataAcces.Concrete;
using DataAcces.Repositories.Concrete;
using Entities.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcces.EntityFramework
{
    public class EfGuideDal : GenericRepository<Guide>, IGuideDal
    {
        TraversalDbContext c = new TraversalDbContext();
        public int GuideTotalCount()
        {
           return c.Guides.Count();
        }
    }
}
