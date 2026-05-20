using Bussiness.Concrete;
using DataAcces.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProject.ViewsComponents.Default
{
    public class DefaultStatsComponent:ViewComponent
    {
        CommentManager cm = new CommentManager(new EfCommentDal());
        GuideManager gm = new GuideManager(new EfGuideDal());
        TestimonialManager tm =new TestimonialManager(new EfTestimonialDal());  
        public IViewComponentResult Invoke()
        {
            ViewBag.ClientSatisfait = cm.CommentCount();
            ViewBag.GuidCount = gm.TGuideTotalCount();
            ViewBag.TestimonialCount = tm.TestimonialCount();
            return View();
        }
    }
}
