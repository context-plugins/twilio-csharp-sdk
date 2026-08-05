using System.Text.Json.Serialization;
using Twilio.Core.Enum;

namespace Twilio.Models.Enums;

/// <summary>
/// Type of Participant in the Conversation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeModel>))]
public sealed record TypeModel : StringEnum<TypeModel>
{
    private TypeModel(string value) : base(value)
    {
    }

    public static readonly TypeModel HumanAgent = new("HUMAN_AGENT");

    public static readonly TypeModel Customer = new("CUSTOMER");

    public static readonly TypeModel AiAgent = new("AI_AGENT");

    public static readonly TypeModel Agent = new("AGENT");

    public static readonly TypeModel Unknown = new("UNKNOWN");

    public static TypeModel FromValue(string value) => FromValueCore(value);
}
