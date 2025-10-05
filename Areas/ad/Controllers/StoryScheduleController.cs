using System;
using System.Linq;
using System.Web.Mvc;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;

namespace web_classicô.Areas.ad.Controllers
{
    public class StoryScheduleController : Controller
    {
        private readonly StoryScheduleMgrRepository _repository = new StoryScheduleMgrRepository();
        private readonly StoryMgrRepository _storyRepository = new StoryMgrRepository();

        public ActionResult Index()
        {
            try
            {
                var storySchedules = _repository.getAll();
                var stories = _storyRepository.getAll();
                ViewBag.Stories = stories;
                return View(storySchedules);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "StorySchedule", "Index"));
            }
        }

        [HttpPost]
        public ActionResult Create(StorySchedule storySchedule)
        {
            try
            {
                if (storySchedule == null || string.IsNullOrWhiteSpace(storySchedule.day) || storySchedule.time < 0 || storySchedule.story_id <= 0)
                {
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ. Vui lòng kiểm tra ngày, giờ và truyện." });
                }

                _repository.add(storySchedule);
                return Json(new { success = true, message = "Thêm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi thêm: {ex.Message}" });
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var storySchedule = _repository.getAll().FirstOrDefault(c => c.id == id);
                if (storySchedule == null)
                {
                    return HttpNotFound();
                }

                var stories = _storyRepository.getAll();
                ViewBag.Stories = stories; // Truyền danh sách truyện vào view
                return View(storySchedule);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "StorySchedule", "Edit"));
            }
        }

        [HttpPost]
        public ActionResult Edit(StorySchedule storySchedule)
        {
            try
            {
                if (storySchedule == null || storySchedule.id <= 0 || string.IsNullOrWhiteSpace(storySchedule.day) || storySchedule.time < 0 || storySchedule.story_id <= 0)
                {
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ. Vui lòng kiểm tra ngày, giờ và truyện." });
                }

                _repository.update(storySchedule);
                return Json(new { success = true, message = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi cập nhật: {ex.Message}" });
            }
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var storySchedule = _repository.getAll().FirstOrDefault(c => c.id == id);
                if (storySchedule == null)
                {
                    return Json(new { success = false, message = "Lịch trình không tồn tại." });
                }

                _repository.delete(id);
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi xóa: {ex.Message}" });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _repository.Dispose();
                _storyRepository.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}