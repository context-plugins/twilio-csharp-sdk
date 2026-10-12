using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2HostedNumberOrderApi;

/// <summary>
/// The inputs of the CreateHostedNumberOrder operation.
/// </summary>
public sealed record CreateHostedNumberOrderRequest
{
    /// <summary>
    /// The number to host in <see href="https://en.wikipedia.org/wiki/E.164">+E.164</see> format
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// The contact phone number of the person authorized to sign the Authorization Document.
    /// </summary>
    public required string ContactPhoneNumber { get; init; }

    /// <summary>
    /// Optional. A 34 character string that uniquely identifies the Address resource that represents the address of the owner of this phone number.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public required string AddressSid { get; init; }

    /// <summary>
    /// Optional. Email of the owner of this phone number that is being hosted.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// This defaults to the AccountSid of the authorization the user is using. This can be provided to specify a subaccount to add the HostedNumberOrder to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? AccountSid { get; init; }

    /// <summary>
    /// A 128 character string that is a human readable text that describes this resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Optional. A list of emails that the LOA document for this HostedNumberOrder will be carbon copied to.
    /// </summary>
    public IReadOnlyList<string>? CcEmails { get; init; }

    /// <summary>
    /// The URL that Twilio should request when somebody sends an SMS to the phone number. This will be copied onto the IncomingPhoneNumber resource.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsUrl { get; init; }

    /// <summary>
    /// The HTTP method that should be used to request the SmsUrl. Must be either <c>GET</c> or <c>POST</c>.  This will be copied onto the IncomingPhoneNumber resource.
    /// </summary>
    public AmdStatusCallbackMethod? SmsMethod { get; init; }

    /// <summary>
    /// A URL that Twilio will request if an error occurs requesting or executing the TwiML defined by SmsUrl. This will be copied onto the IncomingPhoneNumber resource.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsFallbackUrl { get; init; }

    /// <summary>
    /// Used to specify that the SMS capability will be hosted on Twilio's platform.
    /// </summary>
    public bool? SmsCapability { get; init; }

    /// <summary>
    /// The HTTP method that should be used to request the SmsFallbackUrl. Must be either <c>GET</c> or <c>POST</c>. This will be copied onto the IncomingPhoneNumber resource.
    /// </summary>
    public AmdStatusCallbackMethod? SmsFallbackMethod { get; init; }

    /// <summary>
    /// Optional. The Status Callback URL attached to the IncomingPhoneNumber resource.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallbackUrl { get; init; }

    /// <summary>
    /// Optional. The Status Callback Method attached to the IncomingPhoneNumber resource.
    /// </summary>
    public AmdStatusCallbackMethod? StatusCallbackMethod { get; init; }

    /// <summary>
    /// Optional. The 34 character sid of the application Twilio should use to handle SMS messages sent to this number. If a <c>SmsApplicationSid</c> is present, Twilio will ignore all of the SMS urls above and use those set on the application.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public string? SmsApplicationSid { get; init; }

    /// <summary>
    /// The title of the person authorized to sign the Authorization Document for this phone number.
    /// </summary>
    public string? ContactTitle { get; init; }
}
