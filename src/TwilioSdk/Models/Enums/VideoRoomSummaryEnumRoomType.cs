using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumRoomType>))]
public sealed record VideoRoomSummaryEnumRoomType : OpenStringEnum<VideoRoomSummaryEnumRoomType>
{
    private VideoRoomSummaryEnumRoomType(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumRoomType Go = new("go");

    public static readonly VideoRoomSummaryEnumRoomType PeerToPeer = new("peer_to_peer");

    public static readonly VideoRoomSummaryEnumRoomType Group = new("group");

    public static readonly VideoRoomSummaryEnumRoomType GroupSmall = new("group_small");

    public TResult Match<TResult>(Func<TResult> onGo,
        Func<TResult> onPeerToPeer,
        Func<TResult> onGroup,
        Func<TResult> onGroupSmall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Go => onGo(),
            _ when this == PeerToPeer => onPeerToPeer(),
            _ when this == Group => onGroup(),
            _ when this == GroupSmall => onGroupSmall(),
            _ => otherwise(Value)
        };

    public void Match(Action onGo, Action onPeerToPeer, Action onGroup, Action onGroupSmall, Action<string> otherwise)
    {
        if (this == Go) onGo();
        else if (this == PeerToPeer) onPeerToPeer();
        else if (this == Group) onGroup();
        else if (this == GroupSmall) onGroupSmall();
        else otherwise(Value);
    }
}
