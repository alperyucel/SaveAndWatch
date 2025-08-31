using SaveAndWatch.DataAccess.DbContext;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.FakeData
{
    public class Dummy
    {
        static SaveAndWatchDbContext db = new SaveAndWatchDbContext();

        static void CategoryAdd()
        {
            List<Category> categories = new List<Category>()
            {
                new Category { CategoryName = "Horror", CategoryDescription="Korku türündeki filmler yer almaktadır."},
                new Category { CategoryName = "Action", CategoryDescription="Aksiyon türündeki filmler yer almaktadır."},
                new Category { CategoryName = "Comedy", CategoryDescription="Komedi türündeki filmler yer almaktadır."},
                new Category { CategoryName = "Romantic", CategoryDescription="Romantik türündeki filmler yer almaktadır."},
                new Category { CategoryName = "Dram", CategoryDescription="Dram türündeki filmler yer almaktadır."},
                new Category { CategoryName = "Science Fiction", CategoryDescription="Bilim Kurgu türündeki filmler yer almaktadır."}
            };
            db.Categories.AddRange(categories);
            db.SaveChanges();
        }

        static void MoviesAdd()
        {
            var categories = db.Categories.ToList();

            List<Movie> movies = new List<Movie>()
    {
        new Movie
        {
            MovieName = "Interstellar",
            MovieDescription = "2014 yapımı bilim kurgu filmidir.",
            MovieCategories = new List<MovieCategory>
            {
                new MovieCategory
                {
                    CategoryId = categories.First(c => c.CategoryName == "Science Fiction").Id
                }
            }
        },
        new Movie
        {
            MovieName = "Kolpaçino",
            MovieDescription = "Komedi türünde çok sevilen bir filmdir.",
            MovieCategories = new List<MovieCategory>
            {
                new MovieCategory
                {
                    CategoryId = categories.First(c => c.CategoryName == "Comedy").Id
                }
            }
        },
        new Movie
        {
            MovieName = "GORA",
            MovieDescription = "Komedi türünde çok sevilen bir filmdir.",
            MovieCategories = new List<MovieCategory>
            {
                new MovieCategory
                {
                    CategoryId = categories.First(c => c.CategoryName == "Comedy").Id
                }
            }
        },
        new Movie
        {
            MovieName = "Paranormal Aktivite 2",
            MovieDescription = "Korku türünde çok sevilen bir filmdir.",
            MovieCategories = new List<MovieCategory>
            {
                new MovieCategory
                {
                    CategoryId = categories.First(c => c.CategoryName == "Horror").Id
                }
            }
        },
        new Movie
        {
            MovieName = "Piyanist",
            MovieDescription = "Dram türünde çok sevilen bir filmdir.",
            MovieCategories = new List<MovieCategory>
            {
                new MovieCategory
                {
                    CategoryId = categories.First(c => c.CategoryName == "Dram").Id
                }
            }
        }
    };

            db.Movies.AddRange(movies);
            db.SaveChanges();
        }

        public static void DataAdd()
        {
            CategoryAdd();
            MoviesAdd();
        }
    }
}
