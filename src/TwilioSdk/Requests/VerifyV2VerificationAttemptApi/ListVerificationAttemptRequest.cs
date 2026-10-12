using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2VerificationAttemptApi;

/// <summary>
/// The inputs of the ListVerificationAttempt operation.
/// </summary>
public sealed record ListVerificationAttemptRequest
{
    /// <summary>
    /// Datetime filter used to consider only Verification Attempts created after this datetime on the summary aggregation. Given as GMT in ISO 8601 formatted datetime string: yyyy-MM-dd'T'HH:mm:ss'Z.
    /// </summary>
    public DateTimeOffset? DateCreatedAfter { get; init; }

    /// <summary>
    /// Datetime filter used to consider only Verification Attempts created before this datetime on the summary aggregation. Given as GMT in ISO 8601 formatted datetime string: yyyy-MM-dd'T'HH:mm:ss'Z.
    /// </summary>
    public DateTimeOffset? DateCreatedBefore { get; init; }

    /// <summary>
    /// Destination of a verification. It is phone number in E.164 format.
    /// </summary>
    public string? ChannelDataTo { get; init; }

    /// <summary>
    /// Filter used to query Verification Attempts sent to the specified destination country.
    /// </summary>
    public string? Country { get; init; }

    /// <summary>
    /// Filter used to query Verification Attempts by communication channel.
    /// </summary>
    public VerificationAttemptEnumChannels? Channel { get; init; }

    /// <summary>
    /// Filter used to query Verification Attempts by verify service. Only attempts of the provided SID will be returned.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public string? VerifyServiceSid { get; init; }

    /// <summary>
    /// Filter used to return all the Verification Attempts of a single verification. Only attempts of the provided verification SID will be returned.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VE[0-9a-fA-F]{32}$")]
    public string? VerificationSid { get; init; }

    /// <summary>
    /// Filter used to query Verification Attempts by conversion status. Valid values are <c>UNCONVERTED</c>, for attempts that were not converted, and <c>CONVERTED</c>, for attempts that were confirmed.
    /// </summary>
    public VerificationAttemptEnumConversionStatus? Status { get; init; }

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
