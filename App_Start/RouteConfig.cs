using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //Detail
            routes.MapRoute("Detail", "{type}/{meta}",
            new { Controller = "Detail", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "detail" }
                },
                new[] { "WebApplication.Controllers" });

            //Watching
            routes.MapRoute("Watching", "{type}/{meta}",
            new { Controller = "Watching", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "watching" }
                },
                new[] { "WebApplication.Controllers" });

            //Genre
            routes.MapRoute("Genre", "{type}/{meta}",
            new { Controller = "Genre", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "genre" }
                },
                new[] { "WebApplication.Controllers" });
            
            //Login
            routes.MapRoute("Login", "{type}/{meta}",
            new { Controller = "Login", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "login" }
                },
                new[] { "WebApplication.Controllers" });

            //Signup
            routes.MapRoute("Signup", "{type}/{meta}",
            new { Controller = "Signup", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "signup" }
                },
                new[] { "WebApplication.Controllers" });

            //Default
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Default", action = "Index", id = UrlParameter.Optional }
            );
            
        }
    }
}
