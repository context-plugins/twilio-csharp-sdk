<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1UsAppToPerson — operations

Accessor: `client.MessagingV1UsAppToPerson` · Source: `src/TwilioSdk/Api/MessagingV1UsAppToPerson.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUsAppToPerson

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateUsAppToPerson(CreateUsAppToPersonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `BrandRegistrationSid`, `Description`, `MessageFlow`, `MessageSamples`, `UsAppToPersonUsecase`, `HasEmbeddedLinks`, `HasEmbeddedPhone`
- **Returns**: `MessagingV1ServiceUsAppToPersonResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateUsAppToPersonRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPerson/CreateUsAppToPersonRequest.cs` |
| `MessagingV1ServiceUsAppToPersonResponse` | `src/TwilioSdk/Models/AnyOf/MessagingV1ServiceUsAppToPersonResponse.cs` |

### DeleteUsAppToPerson

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteUsAppToPerson(DeleteUsAppToPersonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteUsAppToPersonRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPerson/DeleteUsAppToPersonRequest.cs` |

### FetchUsAppToPerson

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchUsAppToPerson(FetchUsAppToPersonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceUsAppToPersonResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchUsAppToPersonRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPerson/FetchUsAppToPersonRequest.cs` |
| `MessagingV1ServiceUsAppToPersonResponse` | `src/TwilioSdk/Models/AnyOf/MessagingV1ServiceUsAppToPersonResponse.cs` |

### ListUsAppToPerson

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUsAppToPerson(ListUsAppToPersonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUsAppToPersonResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUsAppToPersonRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPerson/ListUsAppToPersonRequest.cs` |
| `ListUsAppToPersonResponse` | `src/TwilioSdk/Models/ListUsAppToPersonResponse.cs` |

### UpdateUsAppToPerson

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateUsAppToPerson(UpdateUsAppToPersonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MessagingServiceSid`, `Sid`, `HasEmbeddedLinks`, `HasEmbeddedPhone`, `MessageSamples`, `MessageFlow`, `Description`, `AgeGated`, `DirectLending`
- **Returns**: `MessagingV1ServiceUsAppToPersonResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateUsAppToPersonRequest` | `src/TwilioSdk/Requests/MessagingV1UsAppToPerson/UpdateUsAppToPersonRequest.cs` |
| `MessagingV1ServiceUsAppToPersonResponse` | `src/TwilioSdk/Models/AnyOf/MessagingV1ServiceUsAppToPersonResponse.cs` |

