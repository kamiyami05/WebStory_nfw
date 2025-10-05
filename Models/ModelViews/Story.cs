// Đặt file này trong thư mục Models/ModelViews của dự án bạn
// web_classicô/Models/ModelViews/Story.cs

using System;
using System.Collections.Generic;

namespace web_classicô.Models.ModelViews // Đảm bảo namespace đúng
{
    public class Story
    {
        public long _id { get; set; }
        public string _title { get; set; }
        public int? _chapter_number { get; set; }
        public string _introduction { get; set; }
        public string _image { get; set; }
        public int? _like_number { get; set; }
        public int? _follow_number { get; set; }
        public decimal? _view_number { get; set; }
        public long? _author_id { get; set; }
        public string _author_name { get; set; }
        public long? _status_id { get; set; }
        public string _status_name { get; set; }
        public long? _category_id { get; set; }
        public string _category_name { get; set; }
        public long? _story_type_id { get; set; }
        public string _story_type_name { get; set; }
        public DateTime? _created_at { get; set; }

        // Các thuộc tính tổng hợp hoặc tính toán thêm cho View
        public int? LikeCount { get; set; }
        public int? CommentCount { get; set; }
        public int DaysSinceLastChapter { get; set; }
        public string ChapterTitle { get; set; }
        public DateTime LastRead { get; set; }
        public int? FirstChapterId { get; set; }
        public int? LastChapterId { get; set; }
        public List<RecentChapter> RecentChapters { get; set; } = new List<RecentChapter>();

        // Thêm thuộc tính Comments để hỗ trợ bình luận
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }

    public class RecentChapter
    {
        public string Title { get; set; }
        public int? ChapterId { get; set; }
        public int DaysAgo { get; set; }
    }

    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}