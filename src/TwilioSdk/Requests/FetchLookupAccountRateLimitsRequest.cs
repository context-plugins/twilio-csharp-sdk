using System.Collections.Generic;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the FetchLookupAccountRateLimits operation.
/// </summary>
public sealed record FetchLookupAccountRateLimitsRequest
{
    public IReadOnlyList<string>? Fields { get; init; }
}
