using CrawlMe.Models.RequestDtos;
using CrawlMe.Models.ResponseDtos;

namespace CrawlMe.Services.IServices
{
    public interface IGeneralService
    {
        Task<BaseResponse<object>> GeneralManager(GeneralQueryParams generalQueryParams);
    }
}
