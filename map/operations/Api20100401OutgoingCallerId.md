<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401OutgoingCallerId — operations

Accessor: `client.Api20100401OutgoingCallerId` · Source: `src/TwilioSdk/Api/Api20100401OutgoingCallerId.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteOutgoingCallerId

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteOutgoingCallerId(DeleteOutgoingCallerIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteOutgoingCallerIdRequest` | `src/TwilioSdk/Requests/Api20100401OutgoingCallerId/DeleteOutgoingCallerIdRequest.cs` |

### FetchOutgoingCallerId

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchOutgoingCallerId(FetchOutgoingCallerIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountOutgoingCallerId`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchOutgoingCallerIdRequest` | `src/TwilioSdk/Requests/Api20100401OutgoingCallerId/FetchOutgoingCallerIdRequest.cs` |
| `ApiV2010AccountOutgoingCallerId` | `src/TwilioSdk/Models/ApiV2010AccountOutgoingCallerId.cs` |

### ListOutgoingCallerId

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListOutgoingCallerId(ListOutgoingCallerIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`
- **Query params (wire ← C#)**: `PhoneNumber` ← `PhoneNumber`, `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListOutgoingCallerIdResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListOutgoingCallerIdRequest` | `src/TwilioSdk/Requests/Api20100401OutgoingCallerId/ListOutgoingCallerIdRequest.cs` |
| `ListOutgoingCallerIdResponse` | `src/TwilioSdk/Models/ListOutgoingCallerIdResponse.cs` |

### UpdateOutgoingCallerId

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateOutgoingCallerId(UpdateOutgoingCallerIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `Sid`
- **Returns**: `ApiV2010AccountOutgoingCallerId`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateOutgoingCallerIdRequest` | `src/TwilioSdk/Requests/Api20100401OutgoingCallerId/UpdateOutgoingCallerIdRequest.cs` |
| `ApiV2010AccountOutgoingCallerId` | `src/TwilioSdk/Models/ApiV2010AccountOutgoingCallerId.cs` |

