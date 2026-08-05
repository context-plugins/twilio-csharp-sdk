using Microsoft.Extensions.Logging;

namespace Twilio.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
