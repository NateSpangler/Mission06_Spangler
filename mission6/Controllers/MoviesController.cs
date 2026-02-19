using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using mission6.Data;
using mission6.Models;

namespace mission6.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext context)
    {
        _context = context;
    }

    private void PopulateRatings()
    {
        ViewBag.Ratings = new List<SelectListItem>
        {
            new("G", "G"),
            new("PG", "PG"),
            new("PG-13", "PG-13"),
            new("R", "R")
        };
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateRatings();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Movie movie)
    {
        PopulateRatings();

        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        return View(movie);
    }
}