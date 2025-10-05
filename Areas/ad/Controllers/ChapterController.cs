using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;

namespace web_classicô.Areas.ad.Controllers
{
    public class chapterController : Controller
    {
        private readonly ChapterRepository _repository = new ChapterRepository();

        public ActionResult Index(string searchName = "", int page = 1)
        {
            const int pageSize = 10;
            var (chapters, totalCount) = _repository.GetPagedChapters(searchName, page, pageSize);
            ViewBag.SearchName = searchName;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(chapters);
        }

        [HttpPost]
        public ActionResult Create(Chapter chapter)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.add(chapter);
                    return Json(new { success = true, message = "Thêm thành công!" });
                }
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Edit(Chapter chapter)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.update(chapter);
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