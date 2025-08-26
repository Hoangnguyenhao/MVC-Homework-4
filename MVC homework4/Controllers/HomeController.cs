using Microsoft.AspNetCore.Mvc;
using MvcMovies.Models;

namespace MvcMovies.Controllers
{
    public class HomeController : Controller
    {
        private readonly List<Movie> _movies = new()
        {
            new Movie
            {
                Id = 1,
                Title = "The Childe",
                ShortDescription = "Neo-noir action thriller about a boxer caught in a deadly chase.",
                Director = "Park Hoon-jung",
                ImageUrl = "/images/thechilde.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=Z-7tW_fvRHY",
                WatchUrl = "https://www.koreanfilm.or.kr",
                Price = 4.99m,
                ReleaseYear = 2023
            },
            new Movie
            {
                Id = 2,
                Title = "Phantom",
                ShortDescription = "Spy action thriller set in Japanese-occupied Korea.",
                Director = "Lee Hae-young",
                ImageUrl = "/images/phantom.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=g7uNchCwZzQ",
                WatchUrl = "https://www.koreanfilm.or.kr",
                Price = 5.49m,
                ReleaseYear = 2023
            },
            new Movie
            {
                Id = 3,
                Title = "The Roundup: Punishment",
                ShortDescription = "Detective Ma Seok-do hunts cyber criminals in Vietnam.",
                Director = "Heo Myung-haeng",
                ImageUrl = "/images/roundup4.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=Rj9Gg5Evv8Y",
                WatchUrl = "https://www.koreanfilm.or.kr",
                Price = 6.99m,
                ReleaseYear = 2024
            },
            new Movie
            {
                Id = 4,
                Title = "I, the Executioner",
                ShortDescription = "Veteran detective chases a ruthless serial killer.",
                Director = "Ryoo Seung-wan",
                ImageUrl = "/images/executioner.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=pSx0Wg7-j24",
                WatchUrl = "https://www.koreanfilm.or.kr",
                Price = 6.49m,
                ReleaseYear = 2024
            },
            new Movie
            {
                Id = 5,
                Title = "Uprising",
                ShortDescription = "Historical action film about rebels rising against tyranny.",
                Director = "Kim Sang-man",
                ImageUrl = "/images/uprising.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=FScsJylV7xY",
                WatchUrl = "https://www.koreanfilm.or.kr",
                Price = 7.99m,
                ReleaseYear = 2024
            }
        };

        public IActionResult Index()
        {
            var movies = _movies.OrderByDescending(m => m.ReleaseYear).ToList();
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }
    }
}
