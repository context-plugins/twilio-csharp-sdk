using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401IpAccessControlListMapping;

/// <summary>
/// The inputs of the DeleteSipIpAccessControlListMapping operation.
/// </summary>
public sealed record DeleteSipIpAccessControlListMappingRequest
{
    /// <summary>
    /// The unique id of the Account that is responsible for this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the SIP domain.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies the resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
