using SaveAndWatch.Core.BusinessLogic;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.BusinessLogic.Abstract
{
    public interface IMovieCategoryService : IGenericService<MovieCategory>
    {
        EntityResult DeleteMovie(int movieId);
    }
}
