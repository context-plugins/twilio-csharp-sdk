<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsQuestionnairesQuestionApi — operations

Accessor: `client.FlexV1InsightsQuestionnairesQuestionApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsQuestionnairesQuestionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInsightsQuestionnairesQuestion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInsightsQuestionnairesQuestion(CreateInsightsQuestionnairesQuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategorySid`, `Question`, `AnswerSetId`, `AllowNa`
- **Returns**: `FlexV1InsightsQuestionnairesQuestion`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInsightsQuestionnairesQuestionRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesQuestionApi/CreateInsightsQuestionnairesQuestionRequest.cs` |
| `FlexV1InsightsQuestionnairesQuestion` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnairesQuestion.cs` |

### DeleteInsightsQuestionnairesQuestion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteInsightsQuestionnairesQuestion(DeleteInsightsQuestionnairesQuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInsightsQuestionnairesQuestionRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesQuestionApi/DeleteInsightsQuestionnairesQuestionRequest.cs` |

### ListInsightsQuestionnairesQuestion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsQuestionnairesQuestion(ListInsightsQuestionnairesQuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `CategorySid` ← `CategorySid`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsQuestionnairesQuestionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsQuestionnairesQuestionRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesQuestionApi/ListInsightsQuestionnairesQuestionRequest.cs` |
| `ListInsightsQuestionnairesQuestionResponse` | `src/TwilioSdk/Models/ListInsightsQuestionnairesQuestionResponse.cs` |

### UpdateInsightsQuestionnairesQuestion

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInsightsQuestionnairesQuestion(UpdateInsightsQuestionnairesQuestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionSid`, `AllowNa`
- **Returns**: `FlexV1InsightsQuestionnairesQuestion`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInsightsQuestionnairesQuestionRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesQuestionApi/UpdateInsightsQuestionnairesQuestionRequest.cs` |
| `FlexV1InsightsQuestionnairesQuestion` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnairesQuestion.cs` |

