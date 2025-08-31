using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.ApiDTO.Category;
using SaveAndWatch.Entity.POCO;

namespace Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        ICategoryService categoryService;
        IMapper mapper;
        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
        }

        [HttpGet("category")]
        public IActionResult GetCategories()
        {
            return Ok(categoryService.GetAll(x => x.Active == true).Data);
        }

        [HttpPost]
        public IActionResult AddCategory(CreateCategory createCategory)
        {
            Category category = mapper.Map<Category>(createCategory);
            categoryService.Add(category);

            return Ok("Kategori başarılı bir şekilde eklendi.");
        }

        [HttpPut]
        public IActionResult UpdateCategory(UpdateCategory updateCategory)
        {
            Category category = mapper.Map<Category>(updateCategory);
            categoryService.Update(category);

            return Ok("Kategori başarılı bir şekilde güncellendi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetCategory(int id)
        {
            Category category = (Category)categoryService.GetById(id).Data;
            if (category.Active == true)
            {
                return Ok(categoryService.GetById(id).Data);
            }
            else
            {
                return BadRequest("Kategori verisi bulunamadı.");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            Category category = (Category)categoryService.GetById(id).Data;
            category.Active = false;

            categoryService.Delete(category);

            return Ok("Kategori başarılı bir şekilde silindi.");
        }
    }
}
