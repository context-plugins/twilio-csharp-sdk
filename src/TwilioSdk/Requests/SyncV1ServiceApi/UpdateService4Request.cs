using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.SyncV1ServiceApi;

/// <summary>
/// The inputs of the UpdateService4 operation.
/// </summary>
public sealed record UpdateService4Request
{
    /// <summary>
    /// The SID of the Service resource to update.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The URL we should call when Sync objects are manipulated.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? WebhookUrl { get; init; }

    /// <summary>
    /// A string that you assign to describe the resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Whether the service instance should call <c>webhook_url</c> when client endpoints connect to Sync. The default is <c>false</c>.
    /// </summary>
    public bool? ReachabilityWebhooksEnabled { get; init; }

    /// <summary>
    /// Whether token identities in the Service must be granted access to Sync objects by using the <see href="https://www.twilio.com/docs/sync/api/sync-permissions">Permissions</see> resource.
    /// </summary>
    public bool? AclEnabled { get; init; }

    /// <summary>
    /// Whether every <c>endpoint_disconnected</c> event should occur after a configurable delay. The default is <c>false</c>, where the <c>endpoint_disconnected</c> event occurs immediately after disconnection. When <c>true</c>, intervening reconnections can prevent the <c>endpoint_disconnected</c> event.
    /// </summary>
    public bool? ReachabilityDebouncingEnabled { get; init; }

    /// <summary>
    /// The reachability event delay in milliseconds if <c>reachability_debouncing_enabled</c> = <c>true</c>.  Must be between 1,000 and 30,000 and defaults to 5,000. This is the number of milliseconds after the last running client disconnects, and a Sync identity is declared offline, before the webhook is called if all endpoints remain offline. A reconnection from the same identity by any endpoint during this interval prevents the webhook from being called.
    /// </summary>
    public int? ReachabilityDebouncingWindow { get; init; }

    /// <summary>
    /// Whether the Service instance should call <c>webhook_url</c> when the REST API is used to update Sync objects. The default is <c>false</c>.
    /// </summary>
    public bool? WebhooksFromRestEnabled { get; init; }
}
