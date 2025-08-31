using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.Concrete.Entityframework
{
    public class EfMovieCategory : EfRepository<MovieCategory>, IMovieCategoryDAL
    {
        public void DeleteMovie(int movieId)
        {
            db.MovieCategories.RemoveRange(db.MovieCategories.Where(x => x.MovieId == movieId).ToList());
            db.SaveChanges();
        }
    }
}
