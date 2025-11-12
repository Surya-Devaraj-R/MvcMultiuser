using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcMultiuser.Models
{
    public class UserReg
    {
        public int id { set; get; }
        public string name { set; get; }
        public int age { set; get; }
        public string address { set; get; }
        public string email { set; get; }
        public string photo { set; get; }

    }
}