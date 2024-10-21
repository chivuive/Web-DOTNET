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
            var v = from t in _db.Episodes
                    where t.meta == meta
                    select t;
            return View(v.FirstOrDefault());
        }
    }
}