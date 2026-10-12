using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401IpAccessControlListMapping;

/// <summary>
/// The inputs of the CreateSipIpAccessControlListMapping operation.
/// </summary>
public sealed record CreateSipIpAccessControlListMappingRequest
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
    /// The unique id of the IP access control list to map to the SIP domain.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AL[0-9a-fA-F]{32}$")]
    public required string IpAccessControlListSid { get; init; }
}
