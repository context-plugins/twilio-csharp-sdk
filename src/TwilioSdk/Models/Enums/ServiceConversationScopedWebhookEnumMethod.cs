using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ServiceConversationScopedWebhookEnumMethod>))]
public sealed record ServiceConversationScopedWebhookEnumMethod : OpenStringEnum<ServiceConversationScopedWebhookEnumMethod>
{
    private ServiceConversationScopedWebhookEnumMethod(string value) : base(value)
    {
    }

    public static readonly ServiceConversationScopedWebhookEnumMethod Get = new("get");

    public static readonly ServiceConversationScopedWebhookEnumMethod Post = new("post");

    public TResult Match<TResult>(Func<TResult> onGet, Func<TResult> onPost, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Post => onPost(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet, Action onPost, Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Post) onPost();
        else otherwise(Value);
    }
}
