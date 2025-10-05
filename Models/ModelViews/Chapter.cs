using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace web_classicô.Models.ModelViews
{
    public class Chapter
    {
        public int _id { get; set; }
        public string _title { get; set; }
        public string _content { get; set; }
        public DateTime? _day_create { get; set; }
        public int? _story_id { get; set; }
    }
}