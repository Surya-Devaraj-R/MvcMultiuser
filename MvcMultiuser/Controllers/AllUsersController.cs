using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcMultiuser.Models;
using System.IO;
namespace MvcMultiuser.Controllers
{
    public class AllUsersController : Controller
    {
        // GET: AllUsers
        student_tablemvcEntities1 dbobj = new student_tablemvcEntities1();
        public ActionResult Display_all_users()
        {
            var data = dbobj.sp_allusers().ToList();
            ViewBag.userdata = data;
            return View();
        }
    }
}