using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The compliance status of the Evaluation resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationEnumStatus>))]
public sealed record EvaluationEnumStatus : OpenStringEnum<EvaluationEnumStatus>
{
    private EvaluationEnumStatus(string value) : base(value)
    {
    }

    public static readonly EvaluationEnumStatus Compliant = new("compliant");

    public static readonly EvaluationEnumStatus Noncompliant = new("noncompliant");

    public TResult Match<TResult>(Func<TResult> onCompliant,
        Func<TResult> onNoncompliant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compliant => onCompliant(),
            _ when this == Noncompliant => onNoncompliant(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompliant, Action onNoncompliant, Action<string> otherwise)
    {
        if (this == Compliant) onCompliant();
        else if (this == Noncompliant) onNoncompliant();
        else otherwise(Value);
    }
}
