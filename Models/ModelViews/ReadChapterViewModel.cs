using System;
using System.Collections.Generic;
using System.Web.Mvc; // Cần thiết cho SelectListItem

namespace web_classicô.Models.ModelViews
{
    // ViewModel cho trang đọc chương
    public class ReadChapterViewModel
    {
        // Thông tin chương hiện tại
        public int ChapterId { get; set; }
        public string ChapterTitle { get; set; }
        public string ChapterContent { get; set; } // Dành cho truyện chữ
        public DateTime? ChapterCreateDate { get; set; }

        // Thông tin truyện
        public int StoryId { get; set; }
        public string StoryTitle { get; set; }
        public int StoryTypeId { get; set; } // Để xác định truyện chữ hay truyện tranh (1: chữ, 2: tranh)
        public string StoryTypeTitle { get; set; } // "Truyện chữ" hoặc "Truyện tranh"

        // Danh sách ảnh (dành cho truyện tranh)
        public List<string> ChapterImages { get; set; } = new List<string>();

        // Điều hướng chương
        public int? PreviousChapterId { get; set; }
        public string PreviousChapterTitle { get; set; }
        public int? NextChapterId { get; set; }
        public string NextChapterTitle { get; set; }

        // Danh sách tất cả các chương của truyện (để tạo dropdown chọn chương)
        public List<SelectListItem> AllChapters { get; set; } = new List<SelectListItem>();
        public int CurrentChapterNumber { get; set; } // Số thứ tự của chương hiện tại (ví dụ: Chương 1, Chương 2...)

        // Thông tin bình luận
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public bool IsLoggedIn { get; set; }
    }


    // Các class Entity/ModelView khác đã có (có thể nằm trong cùng file hoặc file riêng)

   
}