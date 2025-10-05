using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;

namespace web_classicô.Areas.ad.Controllers
{
    public class StatusController : Controller
    {
        private readonly StatusMgrRepository _repository = new StatusMgrRepository();

        public ActionResult Index()
        {
            var statuses = _repository.getAll();
            return View(statuses);
        }

        [HttpPost]
        public ActionResult Create(Status status)
        {
            try
            {
                if (status != null && !string.IsNullOrEmpty(status.title))
                {
                    _repository.add(status);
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
            var status = _repository.getAll().FirstOrDefault(c => c.id == id);
            if (status == null)
            {
                return HttpNotFound();
            }
            return View(status);
        }

        [HttpPost]
        public ActionResult Edit(Status status)
        {
            try
            {
                if (status != null && status.id > 0 && !string.IsNullOrEmpty(status.title))
                {
                    _repository.update(status);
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _repository.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}