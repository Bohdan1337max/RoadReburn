using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using RoadReburn;

const string OpenTabMethod = "Target.createTarget";
const string PageRloadMethod = "Page.reload";
const string ClickButtonMethod = "Runtime.evaluate";
const string WikiUrl = "https://pl.wikipedia.org/wiki/Wikipedia";

JsonSerializerOptions JsonOptions = new JsonSerializerOptions 
{ 
    PropertyNameCaseInsensitive = true, 
};

int _currentId = 0;

using var ws = new ClientWebSocket();

var wsUri = await GetTargetWebSocketUrlAsync();

await ws.ConnectAsync(new Uri(wsUri), CancellationToken.None);

await SendCommandAsync(OpenTabMethod, new TargetParams(WikiUrl) , ws);

Task.Delay(5000).Wait();

var responseString =  await ReceiveFullMessageAsync(ws);
var response = JsonSerializer.Deserialize<WebSocketResponse>(responseString, JsonOptions);

var TargetUri = "ws://localhost:9222/devtools/page/" + response.Result.TargetId;

using var Wikiws = new ClientWebSocket();

await Wikiws.ConnectAsync(new Uri(TargetUri), CancellationToken.None);

await SendCommandAsync(ClickButtonMethod,new EvaluateParams("document.querySelector(\"#skin-client-prefs-vector-feature-custom-font-size > div.vector-menu-content > ul > li > div > form > div:nth-child(1) > label > span\").click()"), Wikiws);
    


async Task<int> SendCommandAsync(string method, object @params, ClientWebSocket socket)
{
    int id = Interlocked.Increment(ref _currentId);
    var command = new
    {
        id = id,
        method =  method,
        @params = @params,
    };
    
    var serializedCommand = JsonSerializer.Serialize(command);
    
    var encodedCommand = Encoding.UTF8.GetBytes(serializedCommand);
    
    await socket.SendAsync(
        new ArraySegment<byte>(encodedCommand),
        WebSocketMessageType.Text,
        endOfMessage: true,
        CancellationToken.None);

    return id;
}

async Task<string?> GetTargetWebSocketUrlAsync()
{
    var client = new HttpClient();
    var Url = "http://localhost:9222/json/version";
    
    var response = client.GetStringAsync(Url).Result;
    
    var target = JsonSerializer.Deserialize<ChromeTarget>(response, JsonOptions);
    
    return target.WebSocketDebuggerUrl;
}

async Task<string> ReceiveFullMessageAsync(ClientWebSocket socket)
{
    using var stream = new MemoryStream();
    var buffer = new ArraySegment<byte>(new byte[1024]);
    WebSocketReceiveResult result;

    do
    {
        result = await socket.ReceiveAsync(buffer, CancellationToken.None);
        stream.Write(buffer.Array, 0, result.Count);
    } while (!result.EndOfMessage);

    return Encoding.UTF8.GetString(stream.ToArray());
}

public record TargetParams(string url);

public record EvaluateParams(string expression);