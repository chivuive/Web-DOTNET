using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Controllers {
    public class DefaultController : Controller {

        websitedata_dotNetEntities _db = new websitedata_dotNetEntities();

        // GET: Default
        public ActionResult Index() {
            return View();
        }

        public ActionResult getMenu() {
            var v = from t in _db.Menus
                    where t.hide == false
                    orderby t.order ascending
                    select t;
            return PartialView(v.ToList());
        }

        public ActionResult getSlide() {
            ViewBag.meta = "detail";
            var v = (from t in _db.Films
                     where t.hide == false
                     orderby t.datebegin descending
                     select t).Take(5);
            return PartialView(v.ToList());
        }

        public ActionResult getNew() {
            ViewBag.meta = "detail";
            var v = (from t in _db.Films
                     where t.hide == false
                     orderby t.datebegin descending
                     select t).Take(5);
            return PartialView(v.ToList());
        }

        public ActionResult getRandom() {
            ViewBag.meta = "detail";
            var v = (from t in _db.Films
                     where t.hide == false
                     orderby Guid.NewGuid()
                     select t).Take(5);
            return PartialView(v.ToList());
        }

        public ActionResult getGenre(String name) {
            ViewBag.meta = "genre";
            var v = (from t in _db.Genres
                    where (t.hide == false && t.name.Equals(name))
                    orderby t.order ascending
                    select t);
            return PartialView(v.ToList());
        }

        public ActionResult getFilm(int id) {
            ViewBag.meta = "detail";
            var v = (from f in _db.Films
                    join fg in _db.Films_Gendes on f.id equals fg.filmid
                    where (f.hide == false && fg.genreid == id)
                    orderby f.order ascending
                    select f).Take(6);
            return PartialView(v.ToList());
        }

        public ActionResult getAllGenre() {
            ViewBag.meta = "genre";
            var v = from t in _db.Genres
                    where (t.hide == false)
                    orderby t.order ascending
                    select t;
            return PartialView(v.ToList());
        }

        public ActionResult getGenresOfFilm(int id) {
            var v = from g in _db.Genres
                    join fg in _db.Films_Gendes on g.id equals fg.genreid
                    where (g.hide == false && fg.filmid == id)
                    orderby g.order ascending
                    select g;
            return PartialView(v.ToList());
        }

    }
}