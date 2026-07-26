using System.Diagnostics;
using System.Net;
using System.Text;

namespace pst.Core;

public class HttpEngine
{
    private readonly HttpClient _client;

    public HttpEngine(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
    }

    public async Task<ResponseModel> ExecuteAsync(RequestModel request)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri))
            {
                stopwatch.Stop();
                return new ResponseModel
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Headers = new Dictionary<string, string>(),
                    Body = $"[Client Error]: Invalid URI target '{request.Url}'. Please check for typos (e.g. extra colons instead of slashes).",
                    ElapsedTime = stopwatch.Elapsed
                };
            }

            using var httpRequest = new HttpRequestMessage(request.Method, uri);

            foreach (var (key, value) in request.Headers)
            {
                httpRequest.Headers.TryAddWithoutValidation(key, value);
            }

            if (!string.IsNullOrEmpty(request.Body) &&
                (request.Method == HttpMethod.Post || request.Method == HttpMethod.Put || request.Method == HttpMethod.Patch))
            {
                httpRequest.Content = new StringContent(request.Body, Encoding.UTF8, "application/json");
            }

            var httpResponse = await _client.SendAsync(httpRequest);
            stopwatch.Stop();

            var responseBody = await httpResponse.Content.ReadAsStringAsync();
            var responseHeaders = httpResponse.Headers
                .Concat(httpResponse.Content.Headers)
                .ToDictionary(h => h.Key, h => string.Join(", ", h.Value));

            return new ResponseModel
            {
                StatusCode = httpResponse.StatusCode,
                Headers = responseHeaders,
                Body = responseBody,
                ElapsedTime = stopwatch.Elapsed
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new ResponseModel
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Headers = new Dictionary<string, string>(),
                Body = $"[Error]: {ex.Message}",
                ElapsedTime = stopwatch.Elapsed
            };
        }
    }
}
