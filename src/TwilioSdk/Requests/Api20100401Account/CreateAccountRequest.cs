namespace TwilioSdk.Requests.Api20100401Account;

/// <summary>
/// The inputs of the CreateAccount operation.
/// </summary>
public sealed record CreateAccountRequest
{
    /// <summary>
    /// A human readable description of the account to create, defaults to <c>SubAccount Created at {YYYY-MM-DD HH:MM meridian}</c>
    /// </summary>
    public string? FriendlyName { get; init; }
}
