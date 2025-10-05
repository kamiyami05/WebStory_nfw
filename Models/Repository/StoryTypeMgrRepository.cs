using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class StoryTypeRepository
    {
        private readonly web_storyEntities _context;
        public StoryTypeRepository()
        {
            _context = new web_storyEntities();
        }

        public void add(StoryType storytype)
        {
            if (storytype == null)
                throw new ArgumentNullException(nameof(storytype));
            var dbStoryType = new tbl_story_type
            {
                C_id = storytype.id,
                C_title = storytype.title,
                C_active = storytype.active
            };

            _context.tbl_story_type.Add(dbStoryType);
            _context.SaveChanges();
        }

        public void update(StoryType storytype)
        {
            if (storytype == null)
                throw new ArgumentNullException(nameof(storytype));

            var dbStoryType = _context.tbl_story_type.Find(storytype.id);
            if (dbStoryType != null)
            {
                dbStoryType.C_title = storytype.title;
                dbStoryType.C_active = storytype.active;
                _context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbStoryType = _context.tbl_story_type.Find(id);
            if (dbStoryType != null)
            {
                _context.tbl_story_type.Remove(dbStoryType);
                _context.SaveChanges();
            }
        }

        public int GetStoryCountByStoryTypeId(int storytypeId)
        {
            return _context.tbl_story.Count(s => s.C_story_type_id == storytypeId);
        }

        public List<StoryType> getAll()
        {
            using (var context = new web_storyEntities())
            {
                var storytypes = context.tbl_story_type.Select(c => new StoryType
                {
                    id = c.C_id,
                    title = c.C_title,
                    active = c.C_active.HasValue ? c.C_active.Value : 0
                }).ToList();
                return storytypes;
            }
        }
    }
}
