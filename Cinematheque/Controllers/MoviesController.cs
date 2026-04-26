using System.Threading.Tasks;
using Cinematheque.Interfaces;
using Cinematheque.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cinematheque.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IDirectorService _directorService;

        public MoviesController(IMovieService movieService, IDirectorService directorService)
        {
            _movieService = movieService;
            _directorService = directorService;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return View(movies);
        }

        public async Task<IActionResult> Create()
        {
            var directors = await _directorService.GetAllDirectorsAsync();
            ViewBag.Directors = new SelectList(directors, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,DirectorId")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                await _movieService.AddMovieAsync(movie);
                return RedirectToAction(nameof(Index));
            }
            var directors = await _directorService.GetAllDirectorsAsync();
            ViewBag.Directors = new SelectList(directors, "Id", "Name", movie.DirectorId);
            return View(movie);
        }
    }
}