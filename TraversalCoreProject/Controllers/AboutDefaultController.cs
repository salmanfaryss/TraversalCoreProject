using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Controllers
{
    public class AboutDefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
