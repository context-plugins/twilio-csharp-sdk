using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TaskrouterV1Event;

/// <summary>
/// The inputs of the FetchEvent operation.
/// </summary>
public sealed record FetchEventRequest
{
    /// <summary>
    /// The SID of the Workspace with the Event to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Event resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EV[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
