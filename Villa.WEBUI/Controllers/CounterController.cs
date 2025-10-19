using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.CounterDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class CounterController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ICounterService _counterService;

        public CounterController(IMapper mapper, ICounterService counterService)
        {
            _mapper = mapper;
            _counterService = counterService;
        }

        public async Task<IActionResult> Index()
        {
            var values =  await _counterService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultCounterDto>>(values);
            return View(mapperValues);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCounter()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCounter(CreateCounterDto createCounterDto)
        {
            var value = _mapper.Map<Counter>(createCounterDto);
            await _counterService.TCreateAsync(value);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> UpdateCounter(ObjectId id)
        {
            var value = await _counterService.TGetByIdAsync(id);
            var mapperValue= _mapper.Map<UpdateCounterDto>(value);
            return View(mapperValue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCounter(UpdateCounterDto updateCounterDto)
        {
            var value = _mapper.Map<Counter>(updateCounterDto);
            await _counterService.TUpdateAsync(value);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteCounter(ObjectId id)
        {
            await _counterService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

    }
}
