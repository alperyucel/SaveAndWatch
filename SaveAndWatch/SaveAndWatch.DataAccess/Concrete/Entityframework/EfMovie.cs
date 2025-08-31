using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.Concrete.Entityframework
{
    public class EfMovie :EfRepository<Movie> ,IMovieDAL
    {
        public bool AddMovie(Movie movie)
        {
            db.Add(movie);
            return db.SaveChanges() > 0 ? true : false;
        }

        public bool UpdateMovie(Movie movie)
        {
            Movie existingMovie = db.Movies.Find(movie.Id);
            if (existingMovie != null)
            {
                existingMovie.MovieName = movie.MovieName;
                existingMovie.MovieDescription = movie.MovieDescription;
                db.SaveChanges();
            }

            return true;

        }
    }
}
