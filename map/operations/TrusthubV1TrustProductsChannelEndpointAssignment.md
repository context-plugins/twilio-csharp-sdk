<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1TrustProductsChannelEndpointAssignment — operations

Accessor: `client.TrusthubV1TrustProductsChannelEndpointAssignment` · Source: `src/TwilioSdk/Api/TrusthubV1TrustProductsChannelEndpointAssignment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustProductChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTrustProductChannelEndpointAssignment(CreateTrustProductChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `ChannelEndpointType`, `ChannelEndpointSid`
- **Returns**: `TrusthubV1TrustProductTrustProductChannelEndpointAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrustProductChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsChannelEndpointAssignment/CreateTrustProductChannelEndpointAssignmentRequest.cs` |
| `TrusthubV1TrustProductTrustProductChannelEndpointAssignment` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductChannelEndpointAssignment.cs` |

### DeleteTrustProductChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTrustProductChannelEndpointAssignment(DeleteTrustProductChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrustProductChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsChannelEndpointAssignment/DeleteTrustProductChannelEndpointAssignmentRequest.cs` |

### FetchTrustProductChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTrustProductChannelEndpointAssignment(FetchTrustProductChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `Sid`
- **Returns**: `TrusthubV1TrustProductTrustProductChannelEndpointAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTrustProductChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsChannelEndpointAssignment/FetchTrustProductChannelEndpointAssignmentRequest.cs` |
| `TrusthubV1TrustProductTrustProductChannelEndpointAssignment` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductChannelEndpointAssignment.cs` |

### ListTrustProductChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTrustProductChannelEndpointAssignment(ListTrustProductChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`
- **Query params (wire ← C#)**: `ChannelEndpointSid` ← `ChannelEndpointSid`, `ChannelEndpointSids` ← `ChannelEndpointSids`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTrustProductChannelEndpointAssignmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTrustProductChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsChannelEndpointAssignment/ListTrustProductChannelEndpointAssignmentRequest.cs` |
| `ListTrustProductChannelEndpointAssignmentResponse` | `src/TwilioSdk/Models/ListTrustProductChannelEndpointAssignmentResponse.cs` |

