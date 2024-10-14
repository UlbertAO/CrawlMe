using CrawlMe.Models.RequestDtos;
using CrawlMe.Models.ResponseDtos;
using CrawlMe.Services.IServices;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;


namespace CrawlMe.Services
{
    public class GeneralService : IGeneralService
    {
        private readonly ILogger<GeneralService> _logger;

        private readonly IUserServices _userService;

        public GeneralService(ILogger<GeneralService> logger, IUserServices userService)
        {
            _logger = logger;
            _userService = userService;
        }

        public async Task<BaseResponse<object>> GeneralManager(GeneralQueryParams generalQueryParams)
        {
            //1. validation
            var response = new BaseResponse<object>();

            var userDetails = await _userService.GetUserById(generalQueryParams.APIKey);
            if (userDetails == null)
            {
                string message = "API key does not have matching user details";
                response = new BaseResponse<object>(false, message, null);
                _logger.LogError(message);
                return response;
            }
            string decodedUrl = Uri.UnescapeDataString(generalQueryParams.Url);

            if (Uri.IsWellFormedUriString(decodedUrl, UriKind.Absolute))
            {
                Uri uri = new Uri(decodedUrl);

                if (!uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
                {
                    string message = "URL should be of HTTPS schema";
                    response = new BaseResponse<object>(false, message, null);
                    _logger.LogError(message);
                    return response;
                }
            }
            else
            {
                string message = "URL is not wellformed";
                response = new BaseResponse<object>(false, message, null);
                _logger.LogError(message);
                return response;
            }

            //2.Action+Result
            if (generalQueryParams.CompareWithHttpClient.HasValue && generalQueryParams.CompareWithHttpClient.Value)
            {
                try
                {
                    var httpClientResponse = await GetPageContentHttpClient(generalQueryParams);
                    var playwrightResponse = await GetPageContentPlaywright(generalQueryParams);

                    string message = "successfully extracted page content";

                    return new BaseResponse<object>(true, message, new
                    {
                        playwrightContentLength = playwrightResponse?.Data?.Length??null,
                        httpClientContentLength = httpClientResponse?.Data?.Length??null,
                        content = new
                        {
                            playwrightResponse = playwrightResponse?.Data??null,
                            httpClientResponse = httpClientResponse?.Data??null
                        }

                    });
                }
                catch (Exception ex)
                {
                    string message = ex.Message;
                    response = new BaseResponse<object>(false, message, null);
                    _logger.LogError(message);
                    return response;
                }
            }
            else
            {
                var result = await GetPageContentPlaywright(generalQueryParams);
                response = new BaseResponse<object>(result.IsSuccess, result.Message, result.Data);
                return response;
            }
        }

        private async Task<BaseResponse<string>> GetPageContentPlaywright(GeneralQueryParams generalQueryParams)
        {
            var response = new BaseResponse<string>();

            try
            {
                // Use Playwright to load the page
                using var playwright = await Playwright.CreateAsync();
                var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
                var context = await browser.NewContextAsync();
                var page = await context.NewPageAsync();

                // Set the required request headers
                await page.SetExtraHTTPHeadersAsync(getReqHeaders());

                // Navigate to the URL and wait for the content to load
                await page.GotoAsync(generalQueryParams.Url, new PageGotoOptions { WaitUntil = WaitUntilState.Load });

                // Get the page content (fully rendered HTML including dynamically loaded content)
                var content = await page.ContentAsync();

                // Close the browser
                await browser.CloseAsync();
                string message = "successfully extracted page contentusing playwright";
                _logger.LogInformation(message);
                response = new BaseResponse<string>(true, message, content);
                return response;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                response = new BaseResponse<string>(false, message, null);
                _logger.LogError(message);
                return response;
            }

        }

        private async Task<BaseResponse<string>> GetPageContentHttpClient(GeneralQueryParams generalQueryParams)
        {
            var response = new BaseResponse<string>();
            try
            {
                using (var httpClient = new HttpClient())
                {
                    foreach (var header in getReqHeaders())
                    {
                        httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                    }
                    var clientResponse = await httpClient.GetAsync(generalQueryParams.Url);
                    clientResponse.EnsureSuccessStatusCode();
                    var content = await clientResponse.Content.ReadAsStringAsync();

                    string message = "successfully extracted page content using HttpClient";
                    _logger.LogInformation(message);
                    response = new BaseResponse<string>(true, message, content);
                    return response;

                }
            }
            catch (HttpRequestException ex)
            {
                string message = ex.Message;
                response = new BaseResponse<string>(false, message, null);
                _logger.LogError(message);
                return response;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                response = new BaseResponse<string>(false, message, null);
                _logger.LogError(message);
                return response;
            }
        }

        private Dictionary<string, string> getReqHeaders()
        {
            return (new()
            {
                { "accept", "*/*" },
                { "accept-encoding", "gzip, deflate, br, zstd" },
                { "accept-language", "en-GB,en;q=0.9,en-US;q=0.8" },
                { "sec-ch-ua", $"\"Microsoft Edge\";v=\"129\", \"Not=A?Brand\";v=\"8\", \"Chromium\";v=\"129\"" },
                { "sec-ch-ua-platform", $"\"Windows\"" },
                { "sec-fetch-dest", "document" },
                { "sec-fetch-mode", "navigate" },
                { "user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/129.0.0.0 Safari/537.36 Edg/129.0.0.0" },
            });
        }
    }
}
