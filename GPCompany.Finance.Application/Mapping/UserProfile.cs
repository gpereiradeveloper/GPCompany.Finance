using AutoMapper;
using GPCompany.Finance.Application.DTOs.User;
using GPCompany.Finance.Domain.Entities;

namespace GPCompany.Finance.Application.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDTO, User>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(x => x.Id ?? Guid.NewGuid()))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(x => x.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(x => x.Email))
                .ForMember(dest => dest.LastLogin, opt => opt.MapFrom(x => x.LastLogin))
                .ReverseMap()
                ;
                //.ForMember(dest => dest.Id, opt => opt.Ignore());

            //builder.Services.AddAutoMapper(typeof(OrderProfile).Assembly);

        }
    }
}