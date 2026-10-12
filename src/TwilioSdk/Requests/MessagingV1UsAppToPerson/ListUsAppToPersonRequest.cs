using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.MessagingV1UsAppToPerson;

/// <summary>
/// The inputs of the ListUsAppToPerson operation.
/// </summary>
public sealed record ListUsAppToPersonRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to fetch the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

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

    /// <summary>
    /// The version of the Messaging API to use for this request
    /// </summary>
    public string? XTwilioApiVersion { get; init; }
}
