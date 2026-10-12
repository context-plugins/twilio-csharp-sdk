using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.StudioV1Engagement;

/// <summary>
/// The inputs of the CreateEngagement operation.
/// </summary>
public sealed record CreateEngagementRequest
{
    /// <summary>
    /// The SID of the Flow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// The Contact phone number to start a Studio Flow Engagement, available as variable <c>{{contact.channel.address}}</c>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The Twilio phone number to send messages or initiate calls from during the Flow Engagement. Available as variable <c>{{flow.channel.address}}</c>
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// A JSON string we will add to your flow's context and that you can access as variables inside your flow. For example, if you pass in <c>Parameters={'name':'Zeke'}</c> then inside a widget you can reference the variable <c>{{flow.data.name}}</c> which will return the string 'Zeke'. Note: the JSON value must explicitly be passed as a string, not as a hash object. Depending on your particular HTTP library, you may need to add quotes or URL encode your JSON string.
    /// </summary>
    public object? Parameters { get; init; }
}
