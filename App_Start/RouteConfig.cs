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
                namespaces: new[] { "WebApplication.Controllers" });
            routes.MapRoute("Watching", "{type}/{meta}/episode-{id}",
            new { Controller = "Detail", action = "watching", id = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "detail" }
                },
                namespaces: new[] { "WebApplication.Controllers" });

            //Genre
            routes.MapRoute("Genre", "{type}/{meta}",
            new { Controller = "Genre", action = "Index", meta = UrlParameter.Optional },
                new RouteValueDictionary
                {
                    {"type", "genre" }
                },
                new[] { "WebApplication.Controllers" });
            //About
            routes.MapRoute("About", "{type}",
            new { Controller = "About", action = "Index" },
                new RouteValueDictionary
                {
                    {"type", "about-us" }
                },
                namespaces: new[] { "WebApplication.Controllers" });

            //Login
            routes.MapRoute("Login", "{type}",
            new { Controller = "Login", action = "Index" },
                new RouteValueDictionary
                {
                    {"type", "login" }
                },
                namespaces: new[] { "WebApplication.Controllers" });
            //Signup
            routes.MapRoute("Signup", "{type}",
            new { Controller = "Signup", action = "Index" },
                new RouteValueDictionary
                {
                    {"type", "signup" }
                },
                namespaces: new[] { "WebApplication.Controllers" });

            //Default
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Default", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "WebApplication.Controllers" }
            );
            
        }
    }
}
