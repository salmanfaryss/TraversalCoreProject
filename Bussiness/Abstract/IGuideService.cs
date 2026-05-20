using Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Abstract
{
   public interface IGuideService:IGenericService<Guide>
    {
        int TGuideTotalCount();
        List<Guide> Get4FirstGuideList();
    }
}
