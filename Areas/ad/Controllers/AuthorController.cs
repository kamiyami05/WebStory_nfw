using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;
using System.IO;

namespace web_classicô.Areas.ad.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AuthorMgrRepository _authorRepository = new AuthorMgrRepository();
        private const string DefaultImagePath = "~/content/img/noimage.png";
        private const string UploadFolder = "~/content/img/";

        public ActionResult Index()
        {
            try
            {
                var authors = _authorRepository.getAll();
                return View(authors);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "Author", "Index"));
            }
        }

        [HttpPost]
        [ValidateInput(false)] // Cho phép HTML trong author.information
        public JsonResult Create(AuthorMgr author, HttpPostedFileBase image)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Create - author.name: {author?.name}, author.information: {author?.information}, image: {image?.FileName}");
                if (author == null || string.IsNullOrWhiteSpace(author.name))
                {
                    return Json(new { success = false, message = "Tên tác giả không được để trống." });
                }

                string imagePath = HandleImageUpload(image);
                author.image = string.IsNullOrEmpty(imagePath) ? DefaultImagePath : imagePath;

                _authorRepository.add(author); // Corrected: Removed assignment to 'success' since add() returns void.
                return Json(new { success = true, message = "Thêm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateInput(false)] // Cho phép HTML trong author.information
        public JsonResult Edit(AuthorMgr author, HttpPostedFileBase image)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Edit - author.id: {author?.id}, author.name: {author?.name}, author.information: {author?.information}, image: {image?.FileName}");
                if (author == null || author.id <= 0)
                {
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
                }

                var existingAuthor = _authorRepository.getAll().FirstOrDefault(a => a.id == author.id);
                if (existingAuthor == null)
                {
                    return Json(new { success = false, message = "Tác giả không tồn tại." });
                }

                if (!string.IsNullOrWhiteSpace(author.name))
                {
                    existingAuthor.name = author.name;
                }
                if (author.information != null)
                {
                    existingAuthor.information = author.information;
                }

                string imagePath = HandleImageUpload(image);
                if (!string.IsNullOrEmpty(imagePath))
                {
                    if (!string.IsNullOrEmpty(existingAuthor.image) && existingAuthor.image != DefaultImagePath)
                    {
                        string oldImagePath = Server.MapPath(existingAuthor.image);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    existingAuthor.image = imagePath;
                }

                _authorRepository.update(existingAuthor); // Corrected: Removed assignment to 'success' since update() returns void.
                return Json(new { success = true, message = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Delete - id: {id}");
                var author = _authorRepository.getAll().FirstOrDefault(a => a.id == id);
                if (author == null)
                {
                    return Json(new { success = false, message = "Tác giả không tồn tại." });
                }

                if (!string.IsNullOrEmpty(author.image) && author.image != DefaultImagePath)
                {
                    string imagePath = Server.MapPath(author.image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _authorRepository.delete(id); // Corrected: Removed assignment to 'success' since delete() returns void.
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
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
                string fileName = Path.GetFileName(image.FileName);
                string fileExtension = Path.GetExtension(fileName).ToLower();
                if (!IsValidImageExtension(fileExtension))
                {
                    return null;
                }

                string uniqueFileName = GenerateUniqueFileName(fileName);
                string path = Path.Combine(Server.MapPath(UploadFolder), uniqueFileName);
                string relativePath = Path.Combine(UploadFolder, uniqueFileName).Replace("\\", "/").Replace("~/", "/");

                Directory.CreateDirectory(Server.MapPath(UploadFolder));
                image.SaveAs(path);
                return relativePath;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string GenerateUniqueFileName(string fileName)
        {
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
                _authorRepository.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}