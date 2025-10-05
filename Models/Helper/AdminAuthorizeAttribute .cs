using System.Web.Mvc;
using web_classicô.Models.ModelViews; // Sử dụng UserMgr từ ModelViews

namespace web_classicô.Filters
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var user = filterContext.HttpContext.Session["CurrentUser"] as UserMgr;

            // Kiểm tra nếu user không tồn tại hoặc user không có quyền admin (role = false)
            if (user == null || !user.role) // Kiểm tra user.role trực tiếp
            {
                filterContext.Result = new RedirectResult("/Login/Login");
            }
            base.OnActionExecuting(filterContext);
        }
    }
}