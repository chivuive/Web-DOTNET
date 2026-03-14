using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using WebApplication.Models;

namespace WebApplication.Areas.admin.Controllers
{
    public class FilmsController : Controller
    {
        private websitedata_dotNetEntities db = new websitedata_dotNetEntities();

        // GET: admin/Films
        public ActionResult Index()
        {
            return View(db.Films.ToList());
        }
        public Film getById(long id)
        {
            return db.Films.Where(x => x.id == id).FirstOrDefault();
        }
        // GET: admin/Films/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Film film = db.Films.Find(id);
            if (film == null)
            {
                return HttpNotFound();
            }
            return View(film);
        }

        // GET: admin/Films/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: admin/Films/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Create([Bind(Include = "id,name,studio,director,description,releasedate,duration,viewnumber,rating,imageurl,meta,hide,order,datebegin")] Film film, HttpPostedFileBase img)
        {
            var path = "";
            var filename = "";
            if (ModelState.IsValid)
            {
                if (img != null)
                {
                    filename = img.FileName;
                    path = Path.Combine(Server.MapPath("~/Content/upload/img/films"), filename);
                    img.SaveAs(path);
                    film.imageurl = filename;
                }
                else
                {
                    film.imageurl = "logo.png";
                }
                film.datebegin = Convert.ToDateTime(DateTime.Now.ToShortDateString());
                db.Films.Add(film);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(film);
        }

        // GET: admin/Films/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Film film = db.Films.Find(id);
            if (film == null)
            {
                return HttpNotFound();
            }
            return View(film);
        }

        // POST: admin/Films/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit([Bind(Include = "id,name,studio,director,description,releasedate,duration,viewnumber,rating,imageurl,meta,hide,order,datebegin")] Film film, HttpPostedFileBase img)
        {
            var path = "";
            var filename = "";
            Film temp = getById(film.id);
            if (ModelState.IsValid)
            {
                if (img != null)
                {
                    filename = DateTime.Now.ToString("dd-MM-yy-hh-mm-ss") + img.FileName;
                    path = Path.Combine(Server.MapPath("~/Content/upload/img/films"), filename);
                    img.SaveAs(path);
                    film.imageurl = filename;
                }
                temp.name = film.name;
                temp.studio = film.studio;
                temp.director = film.director;
                temp.description = film.description;
                temp.releasedate = film.releasedate;
                temp.duration = film.duration;
                temp.viewnumber = film.viewnumber;
                temp.rating = film.rating;
                temp.meta = ConvertToUnsign(film.meta);
                temp.hide = film.hide;
                temp.order = film.order;
                db.Entry(temp).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(film);
        }

        // GET: admin/Films/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Film film = db.Films.Find(id);
            if (film == null)
            {
                return HttpNotFound();
            }
            return View(film);
        }

        // POST: admin/Films/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Film film = db.Films.Find(id);
            db.Films.Remove(film);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        public static string ConvertToUnsign(string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            // Normalize the string to decomposed form (NFD)
            var normalizedString = str.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            // Iterate through each character
            foreach (char c in normalizedString)
            {
                // Check if the character is a non-spacing mark (diacritic)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c); // Add the character to the StringBuilder if it's not a diacritic
                }
            }

            // Normalize back to composed form (NFC) and return
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
