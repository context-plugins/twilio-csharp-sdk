<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1Assessments — operations

Accessor: `client.FlexV1Assessments` · Source: `src/TwilioSdk/Api/FlexV1Assessments.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInsightsAssessments

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInsightsAssessments(CreateInsightsAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategorySid`, `CategoryName`, `SegmentId`, `AgentId`, `Offset`, `MetricId`, `MetricName`, `AnswerText`, `AnswerId`, `QuestionnaireSid`
- **Returns**: `FlexV1InsightsAssessments`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInsightsAssessmentsRequest` | `src/TwilioSdk/Requests/FlexV1Assessments/CreateInsightsAssessmentsRequest.cs` |
| `FlexV1InsightsAssessments` | `src/TwilioSdk/Models/FlexV1InsightsAssessments.cs` |

### ListInsightsAssessments

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsAssessments(ListInsightsAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `SegmentId` ← `SegmentId`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsAssessmentsResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsAssessmentsRequest` | `src/TwilioSdk/Requests/FlexV1Assessments/ListInsightsAssessmentsRequest.cs` |
| `ListInsightsAssessmentsResponse` | `src/TwilioSdk/Models/ListInsightsAssessmentsResponse.cs` |

### UpdateInsightsAssessments

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInsightsAssessments(UpdateInsightsAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentSid`, `Offset`, `AnswerText`, `AnswerId`
- **Returns**: `FlexV1InsightsAssessments`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInsightsAssessmentsRequest` | `src/TwilioSdk/Requests/FlexV1Assessments/UpdateInsightsAssessmentsRequest.cs` |
| `FlexV1InsightsAssessments` | `src/TwilioSdk/Models/FlexV1InsightsAssessments.cs` |

