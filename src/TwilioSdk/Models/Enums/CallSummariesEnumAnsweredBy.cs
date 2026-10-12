using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumAnsweredBy>))]
public sealed record CallSummariesEnumAnsweredBy : OpenStringEnum<CallSummariesEnumAnsweredBy>
{
    private CallSummariesEnumAnsweredBy(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumAnsweredBy Unknown = new("unknown");

    public static readonly CallSummariesEnumAnsweredBy MachineStart = new("machine_start");

    public static readonly CallSummariesEnumAnsweredBy MachineEndBeep = new("machine_end_beep");

    public static readonly CallSummariesEnumAnsweredBy MachineEndSilence = new("machine_end_silence");

    public static readonly CallSummariesEnumAnsweredBy MachineEndOther = new("machine_end_other");

    public static readonly CallSummariesEnumAnsweredBy Human = new("human");

    public static readonly CallSummariesEnumAnsweredBy Fax = new("fax");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onMachineStart,
        Func<TResult> onMachineEndBeep,
        Func<TResult> onMachineEndSilence,
        Func<TResult> onMachineEndOther,
        Func<TResult> onHuman,
        Func<TResult> onFax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == MachineStart => onMachineStart(),
            _ when this == MachineEndBeep => onMachineEndBeep(),
            _ when this == MachineEndSilence => onMachineEndSilence(),
            _ when this == MachineEndOther => onMachineEndOther(),
            _ when this == Human => onHuman(),
            _ when this == Fax => onFax(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onMachineStart,
        Action onMachineEndBeep,
        Action onMachineEndSilence,
        Action onMachineEndOther,
        Action onHuman,
        Action onFax,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == MachineStart) onMachineStart();
        else if (this == MachineEndBeep) onMachineEndBeep();
        else if (this == MachineEndSilence) onMachineEndSilence();
        else if (this == MachineEndOther) onMachineEndOther();
        else if (this == Human) onHuman();
        else if (this == Fax) onFax();
        else otherwise(Value);
    }
}
