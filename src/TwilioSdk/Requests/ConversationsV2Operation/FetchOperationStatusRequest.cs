namespace TwilioSdk.Requests.ConversationsV2Operation;

/// <summary>
/// The inputs of the FetchOperationStatus operation.
/// </summary>
public sealed record FetchOperationStatusRequest
{
    public required string Sid { get; init; }
}
