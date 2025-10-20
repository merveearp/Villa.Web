using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.DealDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIDeal :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IDealService _dealService;

        public _UIDeal(IMapper mapper, IDealService dealService)
        {
            _mapper = mapper;
            _dealService = dealService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _dealService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultDealDto>>(values);
            return View(mapperValues);
        }
    }
}
