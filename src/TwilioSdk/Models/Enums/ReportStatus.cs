using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportStatus>))]
public sealed record ReportStatus : OpenStringEnum<ReportStatus>
{
    private ReportStatus(string value) : base(value)
    {
    }

    public static readonly ReportStatus Created = new("created");

    public static readonly ReportStatus Running = new("running");

    public static readonly ReportStatus Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onRunning,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Running => onRunning(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onRunning, Action onCompleted, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Running) onRunning();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
