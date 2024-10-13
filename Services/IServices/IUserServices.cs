using CrawlMe.Models.ResponseDtos;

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
