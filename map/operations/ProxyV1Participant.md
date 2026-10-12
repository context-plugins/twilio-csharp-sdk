<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProxyV1Participant — operations

Accessor: `client.ProxyV1Participant` · Source: `src/TwilioSdk/Api/ProxyV1Participant.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateParticipant2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateParticipant2(CreateParticipant2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `Identifier`
- **Returns**: `ProxyV1ServiceSessionParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateParticipant2Request` | `src/TwilioSdk/Requests/ProxyV1Participant/CreateParticipant2Request.cs` |
| `ProxyV1ServiceSessionParticipant` | `src/TwilioSdk/Models/ProxyV1ServiceSessionParticipant.cs` |

### DeleteParticipant2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteParticipant2(DeleteParticipant2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteParticipant2Request` | `src/TwilioSdk/Requests/ProxyV1Participant/DeleteParticipant2Request.cs` |

### FetchParticipant3

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchParticipant3(FetchParticipant3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`, `Sid`
- **Returns**: `ProxyV1ServiceSessionParticipant`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchParticipant3Request` | `src/TwilioSdk/Requests/ProxyV1Participant/FetchParticipant3Request.cs` |
| `ProxyV1ServiceSessionParticipant` | `src/TwilioSdk/Models/ProxyV1ServiceSessionParticipant.cs` |

### ListParticipant2

- **Server group**: `Default10`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListParticipant2(ListParticipant2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServiceSid`, `SessionSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListParticipantResponse1`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListParticipant2Request` | `src/TwilioSdk/Requests/ProxyV1Participant/ListParticipant2Request.cs` |
| `ListParticipantResponse1` | `src/TwilioSdk/Models/ListParticipantResponse1.cs` |

