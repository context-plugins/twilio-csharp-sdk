<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1Interaction — operations

Accessor: `client.ProxyV1Interaction` · Source: `src/TwilioSdk/Api/ProxyV1Interaction.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteInteraction(DeleteInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1Interaction/DeleteInteractionRequest.cs` |

### FetchInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchInteraction(FetchInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `Sid`
- **Returns**: `ProxyV1ServiceSessionInteraction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1Interaction/FetchInteractionRequest.cs` |
| `ProxyV1ServiceSessionInteraction` | `src/TwilioSdk/Models/ProxyV1ServiceSessionInteraction.cs` |

### ListInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListInteraction(ListInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListInteractionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1Interaction/ListInteractionRequest.cs` |
| `ListInteractionResponse` | `src/TwilioSdk/Models/ListInteractionResponse.cs` |

