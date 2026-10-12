using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The third-party political vetting provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumVettingProvider>))]
public sealed record TollfreeVerificationEnumVettingProvider : OpenStringEnum<TollfreeVerificationEnumVettingProvider>
{
    private TollfreeVerificationEnumVettingProvider(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumVettingProvider CampaignVerify = new("CAMPAIGN_VERIFY");

    public TResult Match<TResult>(Func<TResult> onCampaignVerify, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CampaignVerify => onCampaignVerify(),
            _ => otherwise(Value)
        };

    public void Match(Action onCampaignVerify, Action<string> otherwise)
    {
        if (this == CampaignVerify) onCampaignVerify();
        else otherwise(Value);
    }
}
