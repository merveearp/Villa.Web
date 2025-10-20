using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.MessageDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIMessage :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IMessageService _messageService;

        public _UIMessage(IMapper mapper, IMessageService messageService)
        {
            _mapper = mapper;
            _messageService = messageService;
        }

        public IViewComponentResult Invoke()
        {
            return View(new CreateMessageDto());
        }
    }
}
