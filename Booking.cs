using System;
using System.ComponentModel.DataAnnotations;
namespace CampusFacilityBooking.Models {
 public class Booking {
  public int BookingId { get; set; }
  [Required] public string StudentName { get; set; }
  [Required] public string Department { get; set; }
  [Required] public string Facility { get; set; }
  [Required] public DateTime BookingDate { get; set; }
  [Required] public string TimeSlot { get; set; }
  public string Status { get; set; }
 }
}
