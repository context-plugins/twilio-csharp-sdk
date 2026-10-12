using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The direction of the message. Can be: <c>inbound</c> for incoming messages, <c>outbound-api</c> for messages created by the REST API, <c>outbound-call</c> for messages created during a call, or <c>outbound-reply</c> for messages created in response to an incoming message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageEnumDirection>))]
public sealed record MessageEnumDirection : OpenStringEnum<MessageEnumDirection>
{
    private MessageEnumDirection(string value) : base(value)
    {
    }

    public static readonly MessageEnumDirection Inbound = new("inbound");

    public static readonly MessageEnumDirection OutboundApi = new("outbound-api");

    public static readonly MessageEnumDirection OutboundCall = new("outbound-call");

    public static readonly MessageEnumDirection OutboundReply = new("outbound-reply");

    public TResult Match<TResult>(Func<TResult> onInbound,
        Func<TResult> onOutboundApi,
        Func<TResult> onOutboundCall,
        Func<TResult> onOutboundReply,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == OutboundApi => onOutboundApi(),
            _ when this == OutboundCall => onOutboundCall(),
            _ when this == OutboundReply => onOutboundReply(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound,
        Action onOutboundApi,
        Action onOutboundCall,
        Action onOutboundReply,
        Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == OutboundApi) onOutboundApi();
        else if (this == OutboundCall) onOutboundCall();
        else if (this == OutboundReply) onOutboundReply();
        else otherwise(Value);
    }
}
