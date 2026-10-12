using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BundleEnumSortBy>))]
public sealed record BundleEnumSortBy : OpenStringEnum<BundleEnumSortBy>
{
    private BundleEnumSortBy(string value) : base(value)
    {
    }

    public static readonly BundleEnumSortBy ValidUntil = new("valid-until");

    public static readonly BundleEnumSortBy DateUpdated = new("date-updated");

    public TResult Match<TResult>(Func<TResult> onValidUntil,
        Func<TResult> onDateUpdated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidUntil => onValidUntil(),
            _ when this == DateUpdated => onDateUpdated(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidUntil, Action onDateUpdated, Action<string> otherwise)
    {
        if (this == ValidUntil) onValidUntil();
        else if (this == DateUpdated) onDateUpdated();
        else otherwise(Value);
    }
}
