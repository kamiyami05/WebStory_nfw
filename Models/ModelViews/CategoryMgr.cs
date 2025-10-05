using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_classicô.Models.ModelViews
{
    public class CategoryMgr
    {
        public long id { get; set; }
        public string name { get; set; }
        public int active { get; set; }
        public int storyCount { get; set; } // Thêm trường này để lưu số truyện
    }
}