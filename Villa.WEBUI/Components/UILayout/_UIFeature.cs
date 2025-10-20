using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.FeatureDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIFeature :ViewComponent
    {
        private readonly IFeatureService _featureService;
        private readonly IMapper _mapper;

        public _UIFeature(IFeatureService featureService, IMapper mapper)
        {
            _featureService = featureService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _featureService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultFeatureDto>>(values);
            return View(mapperValues);
        }
    }
}
