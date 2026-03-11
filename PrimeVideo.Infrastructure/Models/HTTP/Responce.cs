using System.Net;

namespace PrimeVideo.Infrastructure.Models.HTTP
{
    public class Response<T>
    {
        public Response()
        {
            TraceId = Guid.NewGuid().ToString();
            Date = DateTime.UtcNow;
        }

        public string TraceId { get; private set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public DateTime Date { get; private set; }
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    }
}