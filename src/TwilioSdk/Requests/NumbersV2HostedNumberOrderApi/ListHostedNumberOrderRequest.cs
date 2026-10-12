using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2HostedNumberOrderApi;

/// <summary>
/// The inputs of the ListHostedNumberOrder operation.
/// </summary>
public sealed record ListHostedNumberOrderRequest
{
    /// <summary>
    /// The Status of this HostedNumberOrder. One of <c>received</c>, <c>pending-verification</c>, <c>verified</c>, <c>pending-loa</c>, <c>carrier-processing</c>, <c>testing</c>, <c>completed</c>, <c>failed</c>, or <c>action-required</c>.
    /// </summary>
    public DependentOrderEnumStatus? Status { get; init; }

    /// <summary>
    /// Whether the SMS capability will be hosted on our platform. Can be <c>true</c> of <c>false</c>.
    /// </summary>
    public bool? SmsCapability { get; init; }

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
