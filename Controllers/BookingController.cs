using Microsoft.AspNetCore.Mvc;
using showbudz.Data;

namespace showbudz.Controllers;

public class BookingController : Controller
{
    [HttpGet]
    public IActionResult MyBookings()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Index", "Home");

        var bookings = BookingData.GetUserBookings(userId.Value);
        var movies = MovieData.Movies;

        // Pass both bookings and movies to view via ViewBag
        ViewBag.Movies = movies;
        return View(bookings);
    }

    [HttpGet]
    public IActionResult GetBookedSeats(int movieId, string date, string time)
    {
        var seats = BookingData.GetBookedSeats(movieId, date, time);
        return Json(new { success = true, bookedSeats = seats });
    }

    [HttpPost]
    public IActionResult CreateBooking(int movieId, string date, string time, string seats, decimal totalPrice)
    {
        var userIdStr = HttpContext.Session.GetInt32("UserId");
        if (userIdStr == null)
            return Json(new { success = false, message = "User not logged in" });

        if (string.IsNullOrWhiteSpace(seats))
            return Json(new { success = false, message = "No seats selected" });

        var booking = BookingData.CreateBooking(userIdStr.Value, movieId, date, time, seats, totalPrice);
        
        return Json(new { success = true, bookingId = booking.Id });
    }
}
