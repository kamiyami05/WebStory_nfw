using System;
using System.Collections.Generic;
using System.Linq;
using web_classicô.Models.Entities;
using web_classicô.Models.ModelViews;

namespace web_classicô.Models.Repository
{
    public class StoryScheduleMgrRepository : IDisposable
    {
        private readonly web_storyEntities _context;

        public StoryScheduleMgrRepository()
        {
            _context = new web_storyEntities();
        }

        public void add(StorySchedule storySchedule)
        {
            if (storySchedule == null)
                throw new ArgumentNullException(nameof(storySchedule));

            var dbStorySchedule = new tbl_story_schedule
            {
                C_day = storySchedule.day,
                C_time = storySchedule.time,
                tbl_story_id = storySchedule.story_id
            };

            _context.tbl_story_schedule.Add(dbStorySchedule);
            _context.SaveChanges();
        }

        public void update(StorySchedule storySchedule)
        {
            if (storySchedule == null)
                throw new ArgumentNullException(nameof(storySchedule));

            var dbStorySchedule = _context.tbl_story_schedule.Find(storySchedule.id);
            if (dbStorySchedule != null)
            {
                dbStorySchedule.C_day = storySchedule.day;
                dbStorySchedule.C_time = storySchedule.time;
                dbStorySchedule.tbl_story_id = storySchedule.story_id;
                _context.SaveChanges();
            }
        }

        public void delete(int id)
        {
            var dbStorySchedule = _context.tbl_story_schedule.Find(id);
            if (dbStorySchedule != null)
            {
                _context.tbl_story_schedule.Remove(dbStorySchedule);
                _context.SaveChanges();
            }
        }

        public List<StorySchedule> getAll()
        {
            var storySchedules = _context.tbl_story_schedule.Select(c => new StorySchedule
            {
                id = c.C_id,
                day = c.C_day,
                time = (int)c.C_time,
                story_id = (int)c.tbl_story_id,
            }).ToList();

            return storySchedules;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}