using SaveAndWatch.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.POCO
{
    public class Favorite : BaseEntity
    {
        public int AppUserId { get; set; }
        public int MovieId { get; set; }

        public virtual Movie Movie { get; set; }
        public virtual AppUser AppUser { get; set; }
    }
}
