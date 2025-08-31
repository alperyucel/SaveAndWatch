using Microsoft.AspNetCore.Mvc.Rendering;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.DTO
{
	public class MovieDTO
	{
		public int Id { get; set; }
		public string MovieName { get; set; }
		public string MovieDescription { get; set; }
		public List<string> Paths { get; set; }

        public int GId { get; set; }
        public string GMovieName { get; set; }
        public string GMovieDescription { get; set; }
        public List<string> GPaths { get; set; }

        public int[] SelectedCategoryIds { get; set; }
        public int[] GSelectedCategoryIds { get; set; }
        public List<SelectListItem> Categories { get; set; }

        public List<Category> CategoriesModel { get; set; }
    }
}
