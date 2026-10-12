using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1Activity;

/// <summary>
/// The inputs of the ListActivity operation.
/// </summary>
public sealed record ListActivityRequest
{
    /// <summary>
    /// The SID of the Workspace with the Activity resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The <c>friendly_name</c> of the Activity resources to read.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether return only Activity resources that are available or unavailable. A value of <c>true</c> returns only available activities. Values of '1' or <c>yes</c> also indicate <c>true</c>. All other values represent <c>false</c> and return activities that are unavailable.
    /// </summary>
    public string? Available { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
