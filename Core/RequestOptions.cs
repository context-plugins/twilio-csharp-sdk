using Microsoft.Extensions.Logging;

namespace TwilioSdk.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
