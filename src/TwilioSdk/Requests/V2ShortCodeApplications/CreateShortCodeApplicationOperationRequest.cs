using TwilioSdk.Models;

namespace TwilioSdk.Requests.V2ShortCodeApplications;

/// <summary>
/// The inputs of the CreateShortCodeApplication operation.
/// </summary>
public sealed record CreateShortCodeApplicationOperationRequest
{
    public required CreateShortCodeApplicationRequest Body { get; init; }
}
