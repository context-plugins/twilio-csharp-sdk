using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401ConnectApp;

/// <summary>
/// The inputs of the UpdateConnectApp operation.
/// </summary>
public sealed record UpdateConnectAppRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the ConnectApp resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the ConnectApp resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The URL to redirect the user to after we authenticate the user and obtain authorization to access the Connect App.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AuthorizeRedirectUrl { get; init; }

    /// <summary>
    /// The company name to set for the Connect App.
    /// </summary>
    public string? CompanyName { get; init; }

    /// <summary>
    /// The HTTP method to use when calling <c>deauthorize_callback_url</c>.
    /// </summary>
    public DeauthorizeCallbackMethod1? DeauthorizeCallbackMethod { get; init; }

    /// <summary>
    /// The URL to call using the <c>deauthorize_callback_method</c> to de-authorize the Connect App.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? DeauthorizeCallbackUrl { get; init; }

    /// <summary>
    /// A description of the Connect App.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// A public URL where users can obtain more information about this Connect App.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? HomepageUrl { get; init; }

    /// <summary>
    /// A comma-separated list of the permissions you will request from the users of this ConnectApp.  Can include: <c>get-all</c> and <c>post-all</c>.
    /// </summary>
    public IReadOnlyList<ConnectAppEnumPermission>? Permissions { get; init; }
}
