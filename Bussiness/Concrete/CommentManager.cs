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
    public class CommentManager : ICommentService
    {
        ICommentDal _commentDal;
        TraversalDbContext c = new TraversalDbContext();

        public CommentManager(ICommentDal commentDal)
        {
            _commentDal = commentDal;
        }

        public int CommentCount()
        {
          return c.Comments.Count();
        }

        public void TDelete(Comment p)
        {
           _commentDal.Delete(p);
        }

        public Comment TGetById(int id)
        {
           return _commentDal.GetById(id);
        }

        public List<Comment> TGetList()
        {
          return _commentDal.GetList();
        }

        public void TInsert(Comment p)
        {
          _commentDal.Insert(p);
        }

        public void TUpdate(Comment p)
        {
           _commentDal.Update(p);
        }
    }
}
