using DataAcces.Repositories.Abstract;
using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcces.Abstract
{
    public interface IGuideDal:IGenericReposiory<Guide>
    {
        int GuideTotalCount();
    }
}
