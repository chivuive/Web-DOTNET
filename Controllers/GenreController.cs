using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using WebApplication.Models;

namespace WebApplication.Controllers
{
    public class GenreController : Controller
    {
        websitedata_dotNetEntities _db = new websitedata_dotNetEntities();

        
        // GET: Genre
        public ActionResult Index(String meta) {
            var v = from t in _db.Genres
                    where t.meta == meta
                    select t;
            return View(v.FirstOrDefault());
        }

        public ActionResult getFilm(int id) {
            var v = from f in _db.Films
                    join fg in _db.Films_Gendes on f.id equals fg.filmid
                    where (f.hide == false && fg.genreid == id)
                    orderby f.order ascending
                    select f;
            return PartialView(v.ToList());
        }
    }
}