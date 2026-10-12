using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DiscoverableCredentials>))]
public sealed record DiscoverableCredentials : OpenStringEnum<DiscoverableCredentials>
{
    private DiscoverableCredentials(string value) : base(value)
    {
    }

    public static readonly DiscoverableCredentials Required = new("required");

    public static readonly DiscoverableCredentials Preferred = new("preferred");

    public static readonly DiscoverableCredentials Discouraged = new("discouraged");

    public TResult Match<TResult>(Func<TResult> onRequired,
        Func<TResult> onPreferred,
        Func<TResult> onDiscouraged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Preferred => onPreferred(),
            _ when this == Discouraged => onDiscouraged(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onPreferred, Action onDiscouraged, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Preferred) onPreferred();
        else if (this == Discouraged) onDiscouraged();
        else otherwise(Value);
    }
}
