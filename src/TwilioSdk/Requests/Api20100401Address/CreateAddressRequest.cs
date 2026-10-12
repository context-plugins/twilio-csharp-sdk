using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Address;

/// <summary>
/// The inputs of the CreateAddress operation.
/// </summary>
public sealed record CreateAddressRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will be responsible for the new Address resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The name to associate with the new address.
    /// </summary>
    public required string CustomerName { get; init; }

    /// <summary>
    /// The number and street address of the new address.
    /// </summary>
    public required string Street { get; init; }

    /// <summary>
    /// The city of the new address.
    /// </summary>
    public required string City { get; init; }

    /// <summary>
    /// The state or region of the new address.
    /// </summary>
    public required string Region { get; init; }

    /// <summary>
    /// The postal code of the new address.
    /// </summary>
    public required string PostalCode { get; init; }

    /// <summary>
    /// The ISO country code of the new address.
    /// </summary>
    public required string IsoCountry { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the new address. It can be up to 64 characters long for Regulatory Compliance addresses and 32 characters long for Emergency addresses.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether to enable emergency calling on the new address. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? EmergencyEnabled { get; init; }

    /// <summary>
    /// Whether we should automatically correct the address. Can be: <c>true</c> or <c>false</c> and the default is <c>true</c>. If empty or <c>true</c>, we will correct the address you provide if necessary. If <c>false</c>, we won't alter the address you provide.
    /// </summary>
    public bool? AutoCorrectAddress { get; init; }

    /// <summary>
    /// The additional number and street address of the address.
    /// </summary>
    public string? StreetSecondary { get; init; }
}
