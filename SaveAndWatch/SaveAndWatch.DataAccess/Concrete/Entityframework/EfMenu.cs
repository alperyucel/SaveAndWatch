using SaveAndWatch.Core.DataAccess;
using SaveAndWatch.DataAccess.Abstract;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.Concrete.Entityframework
{
    public class EfMenu : EfRepository<Menu>,IMenuDAL
    {
    }
}
