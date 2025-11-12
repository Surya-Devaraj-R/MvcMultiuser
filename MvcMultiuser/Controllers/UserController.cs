using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcMultiuser.Models;

namespace MvcMultiuser.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        student_tablemvcEntities1 usobj = new student_tablemvcEntities1();
        public ActionResult InsertUser()
        {
            return View();
        }

        public ActionResult InsertUser_click(UserCls obj,HttpPostedFileBase file)
        {
            var maxid = usobj.getmaxregid().FirstOrDefault();
            var mid = Convert.ToInt32(maxid);
            int regid = 0;
            if (mid == 0)
            {
                regid = 1;
            }
            else
            {
                regid = mid + 1;
            }

            if (file.ContentLength>0)
            {
                string fname = Path.GetFileName(file.FileName);
                var s = Server.MapPath("~/UserPic");
                string path = Path.Combine(s, fname);
                file.SaveAs(path);

                var fullpath = Path.Combine("\\UserPic", fname);
                obj.photo = fullpath;
            }
            usobj.sp_userreg(regid, obj.name, obj.age, obj.address, obj.email, obj.photo);
            usobj.sp_loginreg(regid, obj.name, obj.password, "user");
            obj.msg = "Registration Successfull";
            return View("InsertUser", obj);
        }
    }
}