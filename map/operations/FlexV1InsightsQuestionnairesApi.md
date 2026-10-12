<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV1InsightsQuestionnairesApi — operations

Accessor: `client.FlexV1InsightsQuestionnairesApi` · Source: `src/TwilioSdk/Api/FlexV1InsightsQuestionnairesApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInsightsQuestionnaires

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateInsightsQuestionnaires(CreateInsightsQuestionnairesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `FlexV1InsightsQuestionnaires`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateInsightsQuestionnairesRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesApi/CreateInsightsQuestionnairesRequest.cs` |
| `FlexV1InsightsQuestionnaires` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnaires.cs` |

### DeleteInsightsQuestionnaires

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteInsightsQuestionnaires(DeleteInsightsQuestionnairesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionnaireSid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInsightsQuestionnairesRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesApi/DeleteInsightsQuestionnairesRequest.cs` |

### FetchInsightsQuestionnaires

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchInsightsQuestionnaires(FetchInsightsQuestionnairesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionnaireSid`
- **Returns**: `FlexV1InsightsQuestionnaires`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchInsightsQuestionnairesRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesApi/FetchInsightsQuestionnairesRequest.cs` |
| `FlexV1InsightsQuestionnaires` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnaires.cs` |

### ListInsightsQuestionnaires

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInsightsQuestionnaires(ListInsightsQuestionnairesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `IncludeInactive` ← `IncludeInactive`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInsightsQuestionnairesResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInsightsQuestionnairesRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesApi/ListInsightsQuestionnairesRequest.cs` |
| `ListInsightsQuestionnairesResponse` | `src/TwilioSdk/Models/ListInsightsQuestionnairesResponse.cs` |

### UpdateInsightsQuestionnaires

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateInsightsQuestionnaires(UpdateInsightsQuestionnairesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `QuestionnaireSid`, `Active`
- **Returns**: `FlexV1InsightsQuestionnaires`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateInsightsQuestionnairesRequest` | `src/TwilioSdk/Requests/FlexV1InsightsQuestionnairesApi/UpdateInsightsQuestionnairesRequest.cs` |
| `FlexV1InsightsQuestionnaires` | `src/TwilioSdk/Models/FlexV1InsightsQuestionnaires.cs` |

