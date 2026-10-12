using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV2Execution;

/// <summary>
/// The inputs of the CreateExecution2 operation.
/// </summary>
public sealed record CreateExecution2Request
{
    /// <summary>
    /// The SID of the Excecution's Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The Contact phone number to start a Studio Flow Execution, available as variable <c>{{contact.channel.address}}</c>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The Twilio phone number to send messages or initiate calls from during the Flow's Execution. Available as variable <c>{{flow.channel.address}}</c>. For SMS, this can also be a Messaging Service SID.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// JSON data that will be added to the Flow's context and that can be accessed as variables inside your Flow. For example, if you pass in <c>Parameters={"name":"Zeke"}</c>, a widget in your Flow can reference the variable <c>{{flow.data.name}}</c>, which returns "Zeke". Note: the JSON value must explicitly be passed as a string, not as a hash object. Depending on your particular HTTP library, you may need to add quotes or URL encode the JSON string.
    /// </summary>
    public object? Parameters { get; init; }
}
