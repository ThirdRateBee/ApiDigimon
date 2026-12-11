using System.Text.Json;
using ApiDigimon;

HttpClient client = new HttpClient();
client.BaseAddress = new Uri("https://digi-api.com/api/v1/");
HttpResponseMessage result = client.GetAsync("digimon/169").Result;
Digimon Test = JsonSerializer.Deserialize<Digimon>(result.Content.ReadAsStringAsync().Result);

JsonContent jsonBody = JsonContent.Create<Digimon>(Test);
// HttpResponseMessage result = client.PostAsync("digimon/169", jsonBody).Result;


if (result.StatusCode == System.Net.HttpStatusCode.NotFound)
{
    Console.WriteLine("Not found!");
}
else
{
    Console.WriteLine("Worked!");
}

string jsonText = result.Content.ReadAsStringAsync().Result;
Console.WriteLine(jsonText);

JsonSerializerOptions options = new()
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};

Digimon Someone = JsonSerializer.Deserialize<Digimon>(jsonText, options);

Console.ReadLine();
Console.Clear();


Console.WriteLine(Someone.Name);
Console.WriteLine(Someone.Id);

Console.ReadLine();