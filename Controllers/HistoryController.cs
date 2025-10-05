using System.Linq;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Controllers
{
    public class HistoryController : Controller
    {
        public ActionResult Index()
        {
            var user = Session["CurrentUser"] as UserMgr;
            if (user == null)
            {
                return RedirectToAction("Login", "Login");
            }

            using (var db = new web_storyEntities())
            {
                var history = db.tbl_history
                    .Where(h => h.C_user_id == user.id)
                    .OrderByDescending(h => h.C_read_time)
                    .Select(h => new History
                    {
                        StoryId = h.C_story_id,
                        StoryName = h.tbl_story.C_title, // Fixed: Changed 'StoryName' to 'C_title'  
                        ChapterName = h.tbl_chapter.C_title, // Fixed: Changed 'ChapterName' to 'C_title'  
                        LastRead = (System.DateTime)h.C_read_time
                    }).ToList();

                return View(history);
            }
        }
    }
}
