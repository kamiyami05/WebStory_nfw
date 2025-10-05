using System.Linq;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            using (var db = new web_storyEntities())
            {
                // Lấy danh sách thể loại từ database
                ViewBag.Categories = db.tbl_category
                    .Select(c => new CategoryMgr
                    {
                        id = c.C_id,
                        name = c.C_name ?? "Không có tên"
                    })
                    .ToList();
            }

            base.OnActionExecuting(filterContext);
        }
    }
}