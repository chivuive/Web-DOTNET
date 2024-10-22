using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class WatchingController : Controller
    {
        websitedata_dotNetEntities _db = new websitedata_dotNetEntities();
        // GET: Watching
        public ActionResult Index(String meta)
        {
            var v = from t in _db.Films
                    where t.meta == meta
                    select t;
            return View(v.FirstOrDefault());
        }

        //getEpisode
        public ActionResult getEpisode(int id)
        {
            var v = from f in _db.Films
                    join e in _db.Episodes on f.id equals e.filmid
                    where (f.hide == false && e.filmid == id)
                    orderby f.order ascending
                    select f;
            return PartialView(v.ToList());
        }
    }
}