using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GitHubWebhookBridge.Managers;

/// <summary>Class that manages the mapping from GitHub user IDs to Discord user IDs.</summary>
public class GitHubUserMapManager(
    IConfiguration config,
    IHttpClientFactory httpClientFactory,
    TimeProvider? timeProvider = null,
    ILogger<GitHubUserMapManager>? logger = null) : BaseManager<Dictionary<long, string>>(config, httpClientFactory, timeProvider, logger), IGitHubUserMapManager
{
    protected override string? FilePath { get; } = config["GITHUB_USER_MAP_FILE_PATH"];

    protected override Uri? FileUrl { get; } = config["GITHUB_USER_MAP_FILE_URL"] is string url ? new Uri(url) : null;

    protected override string? BlobPath { get; } = config["GITHUB_USER_MAP_BLOB"];

    protected override string GetDefaultFilePath() => "data/github-user-map.json";

    /// <summary>Returns an empty object as the default content for the user map.</summary>
    protected override string GetDefaultContent() => "{}";

    /// <inheritdoc/>
    protected override Dictionary<long, string>? Deserialize(string json)
        => DeserializeJson<Dictionary<long, string>>(json);

    /// <summary>Gets the Discord user ID from a GitHub user ID.</summary>
    /// <param name="githubUserId">The GitHub user ID to look up.</param>
    /// <returns>The corresponding Discord user ID, or <see langword="null"/> if no mapping exists.</returns>
    public string? GetById(long githubUserId)
    {
        if (Data is null)
        {
            throw new InvalidOperationException(
                "GitHubUserMapManager is not loaded. Call EnsureLoadedAsync() first.");
        }

        return Data.TryGetValue(githubUserId, out var discordId) ? discordId : null;
    }
}
