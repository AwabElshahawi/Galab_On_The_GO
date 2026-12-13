using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Galab;

internal sealed class Cafeteria : IDisposable
{
    readonly HttpClient http = new(new SocketsHttpHandler
    {
        UseCookies = true,
        CookieContainer = new CookieContainer(),
        AllowAutoRedirect = false,
        UseProxy = false
    })
    { Timeout = TimeSpan.FromSeconds(12) };
    Uri? endpoint;
    public async Task Pair(string link)
    {
        if (!Uri.TryCreate(link.Trim(), UriKind.Absolute, out var url) || url.Scheme != "http" ||
            url.HostNameType != UriHostNameType.IPv4 || url.UserInfo != "" || url.Fragment != "" ||
            !Regex.IsMatch(url.PathAndQuery, @"^/join/[A-Fa-f0-9]{32}$"))
            throw new Exception("Paste the complete Phones link, including /join/ and the code.");
        var ip = IPAddress.Parse(url.Host).GetAddressBytes();
        if (!(ip[0] == 10 || ip[0] == 192 && ip[1] == 168 || ip[0] == 172 && ip[1] >= 16 && ip[1] <= 31))
            throw new Exception("Use the Windows private Wi-Fi address.");
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Accept.ParseAdd("application/json");
        using var res = await http.SendAsync(req);
        if (!res.IsSuccessStatusCode) throw new Exception("This link has expired. Copy the current link from Phones.");
        if (res.Content.Headers.ContentType?.MediaType != "application/json" ||
           JsonNode.Parse(await res.Content.ReadAsStringAsync())?["galab"]?.ToString() != "3")
            throw new Exception("Start the updated Windows version of Galab Orders first.");
        endpoint = new Uri(url, "/api/");
    }
    public async Task<JsonNode> Send(params (string key, string value)[] fields)
    {
        var data = new JsonObject();
        string action = "dashboard";
        foreach (var field in fields)
        {
            if (field.key == "action") action = field.value;
            else data[field.key] = field.value;
        }
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(endpoint!, action));
        request.Headers.TryAddWithoutValidation("Origin", endpoint!.GetLeftPart(UriPartial.Authority));
        request.Content = new StringContent(data.ToJsonString(), Encoding.UTF8, "application/json");
        using var res = await http.SendAsync(request);
        if (!res.IsSuccessStatusCode) throw new Exception("Connection expired. Reconnect using Phones and check My orders.");
        var result = JsonNode.Parse(await res.Content.ReadAsStringAsync())!;
        if (result["error"] != null) throw new Exception(result["error"]!.ToString());
        return result;
    }
    public void Dispose() => http.Dispose();
}

internal sealed record Line(string Name, int Item, int Qty, decimal Price)
{
    public JsonObject Payload() => new() { ["Item"] = Item, ["Qty"] = Qty, ["Price"] = Price };
}
internal sealed class Bag
{
    public List<Line> Items { get; } = new();
    public decimal Total => Items.Sum(x => x.Qty * x.Price);
    public DateTime Due = DateTime.Now.AddMinutes(20);
    string? previous;
    string? token;
    public async Task<string> Checkout(Cafeteria api)
    {
        if (Items.Count == 0) throw new Exception("Choose a meal first.");
        var due = Due.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        var cart = new JsonArray(Items.Select(i => (JsonNode)i.Payload()).ToArray()).ToJsonString();
        if (previous != cart + due) { previous = cart + due; token = Guid.NewGuid().ToString(); }
        var response = await api.Send(("action", "order"), ("due", due), ("cart", cart), ("requestId", token!));
        var ticket = response["orderId"]?.ToString() ?? throw new Exception("Check My orders before trying again.");
        Items.Clear(); previous = null; Due = DateTime.Now.AddMinutes(20);
        return ticket;
    }
}
