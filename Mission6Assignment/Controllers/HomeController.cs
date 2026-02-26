using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6Assignment.Models;

namespace Mission6Assignment.Controllers;

public class HomeController : Controller
{
    private MovieFormContext _context;

    public HomeController(MovieFormContext temp)
    {
        _context = temp;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult About()
    {
        return View();
    }

    // get route for MovieForm. Pass in a new instance of the MovieForm
    [HttpGet]
    public IActionResult MovieForm()
    {
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("MovieForm", new MovieForm());
    }
    
    // post route for MovieForm. Check to make sure entered info is valid. If so, save changes. If not, send them back
    [HttpPost]
    public IActionResult MovieForm(MovieForm response)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();

            return View("Confirmation", response);
        }
        else
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
            
            return View("MovieForm", response);
        }
    }
    
    // route for MovieList. Send data from the database to the view
    public IActionResult MovieList()
    {
        var movies = _context.Movies
            .Include(x => x.Category)
            .OrderBy(x => x.MovieId)
            .ToList();

        return View("MovieList", movies);
    }

    // get route for Edit view. Get the MovieId to identify the Movie to edit
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var recordToEdit = _context.Movies
            .Single(x => x.MovieId == id);
        
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("MovieForm", recordToEdit);
    }
    
    // post route for Edit view. Save changes to the database and send back to the MovieList view
    [HttpPost]
    public IActionResult Edit(MovieForm updatedInfo)
    {
        _context.Update(updatedInfo);
        _context.SaveChanges();
        return RedirectToAction("MovieList");
    }
    
    // get route for Delete view. Get the MovieId to identify the Movie to delete
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Movies
            .Single(x => x.MovieId == id);

        return View(recordToDelete);
    }

    // post route for Delete view. Remove record and save database changes
    [HttpPost]
    public IActionResult Delete(MovieForm movie)
    {
        _context.Movies.Remove(movie);
        _context.SaveChanges();

        return RedirectToAction("MovieList");
    }
    
}