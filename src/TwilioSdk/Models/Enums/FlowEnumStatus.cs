using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Flow. Can be: <c>draft</c> or <c>published</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowEnumStatus>))]
public sealed record FlowEnumStatus : OpenStringEnum<FlowEnumStatus>
{
    private FlowEnumStatus(string value) : base(value)
    {
    }

    public static readonly FlowEnumStatus Draft = new("draft");

    public static readonly FlowEnumStatus Published = new("published");

    public TResult Match<TResult>(Func<TResult> onDraft, Func<TResult> onPublished, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Published => onPublished(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPublished, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Published) onPublished();
        else otherwise(Value);
    }
}
