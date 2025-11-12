using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcMultiuser.Models
{
    public class LoginCls
    {

        [Required(ErrorMessage = "Enter Valid UserName")]
        public string uname { set; get; }

        [Required(ErrorMessage = "Enter Valid Password")]
        public string password { set; get; }

        public string ltype { set; get; }

        public string msg { set; get; }

    }
}