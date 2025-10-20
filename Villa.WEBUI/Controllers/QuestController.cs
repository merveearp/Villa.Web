using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.BusinessLayer.Validators;
using Villa.DtoLayer.Dtos.DealDtos;
using Villa.DtoLayer.Dtos.QuestDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class QuestController : Controller
    {
        private readonly IQuestService _questService;
        private readonly IMapper _mapper;

        public QuestController(IQuestService questService, IMapper mapper)
        {
            _questService = questService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _questService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultQuestDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteQuest(ObjectId id)
        {
            await _questService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateQuest()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateQuest(CreateQuestDto createQuestDto)
        {
            ModelState.Clear();
            var mapperValue = _mapper.Map<Quest>(createQuestDto);
            var validator = new QuestValidator();
            var result =  validator.Validate(mapperValue);
            if(!result.IsValid)
            {
                result.Errors.ForEach(x =>
                {
                    ModelState.AddModelError(x.PropertyName,x.ErrorMessage);
                });
                return View();
            }
            await _questService.TCreateAsync(mapperValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateQuest(ObjectId id)
        {
            var value = await _questService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateQuestDto>(value);
            return View(mapperValue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuest(UpdateQuestDto updateQuestDto)
        {
            var value = _mapper.Map<Quest>(updateQuestDto);
            await _questService.TUpdateAsync(value);
            return RedirectToAction("Index");
        }
    }
}
