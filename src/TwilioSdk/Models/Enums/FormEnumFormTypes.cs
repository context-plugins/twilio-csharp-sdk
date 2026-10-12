using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Type of this Form. Currently only <c>form-push</c> is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormEnumFormTypes>))]
public sealed record FormEnumFormTypes : OpenStringEnum<FormEnumFormTypes>
{
    private FormEnumFormTypes(string value) : base(value)
    {
    }

    public static readonly FormEnumFormTypes FormPush = new("form-push");

    public TResult Match<TResult>(Func<TResult> onFormPush, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FormPush => onFormPush(),
            _ => otherwise(Value)
        };

    public void Match(Action onFormPush, Action<string> otherwise)
    {
        if (this == FormPush) onFormPush();
        else otherwise(Value);
    }
}
