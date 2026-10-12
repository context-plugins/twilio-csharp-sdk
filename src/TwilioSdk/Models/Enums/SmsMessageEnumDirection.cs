using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SmsMessageEnumDirection>))]
public sealed record SmsMessageEnumDirection : OpenStringEnum<SmsMessageEnumDirection>
{
    private SmsMessageEnumDirection(string value) : base(value)
    {
    }

    public static readonly SmsMessageEnumDirection Inbound = new("inbound");

    public static readonly SmsMessageEnumDirection OutboundApi = new("outbound-api");

    public static readonly SmsMessageEnumDirection OutboundCall = new("outbound-call");

    public static readonly SmsMessageEnumDirection OutboundReply = new("outbound-reply");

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
