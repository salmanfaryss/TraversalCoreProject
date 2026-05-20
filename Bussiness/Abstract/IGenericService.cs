using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Abstract
{
    public interface IGenericService<T>
    {
        List<T> TGetList();
        void TInsert(T p);
        void TUpdate(T p);
        void TDelete(T p);
        T TGetById(int id);

        //List<T> List(Expression<Func<T, bool>> filter);
    }
}
