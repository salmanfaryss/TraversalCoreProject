using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.Controllers
{
    public class DestinationDefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
