using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.AboutDefault
{
    public class AboutDefaultHeadComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
