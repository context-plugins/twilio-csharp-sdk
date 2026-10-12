namespace TwilioSdk.Requests.TrusthubV1ComplianceRegistrationInquiries;

/// <summary>
/// The inputs of the UpdateComplianceRegistration operation.
/// </summary>
public sealed record UpdateComplianceRegistrationRequest
{
    /// <summary>
    /// The unique RegistrationId matching the Regulatory Compliance Inquiry that should be resumed or resubmitted. This value will have been returned by the initial Regulatory Compliance Inquiry creation call.
    /// </summary>
    public required string RegistrationId { get; init; }

    /// <summary>
    /// Indicates if the inquiry is being started from an ISV embedded component.
    /// </summary>
    public bool? IsIsvEmbed { get; init; }

    /// <summary>
    /// Theme id for styling the inquiry form.
    /// </summary>
    public string? ThemeSetId { get; init; }
}
