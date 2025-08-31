using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;
using SaveAndWatch.MVC.Services;

namespace SaveAndWatch.MVC.ViewComponents
{
	public class CategoryViewComponent : ViewComponent
	{
		ICategoryService categoryService;
		IMapper mapper;
		IHttpContextAccessor httpContextAccessor;
		ApiService apiService;
		public CategoryViewComponent(ICategoryService categoryService, IMapper mapper, IHttpContextAccessor httpContextAccessor, ApiService apiService)
		{
			this.categoryService = categoryService;
			this.mapper = mapper;
			this.httpContextAccessor = httpContextAccessor;
			this.apiService = apiService;
		}
		public IViewComponentResult Invoke()
		{
			List<CategoryDTO> categories =  mapper.Map<List<CategoryDTO>>(categoryService.GetAll().Data);

			//try
			//{
			//	string json = apiService.MakeApiRequest("/api/Category/category");
			//	var category = JsonConvert.DeserializeObject<List<CategoryDTO>>(json);
			//	return View(category);
			//}
			//catch (Exception)
			//{

			//	return View(new List<CategoryDTO>());
			//}
			return View(categories);
		}
    }
}
