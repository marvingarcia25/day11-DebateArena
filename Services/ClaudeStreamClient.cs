using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace DebateArena.Services;

public class ClaudeStreamClient
{
    private readonly IHttpClientFactory _factory;
    private readonly string? _apiKey;
    private const string Model = "claude-haiku-4-5-20251001";

    public ClaudeStreamClient(IConfiguration config, IHttpClientFactory factory)
    {
        _factory = factory;
        _apiKey = config["Anthropic:ApiKey"];
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string systemPrompt,
        IEnumerable<object> messages,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            yield return "[stub — set Anthropic:ApiKey in appsettings]";
            yield break;
        }

        var payload = JsonSerializer.Serialize(new
        {
            model = Model,
            max_tokens = 150,
            stream = true,
            system = systemPrompt,
            messages
        });

        var req = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
        req.Headers.Add("x-api-key", _apiKey);
        req.Headers.Add("anthropic-version", "2023-06-01");

        var http = _factory.CreateClient();
        using var res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        res.EnsureSuccessStatusCode();

        using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            ct.ThrowIfCancellationRequested();
            var line = await reader.ReadLineAsync(ct);
            if (line is null || !line.StartsWith("data: ")) continue;
            var data = line[6..];
            if (data == "[DONE]") break;

            using var doc = JsonDocument.Parse(data);
            var root = doc.RootElement;
            if (root.GetProperty("type").GetString() != "content_block_delta") continue;
            var delta = root.GetProperty("delta");
            if (delta.GetProperty("type").GetString() != "text_delta") continue;
            if (!delta.TryGetProperty("text", out var textEl)) continue;
            var text = textEl.GetString();
            if (!string.IsNullOrEmpty(text)) yield return text;
        }
    }
}
