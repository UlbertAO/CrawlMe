using AutoMapper;
using CrawlMe.Models.Entities;
using CrawlMe.Models.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
