using MSPCS.AMF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using FluorineFx;
using MSPCS.Extensions;
using System.Security.Cryptography;
using MSPCS.AMF.Checksum;

var server = new HttpServer("http://localhost:8002");

#region ServerRoutes
server.Map("/", async (context) =>
{
    await Task.CompletedTask;
    var htmlContent = "<html><head><title>Joe Mama</title></head><body><h1>Welcome to your everlasting doom!</h1></body></html>";
    return HttpResponse.CreateTextResponse(htmlContent, HttpStatusCode.OK);
});

server.Map("/msp/enc/", async (context) =>
{
    if(context.Request.HttpMethod != HttpMethod.Post.Method.ToUpper() || context.Request.ContentType != "application/json")
        return HttpResponse.CreateTextResponse(JsonConvert.SerializeObject(new { responseCode = 999, message = "Invalid format." }), HttpStatusCode.InternalServerError, "application/json");

    JToken? jsonData = JToken.Parse(await new StreamReader(context.Request.InputStream).ReadToEndAsync());

    if(jsonData.Type == JTokenType.Object && (JObject?)jsonData["Headers"] is not null && (int?)jsonData["Type"] is not null && jsonData["Body"] is not null)
    {
        ChecksumCalculator calc = new();
        DesouAMFClient amfClient = new(AMFEnums.EncodingVersion.AMF3, jsonData["Method"]?.ToString());

        switch((int?)jsonData["Type"])
        {
            case 0: // Request
                amfClient.AddHeader("sessionID", false, Base64.Encode(SHA256.HashData(Encoding.UTF8.GetBytes((new Random().Next() * int.MaxValue).ToString()))));

                if(((JObject?)jsonData["Headers"])?["Checksum"]?.Value<bool>() == true)
                    amfClient.AddHeader("id", false, calc.createChecksum([jsonData["Body"]]));

                amfClient.AddHeader("needClassName", false, true);
                return HttpResponse.CreateBytesResponse(amfClient.EncodeFromJsonObj(jsonData["Body"], AMFEnums.RemotingType.Request), HttpStatusCode.OK, "application/x-amf");

            case 1: // Response
                amfClient.AddHeader("RequestPersistentHeader", true, new ASObject { { "name", "DSId" }, { "mustUnderstand", false }, { "data", Guid.NewGuid().ToString() } });

                if(((JObject?)jsonData["Headers"])?["Checksum"]?.Value<bool>() == true && ((JObject?)jsonData["Headers"])?["Ticket"]?.Value<string?>() is not null)
                    amfClient.AddHeader("hashContent", true, calc.createChecksum([new TicketHeader(((JObject?)jsonData["Headers"])?["Ticket"]?.Value<string>()), jsonData["Body"]]));

                return HttpResponse.CreateBytesResponse(amfClient.EncodeFromJsonObj(jsonData["Body"], AMFEnums.RemotingType.Response), HttpStatusCode.OK, "application/x-amf");

            default:
                break;
        }
    }

    return HttpResponse.CreateTextResponse(JsonConvert.SerializeObject(new { responseCode = 997, message = "Invalid completely." }), HttpStatusCode.InternalServerError);
});
#endregion

// Start server & stop it when console closes
await server.StartAsync();
await server.StopAsync();

#region HttpStuff
public record HttpServer(string UrlPrefix)
{
    private readonly HttpListener _listener = new();
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, Func<HttpContext, Task<HttpResponse>>> _requestHandlers = new();

    public void Map(string path, Func<HttpContext, Task<HttpResponse>> handler)
    {
        if (!path.StartsWith('/'))
            throw new ArgumentException("Path must start with /");

        _listener.Prefixes.Add(UrlPrefix + path);
        _requestHandlers[path] = handler;
        Console.WriteLine($"[!] Added path '{path}' for listening");
    }

    public async Task StartAsync()
    {
        _listener.Start();
        while (_listener.IsListening)
        {
            var context = await _listener.GetContextAsync();
            _ = HandleRequestAsync(context);
        }
    }

    public async Task StopAsync()
    {
        _listener.Stop();
        _listener.Close();
        await Task.CompletedTask;
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        string? url = request.Url?.LocalPath;

        try
        {
            if (_requestHandlers.TryGetValue(url, out var handler))
            {
                var httpContext = new HttpContext(request, response);
                var httpResponse = await handler(httpContext);
                await httpResponse.SendAsync(response);
            }
            else
            {
                response.StatusCode = (int)HttpStatusCode.NotFound;
                response.Close();
            }
        }
        catch (Exception)
        {
            response.StatusCode = (int)HttpStatusCode.InternalServerError;
            response.Close();
        }
    }
}

public record HttpContext(HttpListenerRequest Request, HttpListenerResponse Response);

public record HttpResponse(object? Content, HttpStatusCode StatusCode, string ContentType)
{
    public async Task SendAsync(HttpListenerResponse response)
    {
        response.StatusCode = (int)StatusCode;
        response.ContentType = ContentType;

        if(Content is null)
        {
            response.Close();
            return;
        }

        byte[] buffer = Content is string ? Encoding.UTF8.GetBytes((string)Content) : (byte[])Content;
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
        response.Close();
    }

    public static HttpResponse CreateTextResponse(object? content, HttpStatusCode statusCode = HttpStatusCode.OK, string contentType = "text/html")
        => new(content, statusCode, contentType);

    public static HttpResponse CreateBytesResponse(object? content, HttpStatusCode statusCode = HttpStatusCode.OK, string contentType = "text/html")
        => new(content, statusCode, contentType);
}
#endregion