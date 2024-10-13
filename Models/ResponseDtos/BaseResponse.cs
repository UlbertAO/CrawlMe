namespace CrawlMe.Models.ResponseDtos
{
    public class BaseResponse<T>
    {
        public BaseResponse()
        { }
        public BaseResponse(bool IsSuccess, string Message, T Data)
        {
            this.IsSuccess = IsSuccess;
            this.Message = Message;
            this.Data = Data;
        }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
