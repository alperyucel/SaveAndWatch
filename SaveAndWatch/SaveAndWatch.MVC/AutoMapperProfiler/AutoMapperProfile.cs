using AutoMapper;
using SaveAndWatch.Entity.ApiDTO.Category;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.Entity.ViewModel;

namespace SaveAndWatch.MVC.AutoMapperProfiler
{
	public class AutoMapperProfile : Profile
	{
        public AutoMapperProfile()
        {
			CreateMap<Movie, MovieDTO>().ForMember(des => des.Paths, op => op.MapFrom(x => x.MovieMedias.Select(s => s.Media.Path).ToList())).ForMember(des => des.GSelectedCategoryIds, op=>op.MapFrom(x=>x.MovieCategories.Select(s=>s.CategoryId).ToArray())).ForMember(des => des.SelectedCategoryIds, op => op.MapFrom(x => x.MovieCategories.Select(s => s.CategoryId).ToArray())).ForMember(x=>x.GMovieName,op=>op.MapFrom(x=>x.MovieName)).ForMember(x => x.GMovieDescription, op => op.MapFrom(x => x.MovieDescription)).ForMember(x => x.GId, op => op.MapFrom(x => x.Id)).ReverseMap();

            CreateMap<Movie, AddMovieDTO>().ForMember(des => des.Paths, op => op.MapFrom(x => x.MovieMedias.Select(s => s.Media.Path).ToList())).ForMember(des => des.SelectedCategoryIds, op => op.MapFrom(x => x.MovieCategories.Select(s => s.CategoryId).ToArray())).ForMember(des => des.Categories, op => op.MapFrom(x => x.MovieCategories.Select(s => s.Category).ToList())).ForMember(des => des.CategoriesModel, op => op.MapFrom(x => x.MovieCategories.Select(s => s.Category).ToList())).ReverseMap();

            CreateMap<Category, CategoryDTO>().ReverseMap();

			CreateMap<Favorite, FavoriteDTO>().ForMember(des => des.ImagePath, op => op.MapFrom(x => x.Movie.MovieMedias.Select(s => s.Media.Path).FirstOrDefault())).ForMember(des => des.MovieName, op => op.MapFrom(x => x.Movie.MovieName)).ForMember(des => des.MovieDescription, op => op.MapFrom(x => x.Movie.MovieDescription));

			CreateMap<AppUser, ProfileModel>();
			CreateMap<ProfileModel, AppUser>().ReverseMap();
            CreateMap<Menu, MenuDTO>().ReverseMap();

            //--------------------------------------------------------------------------------------------------
            //Api

            CreateMap<Category, UpdateCategory>().ReverseMap();
            CreateMap<Category, CreateCategory>().ReverseMap();
        }
    }
}
