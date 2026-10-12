using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Where a proxy number must be located relative to the participant identifier. Can be: <c>country</c>, <c>area-code</c>, or <c>extended-area-code</c>. The default value is <c>country</c> and more specific areas than <c>country</c> are only available in North America.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceEnumGeoMatchLevel>))]
public sealed record ServiceEnumGeoMatchLevel : OpenStringEnum<ServiceEnumGeoMatchLevel>
{
    private ServiceEnumGeoMatchLevel(string value) : base(value)
    {
    }

    public static readonly ServiceEnumGeoMatchLevel AreaCode = new("area-code");

    public static readonly ServiceEnumGeoMatchLevel Overlay = new("overlay");

    public static readonly ServiceEnumGeoMatchLevel Radius = new("radius");

    public static readonly ServiceEnumGeoMatchLevel Country = new("country");

    public TResult Match<TResult>(Func<TResult> onAreaCode,
        Func<TResult> onOverlay,
        Func<TResult> onRadius,
        Func<TResult> onCountry,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AreaCode => onAreaCode(),
            _ when this == Overlay => onOverlay(),
            _ when this == Radius => onRadius(),
            _ when this == Country => onCountry(),
            _ => otherwise(Value)
        };

    public void Match(Action onAreaCode, Action onOverlay, Action onRadius, Action onCountry, Action<string> otherwise)
    {
        if (this == AreaCode) onAreaCode();
        else if (this == Overlay) onOverlay();
        else if (this == Radius) onRadius();
        else if (this == Country) onCountry();
        else otherwise(Value);
    }
}
