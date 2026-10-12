using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TrusthubV1ComplianceTollfreeInquiries;

/// <summary>
/// The inputs of the CreateComplianceTollfreeInquiry operation.
/// </summary>
public sealed record CreateComplianceTollfreeInquiryRequest
{
    /// <summary>
    /// The Tollfree phone number to be verified
    /// </summary>
    public required string TollfreePhoneNumber { get; init; }

    /// <summary>
    /// The email address to receive the notification about the verification result.
    /// </summary>
    public required string NotificationEmail { get; init; }

    /// <summary>
    /// The Customer Profile Sid associated with the Account.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public string? CustomerProfileSid { get; init; }

    /// <summary>
    /// The name of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessName { get; init; }

    /// <summary>
    /// The website of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessWebsite { get; init; }

    /// <summary>
    /// The category of the use case for the Tollfree Number. List as many are applicable..
    /// </summary>
    public IReadOnlyList<string>? UseCaseCategories { get; init; }

    /// <summary>
    /// Use this to further explain how messaging is used by the business or organization.
    /// </summary>
    public string? UseCaseSummary { get; init; }

    /// <summary>
    /// An example of message content, i.e. a sample message.
    /// </summary>
    public string? ProductionMessageSample { get; init; }

    /// <summary>
    /// Link to an image that shows the opt-in workflow. Multiple images allowed and must be a publicly hosted URL.
    /// </summary>
    public IReadOnlyList<string>? OptInImageUrls { get; init; }

    /// <summary>
    /// Describe how a user opts-in to text messages.
    /// </summary>
    public ComplianceTollfreeInquiryEnumOptInType? OptInType { get; init; }

    /// <summary>
    /// Estimate monthly volume of messages from the Tollfree Number.
    /// </summary>
    public string? MessageVolume { get; init; }

    /// <summary>
    /// The address of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessStreetAddress { get; init; }

    /// <summary>
    /// The address of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessStreetAddress2 { get; init; }

    /// <summary>
    /// The city of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessCity { get; init; }

    /// <summary>
    /// The state/province/region of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessStateProvinceRegion { get; init; }

    /// <summary>
    /// The postal code of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessPostalCode { get; init; }

    /// <summary>
    /// The country of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessCountry { get; init; }

    /// <summary>
    /// Additional information to be provided for verification.
    /// </summary>
    public string? AdditionalInformation { get; init; }

    /// <summary>
    /// The first name of the contact for the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessContactFirstName { get; init; }

    /// <summary>
    /// The last name of the contact for the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessContactLastName { get; init; }

    /// <summary>
    /// The email address of the contact for the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessContactEmail { get; init; }

    /// <summary>
    /// The phone number of the contact for the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessContactPhone { get; init; }

    /// <summary>
    /// Theme id for styling the inquiry form.
    /// </summary>
    public string? ThemeSetId { get; init; }

    /// <summary>
    /// Skip the messaging use case screen of the inquiry form.
    /// </summary>
    public bool? SkipMessagingUseCase { get; init; }

    /// <summary>
    /// The Business Registration Number of the business or organization.
    /// </summary>
    public string? BusinessRegistrationNumber { get; init; }

    /// <summary>
    /// The Business Registration Authority of the business or organization.
    /// </summary>
    public string? BusinessRegistrationAuthority { get; init; }

    /// <summary>
    /// The Business Registration Country of the business or organization.
    /// </summary>
    public string? BusinessRegistrationCountry { get; init; }

    /// <summary>
    /// Type of Business.
    /// </summary>
    public TollfreeVerificationEnumBusinessType? BusinessType { get; init; }

    /// <summary>
    /// Trade name, sub entity, or downstream business name of business being submitted for verification.
    /// </summary>
    public string? DoingBusinessAs { get; init; }

    /// <summary>
    /// The confirmation message sent to users when they opt in to receive messages.
    /// </summary>
    public string? OptInConfirmationMessage { get; init; }

    /// <summary>
    /// A sample help message provided to users.
    /// </summary>
    public string? HelpMessageSample { get; init; }

    /// <summary>
    /// The URL to the privacy policy for the business or organization.
    /// </summary>
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>
    /// The URL to the terms and conditions for the business or organization.
    /// </summary>
    public string? TermsAndConditionsUrl { get; init; }

    /// <summary>
    /// Indicates if the content is age gated.
    /// </summary>
    public bool? AgeGatedContent { get; init; }

    /// <summary>
    /// A legally recognized business registration number.
    /// </summary>
    public string? ExternalReferenceId { get; init; }

    /// <summary>
    /// List of keywords that users can text in to opt in to receive messages.
    /// </summary>
    public IReadOnlyList<string>? OptInKeywords { get; init; }

    /// <summary>
    /// Unique identifier for the created Vetting .
    /// </summary>
    public string? VettingId { get; init; }

    /// <summary>
    /// Name of the vetting provider.
    /// </summary>
    public string? VettingProvider { get; init; }
}
