using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The strategy Conversation Orchestrator uses to assign communications to conversations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConversationGroupingType3>))]
public sealed record ConversationGroupingType3 : OpenStringEnum<ConversationGroupingType3>
{
    private ConversationGroupingType3(string value) : base(value)
    {
    }

    public static readonly ConversationGroupingType3 GroupByProfile = new("GROUP_BY_PROFILE");

    public static readonly ConversationGroupingType3 GroupByParticipantAddresses = new(
        "GROUP_BY_PARTICIPANT_ADDRESSES");

    public static readonly ConversationGroupingType3 GroupByParticipantAddressesAndChannelType = new(
        "GROUP_BY_PARTICIPANT_ADDRESSES_AND_CHANNEL_TYPE");

    public TResult Match<TResult>(Func<TResult> onGroupByProfile,
        Func<TResult> onGroupByParticipantAddresses,
        Func<TResult> onGroupByParticipantAddressesAndChannelType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GroupByProfile => onGroupByProfile(),
            _ when this == GroupByParticipantAddresses => onGroupByParticipantAddresses(),
            _ when this == GroupByParticipantAddressesAndChannelType => onGroupByParticipantAddressesAndChannelType(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroupByProfile,
        Action onGroupByParticipantAddresses,
        Action onGroupByParticipantAddressesAndChannelType,
        Action<string> otherwise)
    {
        if (this == GroupByProfile) onGroupByProfile();
        else if (this == GroupByParticipantAddresses) onGroupByParticipantAddresses();
        else if (this == GroupByParticipantAddressesAndChannelType) onGroupByParticipantAddressesAndChannelType();
        else otherwise(Value);
    }
}
