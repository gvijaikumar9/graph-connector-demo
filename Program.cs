using Azure.Core;
using Azure.Identity;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

// ---- fill these three in, then run. Do not commit real values. ----
const string tenantId     = "YOUR_TENANT_ID";
const string clientId     = "YOUR_CLIENT_ID";
const string clientSecret = "YOUR_CLIENT_SECRET";

const string connectionId = "fndemo01";   // letters and numbers only, 3 to 32 characters

// ---- get an app-only token ----
var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
var token = (await credential.GetTokenAsync(
    new TokenRequestContext(new[] { "https://graph.microsoft.com/.default" }))).Token;

var http = new HttpClient { BaseAddress = new Uri("https://graph.microsoft.com/v1.0/") };
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
Console.WriteLine("Got a token.");

// ---- 1. create the connection ----
await Send(HttpMethod.Post, "external/connections", new
{
    id          = connectionId,
    name        = "Five Number Demo",
    description = "A minimal demo connector"
}, "Connection created.");

// ---- 2. register the schema (this is the slow step) ----
var schemaResponse = await http.PostAsync($"external/connections/{connectionId}/schema", Json(new
{
    baseType = "microsoft.graph.externalItem",
    properties = new object[]
    {
        new { name = "title", type = "String", isSearchable = true, isRetrievable = true, labels = new[] { "title" } },
        new { name = "url",   type = "String", isRetrievable = true, labels = new[] { "url" } }
    }
}));
Console.WriteLine($"{(int)schemaResponse.StatusCode} schema call returned.");
if (schemaResponse.Headers.Location is null)
{
    Console.WriteLine(await schemaResponse.Content.ReadAsStringAsync());
    return;
}

var operationUrl = schemaResponse.Headers.Location.ToString();
while (true)
{
    await Task.Delay(TimeSpan.FromSeconds(30));
    var body   = await http.GetStringAsync(operationUrl);
    var status = JsonDocument.Parse(body).RootElement.GetProperty("status").GetString();
    Console.WriteLine($"  schema status: {status}");
    if (status is "completed" or "failed") break;
}

// ---- 3. push one item ----
await Send(HttpMethod.Put, $"external/connections/{connectionId}/items/item1", new
{
    acl = new[] { new { type = "everyone", value = "everyone", accessType = "grant" } },
    properties = new { title = "Welcome to Five Number", url = "https://contoso.example/welcome" },
    content = new { value = "This is the body text Microsoft Search will index.", type = "text" }
}, "Item pushed.");

Console.WriteLine("Done. Give it a few minutes, then search for the item.");

// ---- helpers ----
StringContent Json(object body) =>
    new(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

async Task Send(HttpMethod method, string path, object body, string ok)
{
    var request  = new HttpRequestMessage(method, path) { Content = Json(body) };
    var response = await http.SendAsync(request);
    Console.WriteLine(response.IsSuccessStatusCode
        ? $"{(int)response.StatusCode} {ok}"
        : $"{(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
}
