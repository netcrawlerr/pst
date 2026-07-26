using System.Text;

namespace pst.Core;

public static class CurlExporter
{
    public static string ToCurl(RequestModel request)
    {
        var sb = new StringBuilder();
        sb.Append($"curl -X {request.Method.Method} \"{request.Url}\"");

        foreach (var (key, value) in request.Headers)
        {
            sb.Append($" \\\n  -H \"{key}: {value}\"");
        }

        if (!string.IsNullOrWhiteSpace(request.Body) && 
            (request.Method == HttpMethod.Post || request.Method == HttpMethod.Put || request.Method == HttpMethod.Patch))
        {
            var escapedBody = request.Body.Replace("\"", "\\\"");
            sb.Append($" \\\n  -d \"{escapedBody}\"");
        }

        return sb.ToString();
    }
}