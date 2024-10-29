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
            if (string.IsNullOrEmpty(meta)) { return RedirectToAction("Index", "Default"); }
            ViewBag.meta = "detail";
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

        public ActionResult watching(String meta, int id) {
            var v = from e in _db.Episodes
                    join f in _db.Films on e.filmid equals f.id 
                    where (e.hide == false && e.episodenumber == id && f.meta == meta)
                    orderby e.order descending
                    select e;
            var episode = v.FirstOrDefault();
            if (episode == null) {return HttpNotFound();}
            return View(v.FirstOrDefault());
        }

        public ActionResult getEpisode(String meta,int filmid)
        {
            ViewBag.meta = meta;
            var v = from e in _db.Episodes
                     where e.filmid == filmid
                     orderby e.order ascending
                     select e;
            return PartialView(v.ToList());
        }
    }
}