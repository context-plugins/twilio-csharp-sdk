using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// Sort order direction, ascending or descending
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BundleEnumSortDirection>))]
public sealed record BundleEnumSortDirection : OpenStringEnum<BundleEnumSortDirection>
{
    private BundleEnumSortDirection(string value) : base(value)
    {
    }

    public static readonly BundleEnumSortDirection Asc = new("ASC");

    public static readonly BundleEnumSortDirection Desc = new("DESC");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
