using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV1TollfreeVerificationApi;

/// <summary>
/// The inputs of the ListTollfreeVerification operation.
/// </summary>
public sealed record ListTollfreeVerificationRequest
{
    /// <summary>
    /// The SID of the Phone Number associated with the Tollfree Verification.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public string? TollfreePhoneNumberSid { get; init; }

    /// <summary>
    /// The compliance status of the Tollfree Verification record.
    /// </summary>
    public TollfreeVerificationEnumStatus? Status { get; init; }

    /// <summary>
    /// Customer supplied reference id for the Tollfree Verification record.
    /// </summary>
    public string? ExternalReferenceId { get; init; }

    /// <summary>
    /// Whether to include Tollfree Verifications from sub accounts in list response.
    /// </summary>
    public bool? IncludeSubAccounts { get; init; }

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
    /// The trust product sids / tollfree bundle sids of tollfree verifications
    /// </summary>
    public IReadOnlyList<string>? TrustProductSid { get; init; }
}
