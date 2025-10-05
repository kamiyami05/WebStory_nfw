using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace Web_Story.Controllers
{
    public class HomeController : Controller
    {
        private readonly web_storyEntities _db = new web_storyEntities();

        public ActionResult Index(int page = 1)
        {
            int recommendedCount = 10;
            int readHistoryCount = 5;
            int topMembersCount = 5;

            int newUpdatesPageSize = 20;
            var newUpdatesCurrentPage = page;

            var currentUser = Session["CurrentUser"] as UserMgr;

            // Recommended stories
            var recommendedStoriesQuery = (from s in _db.tbl_story
                                           join a in _db.tbl_author on s.C_author_id equals a.C_id into authors
                                           from a in authors.DefaultIfEmpty()
                                           let latestChapterDate = _db.tbl_chapter
                                                                      .Where(c => c.C_story_id == s.C_id && c.C_day_create.HasValue)
                                                                      .Max(c => c.C_day_create)
                                           select new
                                           {
                                               StoryEntity = s,
                                               AuthorName = a != null ? a.C_name : "Không có tác giả",
                                               CalculatedLikeCount = s.C_like_number,
                                               CalculatedFollowCount = s.C_follow_number,
                                               CalculatedViewCount = s.C_view_number,
                                               LatestChapterDate = latestChapterDate
                                           })
                                         .OrderByDescending(x => (x.CalculatedLikeCount ?? 0) + (x.CalculatedFollowCount ?? 0) + (x.CalculatedViewCount ?? 0m))
                                         .Take(recommendedCount);

            var recommendedStories = recommendedStoriesQuery.AsEnumerable()
                .Select(x => new Story
                {
                    _id = x.StoryEntity.C_id,
                    _title = x.StoryEntity.C_title,
                    _chapter_number = x.StoryEntity.C_chapter_number,
                    _introduction = x.StoryEntity.C_introduction,
                    _image = NormalizeImagePath(x.StoryEntity.C_image),
                    _like_number = x.StoryEntity.C_like_number,
                    _follow_number = x.StoryEntity.C_follow_number,
                    _view_number = x.StoryEntity.C_view_number,
                    _author_id = x.StoryEntity.C_author_id,
                    _author_name = x.AuthorName,
                    _status_id = x.StoryEntity.C_status_id,
                    _status_name = "Đang cập nhật",
                    _category_id = x.StoryEntity.C_category_id,
                    _category_name = "Hành Động",
                    _story_type_id = x.StoryEntity.C_story_type_id,
                    _story_type_name = "Truyện Tranh",
                    _created_at = x.StoryEntity.C_created_at,
                    LikeCount = x.StoryEntity.C_like_number,
                    CommentCount = (int?)_db.tbl_story_comment.Count(cm => cm.C_story_id == x.StoryEntity.C_id),
                    DaysSinceLastChapter = CalculateDaysSince(x.LatestChapterDate ?? x.StoryEntity.C_created_at)
                })
                .ToList();

            // New Updates
            var newUpdatesQuery = (from s in _db.tbl_story
                                   let latestChapterDate = _db.tbl_chapter
                                                              .Where(c => c.C_story_id == s.C_id && c.C_day_create.HasValue)
                                                              .Max(c => c.C_day_create)
                                   select new
                                   {
                                       StoryEntity = s,
                                       LatestChapterDate = latestChapterDate,
                                       LikeCountDb = _db.tbl_story_like.Count(l => l.C_story_id == s.C_id),
                                       CommentCountDb = _db.tbl_story_comment.Count(cm => cm.C_story_id == s.C_id)
                                   })
                                 .OrderByDescending(x => x.LatestChapterDate ?? x.StoryEntity.C_created_at);

            var totalNewUpdates = newUpdatesQuery.Count();

            var newUpdates = newUpdatesQuery
                            .Skip((page - 1) * newUpdatesPageSize)
                            .Take(newUpdatesPageSize)
                            .AsEnumerable()
                            .Select(x => new Story
                            {
                                _id = x.StoryEntity.C_id,
                                _title = x.StoryEntity.C_title,
                                _image = NormalizeImagePath(x.StoryEntity.C_image),
                                _created_at = x.StoryEntity.C_created_at,
                                _view_number = x.StoryEntity.C_view_number,
                                LikeCount = x.LikeCountDb,
                                CommentCount = x.CommentCountDb,
                                DaysSinceLastChapter = CalculateDaysSince(x.LatestChapterDate ?? x.StoryEntity.C_created_at)
                            })
                            .ToList();

            foreach (var story in newUpdates)
            {
                story.RecentChapters = _db.tbl_chapter
                    .Where(c => c.C_story_id == story._id && !string.IsNullOrEmpty(c.C_title))
                    .OrderByDescending(c => c.C_day_create ?? DateTime.MinValue)
                    .Take(3)
                    .ToList()
                    .Select(c => new RecentChapter
                    {
                        Title = c.C_title,
                        DaysAgo = CalculateDaysSince(c.C_day_create)
                    })
                    .ToList();
            }

            ViewBag.NewUpdates = newUpdates;
            ViewBag.NewUpdatesTotalCount = totalNewUpdates;
            ViewBag.NewUpdatesPage = page;
            ViewBag.NewUpdatesPageSize = newUpdatesPageSize;

            // Read history
            List<Story> readHistory = new List<Story>();
            if (currentUser != null)
            {
                var rawHistory = (from sf in _db.tbl_story_follow
                                  join s in _db.tbl_story on sf.C_story_id equals s.C_id
                                  where sf.C_user_id == currentUser.id
                                  orderby sf.day_create descending
                                  select new
                                  {
                                      Story = s,
                                      sf.day_create
                                  }).Take(readHistoryCount).ToList();

                readHistory = rawHistory.Select(item =>
                {
                    var lastChapterTitle = _db.tbl_chapter
                        .Where(c => c.C_story_id == item.Story.C_id)
                        .OrderByDescending(c => c.C_id)
                        .Select(c => c.C_title)
                        .FirstOrDefault();

                    return new Story
                    {
                        _id = item.Story.C_id,
                        _title = item.Story.C_title,
                        _image = NormalizeImagePath(item.Story.C_image),
                        _chapter_number = item.Story.C_chapter_number,
                        ChapterTitle = lastChapterTitle,
                        LastRead = item.day_create ?? DateTime.Now
                    };
                }).ToList();
            }

            ViewBag.ReadHistory = readHistory;

            // Top Members
            var topMembersQuery = (from sf in _db.tbl_story_follow
                                   join u in _db.tbl_user on sf.C_user_id equals u.C_id
                                   where !u.C_role
                                   group sf by sf.C_user_id into g
                                   select new
                                   {
                                       UserId = g.Key,
                                       ReadCount = g.Count()
                                   })
                                 .OrderByDescending(x => x.ReadCount)
                                 .Take(topMembersCount)
                                 .ToList();

            var topMembers = _db.tbl_user
                              .Where(u => !u.C_role)
                              .OrderByDescending(u => u.C_score)
                              .Take(topMembersCount)
                              .AsEnumerable()
                              .Select(u => new UserMgr
                              {
                                  id = u.C_id,
                                  name = u.C_name,
                                  image = NormalizeImagePath(u.C_image),
                                  score = u.C_score,
                                  ReadCount = _db.tbl_story_follow.Count(sf => sf.C_user_id == u.C_id)
                              })
                              .ToList();

            ViewBag.TopMembers = topMembers;

            // Categories
            ViewBag.Categories = _db.tbl_category
                                    .Where(c => c.C_active == 1)
                                    .Select(c => new CategoryMgr { id = c.C_id, name = c.C_name })
                                    .OrderBy(c => c.name)
                                    .ToList();

            return View(recommendedStories);
        }

        /// <summary>
        /// Tìm kiếm truyện và trả về danh sách gợi ý
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm</param>
        /// <returns>JSON chứa danh sách gợi ý</returns>
        [HttpGet]
        public ActionResult Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return Json(new List<Story>(), JsonRequestBehavior.AllowGet);
            }

            var suggestions = _db.tbl_story
                               .Where(s => s.C_title.Contains(q) || s.C_introduction.Contains(q))
                               .Take(5)
                               .AsEnumerable()
                               .Select(s => new Story
                               {
                                   _id = s.C_id,
                                   _title = s.C_title,
                                   _image = NormalizeImagePath(s.C_image),
                                   _author_name = _db.tbl_author.FirstOrDefault(a => a.C_id == s.C_author_id)?.C_name ?? "Không có tác giả",
                                   _category_name = _db.tbl_category.FirstOrDefault(c => c.C_id == s.C_category_id)?.C_name ?? "Chưa có thể loại",
                                   _status_name = s.C_status_id == 1 ? "Đang cập nhật" : "Hoàn thành"
                               })
                               .ToList();

            System.Diagnostics.Debug.WriteLine("Search results count: " + suggestions.Count + ", Sample image: " + suggestions.FirstOrDefault()?._image); // Debug
            return Json(suggestions, JsonRequestBehavior.AllowGet);
        }

        #region Helper Methods

        private string NormalizeImagePath(string path)
        {
            if (string.IsNullOrEmpty(path) || path == "noimage.png")
            {
                return Url.Content("~/content/img/noimage.png");
            }
            if (!path.StartsWith("http://") && !path.StartsWith("https://") && !path.StartsWith("/"))
            {
                string fullPath = Url.Content(path);
                System.Diagnostics.Debug.WriteLine("Normalized path: " + fullPath); // Debug
                return fullPath;
            }
            System.Diagnostics.Debug.WriteLine("Original path: " + path); // Debug
            return path;
        }

        private int CalculateDaysSince(DateTime? date)
        {
            return date.HasValue ? (int)(DateTime.Now - date.Value).TotalDays : 0;
        }

        #endregion

        #region Dispose

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}