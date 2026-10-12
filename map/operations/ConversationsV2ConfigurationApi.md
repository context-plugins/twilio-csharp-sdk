<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV2ConfigurationApi — operations

Accessor: `client.ConversationsV2ConfigurationApi` · Source: `src/TwilioSdk/Api/ConversationsV2ConfigurationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateConfiguration(CreateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ConversationsV2OperationAccepted`
- **Error**: `ApiException<CreateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV2ConfigurationApi/CreateConfigurationRequest.cs` |
| `V2ControlPlaneConfigurationsRequest` | `src/TwilioSdk/Models/V2ControlPlaneConfigurationsRequest.cs` |
| `ConversationsV2OperationAccepted` | `src/TwilioSdk/Models/ConversationsV2OperationAccepted.cs` |
| `CreateConfigurationError` | `src/TwilioSdk/Errors/CreateConfigurationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### DeleteConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteConfiguration(DeleteConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2OperationAccepted`
- **Error**: `ApiException<DeleteConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [404, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV2ConfigurationApi/DeleteConfigurationRequest.cs` |
| `ConversationsV2OperationAccepted` | `src/TwilioSdk/Models/ConversationsV2OperationAccepted.cs` |
| `DeleteConfigurationError` | `src/TwilioSdk/Errors/DeleteConfigurationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### FetchConfiguration2

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConfiguration2(FetchConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2Configuration`
- **Error**: `ApiException<FetchConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `FetchConfiguration2Request` | `src/TwilioSdk/Requests/ConversationsV2ConfigurationApi/FetchConfiguration2Request.cs` |
| `ConversationsV2Configuration` | `src/TwilioSdk/Models/ConversationsV2Configuration.cs` |
| `FetchConfiguration2Error` | `src/TwilioSdk/Errors/FetchConfiguration2Error.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### ListConfiguration

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConfiguration(ListConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `pageSize` ← `PageSize`, `pageToken` ← `PageToken`, `memoryStoreId` ← `MemoryStoreId`
- **Returns**: `V2ControlPlaneConfigurationsResponse`
- **Error**: `ApiException<ListConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigurationRequest` | `src/TwilioSdk/Requests/ConversationsV2ConfigurationApi/ListConfigurationRequest.cs` |
| `V2ControlPlaneConfigurationsResponse` | `src/TwilioSdk/Models/V2ControlPlaneConfigurationsResponse.cs` |
| `ListConfigurationError` | `src/TwilioSdk/Errors/ListConfigurationError.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

### UpdateConfiguration2

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateConfiguration2(UpdateConfiguration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV2OperationAccepted`
- **Error**: `ApiException<UpdateConfiguration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetAccountsCallsRecordingsSidJson201041408Error1(out AccountsCallsRecordingsSidJson201041408Error1)` [400, 404, 409, 429, 500, 503] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfiguration2Request` | `src/TwilioSdk/Requests/ConversationsV2ConfigurationApi/UpdateConfiguration2Request.cs` |
| `V2ControlPlaneConfigurationsRequest1` | `src/TwilioSdk/Models/V2ControlPlaneConfigurationsRequest1.cs` |
| `ConversationsV2OperationAccepted` | `src/TwilioSdk/Models/ConversationsV2OperationAccepted.cs` |
| `UpdateConfiguration2Error` | `src/TwilioSdk/Errors/UpdateConfiguration2Error.cs` |
| `AccountsCallsRecordingsSidJson201041408Error1` | `src/TwilioSdk/Models/AccountsCallsRecordingsSidJson201041408Error1.cs` |

