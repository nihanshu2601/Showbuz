using showbudz.Models;

namespace showbudz.Data;

public static class BookingData
{
    public static List<Booking> Bookings { get; } = new List<Booking>();
    private static int _nextId = 1;

    public static Booking CreateBooking(int userId, int movieId, string showDate, string showTime, string seats, decimal totalPrice)
    {
        var booking = new Booking
        {
            Id = _nextId++,
            UserId = userId,
            MovieId = movieId,
            ShowDate = showDate,
            ShowTime = showTime,
            Seats = seats,
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };
        Bookings.Add(booking);
        return booking;
    }

    public static List<Booking> GetUserBookings(int userId)
        => Bookings.Where(b => b.UserId == userId).OrderByDescending(b => b.CreatedAt).ToList();

    public static List<string> GetBookedSeats(int movieId, string showDate, string showTime)
    {
        var bookedSeats = new List<string>();
        var relevantBookings = Bookings.Where(b => b.MovieId == movieId && b.ShowDate == showDate && b.ShowTime == showTime);

        foreach (var booking in relevantBookings)
        {
            if (!string.IsNullOrWhiteSpace(booking.Seats))
            {
                var seats = booking.Seats.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim());
                bookedSeats.AddRange(seats);
            }
        }

        return bookedSeats.Distinct().ToList();
    }
}
