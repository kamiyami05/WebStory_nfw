using System;

namespace web_classicô.Models.ModelViews
{
    public class History
    {
        public int StoryId { get; set; }
        public string StoryName { get; set; }
        public string ChapterName { get; set; }
        public DateTime LastRead { get; set; }
    }

}
