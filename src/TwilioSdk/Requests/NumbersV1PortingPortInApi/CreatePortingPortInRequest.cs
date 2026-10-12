using TwilioSdk.Models;

namespace TwilioSdk.Requests.NumbersV1PortingPortInApi;

/// <summary>
/// The inputs of the CreatePortingPortIn operation.
/// </summary>
public sealed record CreatePortingPortInRequest
{
    public required PortInRequest Body { get; init; }
}
