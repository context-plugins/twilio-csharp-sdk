using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The status of the sender.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelsSenderEnumStatus>))]
public sealed record ChannelsSenderEnumStatus : OpenStringEnum<ChannelsSenderEnumStatus>
{
    private ChannelsSenderEnumStatus(string value) : base(value)
    {
    }

    public static readonly ChannelsSenderEnumStatus Creating = new("CREATING");

    public static readonly ChannelsSenderEnumStatus Online = new("ONLINE");

    public static readonly ChannelsSenderEnumStatus Offline = new("OFFLINE");

    public static readonly ChannelsSenderEnumStatus PendingVerification = new("PENDING_VERIFICATION");

    public static readonly ChannelsSenderEnumStatus Verifying = new("VERIFYING");

    public static readonly ChannelsSenderEnumStatus OnlineUpdating = new("ONLINE:UPDATING");

    public static readonly ChannelsSenderEnumStatus TwilioReview = new("TWILIO_REVIEW");

    public static readonly ChannelsSenderEnumStatus Draft = new("DRAFT");

    public static readonly ChannelsSenderEnumStatus Stubbed = new("STUBBED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onOnline,
        Func<TResult> onOffline,
        Func<TResult> onPendingVerification,
        Func<TResult> onVerifying,
        Func<TResult> onOnlineUpdating,
        Func<TResult> onTwilioReview,
        Func<TResult> onDraft,
        Func<TResult> onStubbed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Online => onOnline(),
            _ when this == Offline => onOffline(),
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == Verifying => onVerifying(),
            _ when this == OnlineUpdating => onOnlineUpdating(),
            _ when this == TwilioReview => onTwilioReview(),
            _ when this == Draft => onDraft(),
            _ when this == Stubbed => onStubbed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onOnline,
        Action onOffline,
        Action onPendingVerification,
        Action onVerifying,
        Action onOnlineUpdating,
        Action onTwilioReview,
        Action onDraft,
        Action onStubbed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Online) onOnline();
        else if (this == Offline) onOffline();
        else if (this == PendingVerification) onPendingVerification();
        else if (this == Verifying) onVerifying();
        else if (this == OnlineUpdating) onOnlineUpdating();
        else if (this == TwilioReview) onTwilioReview();
        else if (this == Draft) onDraft();
        else if (this == Stubbed) onStubbed();
        else otherwise(Value);
    }
}
