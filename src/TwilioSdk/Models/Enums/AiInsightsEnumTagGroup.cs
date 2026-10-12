using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AiInsightsEnumTagGroup>))]
public sealed record AiInsightsEnumTagGroup : OpenStringEnum<AiInsightsEnumTagGroup>
{
    private AiInsightsEnumTagGroup(string value) : base(value)
    {
    }

    public static readonly AiInsightsEnumTagGroup Topics = new("topics");

    public TResult Match<TResult>(Func<TResult> onTopics, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Topics => onTopics(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopics, Action<string> otherwise)
    {
        if (this == Topics) onTopics();
        else otherwise(Value);
    }
}
