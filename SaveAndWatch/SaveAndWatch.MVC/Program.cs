using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.BusinessLogic.Concrete;
using SaveAndWatch.BusinessLogic.DependencyResolver;
using SaveAndWatch.BusinessLogic.ValidationRules;
using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.DataAccess.Concrete.Entityframework;
using SaveAndWatch.DataAccess.DbContext;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.MVC.AutoMapperProfiler;
using SaveAndWatch.MVC.Services;
namespace SaveAndWatch.MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddHttpClient();

            builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });

            //builder.Services.AddScoped<ICategoryDAL, EfCategory>();
            //         builder.Services.AddScoped<IFavoriteDAL, EfFavorite>();
            //         builder.Services.AddScoped<ILogDAL, EfLog>();
            //         builder.Services.AddScoped<ILogTypeDAL, EfLogType>();
            //         builder.Services.AddScoped<IMediaDAL, EfMedia>();
            //         builder.Services.AddScoped<IMediaTypeDAL, EfMediaType>();
            //         builder.Services.AddScoped<IMovieDAL, EfMovie>();
            //         builder.Services.AddScoped<IMovieCategoryDAL, EfMovieCategory>();
            //         builder.Services.AddScoped<IMovieMediaDAL, EfMovieMedia>();

            //         builder.Services.AddScoped<ICategoryService, CategoryManager>();
            //         builder.Services.AddScoped<IFavoriteService, FavoriteManager>();
            //         builder.Services.AddScoped<ILogService, LogManager>();
            //         builder.Services.AddScoped<ILogTypeService, LogTypeManager>();
            //         builder.Services.AddScoped<IMediaService, MediaManager>();
            //         builder.Services.AddScoped<IMediaTypeService, MediaTypeManager>();
            //         builder.Services.AddScoped<IMovieService, MovieManager>();
            //         builder.Services.AddScoped<IMovieCategoryService, MovieCategoryManager>();
            //         builder.Services.AddScoped<IMovieMediaService, MovieMediaManager>();
            //         builder.Services.AddDbContext<SaveAndWatchDbContext>();

            builder.Services.AddBusinessService();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddHttpClient();

            builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

            builder.Services.AddIdentity<AppUser, AppRole>(x =>
            {
                x.User.RequireUniqueEmail = true;
                x.Password.RequiredLength = 3;
                x.Password.RequireNonAlphanumeric = false;
                x.Password.RequireUppercase = false;
                x.Password.RequireLowercase = false;
                x.Password.RequireDigit = false;
                x.SignIn.RequireConfirmedEmail = true;

            }).AddEntityFrameworkStores<SaveAndWatchDbContext>().AddDefaultTokenProviders();

            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(40);
                options.Lockout.AllowedForNewUsers = true;

            });

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddHttpClient<ApiService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7073");
            });

            builder.Services.AddDbContext<SaveAndWatchDbContext>();
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();
			builder.Services.AddValidatorsFromAssemblyContaining<CategoryDTOValidationRule>();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();
            //app.UseMiddleware<SessionCheckMiddleware>();

            app.MapAreaControllerRoute(
                areaName: "Admin",
                name: "Admin",
                pattern: "admin/{controller=Home}/{action=Index}/{id?}"
                );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

			app.Run();
        }
    }
}
