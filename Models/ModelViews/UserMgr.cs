using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_classicô.Models.ModelViews
{
    public class UserMgr
    {
        public long id { get; set; } = 0;
        public string name { get; set; } = "";
        public string image { get; set; } = "noimage.png";
        public int? score { get; set; } = null;
        public int? active { get; set; } = null;
        public string email { get; set; } = "";
        public string password { get; set; } = "";
        public bool role { get; set; } = false;
        public int? ReadCount { get; set; } = null;
    }
}