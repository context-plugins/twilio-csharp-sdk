using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2Bundle;

/// <summary>
/// The inputs of the ListBundle operation.
/// </summary>
public sealed record ListBundleRequest
{
    /// <summary>
    /// The verification status of the Bundle resource. Please refer to <see href="https://www.twilio.com/docs/phone-numbers/regulatory/api/bundles#bundle-statuses">Bundle Statuses</see> for more details.
    /// </summary>
    public BundleEnumStatus? Status { get; init; }

    /// <summary>
    /// A comma-separated list of Bundle SIDs to filter the results (maximum 20). Each Bundle SID must match <c>^BU[0-9a-fA-F]{32}$</c>.
    /// </summary>
    [RegularExpression("^BU[0-9a-fA-F]{32}(,BU[0-9a-fA-F]{32}){0,19}$")]
    public string? BundleSids { get; init; }

    /// <summary>
    /// The string that you assigned to describe the resource. The column can contain 255 variable characters.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The unique string of a <see href="https://www.twilio.com/docs/phone-numbers/regulatory/api/regulations">Regulation resource</see> that is associated to the Bundle resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RN[0-9a-fA-F]{32}$")]
    public string? RegulationSid { get; init; }

    /// <summary>
    /// The 2-digit <see href="https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2">ISO country code</see> of the Bundle's phone number country ownership request.
    /// </summary>
    public string? IsoCountry { get; init; }

    /// <summary>
    /// The type of phone number of the Bundle's ownership request. Can be <c>local</c>, <c>mobile</c>, <c>national</c>, or <c>toll-free</c>.
    /// </summary>
    public string? NumberType { get; init; }

    /// <summary>
    /// The end user type of the regulation of the Bundle. Can be <c>business</c> or <c>individual</c>.
    /// </summary>
    public BundleEnumEndUserType? EndUserType { get; init; }

    /// <summary>
    /// Indicates that the Bundle is a valid Bundle until a specified expiration date.
    /// </summary>
    public bool? HasValidUntilDate { get; init; }

    /// <summary>
    /// Can be <c>valid-until</c> or <c>date-updated</c>. Defaults to <c>date-created</c>.
    /// </summary>
    public BundleEnumSortBy? SortBy { get; init; }

    /// <summary>
    /// Default is <c>DESC</c>. Can be <c>ASC</c> or <c>DESC</c>.
    /// </summary>
    public BundleEnumSortDirection? SortDirection { get; init; }

    /// <summary>
    /// Date to filter Bundles having their <c>valid_until_date</c> before or after the specified date. Can be <c>ValidUntilDate&gt;=</c> or <c>ValidUntilDate&lt;=</c>. Both can be used in conjunction as well. <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> is the acceptable date format.
    /// </summary>
    public DateTimeOffset? ValidUntilDate { get; init; }

    /// <summary>
    /// Date to filter Bundles having their <c>valid_until_date</c> before or after the specified date. Can be <c>ValidUntilDate&gt;=</c> or <c>ValidUntilDate&lt;=</c>. Both can be used in conjunction as well. <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> is the acceptable date format.
    /// </summary>
    public DateTimeOffset? ValidUntilDateQuery { get; init; }

    /// <summary>
    /// Date to filter Bundles having their <c>valid_until_date</c> before or after the specified date. Can be <c>ValidUntilDate&gt;=</c> or <c>ValidUntilDate&lt;=</c>. Both can be used in conjunction as well. <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> is the acceptable date format.
    /// </summary>
    public DateTimeOffset? ValidUntilDateQueryQuery { get; init; }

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
