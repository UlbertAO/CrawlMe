using Azure.Data.Tables;
using CrawlMe.Models.ResponseDtos;
using CrawlMe.Models.Entities;
using CrawlMe.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace CrawlMe.Services
{
    public class UserServices : IUserServices
    {
        private readonly TableClient _tableClient;
        private readonly IMapper _mapper;
        private readonly int partitionKey = (int)UserRole.User;

        public UserServices(TableServiceClient tableServiceClient, IMapper mapper)
        {
            _tableClient = tableServiceClient.GetTableClient(TableName.user.ToString());
            _mapper = mapper;
        }

        public async Task<List<UserResDto>> GetAllUsers()
        {
            var users = new List<UserResDto>();
            var result = _tableClient.QueryAsync<User>();
            await foreach (var item in result)
            {
                users.Add(_mapper.Map<UserResDto>(item));
            }
            return users;
        }

        public async Task<UserResDto> GetUserById(string id)
        {
            try
            {
                var result = await _tableClient.GetEntityAsync<User>(partitionKey.ToString(), id);

                var user = _mapper.Map<UserResDto>(result.Value);
                return user;
            }
            catch (Azure.RequestFailedException ex)
            {
                return null;
            }
        }

        public async Task<bool> AddUser(UserResDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            var result = await _tableClient.AddEntityAsync(user);
            if (result.IsError)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public async Task<bool?> DeleteUser(string id)
        {
            try
            {
                var result = await _tableClient.DeleteEntityAsync(partitionKey.ToString(), id);
                return !result.IsError;
            }
            catch (Azure.RequestFailedException ex)
            {
                return null;
            }
        }

        public async Task<bool?> UpdateUser(string id, UserResDto userDto)
        {
            try
            {
                var userData = await _tableClient.GetEntityAsync<User>(partitionKey.ToString(), id);
                userData.Value.FirstName = !string.IsNullOrEmpty(userDto.FirstName) ? userDto.FirstName : userData.Value.FirstName;
                userData.Value.LastName = !string.IsNullOrEmpty(userDto.LastName) ? userDto.LastName : userData.Value.LastName;
                userData.Value.Email = !string.IsNullOrEmpty(userDto.Email) ? userDto.Email : userData.Value.Email;
                userData.Value.PhoneNumber = !string.IsNullOrEmpty(userDto.PhoneNumber) ? userDto.PhoneNumber : userData.Value.PhoneNumber;

                var result = await _tableClient.UpdateEntityAsync<User>(userData, userData.Value.ETag);

                return !result.IsError;

            }
            catch (Azure.RequestFailedException ex)
            {
                return null;
            }
        }
    }
}
