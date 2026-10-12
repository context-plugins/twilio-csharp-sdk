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
using TwilioSdk.Requests.TaskrouterV1TaskQueueCumulativeStatistics;

namespace TwilioSdk.Api;

public sealed class TaskrouterV1TaskQueueCumulativeStatistics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TaskrouterV1TaskQueueCumulativeStatistics(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    public Task<TaskrouterV1WorkspaceTaskQueueTaskQueueCumulativeStatistics> FetchTaskQueueCumulativeStatistics(FetchTaskQueueCumulativeStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default8("/v1/Workspaces/{WorkspaceSid}/TaskQueues/{TaskQueueSid}/CumulativeStatistics"),
            [
                new TemplateParam("WorkspaceSid", request.WorkspaceSid),
                new TemplateParam("TaskQueueSid", request.TaskQueueSid),
            ],
            [
                new Param("EndDate", request.EndDate?.ToIso8601()),
                new Param("Minutes", request.Minutes),
                new Param("StartDate", request.StartDate?.ToIso8601()),
                new Param("TaskChannel", request.TaskChannel),
                new Param("SplitByWaitTime", request.SplitByWaitTime),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskrouterV1WorkspaceTaskQueueTaskQueueCumulativeStatistics>(),
            RawErrorResponse.Instance,
            [_auth.AccountSidAuthToken],
            requestOptions,
            cancellationToken);
}
