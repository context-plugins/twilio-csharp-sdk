using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Method21>))]
public sealed record Method21 : OpenStringEnum<Method21>
{
    private Method21(string value) : base(value)
    {
    }

    public static readonly Method21 Post = new("POST");

    public static readonly Method21 Get = new("GET");

    public static readonly Method21 Put = new("PUT");

    public static readonly Method21 Delete = new("DELETE");

    public static readonly Method21 Patch = new("PATCH");

    public TResult Match<TResult>(Func<TResult> onPost,
        Func<TResult> onGet,
        Func<TResult> onPut,
        Func<TResult> onDelete,
        Func<TResult> onPatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Get => onGet(),
            _ when this == Put => onPut(),
            _ when this == Delete => onDelete(),
            _ when this == Patch => onPatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost,
        Action onGet,
        Action onPut,
        Action onDelete,
        Action onPatch,
        Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Get) onGet();
        else if (this == Put) onPut();
        else if (this == Delete) onDelete();
        else if (this == Patch) onPatch();
        else otherwise(Value);
    }
}
