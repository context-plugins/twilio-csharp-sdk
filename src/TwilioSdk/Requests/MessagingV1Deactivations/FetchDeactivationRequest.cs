using System;

namespace TwilioSdk.Requests.MessagingV1Deactivations;

/// <summary>
/// The inputs of the FetchDeactivation operation.
/// </summary>
public sealed record FetchDeactivationRequest
{
    /// <summary>
    /// The request will return a list of all United States Phone Numbers that were deactivated on the day specified by this parameter. This date should be specified in YYYY-MM-DD format.
    /// </summary>
    public DateTimeOffset? Date { get; init; }
}
