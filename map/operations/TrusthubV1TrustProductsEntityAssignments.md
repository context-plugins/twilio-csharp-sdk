<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1TrustProductsEntityAssignments — operations

Accessor: `client.TrusthubV1TrustProductsEntityAssignments` · Source: `src/TwilioSdk/Api/TrusthubV1TrustProductsEntityAssignments.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrustProductEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateTrustProductEntityAssignment(CreateTrustProductEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `ObjectSid`
- **Returns**: `TrusthubV1TrustProductTrustProductEntityAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrustProductEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEntityAssignments/CreateTrustProductEntityAssignmentRequest.cs` |
| `TrusthubV1TrustProductTrustProductEntityAssignment` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductEntityAssignment.cs` |

### DeleteTrustProductEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteTrustProductEntityAssignment(DeleteTrustProductEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrustProductEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEntityAssignments/DeleteTrustProductEntityAssignmentRequest.cs` |

### FetchTrustProductEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTrustProductEntityAssignment(FetchTrustProductEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`, `Sid`
- **Returns**: `TrusthubV1TrustProductTrustProductEntityAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTrustProductEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEntityAssignments/FetchTrustProductEntityAssignmentRequest.cs` |
| `TrusthubV1TrustProductTrustProductEntityAssignment` | `src/TwilioSdk/Models/TrusthubV1TrustProductTrustProductEntityAssignment.cs` |

### ListTrustProductEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListTrustProductEntityAssignment(ListTrustProductEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TrustProductSid`
- **Query params (wire ← C#)**: `ObjectType` ← `ObjectType`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListTrustProductEntityAssignmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListTrustProductEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1TrustProductsEntityAssignments/ListTrustProductEntityAssignmentRequest.cs` |
| `ListTrustProductEntityAssignmentResponse` | `src/TwilioSdk/Models/ListTrustProductEntityAssignmentResponse.cs` |

