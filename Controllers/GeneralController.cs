using CrawlMe.Models.RequestDtos;
using CrawlMe.Models.ResponseDtos;
using CrawlMe.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CrawlMe.Controllers
{
    public class GeneralController
    {
        private readonly ILogger<GeneralController> _logger;
        private readonly IGeneralService _generalService;

        public GeneralController(ILogger<GeneralController> logger, IGeneralService generalService)
        {
            _logger = logger;
            _generalService = generalService;
        }

        [Function("CrawlMe")]
        public async  Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
        {
            var queryParams = JsonConvert.SerializeObject(req.Query.ToDictionary(q => q.Key, q => q.Value.ToString()));
            var generalQueryParams = JsonConvert.DeserializeObject<GeneralQueryParams>(queryParams);

            var response = await _generalService.GeneralManager(generalQueryParams);
            if (response.Data == null)
            {
                return new BadRequestObjectResult(response);
            }
            else
            {
                return new OkObjectResult(response);
            }
        }
    }
}
