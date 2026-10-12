using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InteractionChannelAppEnumType>))]
public sealed record InteractionChannelAppEnumType : OpenStringEnum<InteractionChannelAppEnumType>
{
    private InteractionChannelAppEnumType(string value) : base(value)
    {
    }

    public static readonly InteractionChannelAppEnumType Transcription = new("transcription");

    public static readonly InteractionChannelAppEnumType Studio = new("studio");

    public static readonly InteractionChannelAppEnumType Copilot = new("copilot");

    public TResult Match<TResult>(Func<TResult> onTranscription,
        Func<TResult> onStudio,
        Func<TResult> onCopilot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transcription => onTranscription(),
            _ when this == Studio => onStudio(),
            _ when this == Copilot => onCopilot(),
            _ => otherwise(Value)
        };

    public void Match(Action onTranscription, Action onStudio, Action onCopilot, Action<string> otherwise)
    {
        if (this == Transcription) onTranscription();
        else if (this == Studio) onStudio();
        else if (this == Copilot) onCopilot();
        else otherwise(Value);
    }
}
