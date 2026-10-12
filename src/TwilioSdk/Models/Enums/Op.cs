using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Op>))]
public sealed record Op : OpenStringEnum<Op>
{
    private Op(string value) : base(value)
    {
    }

    public static readonly Op And = new("AND");

    public static readonly Op Or = new("OR");

    public static readonly Op Eq = new("EQ");

    public static readonly Op Ne = new("NE");

    public static readonly Op Gt = new("GT");

    public static readonly Op Lt = new("LT");

    public static readonly Op In = new("IN");

    public TResult Match<TResult>(Func<TResult> onAnd,
        Func<TResult> onOr,
        Func<TResult> onEq,
        Func<TResult> onNe,
        Func<TResult> onGt,
        Func<TResult> onLt,
        Func<TResult> onIn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ when this == Eq => onEq(),
            _ when this == Ne => onNe(),
            _ when this == Gt => onGt(),
            _ when this == Lt => onLt(),
            _ when this == In => onIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd,
        Action onOr,
        Action onEq,
        Action onNe,
        Action onGt,
        Action onLt,
        Action onIn,
        Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else if (this == Eq) onEq();
        else if (this == Ne) onNe();
        else if (this == Gt) onGt();
        else if (this == Lt) onLt();
        else if (this == In) onIn();
        else otherwise(Value);
    }
}
