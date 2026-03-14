namespace showbudz.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public string ShowDate { get; set; } = string.Empty;
    public string ShowTime { get; set; } = string.Empty;
    public string Seats { get; set; } = string.Empty; // Comma-separated list of seats e.g. "A1,A2"
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}
