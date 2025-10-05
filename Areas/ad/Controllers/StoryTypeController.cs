using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;

namespace web_classicô.Areas.ad.Controllers
{
    public class StoryTypeController : Controller
    {
        private readonly StoryTypeRepository _repository = new StoryTypeRepository();

        public ActionResult Index()
        {
            try
            {
                var storytypes = _repository.getAll();

                // Tính số truyện cho mỗi thể loại
                foreach (var storytype in storytypes)
                {
                    storytype.storyCount = _repository.GetStoryCountByStoryTypeId(storytype.id);
                }

                return View(storytypes);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "StoryType", "Index"));
            }
        }

        [HttpPost]
        public ActionResult Create(StoryType storytype)
        {
            try
            {
                if (storytype != null && !string.IsNullOrEmpty(storytype.title))
                {
                    _repository.add(storytype);
                    return Json(new { success = true, message = "Thêm thành công!" });
                }
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult Edit(int id)
        {
            try
            {
                var storytype = _repository.getAll().FirstOrDefault(c => c.id == id);
                if (storytype == null)
                {
                    return HttpNotFound();
                }
                return View(storytype);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "StoryType", "Edit"));
            }
        }

        [HttpPost]
        public ActionResult Edit(StoryType storytype)
        {
            try
            {
                if (storytype != null && storytype.id > 0 && !string.IsNullOrEmpty(storytype.title))
                {
                    _repository.update(storytype);
                    return Json(new { success = true, message = "Cập nhật thành công!" });
                }
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                // Kiểm tra số lượng truyện liên quan
                int storyCount = _repository.GetStoryCountByStoryTypeId(id);
                if (storyCount > 0)
                {
                    return Json(new { success = false, message = "Không thể xóa thể loại truyện vì có truyện liên quan!" });
                }

                // Nếu không có truyện, tiến hành xóa
                _repository.delete(id);
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}