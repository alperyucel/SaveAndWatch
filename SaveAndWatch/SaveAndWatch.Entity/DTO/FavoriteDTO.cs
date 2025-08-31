using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.DTO
{
	public class FavoriteDTO
	{
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieName { get; set; }
        public string MovieDescription { get; set; }
        public string ImagePath { get; set; }
    }
}
