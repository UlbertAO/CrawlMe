namespace CrawlMe.Models.RequestDtos
{
    public class GeneralQueryParams
    {
        public string Url { get; set; }
        public string APIKey { get; set; }
        public bool? CompareWithHttpClient  { get; set; }

    }
}