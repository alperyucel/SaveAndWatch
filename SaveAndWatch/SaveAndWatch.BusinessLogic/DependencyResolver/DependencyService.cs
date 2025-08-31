using Microsoft.Extensions.DependencyInjection;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.BusinessLogic.Concrete;
using SaveAndWatch.Core.Utility;
using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.DataAccess.Concrete.Entityframework;
using SaveAndWatch.DataAccess.DbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.BusinessLogic.DependencyResolver
{
    public static class DependencyService
    {
        public static IServiceCollection AddBusinessService(this IServiceCollection services)
        {
            services.AddScoped<ICategoryDAL, EfCategory>();
            services.AddScoped<IFavoriteDAL, EfFavorite>();
            services.AddScoped<ILogDAL, EfLog>();
            services.AddScoped<ILogTypeDAL, EfLogType>();
            services.AddScoped<IMediaDAL, EfMedia>();
            services.AddScoped<IMediaTypeDAL, EfMediaType>();
            services.AddScoped<IMovieDAL, EfMovie>();
            services.AddScoped<IMovieCategoryDAL, EfMovieCategory>();
            services.AddScoped<IMovieMediaDAL, EfMovieMedia>();
            services.AddScoped<IMenuDAL, EfMenu>();

            services.AddScoped<ICategoryService, CategoryManager>();
            services.AddScoped<IFavoriteService, FavoriteManager>();
            services.AddScoped<ILogService, LogManager>();
            services.AddScoped<ILogTypeService, LogTypeManager>();
            services.AddScoped<IMediaService, MediaManager>();
            services.AddScoped<IMediaTypeService, MediaTypeManager>();
            services.AddScoped<IMovieService, MovieManager>();
            services.AddScoped<IMovieCategoryService, MovieCategoryManager>();
            services.AddScoped<IMovieMediaService, MovieMediaManager>();
            services.AddScoped<IMenuService, MenuManager>();

            services.AddDbContext<SaveAndWatchDbContext>();

            services.AddSingleton<EmailService>();
            return services;
        }
    }
}
