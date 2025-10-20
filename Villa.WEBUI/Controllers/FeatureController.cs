using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.FeatureDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class FeatureController : Controller
    {
        private readonly IFeatureService _featureService;
        private readonly IMapper _mapper;

        public FeatureController(IFeatureService featureService, IMapper mapper)
        {
            _featureService = featureService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _featureService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultFeatureDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteFeature(ObjectId id)
        {
            await _featureService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateFeature()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateFeature(CreateFeatureDto createFeatureDto)
        {
            var mapperValue = _mapper.Map<Feature>(createFeatureDto);
            await _featureService.TCreateAsync(mapperValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateFeature(ObjectId id)
        {
            var value = await _featureService.TGetByIdAsync(id);
            var mapperValue= _mapper.Map<UpdateFeatureDto>(value);
            return View(mapperValue);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {
            var mapperValue = _mapper.Map<Feature>(updateFeatureDto);
            await _featureService.TUpdateAsync(mapperValue);
            return RedirectToAction("Index");   
        }
    }
}
