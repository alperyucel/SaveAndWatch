using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.POCO
{
    public class AppUser : IdentityUser<int>
    {
        public virtual ICollection<Favorite> Favorites { get; set; }
    }
}
