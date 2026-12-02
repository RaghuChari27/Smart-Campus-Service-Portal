using System.Web.Mvc;
using System.Web.Routing;
namespace CampusFacilityBooking {
 public class RouteConfig {
  public static void RegisterRoutes(RouteCollection routes) {
   routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
   routes.MapRoute("Default", "{controller}/{action}/{id}", new { controller="Booking", action="Index", id=UrlParameter.Optional });
  }
 }
}
