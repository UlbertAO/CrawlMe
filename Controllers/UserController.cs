using CrawlMe.Models.ResponseDtos;
using CrawlMe.Services;
using CrawlMe.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CrawlMe.Controllers
{
    public class UserController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserServices _userService;

        public UserController(ILogger<UserController> logger, IUserServices userService)
        {
            _logger = logger;
            _userService = userService;
        }

        [Function("GetAllUsers")]
        public async Task<IActionResult> RunGetAll([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            var resData = await _userService.GetAllUsers();
            var response = new BaseResponse<List<UserResDto>>(true, "", resData);
            return new OkObjectResult(response);
        }

        [Function("GetUserById")]
        public async Task<IActionResult> RunGetById([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            string id = req.Query["id"];

            if (string.IsNullOrEmpty(id))
            {
                return new BadRequestObjectResult(new BaseResponse<string>(false, "Missing 'id' parameter.", null));
            }

            var resData = await _userService.GetUserById(id);
            if (resData == null)
            {
                return new BadRequestObjectResult(new BaseResponse<string>(false, "User Not found", null));
            }
            else
            {
                var response = new BaseResponse<UserResDto>(true, "", resData);
                return new OkObjectResult(response);
            }
        }

        [Function("AddUser")]
        public async Task<IActionResult> RunAdd([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
        {
            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var userDto = JsonConvert.DeserializeObject<UserResDto>(requestBody);

                if (userDto == null)
                {
                    return new BadRequestObjectResult(new BaseResponse<string>(false, "Invalid user data.", null));
                }
                var resData = await _userService.AddUser(userDto);
                if (resData)
                {
                    return new OkObjectResult(new BaseResponse<bool>(true, "User added successfully!", resData));
                }
                else
                {
                    return new ObjectResult(new BaseResponse<string>(false, "User NOT added", null));
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError($"Error deserializing request body: {ex.Message}");
                return new BadRequestObjectResult(new BaseResponse<string>(false, "Invalid JSON format.", null));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error: {ex.Message}");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        [Function("RemoveUserById")]
        public async Task<IActionResult> RunRemoveById([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            string id = req.Query["id"];

            if (string.IsNullOrEmpty(id))
            {
                return new BadRequestObjectResult(new BaseResponse<string>(false, "Missing 'id' parameter.", null));
            }

            var resData = await _userService.DeleteUser(id);
            if (!resData.HasValue || !resData.Value)
            {
                return new BadRequestObjectResult(new BaseResponse<string>(false, "User Not found", null));
            }
            else
            {
                var response = new BaseResponse<bool>(resData.Value, resData.Value ? "User Removed" : "User Not found", resData.Value);
                return new OkObjectResult(response);
            }
        }

        [Function("UpdateUser")]
        public async Task<IActionResult> RunUpdate([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
        {
            try
            {
                string id = req.Query["id"];

                if (string.IsNullOrEmpty(id))
                {
                    return new BadRequestObjectResult(new BaseResponse<string>(false, "Missing 'id' parameter.", null));
                }

                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var userDto = JsonConvert.DeserializeObject<UserResDto>(requestBody);

                if (userDto == null)
                {
                    return new BadRequestObjectResult(new BaseResponse<string>(false, "Invalid user data.", null));
                }
                var resData = await _userService.UpdateUser(id, userDto);
                if (resData.HasValue)
                {
                    return new OkObjectResult(new BaseResponse<bool>(resData.Value, resData.Value ? "User updated successfully!" : "Something Went Wrong while updating", resData.Value));
                }
                else
                {
                    return new BadRequestObjectResult(new BaseResponse<string>(false, "User Not found", null));
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError($"Error deserializing request body: {ex.Message}");
                return new BadRequestObjectResult(new BaseResponse<string>(false, "Invalid JSON format.", null));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error: {ex.Message}");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }


    }
}
