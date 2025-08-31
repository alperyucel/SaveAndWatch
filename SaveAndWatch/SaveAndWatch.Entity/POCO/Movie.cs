using SaveAndWatch.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.POCO
{
    public class Movie : BaseEntity
    {
        public string MovieName { get; set; }
        public string MovieDescription { get; set; }

        public virtual ICollection<MovieCategory> MovieCategories { get; set; }
        public virtual ICollection<MovieMedia> MovieMedias { get; set; }
        public virtual ICollection<Favorite> Favorites { get; set; }
    }
}
