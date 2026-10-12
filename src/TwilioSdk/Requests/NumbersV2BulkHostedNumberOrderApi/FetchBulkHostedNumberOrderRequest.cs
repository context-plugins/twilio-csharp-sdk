using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2BulkHostedNumberOrderApi;

/// <summary>
/// The inputs of the FetchBulkHostedNumberOrder operation.
/// </summary>
public sealed record FetchBulkHostedNumberOrderRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this BulkHostedNumberOrder.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BH[0-9a-fA-F]{32}$")]
    public required string BulkHostingSid { get; init; }

    /// <summary>
    /// Order status can be used for filtering on Hosted Number Order status values. To see a complete list of order statuses, please check 'https://www.twilio.com/docs/phone-numbers/hosted-numbers/hosted-numbers-api/hosted-number-order-resource#status-values'.
    /// </summary>
    public string? OrderStatus { get; init; }
}
