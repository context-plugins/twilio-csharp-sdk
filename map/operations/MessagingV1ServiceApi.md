<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1ServiceApi — operations

Accessor: `client.MessagingV1ServiceApi` · Source: `src/TwilioSdk/Api/MessagingV1ServiceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateService(CreateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`
- **Returns**: `MessagingV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceRequest` | `src/TwilioSdk/Requests/MessagingV1ServiceApi/CreateServiceRequest.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `ServiceEnumScanMessageContent` | `src/TwilioSdk/Models/Enums/ServiceEnumScanMessageContent.cs` |
| `MessagingV1Service` | `src/TwilioSdk/Models/MessagingV1Service.cs` |

### DeleteService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteService(DeleteServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceRequest` | `src/TwilioSdk/Requests/MessagingV1ServiceApi/DeleteServiceRequest.cs` |

### FetchService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchService(FetchServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceRequest` | `src/TwilioSdk/Requests/MessagingV1ServiceApi/FetchServiceRequest.cs` |
| `MessagingV1Service` | `src/TwilioSdk/Models/MessagingV1Service.cs` |

### ListService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListService(ListServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceRequest` | `src/TwilioSdk/Requests/MessagingV1ServiceApi/ListServiceRequest.cs` |
| `ListServiceResponse` | `src/TwilioSdk/Models/ListServiceResponse.cs` |

### UpdateService

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateService(UpdateServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `MessagingV1Service`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceRequest` | `src/TwilioSdk/Requests/MessagingV1ServiceApi/UpdateServiceRequest.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `ServiceEnumScanMessageContent` | `src/TwilioSdk/Models/Enums/ServiceEnumScanMessageContent.cs` |
| `MessagingV1Service` | `src/TwilioSdk/Models/MessagingV1Service.cs` |

