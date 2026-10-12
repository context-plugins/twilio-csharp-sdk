using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The webhook version. Default value is <c>v2</c> which includes all the latest fields. Version <c>v1</c> is legacy and may be removed in the future.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebhookEnumVersion>))]
public sealed record WebhookEnumVersion : OpenStringEnum<WebhookEnumVersion>
{
    private WebhookEnumVersion(string value) : base(value)
    {
    }

    public static readonly WebhookEnumVersion V1 = new("v1");

    public static readonly WebhookEnumVersion V2 = new("v2");

    public TResult Match<TResult>(Func<TResult> onV1, Func<TResult> onV2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V1 => onV1(),
            _ when this == V2 => onV2(),
            _ => otherwise(Value)
        };

    public void Match(Action onV1, Action onV2, Action<string> otherwise)
    {
        if (this == V1) onV1();
        else if (this == V2) onV2();
        else otherwise(Value);
    }
}
