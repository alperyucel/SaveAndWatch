using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.BusinessLogic.Abstract;
using SaveAndWatch.Entity.DTO;

namespace SaveAndWatch.MVC.Areas.Admin.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        IMapper mapper;
        IMenuService menuService;

        public MenuViewComponent(IMenuService menuService, IMapper mapper)
        {
            this.menuService = menuService;
            this.mapper = mapper;
        }

        public IViewComponentResult Invoke()
        {
            return View((mapper.Map<List<MenuDTO>>(menuService.GetAll(x => x.Active == true).Data)).ToList());
        }
    }
}
