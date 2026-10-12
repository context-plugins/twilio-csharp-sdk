using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The type of TaskQueue to prioritize when Workers are receiving Tasks from both types of TaskQueues. Can be: <c>LIFO</c> or <c>FIFO</c> and the default is <c>FIFO</c>. For more information, see <see href="https://www.twilio.com/docs/taskrouter/queue-ordering-last-first-out-lifo">Queue Ordering</see>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WorkspaceEnumQueueOrder>))]
public sealed record WorkspaceEnumQueueOrder : OpenStringEnum<WorkspaceEnumQueueOrder>
{
    private WorkspaceEnumQueueOrder(string value) : base(value)
    {
    }

    public static readonly WorkspaceEnumQueueOrder Fifo = new("FIFO");

    public static readonly WorkspaceEnumQueueOrder Lifo = new("LIFO");

    public TResult Match<TResult>(Func<TResult> onFifo, Func<TResult> onLifo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fifo => onFifo(),
            _ when this == Lifo => onLifo(),
            _ => otherwise(Value)
        };

    public void Match(Action onFifo, Action onLifo, Action<string> otherwise)
    {
        if (this == Fifo) onFifo();
        else if (this == Lifo) onLifo();
        else otherwise(Value);
    }
}
