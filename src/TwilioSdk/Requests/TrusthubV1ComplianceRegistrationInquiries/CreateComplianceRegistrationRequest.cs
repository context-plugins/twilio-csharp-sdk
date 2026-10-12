using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.TrusthubV1ComplianceRegistrationInquiries;

/// <summary>
/// The inputs of the CreateComplianceRegistration operation.
/// </summary>
public sealed record CreateComplianceRegistrationRequest
{
    /// <summary>
    /// The type of End User the regulation requires - can be <c>Individual</c> or <c>Business</c>.
    /// </summary>
    public required CustomerType EndUserType { get; init; }

    /// <summary>
    /// The type of phone number of the Bundle's ownership request.  Can be <c>local</c>, <c>mobile</c>, <c>national</c>, or <c>toll-free</c>.
    /// </summary>
    public required ComplianceRegistrationEnumPhoneNumberType PhoneNumberType { get; init; }

    /// <summary>
    /// The type of business identity.  Can be <c>direct customer</c> or <c>ISV</c>.
    /// </summary>
    public ComplianceRegistrationEnumBusinessIdentityType? BusinessIdentityType { get; init; }

    /// <summary>
    /// The authority that registered the business
    /// </summary>
    public ComplianceRegistrationEnumBusinessRegistrationAuthority? BusinessRegistrationAuthority { get; init; }

    /// <summary>
    /// he name of the business or organization using the Tollfree number.
    /// </summary>
    public string? BusinessLegalName { get; init; }

    /// <summary>
    /// he email address to receive the notification about the verification result.
    /// </summary>
    public string? NotificationEmail { get; init; }

    /// <summary>
    /// The email address to receive the notification about the verification result.
    /// </summary>
    public bool? AcceptedNotificationReceipt { get; init; }

    /// <summary>
    /// Business registration number of the business
    /// </summary>
    public string? BusinessRegistrationNumber { get; init; }

    /// <summary>
    /// The URL of the business website
    /// </summary>
    public string? BusinessWebsiteUrl { get; init; }

    /// <summary>
    /// Friendly name for your business information
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// First name of the authorized representative
    /// </summary>
    public string? AuthorizedRepresentative1FirstName { get; init; }

    /// <summary>
    /// Last name of the authorized representative
    /// </summary>
    public string? AuthorizedRepresentative1LastName { get; init; }

    /// <summary>
    /// Phone number of the authorized representative
    /// </summary>
    public string? AuthorizedRepresentative1Phone { get; init; }

    /// <summary>
    /// Email address of the authorized representative
    /// </summary>
    public string? AuthorizedRepresentative1Email { get; init; }

    /// <summary>
    /// Birthdate of the authorized representative
    /// </summary>
    public string? AuthorizedRepresentative1DateOfBirth { get; init; }

    /// <summary>
    /// Street address of the business
    /// </summary>
    public string? AddressStreet { get; init; }

    /// <summary>
    /// Street address of the business
    /// </summary>
    public string? AddressStreetSecondary { get; init; }

    /// <summary>
    /// City of the business
    /// </summary>
    public string? AddressCity { get; init; }

    /// <summary>
    /// State or province of the business
    /// </summary>
    public string? AddressSubdivision { get; init; }

    /// <summary>
    /// Postal code of the business
    /// </summary>
    public string? AddressPostalCode { get; init; }

    /// <summary>
    /// Country code of the business
    /// </summary>
    public string? AddressCountryCode { get; init; }

    /// <summary>
    /// Street address of the business
    /// </summary>
    public string? EmergencyAddressStreet { get; init; }

    /// <summary>
    /// Street address of the business
    /// </summary>
    public string? EmergencyAddressStreetSecondary { get; init; }

    /// <summary>
    /// City of the business
    /// </summary>
    public string? EmergencyAddressCity { get; init; }

    /// <summary>
    /// State or province of the business
    /// </summary>
    public string? EmergencyAddressSubdivision { get; init; }

    /// <summary>
    /// Postal code of the business
    /// </summary>
    public string? EmergencyAddressPostalCode { get; init; }

    /// <summary>
    /// Country code of the business
    /// </summary>
    public string? EmergencyAddressCountryCode { get; init; }

    /// <summary>
    /// Use the business address as the emergency address
    /// </summary>
    public bool? UseAddressAsEmergencyAddress { get; init; }

    /// <summary>
    /// The name of the verification document to upload
    /// </summary>
    public string? FileName { get; init; }

    /// <summary>
    /// The verification document to upload
    /// </summary>
    public string? File { get; init; }

    /// <summary>
    /// The first name of the Individual User.
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// The last name of the Individual User.
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// The date of birth of the Individual User.
    /// </summary>
    public string? DateOfBirth { get; init; }

    /// <summary>
    /// The email address of the Individual User.
    /// </summary>
    public string? IndividualEmail { get; init; }

    /// <summary>
    /// The phone number of the Individual User.
    /// </summary>
    public string? IndividualPhone { get; init; }

    /// <summary>
    /// Indicates if the inquiry is being started from an ISV embedded component.
    /// </summary>
    public bool? IsIsvEmbed { get; init; }

    /// <summary>
    /// Indicates if the isv registering for self or tenant.
    /// </summary>
    public string? IsvRegisteringForSelfOrTenant { get; init; }

    /// <summary>
    /// The url we call to inform you of bundle changes.
    /// </summary>
    public string? StatusCallbackUrl { get; init; }

    /// <summary>
    /// Theme id for styling the inquiry form.
    /// </summary>
    public string? ThemeSetId { get; init; }
}
