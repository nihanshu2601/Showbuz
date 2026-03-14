namespace showbudz.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; } // in minutes
    public string Director { get; set; } = string.Empty;
    public string Cast { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
}