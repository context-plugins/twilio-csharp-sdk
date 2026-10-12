using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV1TollfreeVerificationApi;

/// <summary>
/// The inputs of the UpdateTollfreeVerification operation.
/// </summary>
public sealed record UpdateTollfreeVerificationRequest
{
    /// <summary>
    /// The unique string to identify Tollfree Verification.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HH[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The name of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessName { get; init; }

    /// <summary>
    /// The website of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessWebsite { get; init; }

    /// <summary>
    /// The email address to receive the notification about the verification result. .
    /// </summary>
    public string? NotificationEmail { get; init; }

    /// <summary>
    /// The category of the use case for the Tollfree Number. List as many as are applicable.
    /// </summary>
    public IReadOnlyList<TollfreeVerificationEnumUseCaseCategory>? UseCaseCategories { get; init; }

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
    public TollfreeVerificationEnumOptInType? OptInType { get; init; }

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
    /// The E.164 formatted phone number of the contact for the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessContactPhone { get; init; }

    /// <summary>
    /// Describe why the verification is being edited. If the verification was rejected because of a technical issue, such as the website being down, and the issue has been resolved this parameter should be set to something similar to 'Website fixed'.
    /// </summary>
    public string? EditReason { get; init; }

    /// <summary>
    /// A legally recognized business registration number
    /// </summary>
    public string? BusinessRegistrationNumber { get; init; }

    /// <summary>
    /// The organizational authority for business registrations. Required for all business types except SOLE_PROPRIETOR.
    /// </summary>
    public TollfreeVerificationEnumBusinessRegistrationAuthority? BusinessRegistrationAuthority { get; init; }

    /// <summary>
    /// Country business is registered in
    /// </summary>
    public string? BusinessRegistrationCountry { get; init; }

    /// <summary>
    /// The type of business, valid values are PRIVATE_PROFIT, PUBLIC_PROFIT, NON_PROFIT, SOLE_PROPRIETOR, GOVERNMENT. Required field.
    /// </summary>
    public TollfreeVerificationEnumBusinessType? BusinessType { get; init; }

    /// <summary>
    /// The E.164 formatted number associated with the business.
    /// </summary>
    public string? BusinessRegistrationPhoneNumber { get; init; }

    /// <summary>
    /// Trade name, sub entity, or downstream business name of business being submitted for verification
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
    /// List of keywords that users can text in to opt in to receive messages.
    /// </summary>
    public IReadOnlyList<string>? OptInKeywords { get; init; }

    /// <summary>
    /// The third-party political vetting provider.
    /// </summary>
    public TollfreeVerificationEnumVettingProvider? VettingProvider { get; init; }

    /// <summary>
    /// The unique ID of the vetting
    /// </summary>
    public string? VettingId { get; init; }
}
