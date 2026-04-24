using Microsoft.AspNetCore.WebUtilities;

namespace GhidraMCP.Services;

/// <summary>
/// Typed HTTP client for communicating with the Ghidra server.
/// </summary>
public class GhidraClient : IGhidraClient
{
    private readonly HttpClient _httpClient;
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(5);

    public GhidraClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = DefaultTimeout;
    }

    /// <inheritdoc />
    public async Task<List<string>> SafeGetAsync(string endpoint, Dictionary<string, string>? parameters = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = parameters is { Count: > 0 }
                ? QueryHelpers.AddQueryString(endpoint, parameters!)
                : endpoint;

            var response = await _httpClient.GetAsync(url, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            return response.IsSuccessStatusCode
                ? text.Split('\n').ToList()
                : [$"Error {(int)response.StatusCode}: {text.Trim()}"];
        }
        catch (Exception ex)
        {
            return [$"Request failed: {ex.Message}"];
        }
    }

    /// <inheritdoc />
    public async Task<string> SafePostAsync(string endpoint, Dictionary<string, string> data, CancellationToken cancellationToken = default)
    {
        try
        {
            using var content = new FormUrlEncodedContent(data);
            var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            return response.IsSuccessStatusCode
                ? text.Trim()
                : $"Error {(int)response.StatusCode}: {text.Trim()}";
        }
        catch (Exception ex)
        {
            return $"Request failed: {ex.Message}";
        }
    }

    /// <inheritdoc />
    public async Task<string> SafePostAsync(string endpoint, string data, CancellationToken cancellationToken = default)
    {
        try
        {
            using var content = new StringContent(data, System.Text.Encoding.UTF8);
            var response = await _httpClient.PostAsync(endpoint, content, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);

            return response.IsSuccessStatusCode
                ? text.Trim()
                : $"Error {(int)response.StatusCode}: {text.Trim()}";
        }
        catch (Exception ex)
        {
            return $"Request failed: {ex.Message}";
        }
    }
}
