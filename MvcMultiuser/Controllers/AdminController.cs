using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcMultiuser.Models;

namespace MvcMultiuser.Controllers
{
    public class AdminController : Controller
    {
        student_tablemvcEntities1 dbobj = new student_tablemvcEntities1();
        public ActionResult InsertAdmin_PageLoad()
        {
            return View();
        }

        public ActionResult InsertAdmin_Click(AdminInsert obj)
        {
            if(ModelState.IsValid)
            {
                var maxid = dbobj.getmaxregid().FirstOrDefault();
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

                dbobj.sp_adminreg(regid, obj.name, obj.address, obj.phone, obj.email);
                dbobj.sp_loginreg(regid, obj.name, obj.password,"admin");
                obj.msg = "Registration Successfull";
                return View("InsertAdmin_PageLoad", obj);
            }

            else
            {
                obj.msg = "Registration Failed";
                return View("InsertAdmin_PageLoad", obj);
            }
        }
    }
}