<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1AlphaSender — operations

Accessor: `client.MessagingV1AlphaSender` · Source: `src/TwilioSdk/Api/MessagingV1AlphaSender.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateAlphaSender(CreateAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `AlphaSender`
- **Returns**: `MessagingV1ServiceAlphaSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1AlphaSender/CreateAlphaSenderRequest.cs` |
| `MessagingV1ServiceAlphaSender` | `src/TwilioSdk/Models/MessagingV1ServiceAlphaSender.cs` |

### DeleteAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteAlphaSender(DeleteAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1AlphaSender/DeleteAlphaSenderRequest.cs` |

### FetchAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAlphaSender(FetchAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceAlphaSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1AlphaSender/FetchAlphaSenderRequest.cs` |
| `MessagingV1ServiceAlphaSender` | `src/TwilioSdk/Models/MessagingV1ServiceAlphaSender.cs` |

### ListAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAlphaSender(ListAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAlphaSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1AlphaSender/ListAlphaSenderRequest.cs` |
| `ListAlphaSenderResponse` | `src/TwilioSdk/Models/ListAlphaSenderResponse.cs` |

