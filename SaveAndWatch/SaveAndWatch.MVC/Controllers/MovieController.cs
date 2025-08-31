using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.Entity.POCO;

namespace SaveAndWatch.MVC.Controllers
{
	public class MovieController : Controller
	{
		IMovieService movieService;
		IMapper mapper;
		private readonly ICategoryService categoryService;
		public MovieController(IMovieService movieService, IMapper mapper, ICategoryService categoryService)
        {
			this.movieService = movieService;
			this.mapper = mapper;
			this.categoryService = categoryService;
        }
        public IActionResult Index()
		{
			List<MovieDTO> movieDtoList = mapper.Map<List<MovieDTO>>(movieService.GetAll(includes: "MovieMedias.Media").Data);
			return View(movieDtoList);
		}
		public IActionResult Detail(int id)
		{
			MovieDTO movie = mapper.Map<MovieDTO>(((List<Movie>)movieService.GetAll(expression: x => x.Id == id, includes: "MovieMedias.Media").Data).FirstOrDefault());
			return View(movie);
		}

		public IActionResult MovieByCategory(int id)
		{
			List<MovieDTO> movieDtoList = mapper.Map<List<MovieDTO>>(((List<Movie>)movieService
		.GetAll(includes: new string[] { "MovieMedias.Media", "MovieCategories" }).Data)
		.Where(x => x.MovieCategories.Any(x => x.CategoryId == id)));

			var categoryResult = categoryService.GetById(id);

			if (categoryResult != null && categoryResult.Data != null)
			{
				var category = categoryResult.Data as Category; 
				if (category != null)
				{
					ViewBag.CategoryName = category.CategoryName;
				}
				else
				{
					ViewBag.CategoryName = "Kategori bulunamadı";
				}
			}
			else
			{
				ViewBag.CategoryName = "Kategori bulunamadı";
			}

			return View(movieDtoList);
		}
	}
}
