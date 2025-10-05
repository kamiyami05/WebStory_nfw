using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class AuthorMgrRepository
    {
        private readonly web_storyEntities _Context;

        public AuthorMgrRepository()
        {
            _Context = new web_storyEntities();
        }

        public void add(AuthorMgr author)
        {
            if (author == null)
                throw new ArgumentNullException(nameof(author));
            var dbAuthor = new tbl_author
            {
                C_id = author.id,
                C_name = author.name,
                C_information = author.information,
                C_image = author.image
            };

            _Context.tbl_author.Add(dbAuthor);
            _Context.SaveChanges();
        }

        public void update(AuthorMgr author)
        {
            if (author == null)
                throw new ArgumentNullException(nameof(author));

            var dbAuthor = _Context.tbl_author.Find(author.id);
            if (dbAuthor != null)
            {
                dbAuthor.C_name = author.name;
                dbAuthor.C_information = author.information;
                dbAuthor.C_image = author.image;
                _Context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbAuthor = _Context.tbl_author.Find(id);
            if (dbAuthor != null)
            {
                _Context.tbl_author.Remove(dbAuthor);
                _Context.SaveChanges();
            }
        }

        public List<AuthorMgr> getAll()
        {
            using (var context = new web_storyEntities())
            {
                var author = context.tbl_author.Select(c => new AuthorMgr
                {
                    id = c.C_id,
                    name = c.C_name,
                    information = c.C_information,
                    image = c.C_image
                }).ToList();

                return author;
            }
        }

        public void Dispose()
        {
            _Context.Dispose();
        }
    }
}