using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.AboutDefault
{
    public class AboutDefaultScriptComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
