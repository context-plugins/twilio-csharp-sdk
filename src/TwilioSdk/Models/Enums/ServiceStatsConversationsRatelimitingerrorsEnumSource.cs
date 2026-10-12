using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Source via which the request came from. Can be sdk, api.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceStatsConversationsRatelimitingerrorsEnumSource>))]
public sealed record ServiceStatsConversationsRatelimitingerrorsEnumSource : OpenStringEnum<ServiceStatsConversationsRatelimitingerrorsEnumSource>
{
    private ServiceStatsConversationsRatelimitingerrorsEnumSource(string value) : base(value)
    {
    }

    public static readonly ServiceStatsConversationsRatelimitingerrorsEnumSource Sdk = new("SDK");

    public static readonly ServiceStatsConversationsRatelimitingerrorsEnumSource Api = new("API");

    public TResult Match<TResult>(Func<TResult> onSdk, Func<TResult> onApi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sdk => onSdk(),
            _ when this == Api => onApi(),
            _ => otherwise(Value)
        };

    public void Match(Action onSdk, Action onApi, Action<string> otherwise)
    {
        if (this == Sdk) onSdk();
        else if (this == Api) onApi();
        else otherwise(Value);
    }
}
