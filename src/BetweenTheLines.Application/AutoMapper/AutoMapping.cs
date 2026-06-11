using AutoMapper;
using BetweenTheLines.Communication.Requests;
using BetweenTheLines.Communication.Responses;
using BetweenTheLines.Domain.Entities;

namespace BetweenTheLines.Application.AutoMapper;
public class AutoMapping : Profile
{
    public AutoMapping()
    {
        EntityToResponse();
        RequestToEntity();
    }

    private void RequestToEntity()
    {
        CreateMap<RequestReadingSheetJson, ReadingSheet>();
        CreateMap<RequestUserJson, User>()
            .ForMember(dest => dest.Password, config => config.Ignore());
    }

    private void EntityToResponse()
    {
        CreateMap<ReadingSheet, ResponseShortReadingSheetsJson>();
        CreateMap<ReadingSheet, ResponseRegisterReadingSheetJson>();
        CreateMap<ReadingSheet, ResponseReadingSheetJson>();
        CreateMap<User, ResponseUserProfileJson>();
    }
}
