using Microsoft.AspNetCore.Mvc.Rendering;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.Entity.DTO
{
    public class AddMovieDTO
    {
        public string MovieName { get; set; }
        public string MovieDescription { get; set; }
        public List<string> Paths { get; set; }

        public int[]? SelectedCategoryIds { get; set; }
        public List<SelectListItem> Categories { get; set; }

        public List<Category> CategoriesModel { get; set; }
    }
}
