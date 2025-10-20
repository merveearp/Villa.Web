using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.SubHeaderDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UISubHeader :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly ISubHeaderService _subHeaderService;

        public _UISubHeader(IMapper mapper, ISubHeaderService subHeaderService)
        {
            _mapper = mapper;
            _subHeaderService = subHeaderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _subHeaderService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultSubHeaderDto>>(values);
            return View(mapperValues);
        }
    }
}
