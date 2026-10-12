using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Models;
using TwilioSdk.Requests.TaskrouterV1TaskReservation;

namespace TwilioSdk.Api;

public sealed class TaskrouterV1TaskReservation
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskrouterV1TaskReservation(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Tasks reserved for workers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskrouterV1WorkspaceTaskTaskReservation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<TaskrouterV1WorkspaceTaskTaskReservation> FetchTaskReservation(FetchTaskReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{TaskSid}/Reservations/{Sid}"),
            [
                new TemplateParam("WorkspaceSid", request.WorkspaceSid),
                new TemplateParam("TaskSid", request.TaskSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskrouterV1WorkspaceTaskTaskReservation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tasks reserved for workers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListTaskReservationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<ListTaskReservationResponse> ListTaskReservation(ListTaskReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{TaskSid}/Reservations"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("TaskSid", request.TaskSid)],
            [
                new Param("ReservationStatus", request.ReservationStatus),
                new Param("WorkerSid", request.WorkerSid),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTaskReservationResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tasks reserved for workers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskrouterV1WorkspaceTaskTaskReservation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<TaskrouterV1WorkspaceTaskTaskReservation> UpdateTaskReservation(UpdateTaskReservationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{TaskSid}/Reservations/{Sid}"),
            [
                new TemplateParam("WorkspaceSid", request.WorkspaceSid),
                new TemplateParam("TaskSid", request.TaskSid),
                new TemplateParam("Sid", request.Sid),
            ],
            [],
            [new HeaderParam("If-Match", request.IfMatch), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("ReservationStatus", request.ReservationStatus),
                new Param("WorkerActivitySid", request.WorkerActivitySid),
                new Param("Instruction", request.Instruction),
                new Param("DequeuePostWorkActivitySid", request.DequeuePostWorkActivitySid),
                new Param("DequeueFrom", request.DequeueFrom),
                new Param("DequeueRecord", request.DequeueRecord),
                new Param("DequeueTimeout", request.DequeueTimeout),
                new Param("DequeueTo", request.DequeueTo),
                new Param("DequeueStatusCallbackUrl", request.DequeueStatusCallbackUrl),
                new Param("CallFrom", request.CallFrom),
                new Param("CallRecord", request.CallRecord),
                new Param("CallTimeout", request.CallTimeout),
                new Param("CallTo", request.CallTo),
                new Param("CallUrl", request.CallUrl),
                new Param("CallStatusCallbackUrl", request.CallStatusCallbackUrl),
                new Param("CallAccept", request.CallAccept),
                new Param("RedirectCallSid", request.RedirectCallSid),
                new Param("RedirectAccept", request.RedirectAccept),
                new Param("RedirectUrl", request.RedirectUrl),
                new Param("To", request.To),
                new Param("From", request.From),
                new Param("StatusCallback", request.StatusCallback),
                new Param("StatusCallbackMethod", request.StatusCallbackMethod),
                new Param("StatusCallbackEvent", request.StatusCallbackEvent),
                new Param("Timeout", request.Timeout),
                new Param("Record", request.Record),
                new Param("Muted", request.Muted),
                new Param("Beep", request.Beep),
                new Param("StartConferenceOnEnter", request.StartConferenceOnEnter),
                new Param("EndConferenceOnExit", request.EndConferenceOnExit),
                new Param("WaitUrl", request.WaitUrl),
                new Param("WaitMethod", request.WaitMethod),
                new Param("EarlyMedia", request.EarlyMedia),
                new Param("MaxParticipants", request.MaxParticipants),
                new Param("ConferenceStatusCallback", request.ConferenceStatusCallback),
                new Param("ConferenceStatusCallbackMethod", request.ConferenceStatusCallbackMethod),
                new Param("ConferenceStatusCallbackEvent", request.ConferenceStatusCallbackEvent),
                new Param("ConferenceRecord", request.ConferenceRecord),
                new Param("ConferenceTrim", request.ConferenceTrim),
                new Param("RecordingChannels", request.RecordingChannels),
                new Param("RecordingStatusCallback", request.RecordingStatusCallback),
                new Param("RecordingStatusCallbackMethod", request.RecordingStatusCallbackMethod),
                new Param("ConferenceRecordingStatusCallback", request.ConferenceRecordingStatusCallback),
                new Param("ConferenceRecordingStatusCallbackMethod", request.ConferenceRecordingStatusCallbackMethod),
                new Param("Region", request.Region),
                new Param("SipAuthUsername", request.SipAuthUsername),
                new Param("SipAuthPassword", request.SipAuthPassword),
                new Param("DequeueStatusCallbackEvent", request.DequeueStatusCallbackEvent),
                new Param("PostWorkActivitySid", request.PostWorkActivitySid),
                new Param("SupervisorMode", request.SupervisorMode),
                new Param("Supervisor", request.Supervisor),
                new Param("EndConferenceOnCustomerExit", request.EndConferenceOnCustomerExit),
                new Param("BeepOnCustomerEntrance", request.BeepOnCustomerEntrance),
                new Param("JitterBufferSize", request.JitterBufferSize)),
            JsonResponse.Create<TaskrouterV1WorkspaceTaskTaskReservation>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
