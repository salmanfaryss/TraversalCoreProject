using Bussiness.Concrete;
using DataAcces.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.AboutDefault
{
    public class AboutDefaultOurTeams:ViewComponent
    {
        GuideManager gm = new GuideManager(new EfGuideDal());
        public IViewComponentResult Invoke()
        {
            var values = gm.Get4FirstGuideList();
            return View(values);
        }
    }
}
