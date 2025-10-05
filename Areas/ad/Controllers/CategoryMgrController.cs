using System;
using System.Web.Mvc;
using web_classicô.Models.Repository;
using web_classicô.Models.ModelViews;
using System.Linq;

namespace web_classicô.Areas.ad.Controllers
{
    public class CategoryMgrController : Controller
    {
        private readonly CategoryMgrRepository _repository = new CategoryMgrRepository();

        public ActionResult Index(string searchName = "", int page = 1)
        {
            const int pageSize = 10;
            var (categories, totalCount) = _repository.GetPagedCategories(searchName, page, pageSize);

            // Tính số truyện cho mỗi danh mục
            foreach (var category in categories)
            {
                category.storyCount = _repository.GetStoryCountByCategoryId((int)category.id);
            }

            ViewBag.SearchName = searchName;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(categories);
        }

        [HttpPost]
        public ActionResult Create(CategoryMgr category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.add(category);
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
        public ActionResult Edit(CategoryMgr category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _repository.update(category);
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
                int storyCount = _repository.GetStoryCountByCategoryId(id);
                if (storyCount > 0)
                {
                    return Json(new { success = false, message = "Không thể xóa danh mục vì có truyện liên quan!" });
                }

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