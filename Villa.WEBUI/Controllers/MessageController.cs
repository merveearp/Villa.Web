using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.MessageDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class MessageController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly IMapper _mapper;

        public MessageController(IMessageService messageService, IMapper mapper)
        {
            _messageService = messageService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _messageService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultMessageDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteMessage(ObjectId id)
        {
            await _messageService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateMessageDto createMessageDto)
        {
            var mapperValue = _mapper.Map<Message>(createMessageDto);
            mapperValue.MessageDate = DateTime.Now; 
            await _messageService.TCreateAsync(mapperValue);
            return RedirectToAction("Index","Default");
        }

        [HttpGet]
        public async Task<IActionResult>MessageDetail(ObjectId id)
        {
            var value = await _messageService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateMessageDto>(value);
            return View(mapperValue);
            
        }


    }
}
