using System;
using System.Collections.Generic;
using TwilioSdk.Core.Authentication.Basic;
using TwilioSdk.Core.Configuration;
using TwilioSdk.Core.Hooks;
using TwilioSdk.Servers;

namespace TwilioSdk;

public class TwilioSdkClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to null to wait indefinitely.
    /// </summary>
    public TimeSpan? StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// This API uses <see href="https://www.twilio.com/docs/glossary/what-is-basic-authentication">basic authentication</see>. Use an <see href="https://www.twilio.com/docs/iam/api-keys">API key</see> as the username and the API key secret as the password. You can also use your account SID and auth token, but limit their use to local testing.
    /// </summary>
    public BasicAuthCredentials? AccountSidAuthToken { get; set; }
}
