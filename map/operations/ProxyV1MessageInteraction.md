<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1MessageInteraction — operations

Accessor: `client.ProxyV1MessageInteraction` · Source: `src/TwilioSdk/Api/ProxyV1MessageInteraction.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMessageInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateMessageInteraction(CreateMessageInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `ParticipantSid`
- **Returns**: `ProxyV1ServiceSessionParticipantMessageInteraction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateMessageInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1MessageInteraction/CreateMessageInteractionRequest.cs` |
| `ProxyV1ServiceSessionParticipantMessageInteraction` | `src/TwilioSdk/Models/ProxyV1ServiceSessionParticipantMessageInteraction.cs` |

### FetchMessageInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchMessageInteraction(FetchMessageInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `ParticipantSid`, `Sid`
- **Returns**: `ProxyV1ServiceSessionParticipantMessageInteraction`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchMessageInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1MessageInteraction/FetchMessageInteractionRequest.cs` |
| `ProxyV1ServiceSessionParticipantMessageInteraction` | `src/TwilioSdk/Models/ProxyV1ServiceSessionParticipantMessageInteraction.cs` |

### ListMessageInteraction

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListMessageInteraction(ListMessageInteractionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `ParticipantSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListMessageInteractionResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListMessageInteractionRequest` | `src/TwilioSdk/Requests/ProxyV1MessageInteraction/ListMessageInteractionRequest.cs` |
| `ListMessageInteractionResponse` | `src/TwilioSdk/Models/ListMessageInteractionResponse.cs` |

