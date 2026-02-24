using AutoMapper;
using userManagament_Domain.Dto;
using userManagament_Domain.Entity;

namespace UserManagament.Config
{
    public class MapperConf : Profile
    {
        public MapperConf()
        {
            CreateMap<User, UserDto>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Name, y => y.MapFrom(z => z.Name))
                .ForMember(x => x.Email, y => y.MapFrom(z => z.Email))
                .ReverseMap();
            CreateMap<Tasks, TaskDto>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Title, y => y.MapFrom(z => z.Title))
                .ForMember(x => x.Status, y => y.MapFrom(z => z.Status.ToString()));
            CreateMap<TaskDto, Tasks>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Title, y => y.MapFrom(z => z.Title))
                .ForMember(x => x.Status, y => y.MapFrom(z => z.Status))
                .ForMember(x => x.UserId, y => y.MapFrom(z => z.User.Id))
                .ForMember(x => x.User,  y => y.MapFrom(z => (User?)null));
        }

    }
}
