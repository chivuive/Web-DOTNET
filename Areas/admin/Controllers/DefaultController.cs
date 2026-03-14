using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Areas.admin.Controllers
{
    public class DefaultController : Controller
    {
        // GET: admin/Default
        private websitedata_dotNetEntities db = new websitedata_dotNetEntities();
        public ActionResult Index()
        {
            var films = db.Films.OrderByDescending(f => f.releasedate).Take(6).ToList();
            return View(films);
        }
    }
}