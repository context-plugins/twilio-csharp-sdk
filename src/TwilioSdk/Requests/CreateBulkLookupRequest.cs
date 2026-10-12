using TwilioSdk.Models;

namespace TwilioSdk.Requests;

/// <summary>
/// The inputs of the CreateBulkLookup operation.
/// </summary>
public sealed record CreateBulkLookupRequest
{
    public LookupRequest? Body { get; init; }
}
