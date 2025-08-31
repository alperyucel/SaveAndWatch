using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.Concrete.Entityframework
{
    public class EfMovieMedia : EfRepository<MovieMedia>, IMovieMediaDAL
    {
        public void DeleteMedia(int movieId)
        {
            db.MovieMedias.RemoveRange(db.MovieMedias.Where(x => x.MovieId == movieId).ToList());
            db.SaveChanges();
        }
    }
}
