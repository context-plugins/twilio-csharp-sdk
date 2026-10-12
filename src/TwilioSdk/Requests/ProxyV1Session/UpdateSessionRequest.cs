using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ProxyV1Session;

/// <summary>
/// The inputs of the UpdateSession operation.
/// </summary>
public sealed record UpdateSessionRequest
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> of the resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Session resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KC[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date when the Session should expire. If this is value is present, it overrides the <c>ttl</c> value.
    /// </summary>
    public DateTimeOffset? DateExpiry { get; init; }

    /// <summary>
    /// The time, in seconds, when the session will expire. The time is measured from the last Session create or the Session's last Interaction.
    /// </summary>
    public int? Ttl { get; init; }

    /// <summary>
    /// The status of the Session. Can be: <c>open</c>, <c>in-progress</c>, <c>closed</c>, <c>failed</c>, or <c>unknown</c>.
    /// </summary>
    public SessionEnumStatus? Status { get; init; }
}
