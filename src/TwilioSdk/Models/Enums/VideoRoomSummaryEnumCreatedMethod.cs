using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<VideoRoomSummaryEnumCreatedMethod>))]
public sealed record VideoRoomSummaryEnumCreatedMethod : OpenStringEnum<VideoRoomSummaryEnumCreatedMethod>
{
    private VideoRoomSummaryEnumCreatedMethod(string value) : base(value)
    {
    }

    public static readonly VideoRoomSummaryEnumCreatedMethod Sdk = new("sdk");

    public static readonly VideoRoomSummaryEnumCreatedMethod AdHoc = new("ad_hoc");

    public static readonly VideoRoomSummaryEnumCreatedMethod Api = new("api");

    public TResult Match<TResult>(Func<TResult> onSdk,
        Func<TResult> onAdHoc,
        Func<TResult> onApi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sdk => onSdk(),
            _ when this == AdHoc => onAdHoc(),
            _ when this == Api => onApi(),
            _ => otherwise(Value)
        };

    public void Match(Action onSdk, Action onAdHoc, Action onApi, Action<string> otherwise)
    {
        if (this == Sdk) onSdk();
        else if (this == AdHoc) onAdHoc();
        else if (this == Api) onApi();
        else otherwise(Value);
    }
}
