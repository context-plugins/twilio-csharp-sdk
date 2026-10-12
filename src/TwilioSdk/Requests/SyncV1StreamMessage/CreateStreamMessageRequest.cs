namespace TwilioSdk.Requests.SyncV1StreamMessage;

/// <summary>
/// The inputs of the CreateStreamMessage operation.
/// </summary>
public sealed record CreateStreamMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/sync/api/service">Sync Service</see> to create the new Stream Message in.
    /// </summary>
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the Sync Stream to create the new Stream Message resource for.
    /// </summary>
    public required string StreamSid { get; init; }

    /// <summary>
    /// A JSON string that represents an arbitrary, schema-less object that makes up the Stream Message body. Can be up to 4 KiB in length.
    /// </summary>
    public required object Data { get; init; }
}
