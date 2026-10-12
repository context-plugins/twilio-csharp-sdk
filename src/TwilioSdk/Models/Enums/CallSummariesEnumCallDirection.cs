using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CallSummariesEnumCallDirection>))]
public sealed record CallSummariesEnumCallDirection : OpenStringEnum<CallSummariesEnumCallDirection>
{
    private CallSummariesEnumCallDirection(string value) : base(value)
    {
    }

    public static readonly CallSummariesEnumCallDirection OutboundApi = new("outbound_api");

    public static readonly CallSummariesEnumCallDirection OutboundDial = new("outbound_dial");

    public static readonly CallSummariesEnumCallDirection Inbound = new("inbound");

    public static readonly CallSummariesEnumCallDirection TrunkingOriginating = new("trunking_originating");

    public static readonly CallSummariesEnumCallDirection TrunkingTerminating = new("trunking_terminating");

    public TResult Match<TResult>(Func<TResult> onOutboundApi,
        Func<TResult> onOutboundDial,
        Func<TResult> onInbound,
        Func<TResult> onTrunkingOriginating,
        Func<TResult> onTrunkingTerminating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OutboundApi => onOutboundApi(),
            _ when this == OutboundDial => onOutboundDial(),
            _ when this == Inbound => onInbound(),
            _ when this == TrunkingOriginating => onTrunkingOriginating(),
            _ when this == TrunkingTerminating => onTrunkingTerminating(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutboundApi,
        Action onOutboundDial,
        Action onInbound,
        Action onTrunkingOriginating,
        Action onTrunkingTerminating,
        Action<string> otherwise)
    {
        if (this == OutboundApi) onOutboundApi();
        else if (this == OutboundDial) onOutboundDial();
        else if (this == Inbound) onInbound();
        else if (this == TrunkingOriginating) onTrunkingOriginating();
        else if (this == TrunkingTerminating) onTrunkingTerminating();
        else otherwise(Value);
    }
}
