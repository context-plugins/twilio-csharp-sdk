using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnnotationEnumAnsweredBy>))]
public sealed record AnnotationEnumAnsweredBy : OpenStringEnum<AnnotationEnumAnsweredBy>
{
    private AnnotationEnumAnsweredBy(string value) : base(value)
    {
    }

    public static readonly AnnotationEnumAnsweredBy UnknownAnsweredBy = new("unknown_answered_by");

    public static readonly AnnotationEnumAnsweredBy Human = new("human");

    public static readonly AnnotationEnumAnsweredBy Machine = new("machine");

    public TResult Match<TResult>(Func<TResult> onUnknownAnsweredBy,
        Func<TResult> onHuman,
        Func<TResult> onMachine,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownAnsweredBy => onUnknownAnsweredBy(),
            _ when this == Human => onHuman(),
            _ when this == Machine => onMachine(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownAnsweredBy, Action onHuman, Action onMachine, Action<string> otherwise)
    {
        if (this == UnknownAnsweredBy) onUnknownAnsweredBy();
        else if (this == Human) onHuman();
        else if (this == Machine) onMachine();
        else otherwise(Value);
    }
}
