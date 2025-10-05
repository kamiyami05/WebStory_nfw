using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_classicô.Models.ModelViews
{
    public class Status
    {
        public int id { get; set; }
        public string title { get; set; }
        public int active { get; set; }
        public int group_status_id { get; set; }
    }
}