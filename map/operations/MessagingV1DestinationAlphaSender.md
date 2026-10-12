<!-- Generated file — do not edit; regenerated with the SDK. -->

# MessagingV1DestinationAlphaSender — operations

Accessor: `client.MessagingV1DestinationAlphaSender` · Source: `src/TwilioSdk/Api/MessagingV1DestinationAlphaSender.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDestinationAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateDestinationAlphaSender(CreateDestinationAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `AlphaSender`
- **Returns**: `MessagingV1ServiceDestinationAlphaSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDestinationAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1DestinationAlphaSender/CreateDestinationAlphaSenderRequest.cs` |
| `MessagingV1ServiceDestinationAlphaSender` | `src/TwilioSdk/Models/MessagingV1ServiceDestinationAlphaSender.cs` |

### DeleteDestinationAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteDestinationAlphaSender(DeleteDestinationAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDestinationAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1DestinationAlphaSender/DeleteDestinationAlphaSenderRequest.cs` |

### FetchDestinationAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchDestinationAlphaSender(FetchDestinationAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `Sid`
- **Returns**: `MessagingV1ServiceDestinationAlphaSender`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchDestinationAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1DestinationAlphaSender/FetchDestinationAlphaSenderRequest.cs` |
| `MessagingV1ServiceDestinationAlphaSender` | `src/TwilioSdk/Models/MessagingV1ServiceDestinationAlphaSender.cs` |

### ListDestinationAlphaSender

- **Server group**: `Default1`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListDestinationAlphaSender(ListDestinationAlphaSenderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`
- **Query params (wire ← C#)**: `IsoCountryCode` ← `IsoCountryCode`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListDestinationAlphaSenderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDestinationAlphaSenderRequest` | `src/TwilioSdk/Requests/MessagingV1DestinationAlphaSender/ListDestinationAlphaSenderRequest.cs` |
| `ListDestinationAlphaSenderResponse` | `src/TwilioSdk/Models/ListDestinationAlphaSenderResponse.cs` |

