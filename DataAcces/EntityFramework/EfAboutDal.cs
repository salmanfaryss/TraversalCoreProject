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
    public class EfAboutDal : GenericRepository<About>, IAboutDal
    {
        //public EfAboutDal(TraversalDbContext context) : base(context)
        //{
        //}
    }
}
