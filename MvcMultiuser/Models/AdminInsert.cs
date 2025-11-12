using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcMultiuser.Models
{
    public class AdminInsert
    {

        [Required(ErrorMessage ="Enter Valid Email")]
        public string name { get; set; }

        [Required(ErrorMessage ="Enter Valid Email Address")]
        public string address { get; set; }

        [RegularExpression(@"^(\d{10})$")]
        public string phone { get; set; }

        public string email { get; set; }

        public string username { get; set; }

        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password Mismatches!")]

        public string cpassword { get; set; }

        public string msg { get; set; }

    }
}