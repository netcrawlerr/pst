using System.Net;

namespace pst.Core;

public class ResponseModel
{
    public HttpStatusCode StatusCode { get; set; }
    public int StatusCodeInt => (int)StatusCode;
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = string.Empty;
    public TimeSpan ElapsedTime { get; set; }
    public bool IsSuccess => StatusCodeInt is >= 200 and < 300;
}
