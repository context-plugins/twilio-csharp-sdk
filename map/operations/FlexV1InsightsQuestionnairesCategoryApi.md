<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsQuestionnairesCategoryApi — operations

Accessor: `client.FlexV1InsightsQuestionnairesCategoryApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsQuestionnairesCategoryApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInsightsQuestionnairesCategory

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInsightsQuestionnairesCategory(CreateInsightsQuestionnairesCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `FlexV1InsightsQuestionnairesCategory`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInsightsQuestionnairesCategoryRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesCategoryApi/CreateInsightsQuestionnairesCategoryRequest.cs` |
| `FlexV1InsightsQuestionnairesCategory` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnairesCategory.cs` |

### DeleteInsightsQuestionnairesCategory

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteInsightsQuestionnairesCategory(DeleteInsightsQuestionnairesCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategorySid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInsightsQuestionnairesCategoryRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesCategoryApi/DeleteInsightsQuestionnairesCategoryRequest.cs` |

### ListInsightsQuestionnairesCategory

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsQuestionnairesCategory(ListInsightsQuestionnairesCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsQuestionnairesCategoryResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsQuestionnairesCategoryRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesCategoryApi/ListInsightsQuestionnairesCategoryRequest.cs` |
| `ListInsightsQuestionnairesCategoryResponse` | `src/TwilioSdk/Models/ListInsightsQuestionnairesCategoryResponse.cs` |

### UpdateInsightsQuestionnairesCategory

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInsightsQuestionnairesCategory(UpdateInsightsQuestionnairesCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CategorySid`, `Name`
- **Returns**: `FlexV1InsightsQuestionnairesCategory`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInsightsQuestionnairesCategoryRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesCategoryApi/UpdateInsightsQuestionnairesCategoryRequest.cs` |
| `FlexV1InsightsQuestionnairesCategory` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnairesCategory.cs` |

