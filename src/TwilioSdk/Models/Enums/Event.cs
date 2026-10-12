using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of typing event. "START" indicates the agent began typing, "END" indicates the agent stopped typing. Defaults to "START".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed record Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event Start = new("START");

    public static readonly Event End = new("END");

    public TResult Match<TResult>(Func<TResult> onStart, Func<TResult> onEnd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Start => onStart(),
            _ when this == End => onEnd(),
            _ => otherwise(Value)
        };

    public void Match(Action onStart, Action onEnd, Action<string> otherwise)
    {
        if (this == Start) onStart();
        else if (this == End) onEnd();
        else otherwise(Value);
    }
}
