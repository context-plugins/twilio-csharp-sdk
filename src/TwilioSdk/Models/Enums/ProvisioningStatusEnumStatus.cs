using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Email Provisioning Status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisioningStatusEnumStatus>))]
public sealed record ProvisioningStatusEnumStatus : OpenStringEnum<ProvisioningStatusEnumStatus>
{
    private ProvisioningStatusEnumStatus(string value) : base(value)
    {
    }

    public static readonly ProvisioningStatusEnumStatus Active = new("active");

    public static readonly ProvisioningStatusEnumStatus InProgress = new("in-progress");

    public static readonly ProvisioningStatusEnumStatus NotConfigured = new("not-configured");

    public static readonly ProvisioningStatusEnumStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInProgress,
        Func<TResult> onNotConfigured,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == InProgress => onInProgress(),
            _ when this == NotConfigured => onNotConfigured(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onInProgress,
        Action onNotConfigured,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == InProgress) onInProgress();
        else if (this == NotConfigured) onNotConfigured();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
