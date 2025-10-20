using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.VideoDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIVideo :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IVideoService _videoService;

        public _UIVideo(IMapper mapper, IVideoService videoService)
        {
            _mapper = mapper;
            _videoService = videoService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _videoService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultVideoDto>>(values);
            return View(mapperValues);
        }
    }
}
