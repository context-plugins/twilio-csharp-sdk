using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Member;

/// <summary>
/// The inputs of the UpdateMember operation.
/// </summary>
public sealed record UpdateMemberRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Member resource(s) to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The SID of the Queue in which to find the members to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QU[0-9a-fA-F]{32}$")]
    public required string QueueSid { get; init; }

    /// <summary>
    /// The <see href="https://www.twilio.com/docs/voice/api/call-resource">Call</see> SID of the resource(s) to update.
    /// </summary>
    public required string CallSid { get; init; }

    /// <summary>
    /// The absolute URL of the Queue resource.
    /// </summary>
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// How to pass the update request data. Can be <c>GET</c> or <c>POST</c> and the default is <c>POST</c>. <c>POST</c> sends the data as encoded form data and <c>GET</c> sends the data as query parameters.
    /// </summary>
    public Method2? Method { get; init; }
}
