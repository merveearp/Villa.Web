using AutoMapper;
using Villa.DtoLayer.Dtos.BannerDtos;
using Villa.DtoLayer.Dtos.ContactDtos;
using Villa.DtoLayer.Dtos.CounterDtos;
using Villa.DtoLayer.Dtos.DealDtos;
using Villa.DtoLayer.Dtos.FeatureDtos;
using Villa.DtoLayer.Dtos.MessageDtos;
using Villa.DtoLayer.Dtos.ProductDtos;
using Villa.DtoLayer.Dtos.QuestDtos;
using Villa.DtoLayer.Dtos.SubHeaderDtos;
using Villa.DtoLayer.Dtos.VideoDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Mapping
{
    public class GeneralMapping :Profile
    {
        public GeneralMapping()
        {
            CreateMap<ResultBannerDto, Banner>().ReverseMap();
            CreateMap<CreateBannerDto, Banner>().ReverseMap();
            CreateMap<UpdateBannerDto, Banner>().ReverseMap();

            CreateMap<UpdateContactDto, Contact>().ReverseMap();
            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<ResultContactDto, Contact>().ReverseMap();

            CreateMap<ResultCounterDto, Counter>().ReverseMap();
            CreateMap<UpdateCounterDto, Counter>().ReverseMap();
            CreateMap<CreateCounterDto, Counter>().ReverseMap();

            CreateMap<CreateMessageDto, Message>().ReverseMap();
            CreateMap<UpdateMessageDto, Message>().ReverseMap();
            CreateMap<ResultMessageDto, Message>().ReverseMap();

            CreateMap<ResultDealDto , Deal>().ReverseMap();
            CreateMap<CreateDealDto , Deal>().ReverseMap();
            CreateMap<UpdateDealDto , Deal>().ReverseMap();

            CreateMap<ResultProductDto , Product>().ReverseMap();
            CreateMap<UpdateProductDto , Product>().ReverseMap();
            CreateMap<CreateProductDto , Product>().ReverseMap();

            CreateMap<ResultFeatureDto , Feature>().ReverseMap();
            CreateMap<CreateFeatureDto , Feature>().ReverseMap();
            CreateMap<UpdateFeatureDto , Feature>().ReverseMap();

            CreateMap<ResultQuestDto , Quest>().ReverseMap();
            CreateMap<CreateQuestDto , Quest>().ReverseMap();
            CreateMap<UpdateQuestDto , Quest>().ReverseMap();

            CreateMap<ResultVideoDto  , Video>().ReverseMap();
            CreateMap<UpdateVideoDto  , Video>().ReverseMap();
            CreateMap<CreateVideoDto  , Video>().ReverseMap();

            CreateMap<ResultSubHeaderDto, SubHeader>().ReverseMap();
            CreateMap<UpdateSubHeaderDto, SubHeader>().ReverseMap();
            CreateMap<CreateSubHeaderDto, SubHeader>().ReverseMap();
        }
    }
}
