using SaveAndWatch.Core.DataAccess;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.Abstract
{
    public interface IMovieDAL : IRepository<Movie>
    {
        public bool AddMovie(Movie movie);
        public bool UpdateMovie(Movie movie);
    }
}
