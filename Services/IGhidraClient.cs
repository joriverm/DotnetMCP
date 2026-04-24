namespace GhidraMCP.Services;

/// <summary>
/// Interface for the typed HTTP client for communicating with the Ghidra server.
/// </summary>
public interface IGhidraClient
{
    /// <summary>
    /// Perform a GET request with optional query parameters.
    /// Returns list of lines from response or error message.
    /// </summary>
    /// <param name="endpoint">The API endpoint to call.</param>
    /// <param name="parameters">Optional query parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of response lines or error messages.</returns>
    Task<List<string>> SafeGetAsync(string endpoint, Dictionary<string, string>? parameters = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Perform a POST request with data (dictionary or string).
    /// Returns response text or error message.
    /// </summary>
    /// <param name="endpoint">The API endpoint to call.</param>
    /// <param name="data">Dictionary of form data to post.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Response text or error message.</returns>
    Task<string> SafePostAsync(string endpoint, Dictionary<string, string> data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Perform a POST request with string data.
    /// Returns response text or error message.
    /// </summary>
    /// <param name="endpoint">The API endpoint to call.</param>
    /// <param name="data">String data to post.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Response text or error message.</returns>
    Task<string> SafePostAsync(string endpoint, string data, CancellationToken cancellationToken = default);
}
