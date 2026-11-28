
using System.ComponentModel;
using System.Net.Http.Headers;
using ModelContextProtocol.Server;

namespace GitHubMcpServer.Tools;

[McpServerToolType]
public static class GitHubTools
{
    private static readonly HttpClient Client = new();

    [McpServerTool]
    [Description("Get the authenticated GitHub user profile.")]
    public static async Task<string> GetAuthenticatedUser()
    {
        var token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");

        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException(
                "GITHUB_TOKEN environment variable is missing.");

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "https://api.github.com/user");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Headers.UserAgent.ParseAdd("GitHubMcpServer");

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue(
                "application/vnd.github+json"));

        using var response = await Client.SendAsync(request);

        var result = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        return result;
    }
}
