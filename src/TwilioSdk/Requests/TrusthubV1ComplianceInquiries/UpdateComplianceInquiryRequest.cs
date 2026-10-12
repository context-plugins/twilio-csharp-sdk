using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1ComplianceInquiries;

/// <summary>
/// The inputs of the UpdateComplianceInquiry operation.
/// </summary>
public sealed record UpdateComplianceInquiryRequest
{
    /// <summary>
    /// The unique CustomerId matching the Customer Profile/Compliance Inquiry that should be resumed or resubmitted. This value will have been returned by the initial Compliance Inquiry creation call.
    /// </summary>
    public required string CustomerId { get; init; }

    /// <summary>
    /// The unique SID identifier of the Primary Customer Profile that should be used as a parent. Only necessary when creating a secondary Customer Profile.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string PrimaryProfileSid { get; init; }

    /// <summary>
    /// Theme id for styling the inquiry form.
    /// </summary>
    public string? ThemeSetId { get; init; }
}
