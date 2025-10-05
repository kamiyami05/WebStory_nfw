using System.Web.Mvc;
using web_classicô.Models.ModelViews; // Đảm bảo UserMgr, LoginViewModel, RegisterViewModel ở đây
using System.Linq;
using web_classicô.Models.Entities;
using System;
using Microsoft.AspNet.Identity;

namespace web_classicô.Controllers
{
    public class LoginController : Controller
    {
        private readonly web_storyEntities _db = new web_storyEntities();

        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _db.tbl_user.FirstOrDefault(u => u.C_email == model.Email);
                if (user != null && VerifyPassword(model.Password, user.C_password))
                {
                    // Ánh xạ các thuộc tính từ tbl_user entity sang UserMgr ViewModel
                    Session["CurrentUser"] = new UserMgr
                    {
                        id = user.C_id, // C_id là long (NOT NULL)
                        name = user.C_name, // C_name là string
                        email = user.C_email, // C_email là string
                        image = user.C_image ?? "noimage.png", // C_image là string
                        score = user.C_score, // C_score là Nullable<int>
                        active = user.C_active, // C_active là Nullable<int>
                        password = user.C_password, // C_password là string
                        role = user.C_role // C_role là bool (NOT NULL)
                    };

                    // Lưu ID người dùng vào Session["CurrentUserId"] để sử dụng trong HomeController
                    Session["CurrentUserId"] = user.C_id;

                    if (user.C_role)
                    {
                        return RedirectToAction("Index", "Admin", new { area = "ad" });
                    }
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            // Xóa session cookie
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddDays(-1);
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_db.tbl_user.Any(u => u.C_email == model.Email))
                {
                    ModelState.AddModelError("", "Email đã được sử dụng.");
                    return View(model);
                }

                var newUser = new tbl_user
                {
                    C_email = model.Email,
                    C_password = HashPassword(model.Password),
                    C_name = model.Name, // Đảm bảo gán Name từ RegisterViewModel
                    C_active = 1,
                    C_score = 0,
                    C_image = "noimage.png", // Giá trị mặc định nếu không có ảnh
                    C_role = false
                };

                _db.tbl_user.Add(newUser);
                try
                {
                    _db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            ModelState.AddModelError(
                                validationError.PropertyName,
                                $"Lỗi: {validationError.ErrorMessage} (Trường: {validationError.PropertyName})"
                            );
                        }
                    }
                    return View(model);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Đã xảy ra lỗi: {ex.Message}");
                    return View(model);
                }

                return RedirectToAction("Login");
            }
            return View(model);
        }

        private bool VerifyPassword(string providedPassword, string hashedPassword)
        {
            var passwordHasher = new PasswordHasher();
            return passwordHasher.VerifyHashedPassword(hashedPassword, providedPassword) == PasswordVerificationResult.Success;
        }

        private string HashPassword(string password)
        {
            var passwordHasher = new PasswordHasher();
            return passwordHasher.HashPassword(password);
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