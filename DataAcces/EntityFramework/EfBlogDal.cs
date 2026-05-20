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
    public class EfBlogDal : GenericRepository<Blog>, IBlogDal
    {
        //public EfBlogDal(TraversalDbContext context) : base(context)
        //{
        //}
    }
}
