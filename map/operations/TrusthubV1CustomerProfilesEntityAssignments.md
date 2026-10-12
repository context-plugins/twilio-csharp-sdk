<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1CustomerProfilesEntityAssignments — operations

Accessor: `client.TrusthubV1CustomerProfilesEntityAssignments` · Source: `src/TwilioSdk/Api/TrusthubV1CustomerProfilesEntityAssignments.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerProfileEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCustomerProfileEntityAssignment(CreateCustomerProfileEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `ObjectSid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileEntityAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCustomerProfileEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEntityAssignments/CreateCustomerProfileEntityAssignmentRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileEntityAssignment` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileEntityAssignment.cs` |

### DeleteCustomerProfileEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCustomerProfileEntityAssignment(DeleteCustomerProfileEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCustomerProfileEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEntityAssignments/DeleteCustomerProfileEntityAssignmentRequest.cs` |

### FetchCustomerProfileEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCustomerProfileEntityAssignment(FetchCustomerProfileEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `Sid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileEntityAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCustomerProfileEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEntityAssignments/FetchCustomerProfileEntityAssignmentRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileEntityAssignment` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileEntityAssignment.cs` |

### ListCustomerProfileEntityAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCustomerProfileEntityAssignment(ListCustomerProfileEntityAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`
- **Query params (wire ← C#)**: `ObjectType` ← `ObjectType`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCustomerProfileEntityAssignmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCustomerProfileEntityAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesEntityAssignments/ListCustomerProfileEntityAssignmentRequest.cs` |
| `ListCustomerProfileEntityAssignmentResponse` | `src/TwilioSdk/Models/ListCustomerProfileEntityAssignmentResponse.cs` |

