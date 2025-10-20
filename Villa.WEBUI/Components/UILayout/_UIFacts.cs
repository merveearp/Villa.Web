using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.CounterDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIFacts :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly ICounterService _counterService;

        public _UIFacts(IMapper mapper, ICounterService counterService)
        {
            _mapper = mapper;
            _counterService = counterService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _counterService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultCounterDto>>(values);
            return View(mapperValues);
        }
    }
}
