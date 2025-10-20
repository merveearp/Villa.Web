using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.ContactDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIContact :ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IContactService _contactService;

        public _UIContact(IMapper mapper, IContactService contactService)
        {
            _mapper = mapper;
            _contactService = contactService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _contactService.TGetListAsync();
            var mapperValue = _mapper.Map<List<ResultContactDto>>(values);
            return View(mapperValue);
        }
    }
}
