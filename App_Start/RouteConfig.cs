using System.Web.Mvc;
using System.Web.Routing;

public class RouteConfig
{
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        // Route đọc chương: storyId và chapterId là BẮT BUỘC
        routes.MapRoute(
            name: "ReadChapter",
            url: "truyen/{storyId}/chuong/{chapterId}",
            defaults: new { controller = "DetailStory", action = "Chapter" }
        );

        // Route chi tiết truyện
        routes.MapRoute(
            name: "StoryDetail",
            url: "truyen/{id}",
            defaults: new { controller = "DetailStory", action = "Index", id = UrlParameter.Optional }
        );

        // Route mặc định (phải đặt cuối cùng)
        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional } // Hoặc controller/action mặc định của bạn
        );
    }
}