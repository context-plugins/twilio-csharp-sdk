using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoParticipantSummaryEnumEdgeLocation>))]
public sealed record VideoParticipantSummaryEnumEdgeLocation : OpenStringEnum<VideoParticipantSummaryEnumEdgeLocation>
{
    private VideoParticipantSummaryEnumEdgeLocation(string value) : base(value)
    {
    }

    public static readonly VideoParticipantSummaryEnumEdgeLocation Ashburn = new("ashburn");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Dublin = new("dublin");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Frankfurt = new("frankfurt");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Singapore = new("singapore");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Sydney = new("sydney");

    public static readonly VideoParticipantSummaryEnumEdgeLocation SaoPaulo = new("sao_paulo");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Roaming = new("roaming");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Umatilla = new("umatilla");

    public static readonly VideoParticipantSummaryEnumEdgeLocation Tokyo = new("tokyo");

    public TResult Match<TResult>(Func<TResult> onAshburn,
        Func<TResult> onDublin,
        Func<TResult> onFrankfurt,
        Func<TResult> onSingapore,
        Func<TResult> onSydney,
        Func<TResult> onSaoPaulo,
        Func<TResult> onRoaming,
        Func<TResult> onUmatilla,
        Func<TResult> onTokyo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ashburn => onAshburn(),
            _ when this == Dublin => onDublin(),
            _ when this == Frankfurt => onFrankfurt(),
            _ when this == Singapore => onSingapore(),
            _ when this == Sydney => onSydney(),
            _ when this == SaoPaulo => onSaoPaulo(),
            _ when this == Roaming => onRoaming(),
            _ when this == Umatilla => onUmatilla(),
            _ when this == Tokyo => onTokyo(),
            _ => otherwise(Value)
        };

    public void Match(Action onAshburn,
        Action onDublin,
        Action onFrankfurt,
        Action onSingapore,
        Action onSydney,
        Action onSaoPaulo,
        Action onRoaming,
        Action onUmatilla,
        Action onTokyo,
        Action<string> otherwise)
    {
        if (this == Ashburn) onAshburn();
        else if (this == Dublin) onDublin();
        else if (this == Frankfurt) onFrankfurt();
        else if (this == Singapore) onSingapore();
        else if (this == Sydney) onSydney();
        else if (this == SaoPaulo) onSaoPaulo();
        else if (this == Roaming) onRoaming();
        else if (this == Umatilla) onUmatilla();
        else if (this == Tokyo) onTokyo();
        else otherwise(Value);
    }
}
