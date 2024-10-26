using Microsoft.Ajax.Utilities;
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
        
        public int getFilmNumber(int id)
        {
            ViewBag.meta = "detail";
            var v = from f in _db.Films
                     join fg in _db.Films_Gendes on f.id equals fg.filmid
                     where (f.hide == false && fg.genreid == id)
                     orderby f.order ascending
                     select f;
            return v.ToList().Count();
        }

        // GET: Genre
        public ActionResult Index(String meta) {
            var v = from t in _db.Genres
                    where t.meta == meta
                    select t;
            return View(v.FirstOrDefault());
        }

        public ActionResult getFilm(int id) {
            ViewBag.meta = "detail";
            ViewBag.filmCount = getFilmNumber(id);
            var v = (from f in _db.Films
                     join fg in _db.Films_Gendes on f.id equals fg.filmid
                     where (f.hide == false && fg.genreid == id)
                     orderby f.order ascending
                     select f).Take(15);
            return PartialView(v.ToList());
        }

        public ActionResult getAllFilms() {
            ViewBag.meta = "detail";
            var v = from t in _db.Films
                    select t;
            return PartialView(v.ToList());
        }
    }
}