using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The software that will handle inbound messages. <see href="https://www.twilio.com/docs/flex/developer/messaging/manage-flows#integration-types">Integration Type</see> can be: <c>studio</c>, <c>external</c>,  or <c>task</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlexFlowEnumIntegrationType>))]
public sealed record FlexFlowEnumIntegrationType : OpenStringEnum<FlexFlowEnumIntegrationType>
{
    private FlexFlowEnumIntegrationType(string value) : base(value)
    {
    }

    public static readonly FlexFlowEnumIntegrationType Studio = new("studio");

    public static readonly FlexFlowEnumIntegrationType External = new("external");

    public static readonly FlexFlowEnumIntegrationType Task = new("task");

    public TResult Match<TResult>(Func<TResult> onStudio,
        Func<TResult> onExternal,
        Func<TResult> onTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Studio => onStudio(),
            _ when this == External => onExternal(),
            _ when this == Task => onTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onStudio, Action onExternal, Action onTask, Action<string> otherwise)
    {
        if (this == Studio) onStudio();
        else if (this == External) onExternal();
        else if (this == Task) onTask();
        else otherwise(Value);
    }
}
