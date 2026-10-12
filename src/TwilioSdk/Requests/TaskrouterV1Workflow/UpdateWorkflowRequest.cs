using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1Workflow;

/// <summary>
/// The inputs of the UpdateWorkflow operation.
/// </summary>
public sealed record UpdateWorkflowRequest
{
    /// <summary>
    /// The SID of the Workspace with the Workflow to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// The SID of the Workflow resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Workflow resource. For example, <c>Inbound Call Workflow</c> or <c>2014 Outbound Campaign</c>.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The URL from your application that will process task assignment events. See <see href="https://www.twilio.com/docs/taskrouter/handle-assignment-callbacks">Handling Task Assignment Callback</see> for more details.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? AssignmentCallbackUrl { get; init; }

    /// <summary>
    /// The URL that we should call when a call to the <c>assignment_callback_url</c> fails.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? FallbackAssignmentCallbackUrl { get; init; }

    /// <summary>
    /// A JSON string that contains the rules to apply to the Workflow. See <see href="https://www.twilio.com/docs/taskrouter/workflow-configuration">Configuring Workflows</see> for more information.
    /// </summary>
    public string? Configuration { get; init; }

    /// <summary>
    /// How long TaskRouter will wait for a confirmation response from your application after it assigns a Task to a Worker. Can be up to <c>86,400</c> (24 hours) and the default is <c>120</c>.
    /// </summary>
    public int? TaskReservationTimeout { get; init; }

    /// <summary>
    /// Whether or not to re-evaluate Tasks. The default is <c>false</c>, which means Tasks in the Workflow will not be processed through the assignment loop again.
    /// </summary>
    public string? ReEvaluateTasks { get; init; }
}
