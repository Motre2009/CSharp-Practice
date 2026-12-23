using HtmlAgilityPack;
using System.Net.Http;
using System.Text;

namespace ClientRequest;

public class HttpClientRequest
{
    public static async Task StartClient()
    { 
        Console.Write("What do you want to find? ");
        string? ask = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ask)) return;

        Console.WriteLine("Which engines do you want to use?");
        Console.WriteLine("1. Bing");
        Console.WriteLine("2. DuckDuckGo");
        Console.WriteLine("Type 'all' to search in both engines.");
        string? engineChoice = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(engineChoice)) return;

        string query = Uri.EscapeDataString(ask);

        var selectedEngines = new List<string>();
        if (engineChoice == "1" || engineChoice?.ToLower() == "all") selectedEngines.Add("Bing");
        if (engineChoice == "2" || engineChoice?.ToLower() == "all") selectedEngines.Add("DuckDuckGo");

        try
        {
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");

            var tasks = selectedEngines.Select(engine => SearchInEngine(client, engine, query));
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
        }
    }

    private static async Task SearchInEngine(HttpClient client, string engine, string query, int maxResults = 5)
    {
        var searchEngines = new Dictionary<string, string>
        {
            { "Bing", $"https://www.bing.com/search?q={query}" },
            { "DuckDuckGo", $"https://duckduckgo.com/html/?q={query}" }
        };

        string url = searchEngines[engine];

        HttpResponseMessage response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        string html = await response.Content.ReadAsStringAsync();

        HtmlDocument doc = new HtmlDocument();
        doc.LoadHtml(html);

        string xpath = engine == "Bing" ? "//li[@class='b_algo']//h2/a" : "//a[@class='result__a']";
        var results = doc.DocumentNode.SelectNodes(xpath);

        Console.WriteLine($"\n--- Results from {engine} ---\n");

        if (results == null || results.Count == 0)
        {
            Console.WriteLine("Not found");
            return;
        }

        int count = 0;
        foreach (var item in results)
        {
            if (count >= maxResults) break;

            string href = item.GetAttributeValue("href", "");
            string realUrl = href;

            if (href.StartsWith("/ck/a?"))
            {
                int uIndex = href.IndexOf("u=");
                if (uIndex > 0)
                {
                    realUrl = href.Substring(uIndex + 2);
                    int ampIndex = realUrl.IndexOf('&');
                    if (ampIndex > 0) realUrl = realUrl.Substring(0, ampIndex);

                    realUrl = Uri.UnescapeDataString(realUrl);
                }
            }

            string title = HtmlEntity.DeEntitize(item.InnerText.Trim());
            Console.WriteLine($"{title}\n{realUrl}\n");

            count++;
        }
    }
}
