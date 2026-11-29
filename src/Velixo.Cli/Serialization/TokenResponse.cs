using System.Text.Json.Serialization;

namespace Velixo.Cli.Serialization;

/// <summary>A successful answer from the token endpoint.</summary>
public sealed class TokenResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    /// <summary>Gets or sets the access token's lifetime, in seconds.</summary>
    [JsonPropertyName("expires_in")]
    public long? ExpiresIn { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets how many seconds the refresh token lasts unused, as draft-ietf-oauth-refresh-token-expiration
    /// names it. Null from a server that does not say, as the Velixo server before RD-16309 does not.
    /// </summary>
    [JsonPropertyName("refresh_token_expires_in")]
    public long? RefreshTokenExpiresIn { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [JsonPropertyName("id_token")]
    public string? IdToken { get; set; }
}
