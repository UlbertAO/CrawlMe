using CrawlMe.Models.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrawlMe.Services.IServices
{
    public interface IUserServices
    {
        Task<List<UserResDto>> GetAllUsers();
        Task<UserResDto> GetUserById(string id);
        Task<bool> AddUser(UserResDto user);
        Task<bool?> DeleteUser(string id);
        Task<bool?> UpdateUser(string id, UserResDto user);
    }
}
