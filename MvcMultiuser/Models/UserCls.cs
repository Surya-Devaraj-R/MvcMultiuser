using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcMultiuser.Models
{
    public class UserCls
    {
        [Required(ErrorMessage ="Enter Valid Name")]
        public string name { set; get; }
        [Range(18,60,ErrorMessage ="Enetr Valid Age")]
        public int age { set; get; }
        [EmailAddress(ErrorMessage ="Enter Valid Emial ID")]
        public string address { set; get; }
        public string email { set; get; }
       public string photo { set; get; }
       public string uname { set; get; }
        public string password { set; get; }
        [Compare("password",ErrorMessage ="Password Miss Match")]
        public string upassword { set; get; }
        public string msg { set; get; }
    }
}