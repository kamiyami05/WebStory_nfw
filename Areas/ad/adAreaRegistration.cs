using System.Web.Mvc;

namespace web_classicô.Areas.ad
{
    public class adAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ad";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ad_default",
                "ad/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}