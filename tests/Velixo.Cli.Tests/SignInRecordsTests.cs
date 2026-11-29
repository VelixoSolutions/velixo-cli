using Velixo.Cli.Auth;
using Velixo.Cli.Serialization;

namespace Velixo.Cli.Tests;

public sealed class SignInRecordsTests
{
    private static readonly DateTimeOffset SignedInAt = new(2026, 10, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_server_that_says_how_long_the_refresh_token_lasts_moves_the_session_end_on_every_refresh()
    {
        StoredCredentials credentials = new() { SignedInAt = SignedInAt };
        DateTimeOffset firstAnswer = SignedInAt;
        DateTimeOffset secondAnswer = SignedInAt.AddDays(60);

        SignInRecords.ApplyTokens(credentials, Tokens(refreshTokenExpiresIn: TimeSpan.FromDays(90)), firstAnswer);
        DateTimeOffset? afterSignIn = credentials.SessionExpiresAt;
        SignInRecords.ApplyTokens(credentials, Tokens(refreshTokenExpiresIn: TimeSpan.FromDays(90)), secondAnswer);

        Assert.Equal(firstAnswer.AddDays(90), afterSignIn);
        Assert.Equal(secondAnswer.AddDays(90), credentials.SessionExpiresAt);
    }

    /// <summary>
    /// A profile signed in before the server said how long its refresh token lasts holds the old fixed
    /// end. The first answer that says it replaces that end, or the CLI would still stop the profile on it.
    /// </summary>
    [Fact]
    public void An_answer_that_says_how_long_the_refresh_token_lasts_replaces_an_end_stored_before()
    {
        StoredCredentials credentials = new() { SignedInAt = SignedInAt, SessionExpiresAt = SignedInAt.AddDays(30) };
        DateTimeOffset now = SignedInAt.AddDays(29);

        SignInRecords.ApplyTokens(credentials, Tokens(refreshTokenExpiresIn: TimeSpan.FromDays(90)), now);

        Assert.Equal(now.AddDays(90), credentials.SessionExpiresAt);
    }

    [Fact]
    public void A_server_that_does_not_say_how_long_the_refresh_token_lasts_keeps_the_fixed_30_day_session()
    {
        StoredCredentials credentials = new() { SignedInAt = SignedInAt };

        SignInRecords.ApplyTokens(credentials, Tokens(refreshTokenExpiresIn: null), SignedInAt);
        SignInRecords.ApplyTokens(credentials, Tokens(refreshTokenExpiresIn: null), SignedInAt.AddDays(20));

        Assert.Equal(SignedInAt.AddDays(30), credentials.SessionExpiresAt);
    }

    private static TokenResponse Tokens(TimeSpan? refreshTokenExpiresIn) => new()
    {
        AccessToken = "e30.e30.sig",
        ExpiresIn = 3600,
        RefreshToken = "refresh",
        RefreshTokenExpiresIn = refreshTokenExpiresIn is { } lifetime ? (long)lifetime.TotalSeconds : null,
    };
}
