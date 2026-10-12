using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2Regulation;

/// <summary>
/// The inputs of the ListRegulation operation.
/// </summary>
public sealed record ListRegulationRequest
{
    /// <summary>
    /// The type of End User the regulation requires - can be <c>individual</c> or <c>business</c>.
    /// </summary>
    public RegulationEnumEndUserType? EndUserType { get; init; }

    /// <summary>
    /// The ISO country code of the phone number's country.
    /// </summary>
    public string? IsoCountry { get; init; }

    /// <summary>
    /// The type of phone number that the regulatory requiremnt is restricting.
    /// </summary>
    public string? NumberType { get; init; }

    /// <summary>
    /// A boolean parameter indicating whether to include constraints or not for supporting end user, documents and their fields
    /// </summary>
    public bool? IncludeConstraints { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
