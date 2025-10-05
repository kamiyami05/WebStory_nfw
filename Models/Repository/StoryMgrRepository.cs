using System;
using System.Collections.Generic;
using System.Linq;
using web_classicô.Models.ModelViews;
using web_classicô.Models.Entities;

namespace web_classicô.Models.Repository
{
    public class StoryMgrRepository : IDisposable
    {
        private bool _disposed = false;
        private readonly web_storyEntities _context;

        public StoryMgrRepository()
        {
            _context = new web_storyEntities();
        }

        public List<Story> getAll()
        {
            try
            {
                return (from story in _context.tbl_story
                        join author in _context.tbl_author on story.C_author_id equals author.C_id into authorGroup
                        from author in authorGroup.DefaultIfEmpty()
                        join status in _context.tbl_status on story.C_status_id equals status.C_id into statusGroup
                        from status in statusGroup.DefaultIfEmpty()
                        join category in _context.tbl_category on story.C_category_id equals category.C_id into categoryGroup
                        from category in categoryGroup.DefaultIfEmpty()
                        join storyType in _context.tbl_story_type on story.C_story_type_id equals storyType.C_id into storyTypeGroup
                        from storyType in storyTypeGroup.DefaultIfEmpty()
                        select new Story
                        {
                            _id = story.C_id,
                            _title = story.C_title ?? "Không có tiêu đề",
                            _chapter_number = story.C_chapter_number ?? 0,
                            _introduction = story.C_introduction ?? string.Empty,
                            _image = story.C_image ?? string.Empty,
                            _like_number = story.C_like_number,
                            _follow_number = story.C_follow_number,
                            _view_number = story.C_view_number,
                            _author_id = story.C_author_id,
                            _author_name = author != null ? author.C_name : "Không có tác giả",
                            _status_id = story.C_status_id,
                            _status_name = status != null ? status.C_title : "Không có trạng thái",
                            _category_id = story.C_category_id,
                            _category_name = category != null ? category.C_name : "Không có thể loại",
                            _story_type_id = story.C_story_type_id,
                            _story_type_name = storyType != null ? storyType.C_title : "Không có loại truyện"
                        }).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryMgrRepository.getAll: {ex.Message}");
                return new List<Story>();
            }
        }

        public Story getById(int id)
        {
            try
            {
                var story = (from s in _context.tbl_story
                             join author in _context.tbl_author on s.C_author_id equals author.C_id into authorGroup
                             from author in authorGroup.DefaultIfEmpty()
                             join status in _context.tbl_status on s.C_status_id equals status.C_id into statusGroup
                             from status in statusGroup.DefaultIfEmpty()
                             join category in _context.tbl_category on s.C_category_id equals category.C_id into categoryGroup
                             from category in categoryGroup.DefaultIfEmpty()
                             join storyType in _context.tbl_story_type on s.C_story_type_id equals storyType.C_id into storyTypeGroup
                             from storyType in storyTypeGroup.DefaultIfEmpty()
                             where s.C_id == id
                             select new Story
                             {
                                 _id = s.C_id,
                                 _title = s.C_title ?? "Không có tiêu đề",
                                 _chapter_number = s.C_chapter_number ?? 0,
                                 _introduction = s.C_introduction ?? string.Empty,
                                 _image = s.C_image ?? string.Empty,
                                 _like_number = s.C_like_number,
                                 _follow_number = s.C_follow_number,
                                 _view_number = s.C_view_number,
                                 _author_id = s.C_author_id,
                                 _author_name = author != null ? author.C_name : "Không có tác giả",
                                 _status_id = s.C_status_id,
                                 _status_name = status != null ? status.C_title : "Không có trạng thái",
                                 _category_id = s.C_category_id,
                                 _category_name = category != null ? category.C_name : "Không có thể loại",
                                 _story_type_id = s.C_story_type_id,
                                 _story_type_name = storyType != null ? storyType.C_title : "Không có loại truyện"
                             }).FirstOrDefault();

                return story ?? new Story();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryMgrRepository.getById: {ex.Message}");
                return new Story();
            }
        }

        public bool add(Story story)
        {
            try
            {
                var entity = new tbl_story
                {
                    C_id = (int)story._id,
                    C_title = story._title,
                    C_chapter_number = story._chapter_number,
                    C_introduction = story._introduction,
                    C_image = story._image,
                    C_like_number = story._like_number,
                    C_follow_number = story._follow_number,
                    C_view_number = story._view_number,
                    C_author_id = (int?)story._author_id,
                    C_status_id = (int?)story._status_id,
                    C_category_id = (int?)story._category_id,
                    C_story_type_id = (int?)story._story_type_id
                };
                _context.tbl_story.Add(entity);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryMgrRepository.add: {ex.Message}");
                return false;
            }
        }

        public bool update(Story story)
        {
            try
            {
                var entity = _context.tbl_story.FirstOrDefault(c => c.C_id == story._id);
                if (entity != null)
                {
                    entity.C_title = story._title;
                    entity.C_chapter_number = story._chapter_number;
                    entity.C_introduction = story._introduction;
                    entity.C_image = story._image;
                    entity.C_like_number = story._like_number;
                    entity.C_follow_number = story._follow_number;
                    entity.C_view_number = story._view_number;
                    entity.C_author_id = (int?)story._author_id;
                    entity.C_status_id = (int?)story._status_id;
                    entity.C_category_id = (int?)story._category_id;
                    entity.C_story_type_id = (int?)story._story_type_id;
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryMgrRepository.update: {ex.Message}");
                return false;
            }
        }

        public bool delete(int id)
        {
            try
            {
                var entity = _context.tbl_story.FirstOrDefault(c => c.C_id == id);
                if (entity != null)
                {
                    _context.tbl_story.Remove(entity);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in StoryMgrRepository.delete: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context?.Dispose();
                }
                _disposed = true;
            }
        }

        ~StoryMgrRepository()
        {
            Dispose(false);
        }
    }
}