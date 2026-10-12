using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.TrusthubV1CustomerProfiles;

/// <summary>
/// The inputs of the DeleteCustomerProfile operation.
/// </summary>
public sealed record DeleteCustomerProfileRequest
{
    /// <summary>
    /// The unique string that we created to identify the Customer-Profile resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
