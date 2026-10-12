using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumEdgeLocation>))]
public sealed record VideoRoomSummaryEnumEdgeLocation : OpenStringEnum<VideoRoomSummaryEnumEdgeLocation>
{
    private VideoRoomSummaryEnumEdgeLocation(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumEdgeLocation Ashburn = new("ashburn");

    public static readonly VideoRoomSummaryEnumEdgeLocation Dublin = new("dublin");

    public static readonly VideoRoomSummaryEnumEdgeLocation Frankfurt = new("frankfurt");

    public static readonly VideoRoomSummaryEnumEdgeLocation Singapore = new("singapore");

    public static readonly VideoRoomSummaryEnumEdgeLocation Sydney = new("sydney");

    public static readonly VideoRoomSummaryEnumEdgeLocation SaoPaulo = new("sao_paulo");

    public static readonly VideoRoomSummaryEnumEdgeLocation Roaming = new("roaming");

    public static readonly VideoRoomSummaryEnumEdgeLocation Umatilla = new("umatilla");

    public static readonly VideoRoomSummaryEnumEdgeLocation Tokyo = new("tokyo");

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
