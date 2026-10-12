using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2DependentHostedNumberOrder;

/// <summary>
/// The inputs of the ListDependentHostedNumberOrder operation.
/// </summary>
public sealed record ListDependentHostedNumberOrderRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies the LOA document associated with this HostedNumberOrder.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PX[0-9a-fA-F]{32}$")]
    public required string SigningDocumentSid { get; init; }

    /// <summary>
    /// Status of an instance resource. It can hold one of the values: 1. opened 2. signing, 3. signed LOA, 4. canceled, 5. failed. See the section entitled <see href="https://www.twilio.com/docs/phone-numbers/hosted-numbers/hosted-numbers-api/authorization-document-resource#status-values">Status Values</see> for more information on each of these statuses.
    /// </summary>
    public DependentHostedNumberOrderEnumStatus? Status { get; init; }

    /// <summary>
    /// An E164 formatted phone number hosted by this HostedNumberOrder.
    /// </summary>
    public string? PhoneNumber { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the IncomingPhoneNumber resource created by this HostedNumberOrder.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public string? IncomingPhoneNumberSid { get; init; }

    /// <summary>
    /// A human readable description of this resource, up to 128 characters.
    /// </summary>
    public string? FriendlyName { get; init; }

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
