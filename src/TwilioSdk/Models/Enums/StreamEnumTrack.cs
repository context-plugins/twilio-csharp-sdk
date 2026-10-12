using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The tracks to be included in the Stream. Possible values are <c>inbound_track</c>, <c>outbound_track</c>, <c>both_tracks</c>. Default value is <c>inbound_track</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamEnumTrack>))]
public sealed record StreamEnumTrack : OpenStringEnum<StreamEnumTrack>
{
    private StreamEnumTrack(string value) : base(value)
    {
    }

    public static readonly StreamEnumTrack InboundTrack = new("inbound_track");

    public static readonly StreamEnumTrack OutboundTrack = new("outbound_track");

    public static readonly StreamEnumTrack BothTracks = new("both_tracks");

    public TResult Match<TResult>(Func<TResult> onInboundTrack,
        Func<TResult> onOutboundTrack,
        Func<TResult> onBothTracks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InboundTrack => onInboundTrack(),
            _ when this == OutboundTrack => onOutboundTrack(),
            _ when this == BothTracks => onBothTracks(),
            _ => otherwise(Value)
        };

    public void Match(Action onInboundTrack, Action onOutboundTrack, Action onBothTracks, Action<string> otherwise)
    {
        if (this == InboundTrack) onInboundTrack();
        else if (this == OutboundTrack) onOutboundTrack();
        else if (this == BothTracks) onBothTracks();
        else otherwise(Value);
    }
}
