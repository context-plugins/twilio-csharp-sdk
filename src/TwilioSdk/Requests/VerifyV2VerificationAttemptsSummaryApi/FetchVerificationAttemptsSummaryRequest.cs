using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2VerificationAttemptsSummaryApi;

/// <summary>
/// The inputs of the FetchVerificationAttemptsSummary operation.
/// </summary>
public sealed record FetchVerificationAttemptsSummaryRequest
{
    /// <summary>
    /// Filter used to consider only Verification Attempts of the given verify service on the summary aggregation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public string? VerifyServiceSid { get; init; }

    /// <summary>
    /// Datetime filter used to consider only Verification Attempts created after this datetime on the summary aggregation. Given as GMT in ISO 8601 formatted datetime string: yyyy-MM-dd'T'HH:mm:ss'Z.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Datetime filter used to consider only Verification Attempts created before this datetime on the summary aggregation. Given as GMT in ISO 8601 formatted datetime string: yyyy-MM-dd'T'HH:mm:ss'Z.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Filter used to consider only Verification Attempts sent to the specified destination country on the summary aggregation.
    /// </summary>
    public string? Country { get; init; }

    /// <summary>
    /// Filter Verification Attempts considered on the summary aggregation by communication channel.
    /// </summary>
    public VerificationAttemptsSummaryEnumChannels? Channel { get; init; }

    /// <summary>
    /// Filter the Verification Attempts considered on the summary aggregation by Destination prefix. It is the prefix of a phone number in E.164 format.
    /// </summary>
    public string? DestinationPrefix { get; init; }
}
