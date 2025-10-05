using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_classicô.Models.ModelViews
{
    public class AuthorMgr
    {
        public int id { get; set; } = 0;
        public string name { get; set; }= "";
        public string information { get; set; } = "";
        public string image { get; set; } = "noimage.png";
    }
}