using AutoMapper;
using Meter_Management_System.Dtos.MeterDTOs;
using Meter_Management_System.Models;

namespace Meter_Management_System.Mappers
{
    public class MeterProfile : Profile
    {
        public MeterProfile()
        {
            CreateMap<Meter, MeterReadDTO>()
    .ForMember(dest => dest.Status,
        opt => opt.MapFrom(src => src.Status.ToString()))
    .ForMember(dest => dest.AssignedToUserName,
        opt => opt.MapFrom(src =>
            (src.AssignedToUser != null)
            ? src.AssignedToUser.FullName
            : "Not Assigned"));


            CreateMap<MeterCreateDTO, Meter>();


            CreateMap<MeterUpdateDTO, Meter>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            
        }
    }
}
