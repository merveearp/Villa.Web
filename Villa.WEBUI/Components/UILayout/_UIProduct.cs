using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.ProductDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIProduct :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IProductService _productService;

        public _UIProduct(IMapper mapper, IProductService productService)
        {
            _mapper = mapper;
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _productService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultProductDto>>(values);
            return View(mapperValues);
        }
    }
}
