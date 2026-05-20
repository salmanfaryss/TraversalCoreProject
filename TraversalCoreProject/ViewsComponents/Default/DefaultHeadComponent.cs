using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.Default
{
    public class DefaultHeadComponent:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
