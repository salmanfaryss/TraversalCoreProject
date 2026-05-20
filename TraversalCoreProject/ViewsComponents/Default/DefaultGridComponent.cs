using Bussiness.Abstract;
using Bussiness.Concrete;
using DataAcces.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.Default
{
    public class DefaultGridComponent:ViewComponent
    {

        DestinationManager dm = new DestinationManager(new EfDestinationDal());

        public IViewComponentResult Invoke()
        {
            var values = dm.TGetList();
            return View(values);
        }
    }
}
