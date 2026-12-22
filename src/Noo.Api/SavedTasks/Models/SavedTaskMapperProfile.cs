using AutoMapper;
using Noo.Api.Core.Utils.AutoMapper;
using Noo.Api.SavedTasks.DTO;

namespace Noo.Api.SavedTasks.Models;

[AutoMapperProfile]
public class SavedTaskMapperProfile : Profile
{
    public SavedTaskMapperProfile()
    {
        CreateMap<SavedTaskModel, SavedTaskDTO>()
            .ForMember(dest => dest.WorkId, opt => opt.MapFrom(src => src.Task.WorkId))
            .ForMember(dest => dest.Work, opt => opt.MapFrom(src => src.Task.Work));
    }
}
