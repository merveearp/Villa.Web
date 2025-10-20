using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.QuestDtos;

namespace Villa.WEBUI.Components.UILayout
{
    public class _UIQuest :ViewComponent
    {
        private readonly IQuestService _questService;
        private readonly IMapper _mapper;

        public _UIQuest(IQuestService questService, IMapper mapper)
        {
            _questService = questService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _questService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultQuestDto>>(values);
            return View(mapperValues);
        }
    }
}
