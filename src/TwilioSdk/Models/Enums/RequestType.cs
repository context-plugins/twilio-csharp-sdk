using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RequestType>))]
public sealed record RequestType : OpenStringEnum<RequestType>
{
    private RequestType(string value) : base(value)
    {
    }

    public static readonly RequestType New = new("NEW");

    public static readonly RequestType Migration = new("MIGRATION");

    public static readonly RequestType Lease = new("LEASE");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onMigration,
        Func<TResult> onLease,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Migration => onMigration(),
            _ when this == Lease => onLease(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onMigration, Action onLease, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Migration) onMigration();
        else if (this == Lease) onLease();
        else otherwise(Value);
    }
}
