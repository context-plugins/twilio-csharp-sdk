using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.TaskrouterV1Event;

/// <summary>
/// The inputs of the ListEvent operation.
/// </summary>
public sealed record ListEventRequest
{
    /// <summary>
    /// The SID of the Workspace with the Events to read. Returns only the Events that pertain to the specified Workspace.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public required string WorkspaceSid { get; init; }

    /// <summary>
    /// Only include Events that occurred on or before this date, specified in GMT as an <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time.
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The type of Events to read. Returns only Events of the type specified.
    /// </summary>
    public string? EventType { get; init; }

    /// <summary>
    /// The period of events to read in minutes. Returns only Events that occurred since this many minutes in the past. The default is <c>15</c> minutes. Task Attributes for Events occuring more 43,200 minutes ago will be redacted.
    /// </summary>
    public int? Minutes { get; init; }

    /// <summary>
    /// The SID of the Reservation with the Events to read. Returns only Events that pertain to the specified Reservation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WR[0-9a-fA-F]{32}$")]
    public string? ReservationSid { get; init; }

    /// <summary>
    /// Only include Events from on or after this date and time, specified in <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> format. Task Attributes for Events older than 30 days will be redacted.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The SID of the TaskQueue with the Events to read. Returns only the Events that pertain to the specified TaskQueue.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WQ[0-9a-fA-F]{32}$")]
    public string? TaskQueueSid { get; init; }

    /// <summary>
    /// The SID of the Task with the Events to read. Returns only the Events that pertain to the specified Task.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WT[0-9a-fA-F]{32}$")]
    public string? TaskSid { get; init; }

    /// <summary>
    /// The SID of the Worker with the Events to read. Returns only the Events that pertain to the specified Worker.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WK[0-9a-fA-F]{32}$")]
    public string? WorkerSid { get; init; }

    /// <summary>
    /// The SID of the Workflow with the Events to read. Returns only the Events that pertain to the specified Workflow.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public string? WorkflowSid { get; init; }

    /// <summary>
    /// The TaskChannel with the Events to read. Returns only the Events that pertain to the specified TaskChannel.
    /// </summary>
    public string? TaskChannel { get; init; }

    /// <summary>
    /// The SID of the Event resource to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^EV[0-9a-fA-F]{32}$")]
    public string? Sid { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
