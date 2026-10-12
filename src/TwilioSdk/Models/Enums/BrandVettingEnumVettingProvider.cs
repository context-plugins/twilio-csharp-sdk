using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The third-party provider that has conducted the vetting. One of “CampaignVerify” (Campaign Verify tokens) or “AEGIS” (Secondary Vetting).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrandVettingEnumVettingProvider>))]
public sealed record BrandVettingEnumVettingProvider : OpenStringEnum<BrandVettingEnumVettingProvider>
{
    private BrandVettingEnumVettingProvider(string value) : base(value)
    {
    }

    public static readonly BrandVettingEnumVettingProvider CampaignVerify = new("campaign-verify");

    public static readonly BrandVettingEnumVettingProvider Aegis = new("aegis");

    public TResult Match<TResult>(Func<TResult> onCampaignVerify,
        Func<TResult> onAegis,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CampaignVerify => onCampaignVerify(),
            _ when this == Aegis => onAegis(),
            _ => otherwise(Value)
        };

    public void Match(Action onCampaignVerify, Action onAegis, Action<string> otherwise)
    {
        if (this == CampaignVerify) onCampaignVerify();
        else if (this == Aegis) onAegis();
        else otherwise(Value);
    }
}
