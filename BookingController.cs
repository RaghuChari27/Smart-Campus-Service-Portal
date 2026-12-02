using System;
using System.Web.Mvc;
using CampusFacilityBooking.DAL;
using CampusFacilityBooking.Models;
namespace CampusFacilityBooking.Controllers {
 public class BookingController : Controller {
  private readonly BookingDAL dal = new BookingDAL();
  public ActionResult Index() { try { return View(dal.GetAll()); } catch { ViewBag.DbMessage="Connect the CampusFacilityDB database to view saved bookings."; return View(new System.Collections.Generic.List<Booking>()); } }
  [HttpGet] public ActionResult Create() { return View(new Booking { BookingDate=DateTime.Today }); }
  [HttpPost, ValidateAntiForgeryToken] public ActionResult Create(Booking model) {
   if (ModelState.IsValid) { try { dal.Add(model); TempData["Message"]="Booking submitted successfully!"; return RedirectToAction("Index"); } catch { ModelState.AddModelError("", "Database connection failed. Run database.sql and check Web.config."); } }
   return View(model);
  }
 }
}
