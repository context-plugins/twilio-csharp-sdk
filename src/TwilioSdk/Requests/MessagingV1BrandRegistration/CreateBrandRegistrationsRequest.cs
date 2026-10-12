using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1BrandRegistration;

/// <summary>
/// The inputs of the CreateBrandRegistrations operation.
/// </summary>
public sealed record CreateBrandRegistrationsRequest
{
    /// <summary>
    /// Customer Profile Bundle Sid.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string CustomerProfileBundleSid { get; init; }

    /// <summary>
    /// A2P Messaging Profile Bundle Sid.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public required string A2PProfileBundleSid { get; init; }

    /// <summary>
    /// Type of brand being created. One of: "STANDARD", "SOLE_PROPRIETOR". SOLE_PROPRIETOR is for low volume, SOLE_PROPRIETOR use cases. STANDARD is for all other use cases.
    /// </summary>
    public string? BrandType { get; init; }

    /// <summary>
    /// A boolean that specifies whether brand should be a mock or not. If true, brand will be registered as a mock brand. Defaults to false if no value is provided.
    /// </summary>
    public bool? Mock { get; init; }

    /// <summary>
    /// A flag to disable automatic secondary vetting for brands which it would otherwise be done.
    /// </summary>
    public bool? SkipAutomaticSecVet { get; init; }
}
