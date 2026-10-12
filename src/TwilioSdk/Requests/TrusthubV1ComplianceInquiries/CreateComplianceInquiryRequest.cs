using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1ComplianceInquiries;

/// <summary>
/// The inputs of the CreateComplianceInquiry operation.
/// </summary>
public sealed record CreateComplianceInquiryRequest
{
    /// <summary>
    /// The email address that approval status updates will be sent to. If not specified, the email address associated with your primary customer profile will be used.
    /// </summary>
    public string? NotificationEmail { get; init; }

    /// <summary>
    /// Theme id for styling the inquiry form.
    /// </summary>
    public string? ThemeSetId { get; init; }

    /// <summary>
    /// The unique SID identifier of the Primary Customer Profile that should be used as a parent. Only necessary when creating a secondary Customer Profile.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public string? PrimaryProfileSid { get; init; }
}
