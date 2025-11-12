using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcMultiuser.Models;
namespace MvcMultiuser.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        student_tablemvcEntities1 dbobj = new student_tablemvcEntities1();
        public ActionResult Login_pageload()
        {
            return View();
        }
        public ActionResult Login_Click(LoginCls obj)
        {
            var res = dbobj.sp_logincount(obj.uname, obj.password).First();
            if (res == 1)
            {
                string utype = dbobj.sp_logintype(obj.uname, obj.password).First();
                if (utype == "admin")
                {
                    obj.msg = "Admin Logined..!!";
                    return View("Admin_Home", obj);
                }
                else
                {
                    obj.msg = "User Logined..!!";
                    return View("User_Home", obj);
                }
            }
            else
            {
                obj.msg = "Invalid Username or Password";
                return View("Login_pageload", obj);
            }

        }

        public ActionResult Admin_Home()
        {
            return View();
        }

        public ActionResult User_Home()
        {
            return View();
        }
    }
}