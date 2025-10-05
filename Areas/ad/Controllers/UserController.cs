using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Repository;

namespace web_classicô.Areas.ad.Controllers
{
    public class UserController : Controller
    {
        private readonly UserMgrRepository _repository = new UserMgrRepository();
        private const string DefaultImagePath = "~/content/img/noimage.png";
        private const string UploadFolder = "~/content/img/";

        public ActionResult Index()
        {
            try
            {
                var users = _repository.GetAll();
                return View(users);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "User", "Index"));
            }
        }

        [HttpPost]
        public ActionResult Create(UserMgr user, HttpPostedFileBase image)
        {
            try
            {
                if (user == null || string.IsNullOrWhiteSpace(user.name) || string.IsNullOrWhiteSpace(user.email) || string.IsNullOrWhiteSpace(user.password))
                {
                    return Json(new { success = false, message = "Tên, email và mật khẩu không được để trống." });
                }

                if (user.name.Length > 10)
                {
                    return Json(new { success = false, message = "Tên không được dài quá 10 ký tự." });
                }
                if (user.email.Length > 100)
                {
                    return Json(new { success = false, message = "Email không được dài quá 100 ký tự." });
                }
                if (user.password.Length > 100)
                {
                    return Json(new { success = false, message = "Mật khẩu không được dài quá 100 ký tự." });
                }

                string imagePath = HandleImageUpload(image);
                user.image = string.IsNullOrEmpty(imagePath) ? DefaultImagePath : imagePath;

                _repository.Add(user);
                return Json(new { success = true, message = "Thêm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi thêm: {ex.Message}" });
            }
        }

        public ActionResult Edit(long id)
        {
            try
            {
                var user = _repository.GetAll().FirstOrDefault(u => u.id == id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            catch (Exception ex)
            {
                return View("Error", new HandleErrorInfo(ex, "User", "Edit"));
            }
        }

        [HttpPost]
        public ActionResult Edit(long? id, UserMgr user, HttpPostedFileBase image)
        {
            try
            {
                // Handle image-only update
                if (id.HasValue && image != null && image.ContentLength > 0)
                {
                    var existingUser = _repository.GetAll().FirstOrDefault(u => u.id == id.Value);
                    if (existingUser == null)
                    {
                        return Json(new { success = false, message = "Người dùng không tồn tại." });
                    }

                    string imagePath = HandleImageUpload(image);
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        // Delete old image if it exists and is not the default
                        if (!string.IsNullOrEmpty(existingUser.image) && existingUser.image != DefaultImagePath)
                        {
                            string oldImagePath = Server.MapPath(existingUser.image);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }
                        // Update only the image
                        _repository.UpdateImage(id.Value, imagePath);
                    }
                    else
                    {
                        return Json(new { success = false, message = "Hình ảnh không hợp lệ." });
                    }

                    return Json(new { success = true, message = "Cập nhật ảnh thành công!" });
                }

                // Handle full user update
                if (user == null || user.id <= 0 || string.IsNullOrWhiteSpace(user.name) || string.IsNullOrWhiteSpace(user.email))
                {
                    return Json(new { success = false, message = "Tên và email không được để trống." });
                }

                if (user.name.Length > 10)
                {
                    return Json(new { success = false, message = "Tên không được dài quá 10 ký tự." });
                }
                if (user.email.Length > 100)
                {
                    return Json(new { success = false, message = "Email không được dài quá 100 ký tự." });
                }

                var existingUserFull = _repository.GetAll().FirstOrDefault(u => u.id == user.id);
                if (existingUserFull == null)
                {
                    return Json(new { success = false, message = "Người dùng không tồn tại." });
                }

                // Update all fields except image and password
                existingUserFull.name = user.name;
                existingUserFull.email = user.email;
                existingUserFull.score = user.score;
                existingUserFull.active = user.active;
                existingUserFull.role = user.role;

                _repository.Update(existingUserFull);
                return Json(new { success = true, message = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi cập nhật: {ex.Message}" });
            }
        }

        [HttpPost]
        public ActionResult Delete(long id)
        {
            try
            {
                var user = _repository.GetAll().FirstOrDefault(u => u.id == id);
                if (user == null)
                {
                    return Json(new { success = false, message = "Người dùng không tồn tại." });
                }

                if (user.role)
                {
                    return Json(new { success = false, message = "Không thể xóa tài khoản Admin!" });
                }

                if (!string.IsNullOrEmpty(user.image) && user.image != DefaultImagePath)
                {
                    string imagePath = Server.MapPath(user.image);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _repository.Delete(id);
                return Json(new { success = true, message = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi xóa: {ex.Message}" });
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
                _repository.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}