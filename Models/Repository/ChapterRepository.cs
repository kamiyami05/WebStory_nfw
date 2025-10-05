using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class ChapterRepository
    {
        private readonly web_storyEntities _context;

        public ChapterRepository()
        {
            _context = new web_storyEntities();
        }

        public void add(Chapter chapter)
        {
            if (chapter == null)
                throw new ArgumentNullException(nameof(chapter));
            var dbchapter = new tbl_chapter
            {
                C_id = chapter._id, // Fixed: Use '_id' instead of 'id'
                C_title = chapter._title, // Fixed: Use '_title' instead of 'title'
                C_content = chapter._content, // Fixed: Use '_content' instead of 'content'
                C_day_create = DateTime.Now,
                C_story_id = chapter._story_id // Fixed: Use '_story_id' instead of 'story_id'
            };

            _context.tbl_chapter.Add(dbchapter);
            _context.SaveChanges();
        }

        public void update(Chapter chapter)
        {
            if (chapter == null)
                throw new ArgumentNullException(nameof(chapter));

            var dbchapter = _context.tbl_chapter.Find(chapter._id); // Fixed: Use '_id' instead of 'id'
            if (dbchapter != null)
            {
                dbchapter.C_title = chapter._title; // Fixed: Use '_title' instead of 'title'
                dbchapter.C_content = chapter._content; // Fixed: Use '_content' instead of 'content'
                dbchapter.C_day_create = DateTime.Now;
                dbchapter.C_story_id = chapter._story_id; // Fixed: Use '_story_id' instead of 'story_id'
                _context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbchapter = _context.tbl_chapter.Find(id);
            if (dbchapter != null)
            {
                _context.tbl_chapter.Remove(dbchapter);
                _context.SaveChanges();
            }
        }

        public (List<Chapter> chapters, int TotalCount) GetPagedChapters(string searchName, int page, int pageSize = 10)
        {
            var query = _context.tbl_chapter.AsQueryable();

            if (!string.IsNullOrEmpty(searchName))
            {
                query = query.Where(c => c.C_title.Contains(searchName));
            }

            var totalCount = query.Count();

            var chapters = query
                .OrderBy(c => c.C_id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList() // Materialize the query before using .ToString("yyyy-MM-dd")
                .Select(c => new Chapter
                {
                    _id = c.C_id, // Fixed: Use '_id' instead of 'id'
                    _title = c.C_title, // Fixed: Use '_title' instead of 'title'
                    _content = c.C_content, // Fixed: Use '_content' instead of 'content'
                    _day_create = c.C_day_create, // Fixed: Use '_day_create' instead of 'day_create'
                    _story_id = c.C_story_id.HasValue ? c.C_story_id.Value : 0 // Fixed: Use '_story_id' instead of 'story_id'
                })
                .ToList();

            return (chapters, totalCount);
        }
    }
}