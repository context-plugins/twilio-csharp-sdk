using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the Flex onboarding. Can be: <c>ok</c>, <c>inprogress</c>,<c>notstarted</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationEnumStatus>))]
public sealed record ConfigurationEnumStatus : OpenStringEnum<ConfigurationEnumStatus>
{
    private ConfigurationEnumStatus(string value) : base(value)
    {
    }

    public static readonly ConfigurationEnumStatus Ok = new("ok");

    public static readonly ConfigurationEnumStatus Inprogress = new("inprogress");

    public static readonly ConfigurationEnumStatus Notstarted = new("notstarted");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onInprogress,
        Func<TResult> onNotstarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Inprogress => onInprogress(),
            _ when this == Notstarted => onNotstarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onInprogress, Action onNotstarted, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Inprogress) onInprogress();
        else if (this == Notstarted) onNotstarted();
        else otherwise(Value);
    }
}
