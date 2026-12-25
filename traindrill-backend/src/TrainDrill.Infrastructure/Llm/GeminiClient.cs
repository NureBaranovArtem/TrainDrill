using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TrainDrill.Application.Abstractions;

namespace TrainDrill.Infrastructure.Llm;

public sealed class GeminiOptions
{
    public string? ApiKey { get; set; }
    public string? Model { get; set; }
}

internal sealed class GeminiClient(HttpClient http, IOptions<GeminiOptions> options) : ILlmClient
{
    public async Task<string?> GenerateAsync(string instructions, string input, CancellationToken ct)
    {
        var (apiKey, model) = (options.Value.ApiKey, options.Value.Model);
        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(model))
        {
            return null;
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{Uri.EscapeDataString(model)}:generateContent");
        request.Headers.Add("x-goog-api-key", apiKey);
        request.Content = JsonContent.Create(new
        {
            systemInstruction = new { parts = new[] { new { text = instructions } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = input } } } },

            // At the default thinking level the answer often takes longer than the timeout.
            generationConfig = new { thinkingConfig = new { thinkingLevel = "low" } }
        });

        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        return ReadText(body);
    }

    private static string ReadText(JsonElement body)
    {
        if (!body.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException("Gemini returned no answer.");
        }

        var candidate = candidates[0];
        var finishReason = candidate.TryGetProperty("finishReason", out var reason) ? reason.GetString() : null;
        if (finishReason != "STOP")
        {
            throw new InvalidOperationException($"Gemini stopped early: {finishReason}.");
        }

        var parts = candidate.GetProperty("content").GetProperty("parts").EnumerateArray();
        return string.Concat(parts.Select(p => p.TryGetProperty("text", out var text) ? text.GetString() : null));
    }
}
