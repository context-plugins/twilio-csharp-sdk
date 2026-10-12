using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models;

namespace TwilioSdk.Requests.Contentv1ApprovalCreate;

/// <summary>
/// The inputs of the CreateApprovalCreate operation.
/// </summary>
public sealed record CreateApprovalCreateRequest
{
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public required string ContentSid { get; init; }

    public required ContentApprovalRequest Body { get; init; }
}
