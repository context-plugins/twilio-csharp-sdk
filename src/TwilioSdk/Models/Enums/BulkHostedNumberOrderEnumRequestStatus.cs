using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// A string that shows the status of the current Bulk Hosting request, it can vary between these values: 'QUEUED','IN_PROGRESS','PROCESSED'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkHostedNumberOrderEnumRequestStatus>))]
public sealed record BulkHostedNumberOrderEnumRequestStatus : OpenStringEnum<BulkHostedNumberOrderEnumRequestStatus>
{
    private BulkHostedNumberOrderEnumRequestStatus(string value) : base(value)
    {
    }

    public static readonly BulkHostedNumberOrderEnumRequestStatus Queued = new("QUEUED");

    public static readonly BulkHostedNumberOrderEnumRequestStatus InProgress = new("IN_PROGRESS");

    public static readonly BulkHostedNumberOrderEnumRequestStatus Processed = new("PROCESSED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onInProgress,
        Func<TResult> onProcessed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == InProgress => onInProgress(),
            _ when this == Processed => onProcessed(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onInProgress, Action onProcessed, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == InProgress) onInProgress();
        else if (this == Processed) onProcessed();
        else otherwise(Value);
    }
}
