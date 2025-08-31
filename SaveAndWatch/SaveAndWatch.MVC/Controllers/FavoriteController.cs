using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.MVC.CustomAttributes;

namespace SaveAndWatch.MVC.Controllers
{
	public class FavoriteController : Controller
	{
        IMapper mapper;
        IFavoriteService favoriteService;
        UserManager<AppUser> userManager;
        public FavoriteController(IMapper mapper, IFavoriteService favoriteService, UserManager<AppUser> userManager)
        {
            this.mapper = mapper;
            this.favoriteService = favoriteService;
            this.userManager = userManager;
        }

        [ActiveUser]
        public IActionResult Index()
		{
            if (User.Identity.IsAuthenticated)
            {
                AppUser user = userManager.FindByNameAsync(User.Identity.Name).Result;
				List<FavoriteDTO> favorites = mapper.Map<List<FavoriteDTO>>(favoriteService.GetAll(x => x.AppUserId == user.Id && x.Active == true, includes: "Movie.MovieMedias.Media").Data);
				return View(favorites);
            }
			return View();
		}

        [HttpPost]
        public IActionResult FavoriteAdd(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
				AppUser user = userManager.FindByNameAsync(User.Identity.Name).Result;
				favoriteService.Add(new Favorite { AppUserId = user.Id, MovieId = id });
			}
			 
			return RedirectToAction("Index", "Home");
		}

        public IActionResult DeleteFavorite(int id)
        {
            Favorite favorite = (Favorite)favoriteService.GetById(id).Data;
            favorite.Active = false;
            favoriteService.Delete(favorite);
            return RedirectToAction("Index");
        }
    }
}
