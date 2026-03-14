using showbudz.Models;

namespace showbudz.Data;

public static class MovieData
{
    public static List<Movie> Movies { get; } = new List<Movie>
    {
        new Movie
        {
            Id = 1,
            Title = "Avengers: Endgame",
            Description = "After the devastating events of Avengers: Infinity War, the universe is in ruins. With the help of remaining allies, the Avengers assemble once more in order to reverse Thanos' actions and restore balance to the universe.",
            ImageUrl = "/images/movies/avengers.jpg",
            Price = 12.99m,
            Genre = "Action, Adventure, Sci-Fi",
            Duration = 181,
            Director = "Anthony Russo, Joe Russo",
            Cast = "Robert Downey Jr., Chris Evans, Mark Ruffalo",
            ReleaseDate = new DateTime(2019, 4, 26)
        },
        new Movie
        {
            Id = 2,
            Title = "The Batman",
            Description = "When the Riddler, a sadistic serial killer, begins murdering key political figures in Gotham, Batman is forced to investigate the city's hidden corruption and question his family's involvement.",
            ImageUrl = "/images/movies/batman.jpg",
            Price = 14.99m,
            Genre = "Action, Crime, Drama",
            Duration = 176,
            Director = "Matt Reeves",
            Cast = "Robert Pattinson, Zoë Kravitz, Jeffrey Wright",
            ReleaseDate = new DateTime(2022, 3, 4)
        },
        new Movie
        {
            Id = 3,
            Title = "Joker",
            Description = "In Gotham City, mentally troubled comedian Arthur Fleck is disregarded and mistreated by society. He then embarks on a downward spiral of revolution and bloody crime. This path brings him face-to-face with his alter-ego: the Joker.",
            ImageUrl = "/images/movies/joker.jpg",
            Price = 11.99m,
            Genre = "Crime, Drama, Thriller",
            Duration = 122,
            Director = "Todd Phillips",
            Cast = "Joaquin Phoenix, Robert De Niro, Zazie Beetz",
            ReleaseDate = new DateTime(2019, 10, 4)
        }
    };
}
