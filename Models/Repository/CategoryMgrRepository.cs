using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Entities;

namespace web_classicô.Models.Repository
{
    public class CategoryMgrRepository
    {
        private readonly web_storyEntities _context;

        public CategoryMgrRepository()
        {
            _context = new web_storyEntities();
        }

        public void add(CategoryMgr category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));
            var dbCategory = new tbl_category
            {
                C_id = (int)category.id,
                C_name = category.name,
                C_active = category.active
            };

            _context.tbl_category.Add(dbCategory);
            _context.SaveChanges();
        }

        public void update(CategoryMgr category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            var dbCategory = _context.tbl_category.Find(category.id);
            if (dbCategory != null)
            {
                dbCategory.C_name = category.name;
                dbCategory.C_active = category.active;
                _context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbCategory = _context.tbl_category.Find(id);
            if (dbCategory != null)
            {
                _context.tbl_category.Remove(dbCategory);
                _context.SaveChanges();
            }
        }

        public int GetStoryCountByCategoryId(int categoryId)
        {
            return _context.tbl_story.Count(s => s.C_category_id == categoryId);
        }

        public (List<CategoryMgr> Categories, int TotalCount) GetPagedCategories(string searchName, int page, int pageSize = 10)
        {
            var query = _context.tbl_category.AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(c => c.C_name.Contains(searchName));
            }

            var totalCount = query.Count();

            var categories = query
                .OrderBy(c => c.C_id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CategoryMgr
                {
                    id = c.C_id,
                    name = c.C_name,
                    active = c.C_active.HasValue ? c.C_active.Value : 0
                })
                .ToList();

            return (categories, totalCount);
        }
    }
}