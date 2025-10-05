using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews; // Đảm bảo đã import

namespace web_classicô.Controllers
{
    public class DetailStoryController : Controller
    {
        private readonly web_storyEntities _db = new web_storyEntities();

        // ... (Các Action Index và AddComment như bạn đã có) ...

        public ActionResult Index(int id)
        {
            try
            {
                var story = _db.tbl_story
                               .Include("tbl_author")
                               .Include("tbl_status")
                               .Include("tbl_category")
                               .Include("tbl_story_type")
                               .FirstOrDefault(s => s.C_id == id);

                if (story == null)
                {
                    return HttpNotFound("Truyện không tồn tại.");
                }

                story.C_view_number = (story.C_view_number ?? 0) + 1;
                _db.SaveChanges();

                var currentUser = Session["CurrentUser"] as UserMgr;

                string imageUrl = story.C_image;
                if (!string.IsNullOrEmpty(imageUrl) && !imageUrl.StartsWith("http://") && !imageUrl.StartsWith("https://") && !imageUrl.StartsWith("/"))
                {
                    imageUrl = Url.Content("~/content/img/" + imageUrl);
                }
                else if (string.IsNullOrEmpty(imageUrl) || imageUrl == "noimage.png")
                {
                    imageUrl = Url.Content("~/content/img/noimage.png");
                }

                var model = new Story
                {
                    _id = story.C_id,
                    _title = story.C_title,
                    _chapter_number = story.C_chapter_number,
                    _introduction = story.C_introduction,
                    _image = imageUrl,
                    _like_number = story.C_like_number,
                    _follow_number = story.C_follow_number,
                    _view_number = story.C_view_number,
                    _author_id = story.C_author_id,
                    _author_name = story.tbl_author?.C_name ?? "Không có tác giả",
                    _status_id = story.C_status_id,
                    _status_name = story.tbl_status?.C_title ?? "Đang cập nhật",
                    _category_id = story.C_category_id,
                    _category_name = story.tbl_category?.C_name ?? "Chưa có thể loại",
                    _story_type_id = story.C_story_type_id,
                    _story_type_name = story.tbl_story_type?.C_title ?? "Truyện Chữ",
                    _created_at = story.C_created_at,
                    LikeCount = story.tbl_story_like.Count(l => l.C_like == 1),
                    CommentCount = story.tbl_story_comment.Count(),
                    DaysSinceLastChapter = CalculateDaysSince(story.C_created_at)
                };

                // Lấy 10 chương gần đây nhất với chapterId
                model.RecentChapters = _db.tbl_chapter
                    .Where(c => c.C_story_id == model._id)
                    .OrderByDescending(c => c.C_day_create)
                    .Take(10)
                    .ToList()
                    .Select(c => new RecentChapter
                    {
                        Title = c.C_title,
                        ChapterId = c.C_id, // Thêm chapterId vào RecentChapter
                        DaysAgo = CalculateDaysSince(c.C_day_create)
                    })
                    .ToList();

                // Lấy chapter đầu tiên và chapter cuối cùng
                var firstChapter = _db.tbl_chapter
                    .Where(c => c.C_story_id == model._id)
                    .OrderBy(c => c.C_id)
                    .FirstOrDefault();
                var lastChapter = _db.tbl_chapter
                    .Where(c => c.C_story_id == model._id)
                    .OrderByDescending(c => c.C_id)
                    .FirstOrDefault();

                model.FirstChapterId = firstChapter?.C_id;
                model.LastChapterId = lastChapter?.C_id;

                var comments = _db.tbl_story_comment
                    .Where(c => c.C_story_id == model._id)
                    .OrderByDescending(c => c.C_created_at)
                    .ToList()
                    .Select(c => new Comment
                    {
                        Id = (int)c.C_id,
                        Content = c.C_content,
                        UserName = _db.tbl_user.FirstOrDefault(u => u.C_id == c.C_user_id)?.C_name ?? "Ẩn danh",
                        CreatedAt = c.C_created_at ?? DateTime.Now
                    })
                    .ToList();

                model.Comments = comments;

                if (currentUser != null)
                {
                    var storyFollow = _db.tbl_story_follow.FirstOrDefault(r => r.C_user_id == currentUser.id && r.C_story_id == id);
                    if (storyFollow == null)
                    {
                        _db.tbl_story_follow.Add(new tbl_story_follow
                        {
                            C_user_id = currentUser.id,
                            C_story_id = id,
                            day_create = DateTime.Now,
                            C_folow = 1
                        });
                    }
                    else
                    {
                        storyFollow.day_create = DateTime.Now;
                    }
                    _db.SaveChanges();
                }

                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DetailStoryController.Index: {ex.Message}\n{ex.StackTrace}");
                return View("Error", new HandleErrorInfo(ex, "DetailStory", "Index"));
            }
        }
        // ... (Giữ nguyên các phần khác của DetailStoryController) ...

        public ActionResult Chapter(int storyId, int chapterId)
        {
            try
            {
                var story = _db.tbl_story
                               .Include("tbl_story_type")
                               .FirstOrDefault(s => s.C_id == storyId);
                if (story == null)
                {
                    return HttpNotFound("Truyện không tồn tại.");
                }

                var chapter = _db.tbl_chapter.FirstOrDefault(c => c.C_id == chapterId && c.C_story_id == storyId);
                if (chapter == null)
                {
                    return HttpNotFound("Chương không tồn tại hoặc không thuộc truyện này.");
                }

                // Lấy danh sách ảnh nếu là truyện tranh (C_story_type_id = 2)
                List<string> chapterImages = new List<string>();
                if (story.C_story_type_id == 2)
                {
                    chapterImages = _db.tbl_chapter_image
                                      .Where(ci => ci.C_chapter_id == chapterId)
                                      .OrderBy(ci => ci.C_index) // Sắp xếp theo thứ tự nếu có
                                      .Select(ci => ci.C_image)
                                      .ToList();

                    // Chuẩn hóa đường dẫn ảnh
                    for (int i = 0; i < chapterImages.Count; i++)
                    {
                        if (!string.IsNullOrEmpty(chapterImages[i]) && !chapterImages[i].StartsWith("http://") && !chapterImages[i].StartsWith("https://") && !chapterImages[i].StartsWith("/"))
                        {
                            chapterImages[i] = Url.Content("~/content/img/" + chapterImages[i]);
                        }
                    }
                }

                // Lấy chương trước và chương sau để điều hướng
                var allChaptersInStory = _db.tbl_chapter
                                            .Where(c => c.C_story_id == storyId)
                                            .OrderBy(c => c.C_id)
                                            .ToList();

                int currentChapterIndex = allChaptersInStory.FindIndex(c => c.C_id == chapterId);
                var previousChapter = currentChapterIndex > 0 ? allChaptersInStory[currentChapterIndex - 1] : null;
                var nextChapter = currentChapterIndex < allChaptersInStory.Count - 1 ? allChaptersInStory[currentChapterIndex + 1] : null;

                // Lấy bình luận cho chương
                var comments = _db.tbl_chapter_comment
                                  .Where(cm => cm.C_chapter_id == chapterId)
                                  .OrderByDescending(cm => cm.C_created_at)
                                  .ToList()
                                  .Select(cm => new Comment
                                  {
                                      Id = (int)cm.C_id,
                                      Content = cm.C_content,
                                      UserName = _db.tbl_user.FirstOrDefault(u => u.C_id == cm.C_user_id)?.C_name ?? "Ẩn danh",
                                      CreatedAt = cm.C_created_at ?? DateTime.Now
                                  }).ToList();

                var currentUser = Session["CurrentUser"] as UserMgr;

                var viewModel = new ReadChapterViewModel
                {
                    ChapterId = chapter.C_id,
                    ChapterTitle = chapter.C_title,
                    ChapterContent = chapter.C_content,
                    ChapterCreateDate = chapter.C_day_create,
                    StoryId = story.C_id,
                    StoryTitle = story.C_title,
                    StoryTypeId = story.C_story_type_id ?? 1,
                    StoryTypeTitle = story.tbl_story_type?.C_title ?? "Truyện Chữ",
                    ChapterImages = chapterImages,
                    PreviousChapterId = previousChapter?.C_id,
                    PreviousChapterTitle = previousChapter?.C_title,
                    NextChapterId = nextChapter?.C_id,
                    NextChapterTitle = nextChapter?.C_title,
                    AllChapters = allChaptersInStory.Select(c => new SelectListItem
                    {
                        Value = c.C_id.ToString(),
                        Text = c.C_title,
                        Selected = c.C_id == chapterId
                    }).ToList(),
                    CurrentChapterNumber = currentChapterIndex + 1,
                    Comments = comments,
                    IsLoggedIn = currentUser != null
                };

                // Cập nhật lịch sử đọc
                if (currentUser != null)
                {
                    var history = _db.tbl_history.FirstOrDefault(h => h.C_user_id == currentUser.id && h.C_story_id == storyId);
                    if (history == null)
                    {
                        _db.tbl_history.Add(new tbl_history
                        {
                            C_user_id = currentUser.id,
                            C_story_id = storyId,
                            C_chapter_id = chapterId,
                            C_read_time = DateTime.Now,
                            C_position = 0
                        });
                    }
                    else
                    {
                        history.C_chapter_id = chapterId;
                        history.C_read_time = DateTime.Now;
                    }
                    _db.SaveChanges();
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DetailStoryController.Chapter: {ex.Message}\n{ex.StackTrace}");
                return View("Error", new HandleErrorInfo(ex, "DetailStory", "Chapter"));
            }
        }
        [HttpPost]
        public ActionResult AddComment(int storyId, string content)
        {
            try
            {
                var currentUser = Session["CurrentUser"] as UserMgr;
                if (currentUser == null || string.IsNullOrWhiteSpace(content))
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập và nhập nội dung bình luận." });
                }

                var comment = new tbl_story_comment
                {
                    C_story_id = storyId,
                    C_user_id = currentUser.id,
                    C_content = content,
                    C_active = 1, // Kích hoạt mặc định
                    C_created_at = DateTime.Now
                };
                _db.tbl_story_comment.Add(comment);
                _db.SaveChanges();

                var newComment = new Comment
                {
                    Id = (int)comment.C_id,
                    Content = comment.C_content,
                    UserName = _db.tbl_user.FirstOrDefault(u => u.C_id == currentUser.id)?.C_name ?? "Ẩn danh",
                    CreatedAt = comment.C_created_at ?? DateTime.Now
                };

                return Json(new { success = true, message = "Bình luận đã được gửi.", comment = newComment });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DetailStoryController.AddComment: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = $"Lỗi khi gửi bình luận: {ex.Message}" });
            }
        }

        // Action để xử lý bình luận chương (tương tự AddComment cho Story, nhưng giờ cho Chapter)
        [HttpPost]
        public ActionResult AddChapterComment(int chapterId, string content)
        {
            try
            {
                var currentUser = Session["CurrentUser"] as UserMgr;
                if (currentUser == null || string.IsNullOrWhiteSpace(content))
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập và nhập nội dung bình luận." });
                }

                var comment = new tbl_chapter_comment
                {
                    C_chapter_id = chapterId,
                    C_user_id = currentUser.id,
                    C_content = content,
                    C_active = 1, // Kích hoạt mặc định
                    C_created_at = DateTime.Now // Dựa trên CSDL bạn đã thêm
                };
                _db.tbl_chapter_comment.Add(comment);
                _db.SaveChanges();

                // Trả về thông tin bình luận mới để cập nhật ngay trên giao diện
                var newComment = new Comment
                {
                    Id = (int)comment.C_id,
                    Content = comment.C_content,
                    UserName = _db.tbl_user.FirstOrDefault(u => u.C_id == currentUser.id)?.C_name ?? "Ẩn danh",
                    CreatedAt = comment.C_created_at ?? DateTime.Now
                };

                return Json(new { success = true, message = "Bình luận đã được gửi.", comment = newComment });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in DetailStoryController.AddChapterComment: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = $"Lỗi khi gửi bình luận: {ex.Message}" });
            }
        }

        private int CalculateDaysSince(DateTime? date)
        {
            return date.HasValue ? (int)(DateTime.Now - date.Value).TotalDays : 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}