using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.AboutDefault
{
    public class AboutDefaultComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
