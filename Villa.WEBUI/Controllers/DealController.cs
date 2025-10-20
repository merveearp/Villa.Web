using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.DealDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class DealController : Controller
    {
        private readonly IDealService _dealService;
        private readonly IMapper _mapper;

        public DealController(IDealService dealService, IMapper mapper)
        {
            _dealService = dealService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _dealService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultDealDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteDeal(ObjectId id)
        {
            await _dealService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateDeal()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateDeal(CreateDealDto createDealDto)
        {
            var mapperValue = _mapper.Map<Deal>(createDealDto);
            await _dealService.TCreateAsync(mapperValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDeal(ObjectId id)
        {
            var value= await _dealService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateDealDto>(value);
            return View(mapperValue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDeal(UpdateDealDto updateDealDto)
        {
            var value = _mapper.Map<Deal>(updateDealDto);
            await _dealService.TUpdateAsync(value);
            return RedirectToAction("Index");
        }
    }
}
