using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.DealDtos;
using Villa.DtoLayer.Dtos.VideoDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class VideoController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IVideoService _videoService;

        public VideoController(IMapper mapper, IVideoService videoService)
        {
            _mapper = mapper;
            _videoService = videoService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _videoService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultVideoDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteVideo(ObjectId id)
        {
            await _videoService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateVideo()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateVideo(CreateVideoDto createVideoDto)
        {
            var mapperValue = _mapper.Map<Video>(createVideoDto);
            await _videoService.TCreateAsync(mapperValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateVideo(ObjectId id)
        {
            var value = await _videoService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateVideoDto>(value);
            return View(mapperValue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateVideo(UpdateVideoDto updateVideoDto)
        {
            var value = _mapper.Map<Video>(updateVideoDto);
            await _videoService.TUpdateAsync(value);
            return RedirectToAction("Index");
        }
    }
}
