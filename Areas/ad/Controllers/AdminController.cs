using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Filters;

namespace web_classicô.Areas.ad.Controllers
{
    public class AdminController : Controller
    {
        [AdminAuthorize]
        public ActionResult Index()
        {
            return View();
        }
    }
}