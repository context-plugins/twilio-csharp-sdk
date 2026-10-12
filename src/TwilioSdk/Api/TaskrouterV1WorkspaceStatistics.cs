using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TwilioSdk.Core;
using TwilioSdk.Core.ErrorResponse;
using TwilioSdk.Core.Exceptions;
using TwilioSdk.Core.Extensions;
using TwilioSdk.Core.Models;
using TwilioSdk.Core.Request;
using TwilioSdk.Core.Response;
using TwilioSdk.Models;
using TwilioSdk.Requests.TaskrouterV1WorkspaceStatistics;

namespace TwilioSdk.Api;

public sealed class TaskrouterV1WorkspaceStatistics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskrouterV1WorkspaceStatistics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<TaskrouterV1WorkspaceWorkspaceStatistics> FetchWorkspaceStatistics(FetchWorkspaceStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/Statistics"),
            [new TemplateParam("WorkspaceSid", request.WorkspaceSid)],
            [
                new Param("Minutes", request.Minutes),
                new Param("StartDate", request.StartDate?.ToIso8601()),
                new Param("EndDate", request.EndDate?.ToIso8601()),
                new Param("TaskChannel", request.TaskChannel),
                new Param("SplitByWaitTime", request.SplitByWaitTime),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskrouterV1WorkspaceWorkspaceStatistics>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
