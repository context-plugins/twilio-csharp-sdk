using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.MessagingV1DomainConfigApi;

/// <summary>
/// The inputs of the UpdateDomainConfig operation.
/// </summary>
public sealed record UpdateDomainConfigRequest
{
    /// <summary>
    /// Unique string used to identify the domain that this config should be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// Any requests we receive to this domain that do not match an existing shortened message will be redirected to the fallback url. These will likely be either expired messages, random misdirected traffic, or intentional scraping.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? FallbackUrl { get; init; }

    /// <summary>
    /// URL to receive click events to your webhook whenever the recipients click on the shortened links
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? CallbackUrl { get; init; }

    /// <summary>
    /// Boolean field to set customer delivery preference when there is a failure in linkShortening service
    /// </summary>
    public bool? ContinueOnFailure { get; init; }

    /// <summary>
    /// Customer's choice to send links with/without "https://" attached to shortened url. If true, messages will not be sent with https:// at the beginning of the url. If false, messages will be sent with https:// at the beginning of the url. False is the default behavior if it is not specified.
    /// </summary>
    public bool? DisableHttps { get; init; }
}
