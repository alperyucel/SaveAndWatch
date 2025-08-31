using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.MVC.CustomAttributes;

namespace SaveAndWatch.MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [ActiveUser]
    //[Authorize(Roles = "Admin")]
    public class MovieController : Controller
    {
        IMapper mapper;
        IMovieService movieService;
        ICategoryService categoryService;
        IMovieCategoryService movieCategoryService;
        IMovieMediaService movieMediaService;
        IMediaService mediaService;
        public MovieController(IMovieService movieService, IMapper mapper, ICategoryService categoryService, IMovieCategoryService movieCategoryService, IMovieMediaService movieMediaService, IMediaService mediaService)
        {
            this.movieService = movieService;
            this.mapper = mapper;
            this.categoryService = categoryService;
            this.movieCategoryService = movieCategoryService;
            this.movieMediaService = movieMediaService;
            this.mediaService = mediaService;
        }

        public IActionResult Index()
        {
            MovieDTO movie = new MovieDTO();
            movie.Categories = mapper.Map<List<CategoryDTO>>(categoryService.GetAll(x => x.Active == true).Data).Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = x.CategoryName, Value = x.Id.ToString() }).ToList();
            return View(movie);
        }

        public JsonResult GetMovies()
        {
            return Json(new { data = mapper.Map<List<MovieDTO>>(movieService.GetAll(x => x.Active == true, includes: "MovieMedias.Media").Data) });
        }

        //[Authorize(Roles = "MovieEkleme")]
        public JsonResult AddMovie(AddMovieDTO movieDTO, List<IFormFile> files)
        {
            Movie movie = mapper.Map<Movie>(movieDTO);

            movieService.AddMovie(movie);

            Movie saveMovie = ((List<Movie>)movieService.GetAll(x => x.MovieName == movieDTO.MovieName && x.Active == true).Data).FirstOrDefault();

            for (int i = 0; i < movieDTO.SelectedCategoryIds.Length; i++)
            {
                movieCategoryService.Add(new MovieCategory { MovieId = saveMovie.Id, CategoryId = movieDTO.SelectedCategoryIds[i] });
            }


            for (int i = 0; i < files.Count; i++)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "medias", files[i].FileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    files[i].CopyTo(stream);
                    int mediaId = (int)mediaService.MediaAdd(new Media { Path = Path.Combine("/medias", files[i].FileName), MediaTypeId = 1 }).Data;

                    movieMediaService.Add(new MovieMedia { MediaId = mediaId, MovieId = saveMovie.Id });

                }
            }

            return Json(new { result = true, message = "Movie Başarılı Bir Şekilde Eklendi" });
        }


        public JsonResult GetMovie(int id)
        {
            return Json(new
            {
                result = true,
                data = mapper.Map<MovieDTO>(((List<Movie>)movieService.GetAll(x => x.Id == id && x.Active == true, includes:
            new string[] { "MovieCategories", "MovieMedias.Media" }).Data).FirstOrDefault())
            });
        }
        public JsonResult DeleteMovie(int id)
        {
            Movie movie = (Movie)movieService.GetById(id).Data;
            movie.Active = false;
            movieService.Delete(movie);
            return Json(new { result = true, message = "Movie Başarılı Bir Şekilde Silindi" });
        }
        public JsonResult UpdateMovie(MovieDTO movieDTO, List<IFormFile> files)
        {
            Movie movie = mapper.Map<Movie>(movieDTO);

            movieService.UpdateMovie(movie);

            movieCategoryService.DeleteMovie(movie.Id);

            for (int i = 0; i < movieDTO.GSelectedCategoryIds.Length; i++)
            {
                movieCategoryService.Add(new MovieCategory { MovieId = movie.Id, CategoryId = movieDTO.GSelectedCategoryIds[i] });
            }

            // Medya silme işlemi kaldırıldı, sadece yeni dosya varsa ekle
            if (files != null && files.Count > 0)
            {
                foreach (var file in files)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "medias", uniqueFileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    int mediaId = (int)mediaService.MediaAdd(new Media
                    {
                        Path = Path.Combine("/medias", uniqueFileName),
                        MediaTypeId = 1
                    }).Data;

                    movieMediaService.Add(new MovieMedia { MediaId = mediaId, MovieId = movie.Id });
                }
            }

            return Json(new { result = true, message = "Movie Başarılı Bir Şekilde Güncellendi" });
        }
    }
}
