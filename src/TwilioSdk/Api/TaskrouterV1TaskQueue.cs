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
using TwilioSdk.Requests.TaskrouterV1TaskQueue;

namespace TwilioSdk.Api;

public sealed class TaskrouterV1TaskQueue
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskrouterV1TaskQueue(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<TaskrouterV1WorkspaceTaskQueue> CreateTaskQueue(CreateTaskQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("TargetWorkers", request.TargetWorkers),
                new Param("MaxReservedWorkers", request.MaxReservedWorkers),
                new Param("TaskOrder", request.TaskOrder),
                new Param("ReservationActivitySid", request.ReservationActivitySid),
                new Param("AssignmentActivitySid", request.AssignmentActivitySid)),
            JsonResponse.Create<TaskrouterV1WorkspaceTaskQueue>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task DeleteTaskQueue(DeleteTaskQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<TaskrouterV1WorkspaceTaskQueue> FetchTaskQueue(FetchTaskQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskrouterV1WorkspaceTaskQueue>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListTaskQueueResponse> ListTaskQueue(ListTaskQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid)],
            [
                new Param("FriendlyName", request.FriendlyName),
                new Param("EvaluateWorkerAttributes", request.EvaluateWorkerAttributes),
                new Param("WorkerSid", request.WorkerSid),
                new Param("Ordering", request.Ordering),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTaskQueueResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<TaskrouterV1WorkspaceTaskQueue> UpdateTaskQueue(UpdateTaskQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("FriendlyName", request.FriendlyName),
                new Param("TargetWorkers", request.TargetWorkers),
                new Param("ReservationActivitySid", request.ReservationActivitySid),
                new Param("AssignmentActivitySid", request.AssignmentActivitySid),
                new Param("MaxReservedWorkers", request.MaxReservedWorkers),
                new Param("TaskOrder", request.TaskOrder)),
            JsonResponse.Create<TaskrouterV1WorkspaceTaskQueue>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
