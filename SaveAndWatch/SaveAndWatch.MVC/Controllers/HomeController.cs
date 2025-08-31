using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.MVC.Models;
using System.Diagnostics;

namespace SaveAndWatch.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        IMapper mapper;
        IMovieService movieService;
 
        public HomeController(ILogger<HomeController> logger, IMapper mapper, IMovieService movieService)
        {
            _logger = logger;
            this.mapper = mapper;
            this.movieService = movieService;
        }

        public IActionResult Index()
        {
			List<MovieDTO> movies = mapper.Map<List<MovieDTO>>((List<Movie>)movieService.GetAll(x => x.Active == true, includes: "MovieMedias.Media").Data).Take(4).ToList();
            return View(movies);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
