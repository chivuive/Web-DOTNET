using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class DetailController : Controller
    {
        websitedata_dotNetEntities _db = new websitedata_dotNetEntities();
        // GET: Detail
        public ActionResult Index(String meta)
        {
            var v = from t in _db.Films
                    where t.meta == meta
                    select t;
            return View(v.FirstOrDefault());
        }

        public ActionResult getReview(int filmid)
        {
            var v = (from t in _db.Reviews
                     where t.filmid == filmid
                     orderby t.order ascending
                     select t).Take(5);
            return PartialView(v.ToList());
        }


    }
}