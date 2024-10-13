using CrawlMe.Models.RequestDtos;
using CrawlMe.Models.ResponseDtos;

namespace CrawlMe.Services.IServices
{
    public interface IGeneralService
    {
        Task<BaseResponse<string>> GetPageContent(GeneralQueryParams generalQueryParams);
    }
}
