using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_classicô.Models.ModelViews
{
    public class StorySchedule
    {
        public int id { get; set; }
        public string day { get; set; }
        public int time { get; set; }
        public int story_id { get; set; }
    }
}