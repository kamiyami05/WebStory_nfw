using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class UserMgrRepository : IDisposable
    {
        private readonly web_storyEntities _context;

        public UserMgrRepository()
        {
            _context = new web_storyEntities();
        }

        public void Add(UserMgr user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var dbUser = new tbl_user
            {
                C_id = (int)user.id,
                C_name = user.name?.Trim(),
                C_image = user.image,
                C_score = (int)user.score,
                C_active = (int)user.active,
                C_email = user.email,
                C_password = user.password,
                C_role = user.role
            };

            _context.tbl_user.Add(dbUser);
            try
            {
                _context.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);
                var fullErrorMessage = string.Join("; ", errorMessages);
                throw new Exception($"Validation errors: {fullErrorMessage}", ex);
            }
        }

        public void Update(UserMgr user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var dbUser = _context.tbl_user.Find(user.id);
            if (dbUser != null)
            {
                dbUser.C_name = user.name?.Trim();
                dbUser.C_image = user.image;
                dbUser.C_score = (int)user.score;
                dbUser.C_active = (int)user.active;
                dbUser.C_email = user.email;
                dbUser.C_password = user.password;
                dbUser.C_role = user.role;

                try
                {
                    _context.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    var errorMessages = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);
                    var fullErrorMessage = string.Join("; ", errorMessages);
                    throw new Exception($"Validation errors: {fullErrorMessage}", ex);
                }
            }
        }

        // New method to update only the image
        public void UpdateImage(long id, string imagePath)
        {
            var dbUser = _context.tbl_user.Find(id);
            if (dbUser != null)
            {
                dbUser.C_image = imagePath;
                try
                {
                    _context.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    var errorMessages = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);
                    var fullErrorMessage = string.Join("; ", errorMessages);
                    throw new Exception($"Validation errors: {fullErrorMessage}", ex);
                }
            }
        }

        public void Delete(long id)
        {
            var dbUser = _context.tbl_user.Find(id);
            if (dbUser != null)
            {
                _context.tbl_user.Remove(dbUser);
                _context.SaveChanges();
            }
        }

        public List<UserMgr> GetAll()
        {
            return _context.tbl_user.Select(u => new UserMgr
            {
                id = (long)u.C_id,
                name = u.C_name,
                image = u.C_image,
                score = u.C_score,
                active = u.C_active,
                email = u.C_email,
                password = u.C_password,
                role = u.C_role
            }).ToList();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}