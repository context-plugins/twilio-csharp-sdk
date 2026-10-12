namespace TwilioSdk.Requests.ConversationsV1UserApi;

/// <summary>
/// The inputs of the FetchUser operation.
/// </summary>
public sealed record FetchUserRequest
{
    /// <summary>
    /// The SID of the User resource to fetch. This value can be either the <c>sid</c> or the <c>identity</c> of the User resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
