using AutoMapper;
using CrawlMe.Models.Entities;
using CrawlMe.Models.ResponseDtos;

namespace CrawlMe.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResDto>()
                .ForMember(dest=>dest.UserId,opt=>opt.MapFrom(src=>src.RowKey));
            CreateMap<UserResDto,User>()
                .ForMember(dest=>dest.PartitionKey,opt=> opt.MapFrom(src => (int) UserRole.User))
                .ForMember(dest=>dest.RowKey,opt=> opt.MapFrom(src => Guid.NewGuid().ToString()));
        }
    }
}
