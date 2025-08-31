using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.DbContext
{
    public class SaveAndWatchDbContext : IdentityDbContext<AppUser,AppRole,int>
    {
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=SaveAndWatchDb;TrustServerCertificate=True;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
			builder.Entity<AppRole>().HasData(
				new AppRole
				{
					Id = 1,
					Name = "Admin",
					NormalizedName = "ADMIN",
					ConcurrencyStamp = Guid.NewGuid().ToString()
				},
				new AppRole
				{
					Id = 2,
					Name = "UserApp",
					NormalizedName = "USERAPP",
					ConcurrencyStamp = Guid.NewGuid().ToString()
				});

            builder.Entity<Menu>().HasData(
               new Menu { Id = 1, Title = "Dashboard", Icon = "nav-icon fas fa-tachometer-alt", AreaName = "admin", ControllerName = "Home", ActionName = "Index" },

               new Menu { Id = 2, Title = "Movies", Icon = "nav-icon fas fa-th", AreaName = "admin", ControllerName = "Movie", ActionName = "Index" },

               new Menu { Id = 3, Title = "Categories", Icon = "nav-icon fas fa-th", AreaName = "admin", ControllerName = "Category", ActionName = "Index" },

               new Menu { Id = 4, Title = "Menu Management", Icon = "nav-icon fas fa-th", AreaName = "admin", ControllerName = "Menu", ActionName = "Index"}
               );

            base.OnModelCreating(builder);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Media> Medias { get; set; }
        public DbSet<MediaType> MediaTypes { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieCategory> MovieCategories { get; set; }
        public DbSet<MovieMedia> MovieMedias { get; set; }
        public DbSet<Menu> Menus { get; set; }
    }
}
