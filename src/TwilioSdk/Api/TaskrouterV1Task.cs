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
using TwilioSdk.Requests.TaskrouterV1Task;

namespace TwilioSdk.Api;

public sealed class TaskrouterV1Task
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskrouterV1Task(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<TaskrouterV1WorkspaceTask> CreateTask(CreateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Timeout", request.Timeout),
                new Param("Priority", request.Priority),
                new Param("TaskChannel", request.TaskChannel),
                new Param("WorkflowSid", request.WorkflowSid),
                new Param("Attributes", request.Attributes),
                new Param("VirtualStartTime", request.VirtualStartTime),
                new Param("RoutingTarget", request.RoutingTarget),
                new Param("IgnoreCapacity", request.IgnoreCapacity),
                new Param("TaskQueueSid", request.TaskQueueSid)),
            JsonResponse.Create<TaskrouterV1WorkspaceTask>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task DeleteTask(DeleteTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("If-Match", request.IfMatch), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<TaskrouterV1WorkspaceTask> FetchTask(FetchTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskrouterV1WorkspaceTask>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<ListTaskResponse> ListTask(ListTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid)],
            [
                new Param("Priority", request.Priority),
                new Param("AssignmentStatus", request.AssignmentStatus),
                new Param("WorkflowSid", request.WorkflowSid),
                new Param("WorkflowName", request.WorkflowName),
                new Param("TaskQueueSid", request.TaskQueueSid),
                new Param("TaskQueueName", request.TaskQueueName),
                new Param("EvaluateTaskAttributes", request.EvaluateTaskAttributes),
                new Param("RoutingTarget", request.RoutingTarget),
                new Param("Ordering", request.Ordering),
                new Param("HasAddons", request.HasAddons),
                new Param("PageSize", request.PageSize),
                new Param("Page", request.Page),
                new Param("PageToken", request.PageToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListTaskResponse>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);

    public Task<TaskrouterV1WorkspaceTask> UpdateTask(UpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Tasks/{Sid}"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid), new TemplateParam("Sid", request.Sid)],
            [],
            [new HeaderParam("If-Match", request.IfMatch), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("Attributes", request.Attributes),
                new Param("AssignmentStatus", request.AssignmentStatus),
                new Param("Reason", request.Reason),
                new Param("Priority", request.Priority),
                new Param("TaskChannel", request.TaskChannel),
                new Param("VirtualStartTime", request.VirtualStartTime)),
            JsonResponse.Create<TaskrouterV1WorkspaceTask>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
