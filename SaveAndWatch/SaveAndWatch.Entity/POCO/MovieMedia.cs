using SaveAndWatch.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.POCO
{
    public class MovieMedia : IBaseEntity
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int MediaId { get; set; }

        public virtual Media Media { get; set; }
        public virtual Movie Movie { get; set; }
    }
}
