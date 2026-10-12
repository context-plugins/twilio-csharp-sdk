using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MetricEnumTwilioEdge>))]
public sealed record MetricEnumTwilioEdge : OpenStringEnum<MetricEnumTwilioEdge>
{
    private MetricEnumTwilioEdge(string value) : base(value)
    {
    }

    public static readonly MetricEnumTwilioEdge UnknownEdge = new("unknown_edge");

    public static readonly MetricEnumTwilioEdge CarrierEdge = new("carrier_edge");

    public static readonly MetricEnumTwilioEdge SipEdge = new("sip_edge");

    public static readonly MetricEnumTwilioEdge SdkEdge = new("sdk_edge");

    public static readonly MetricEnumTwilioEdge ClientEdge = new("client_edge");

    public TResult Match<TResult>(Func<TResult> onUnknownEdge,
        Func<TResult> onCarrierEdge,
        Func<TResult> onSipEdge,
        Func<TResult> onSdkEdge,
        Func<TResult> onClientEdge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnknownEdge => onUnknownEdge(),
            _ when this == CarrierEdge => onCarrierEdge(),
            _ when this == SipEdge => onSipEdge(),
            _ when this == SdkEdge => onSdkEdge(),
            _ when this == ClientEdge => onClientEdge(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknownEdge,
        Action onCarrierEdge,
        Action onSipEdge,
        Action onSdkEdge,
        Action onClientEdge,
        Action<string> otherwise)
    {
        if (this == UnknownEdge) onUnknownEdge();
        else if (this == CarrierEdge) onCarrierEdge();
        else if (this == SipEdge) onSipEdge();
        else if (this == SdkEdge) onSdkEdge();
        else if (this == ClientEdge) onClientEdge();
        else otherwise(Value);
    }
}
