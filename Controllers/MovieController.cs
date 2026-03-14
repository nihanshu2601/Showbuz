using Microsoft.AspNetCore.Mvc;
using showbudz.Data;
using showbudz.Models;

namespace showbudz.Controllers;

public class MovieController : Controller
{
    public IActionResult Index()
    {
        return View(MovieData.Movies);
    }

    public IActionResult Details(int id)
    {
        var movie = MovieData.Movies.FirstOrDefault(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }
        return View(movie);
    }
}