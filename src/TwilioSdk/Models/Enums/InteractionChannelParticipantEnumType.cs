using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Participant type. Can be: <c>agent</c>, <c>customer</c>, <c>supervisor</c>, <c>external</c>, <c>unknown</c>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InteractionChannelParticipantEnumType>))]
public sealed record InteractionChannelParticipantEnumType : OpenStringEnum<InteractionChannelParticipantEnumType>
{
    private InteractionChannelParticipantEnumType(string value) : base(value)
    {
    }

    public static readonly InteractionChannelParticipantEnumType Supervisor = new("supervisor");

    public static readonly InteractionChannelParticipantEnumType Customer = new("customer");

    public static readonly InteractionChannelParticipantEnumType External = new("external");

    public static readonly InteractionChannelParticipantEnumType Agent = new("agent");

    public static readonly InteractionChannelParticipantEnumType Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onSupervisor,
        Func<TResult> onCustomer,
        Func<TResult> onExternal,
        Func<TResult> onAgent,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Supervisor => onSupervisor(),
            _ when this == Customer => onCustomer(),
            _ when this == External => onExternal(),
            _ when this == Agent => onAgent(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onSupervisor,
        Action onCustomer,
        Action onExternal,
        Action onAgent,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Supervisor) onSupervisor();
        else if (this == Customer) onCustomer();
        else if (this == External) onExternal();
        else if (this == Agent) onAgent();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
