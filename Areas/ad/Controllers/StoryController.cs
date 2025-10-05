using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;
using System.IO;
using System.Collections.Generic;

namespace web_classicô.Areas.ad.Controllers
{
    // Xóa [Authorize] để bỏ yêu cầu đăng nhập
    public class StoryController : Controller
    {
        private readonly StoryMgrRepository _storyRepository = new StoryMgrRepository();
        private const string DefaultImagePath = "~/content/img/noimage.png";
        private const string UploadFolder = "~/content/img/";
        private const int MaxNumberValue = 999999;

        // Các phương thức hiện tại (Index, Save, Delete, HandleImageUpload, v.v.) giữ nguyên

        [HttpPost]
        [ValidateInput(false)] // Cho phép HTML trong nội dung chương
        public JsonResult SaveChapter(Chapter chapter, List<HttpPostedFileBase> images)
        {
            try
            {
                // Debug chi tiết dữ liệu nhận được
                System.Diagnostics.Debug.WriteLine("--- SaveChapter Debug Start ---");
                System.Diagnostics.Debug.WriteLine($"Received chapter: _id={chapter?._id}, _story_id={chapter?._story_id}, _title={chapter?._title}, _content={chapter?._content}, _day_create={chapter?._day_create}");
                System.Diagnostics.Debug.WriteLine($"Received images count: {images?.Count ?? 0}");
                if (chapter != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Chapter Model State: IsValid={ModelState.IsValid}");
                    foreach (var key in ModelState.Keys)
                    {
                        System.Diagnostics.Debug.WriteLine($"ModelState[{key}]: {ModelState[key].Value?.AttemptedValue}");
                    }
                }

                // Kiểm tra dữ liệu đầu vào
                if (chapter == null || chapter._story_id <= 0 || string.IsNullOrWhiteSpace(chapter._title))
                {
                    System.Diagnostics.Debug.WriteLine("Validation failed: chapter null or invalid _story_id or empty _title");
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại (Story ID, Tiêu đề)." });
                }

                using (var db = new web_storyEntities())
                {
                    var story = db.tbl_story.FirstOrDefault(s => s.C_id == chapter._story_id);
                    if (story == null)
                    {
                        System.Diagnostics.Debug.WriteLine($"Story not found with id: {chapter._story_id}");
                        return Json(new { success = false, message = "Truyện không tồn tại." });
                    }

                    tbl_chapter entity;
                    if (chapter._id > 0) // Edit
                    {
                        entity = db.tbl_chapter.FirstOrDefault(c => c.C_id == chapter._id);
                        if (entity == null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Chapter not found with id: {chapter._id}");
                            return Json(new { success = false, message = "Chương không tồn tại để chỉnh sửa." });
                        }

                        System.Diagnostics.Debug.WriteLine($"Editing chapter: Old Title={entity.C_title}, New Title={chapter._title}");
                        entity.C_title = chapter._title;
                        entity.C_content = string.IsNullOrWhiteSpace(chapter._content) ? entity.C_content : chapter._content;
                        entity.C_day_create = DateTime.Now; // Sử dụng thời gian hiện tại khi sửa

                        // Xử lý ảnh cũ nếu là truyện tranh và có ảnh mới
                        if (story.C_story_type_id == 2 && images != null && images.Any(i => i != null && i.ContentLength > 0))
                        {
                            var oldImages = db.tbl_chapter_image.Where(ci => ci.C_chapter_id == chapter._id).ToList();
                            System.Diagnostics.Debug.WriteLine($"Old images count: {oldImages.Count}");
                            foreach (var oldImage in oldImages)
                            {
                                if (!string.IsNullOrEmpty(oldImage.C_image) && oldImage.C_image != DefaultImagePath)
                                {
                                    string oldImagePath = Server.MapPath(oldImage.C_image);
                                    System.Diagnostics.Debug.WriteLine($"Deleting old image: {oldImagePath}");
                                    if (System.IO.File.Exists(oldImagePath))
                                    {
                                        System.IO.File.Delete(oldImagePath);
                                    }
                                }
                                db.tbl_chapter_image.Remove(oldImage);
                            }
                        }
                    }
                    else // Create
                    {
                        entity = new tbl_chapter
                        {
                            C_title = chapter._title,
                            C_content = chapter._content,
                            C_day_create = DateTime.Now, // Sử dụng thời gian hiện tại khi thêm
                            C_story_id = (int)chapter._story_id
                        };
                        db.tbl_chapter.Add(entity);
                        db.SaveChanges(); // Lưu để lấy C_id
                        chapter._id = entity.C_id;
                        System.Diagnostics.Debug.WriteLine($"New chapter created with id: {entity.C_id}");
                    }

                    // Xử lý upload nhiều ảnh cho truyện tranh
                    if (story.C_story_type_id == 2 && images != null && images.Any(i => i != null && i.ContentLength > 0))
                    {
                        System.Diagnostics.Debug.WriteLine($"Uploading {images.Count} new images");
                        foreach (var image in images.Where(i => i != null && i.ContentLength > 0))
                        {
                            string imagePath = HandleImageUpload(image);
                            if (imagePath != null)
                            {
                                db.tbl_chapter_image.Add(new tbl_chapter_image
                                {
                                    C_chapter_id = entity.C_id,
                                    C_image = imagePath
                                });
                                System.Diagnostics.Debug.WriteLine($"Uploaded image: {imagePath}");
                            }
                        }
                        db.SaveChanges();
                    }

                    // Cập nhật số chương trong tbl_story
                    var chapterCount = db.tbl_chapter.Count(c => c.C_story_id == chapter._story_id);
                    story.C_chapter_number = chapterCount;
                    db.SaveChanges();
                    System.Diagnostics.Debug.WriteLine($"Chapter count updated to: {chapterCount}");

                    return Json(new { success = true, message = "Thao tác thành công!" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.SaveChapter: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }
        [HttpPost]
        public JsonResult DeleteChapter(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Json(new { success = false, message = "ID không hợp lệ." });
                }

                using (var db = new web_storyEntities())
                {
                    var chapter = db.tbl_chapter.FirstOrDefault(c => c.C_id == id);
                    if (chapter == null)
                    {
                        return Json(new { success = false, message = "Chương không tồn tại." });
                    }

                    // Xóa ảnh nếu là truyện tranh
                    var story = db.tbl_story.FirstOrDefault(s => s.C_id == chapter.C_story_id);
                    if (story != null && story.C_story_type_id == 2) // 2 là truyện tranh
                    {
                        var images = db.tbl_chapter_image.Where(ci => ci.C_chapter_id == id).ToList();
                        foreach (var image in images)
                        {
                            if (!string.IsNullOrEmpty(image.C_image) && image.C_image != DefaultImagePath)
                            {
                                string imagePath = Server.MapPath(image.C_image);
                                if (System.IO.File.Exists(imagePath))
                                {
                                    System.IO.File.Delete(imagePath);
                                }
                            }
                            db.tbl_chapter_image.Remove(image);
                        }
                    }

                    db.tbl_chapter.Remove(chapter);
                    db.SaveChanges();

                    // Cập nhật số chương trong tbl_story
                    var updatedStory = db.tbl_story.FirstOrDefault(s => s.C_id == chapter.C_story_id);
                    if (updatedStory != null)
                    {
                        var chapterCount = db.tbl_chapter.Count(c => c.C_story_id == chapter.C_story_id);
                        updatedStory.C_chapter_number = chapterCount;
                        db.SaveChanges();
                    }

                    return Json(new { success = true, message = "Xóa thành công!" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.DeleteChapter: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }
        [HttpGet]
        public JsonResult GetChapterImages(int chapterId)
        {
            try
            {
                using (var db = new web_storyEntities())
                {
                    var images = db.tbl_chapter_image
                        .Where(ci => ci.C_chapter_id == chapterId)
                        .Select(ci => ci.C_image)
                        .ToList();

                    var imageUrls = images.Select(img => Url.Content(img)).ToList();
                    return Json(new { success = true, images = imageUrls }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetChapterImages: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = "Có lỗi xảy ra khi tải ảnh." }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Chapters(int storyId)
        {
            try
            {
                using (var db = new web_storyEntities())
                {
                    var story = db.tbl_story.FirstOrDefault(s => s.C_id == storyId);
                    if (story == null)
                    {
                        return HttpNotFound("Truyện không tồn tại.");
                    }

                    ViewBag.StoryId = storyId;
                    ViewBag.StoryTitle = story.C_title; // Đảm bảo truyền tiêu đề
                    ViewBag.StoryTypeId = story.C_story_type_id;
                    System.Diagnostics.Debug.WriteLine($"Story ID: {storyId}, StoryTitle: {story.C_title}, StoryTypeId: {story.C_story_type_id}");

                    var chapters = (from chapter in db.tbl_chapter
                                    where chapter.C_story_id == storyId
                                    select new Chapter
                                    {
                                        _id = chapter.C_id,
                                        _title = chapter.C_title ?? "Chưa có tiêu đề",
                                        _content = chapter.C_content ?? string.Empty,
                                        _day_create = chapter.C_day_create
                                    }).ToList();

                    return View(chapters);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.Chapters: {ex.Message}\n{ex.StackTrace}");
                return View("Error", new HandleErrorInfo(ex, "Story", "Chapters"));
            }
        }
        public ActionResult Index()
        {
            try
            {
                var stories = _storyRepository.getAll();

                // Sử dụng một đối tượng web_storyEntities duy nhất
                using (var db = new web_storyEntities())
                {
                    // Lấy danh sách tác giả
                    ViewBag.Authors = db.tbl_author
                        .Select(a => new AuthorMgr
                        {
                            id = a.C_id,
                            name = a.C_name ?? "Không có tên"
                        })
                        .ToList();

                    // Lấy danh sách trạng thái
                    ViewBag.Statuses = db.tbl_status
                        .Select(s => new Status
                        {
                            id = s.C_id,
                            title = s.C_title ?? "Không có tên"
                        })
                        .ToList();

                    // Lấy danh sách thể loại
                    ViewBag.Categories = db.tbl_category
                        .Select(c => new CategoryMgr
                        {
                            id = c.C_id,
                            name = c.C_name ?? "Không có tên"
                        })
                        .ToList();

                    // Lấy danh sách loại truyện
                    ViewBag.StoryTypes = db.tbl_story_type
                        .Select(st => new StoryType
                        {
                            id = st.C_id,
                            title = st.C_title ?? "Không có tên"
                        })
                        .ToList();
                }

                return View(stories);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.Index: {ex.Message}\n{ex.StackTrace}");
                return View("Error", new HandleErrorInfo(ex, "Story", "Index"));
            }
        }

        [HttpPost]
        [ValidateInput(false)] // Cho phép HTML trong story._introduction
        public JsonResult Save(Story story, HttpPostedFileBase image)
        {
            try
            {
                if (story == null || story._id < 0)
                {
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
                }

                string action = Request.Form["action"];
                if (string.IsNullOrEmpty(action) || (action != "Create" && action != "Edit"))
                {
                    return Json(new { success = false, message = "Hành động không hợp lệ." });
                }

                Story existingStory = null;

                // Kiểm tra và lấy truyện hiện tại nếu là Edit
                if (action == "Edit" || story._id > 0)
                {
                    existingStory = _storyRepository.getAll().FirstOrDefault(s => s._id == story._id);
                    if (existingStory == null)
                    {
                        return Json(new { success = false, message = "Truyện không tồn tại." });
                    }
                }

                // Kiểm tra các trường bắt buộc và giới hạn số
                if (action == "Create")
                {
                    if (string.IsNullOrWhiteSpace(story._title) || story._chapter_number < 0 ||
                        story._author_id <= 0 || story._status_id <= 0 || story._category_id <= 0 || story._story_type_id <= 0)
                    {
                        return Json(new { success = false, message = "Vui lòng điền đầy đủ thông tin bắt buộc (tiêu đề, số chương, tác giả, trạng thái, thể loại, loại truyện)." });
                    }
                }

                // Kiểm tra giới hạn số
                if (story._chapter_number > MaxNumberValue || story._like_number > MaxNumberValue ||
                    story._follow_number > MaxNumberValue || story._view_number > MaxNumberValue)
                {
                    return Json(new { success = false, message = "Các giá trị số không được vượt quá " + MaxNumberValue + "." });
                }

                // Xử lý ảnh
                string imagePath = HandleImageUpload(image);
                if (action == "Create")
                {
                    story._image = imagePath ?? DefaultImagePath; // Gán ảnh mặc định nếu không có ảnh upload
                }
                else if (existingStory != null)
                {
                    // Chỉ cập nhật các trường được gửi
                    if (!string.IsNullOrWhiteSpace(story._title))
                    {
                        existingStory._title = story._title;
                    }
                    if (story._chapter_number >= 0)
                    {
                        existingStory._chapter_number = story._chapter_number;
                    }
                    if (story._introduction != null) // Có thể là chuỗi rỗng
                    {
                        existingStory._introduction = story._introduction;
                    }
                    if (story._like_number >= 0)
                    {
                        existingStory._like_number = story._like_number;
                    }
                    if (story._follow_number >= 0)
                    {
                        existingStory._follow_number = story._follow_number;
                    }
                    if (story._view_number >= 0)
                    {
                        existingStory._view_number = story._view_number;
                    }
                    if (story._author_id > 0)
                    {
                        existingStory._author_id = story._author_id;
                    }
                    if (story._status_id > 0)
                    {
                        existingStory._status_id = story._status_id;
                    }
                    if (story._category_id > 0)
                    {
                        existingStory._category_id = story._category_id;
                    }
                    if (story._story_type_id > 0)
                    {
                        existingStory._story_type_id = story._story_type_id;
                    }

                    // Cập nhật ảnh nếu có
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        // Xóa ảnh cũ nếu không phải ảnh mặc định
                        if (!string.IsNullOrEmpty(existingStory._image) && existingStory._image != DefaultImagePath)
                        {
                            string oldImagePath = Server.MapPath(existingStory._image);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }
                        existingStory._image = imagePath;
                    }

                    story = existingStory; // Sử dụng truyện đã cập nhật
                }

                bool success;
                if (action == "Create")
                {
                    success = _storyRepository.add(story);
                }
                else
                {
                    success = _storyRepository.update(story);
                }

                return Json(new { success = success, message = success ? "Thao tác thành công!" : "Thao tác thất bại." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.Save: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Json(new { success = false, message = "ID không hợp lệ." });
                }

                var story = _storyRepository.getAll().FirstOrDefault(s => s._id == id);
                if (story == null)
                {
                    return Json(new { success = false, message = "Truyện không tồn tại." });
                }

                // Xóa ảnh nếu không phải ảnh mặc định
                if (!string.IsNullOrEmpty(story._image) && story._image != DefaultImagePath)
                {
                    string imagePath = Server.MapPath(story._image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                bool success = _storyRepository.delete(id);
                return Json(new { success = success, message = success ? "Xóa thành công!" : "Xóa thất bại." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryController.Delete: {ex.Message}\n{ex.StackTrace}");
                return Json(new { success = false, message = "Có lỗi xảy ra. Vui lòng thử lại sau." });
            }
        }

        private string HandleImageUpload(HttpPostedFileBase image)
        {
            if (image == null || image.ContentLength == 0)
            {
                return null;
            }

            try
            {
                string fileName = Path.GetFileName(image.FileName); // Giữ nguyên tên file gốc
                string fileExtension = Path.GetExtension(fileName).ToLower();
                if (!IsValidImageExtension(fileExtension))
                {
                    System.Diagnostics.Debug.WriteLine("Định dạng ảnh không hợp lệ: " + fileExtension);
                    return null;
                }

                string folderPath = Server.MapPath(UploadFolder);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath); // Tạo thư mục nếu chưa tồn tại
                    System.Diagnostics.Debug.WriteLine("Thư mục đã được tạo: " + folderPath);
                }

                string path = Path.Combine(folderPath, fileName);
                string relativePath = Path.Combine(UploadFolder, fileName).Replace("\\", "/").Replace("~/", "/");

                // Kiểm tra trùng lặp và thêm số đếm nếu cần
                int count = 1;
                string originalFileName = fileName;
                while (System.IO.File.Exists(path))
                {
                    string newFileName = Path.GetFileNameWithoutExtension(originalFileName) + $"_{count}" + fileExtension;
                    path = Path.Combine(folderPath, newFileName);
                    relativePath = Path.Combine(UploadFolder, newFileName).Replace("\\", "/").Replace("~/", "/");
                    count++;
                }

                // Ghi file
                image.SaveAs(path);
                System.Diagnostics.Debug.WriteLine("File đã được lưu tại: " + path);
                return relativePath;
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi quyền truy cập: {ex.Message}\n{ex.StackTrace}");
                return null;
            }
            catch (DirectoryNotFoundException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi thư mục không tìm thấy: {ex.Message}\n{ex.StackTrace}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi upload ảnh: {ex.Message}\n{ex.StackTrace}");
                return null;
            }
        }

        private string GenerateUniqueFileName(string fileName)
        {
            // Phương thức này không còn cần thiết vì giữ tên gốc, có thể bỏ hoặc giữ để dùng sau
            string fileExtension = Path.GetExtension(fileName).ToLower();
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            return $"{fileNameWithoutExt}_{DateTime.Now:yyyyMMddHHmmssfff}{fileExtension}";
        }

        private bool IsValidImageExtension(string extension)
        {
            string[] validExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            return validExtensions.Contains(extension.ToLower());
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _storyRepository.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}