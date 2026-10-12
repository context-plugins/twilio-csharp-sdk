using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Type of room. Use <c>group</c> for new implementations. <c>go</c>, <c>peer-to-peer</c>, and <c>group-small</c> are deprecated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RoomEnumRoomType>))]
public sealed record RoomEnumRoomType : OpenStringEnum<RoomEnumRoomType>
{
    private RoomEnumRoomType(string value) : base(value)
    {
    }

    public static readonly RoomEnumRoomType Group = new("group");

    public static readonly RoomEnumRoomType Go = new("go");

    public static readonly RoomEnumRoomType PeerToPeer = new("peer-to-peer");

    public static readonly RoomEnumRoomType GroupSmall = new("group-small");

    public TResult Match<TResult>(Func<TResult> onGroup,
        Func<TResult> onGo,
        Func<TResult> onPeerToPeer,
        Func<TResult> onGroupSmall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Group => onGroup(),
            _ when this == Go => onGo(),
            _ when this == PeerToPeer => onPeerToPeer(),
            _ when this == GroupSmall => onGroupSmall(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroup, Action onGo, Action onPeerToPeer, Action onGroupSmall, Action<string> otherwise)
    {
        if (this == Group) onGroup();
        else if (this == Go) onGo();
        else if (this == PeerToPeer) onPeerToPeer();
        else if (this == GroupSmall) onGroupSmall();
        else otherwise(Value);
    }
}
