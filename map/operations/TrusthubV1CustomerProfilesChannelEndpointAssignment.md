<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrusthubV1CustomerProfilesChannelEndpointAssignment — operations

Accessor: `client.TrusthubV1CustomerProfilesChannelEndpointAssignment` · Source: `src/TwilioSdk/Api/TrusthubV1CustomerProfilesChannelEndpointAssignment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCustomerProfileChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateCustomerProfileChannelEndpointAssignment(CreateCustomerProfileChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `ChannelEndpointType`, `ChannelEndpointSid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateCustomerProfileChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesChannelEndpointAssignment/CreateCustomerProfileChannelEndpointAssignmentRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment.cs` |

### DeleteCustomerProfileChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteCustomerProfileChannelEndpointAssignment(DeleteCustomerProfileChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteCustomerProfileChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesChannelEndpointAssignment/DeleteCustomerProfileChannelEndpointAssignmentRequest.cs` |

### FetchCustomerProfileChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchCustomerProfileChannelEndpointAssignment(FetchCustomerProfileChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`, `Sid`
- **Returns**: `TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchCustomerProfileChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesChannelEndpointAssignment/FetchCustomerProfileChannelEndpointAssignmentRequest.cs` |
| `TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment` | `src/TwilioSdk/Models/TrusthubV1CustomerProfileCustomerProfileChannelEndpointAssignment.cs` |

### ListCustomerProfileChannelEndpointAssignment

- **Server group**: `Default9`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListCustomerProfileChannelEndpointAssignment(ListCustomerProfileChannelEndpointAssignmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CustomerProfileSid`
- **Query params (wire ← C#)**: `ChannelEndpointSid` ← `ChannelEndpointSid`, `ChannelEndpointSids` ← `ChannelEndpointSids`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListCustomerProfileChannelEndpointAssignmentResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListCustomerProfileChannelEndpointAssignmentRequest` | `src/TwilioSdk/Requests/TrusthubV1CustomerProfilesChannelEndpointAssignment/ListCustomerProfileChannelEndpointAssignmentRequest.cs` |
| `ListCustomerProfileChannelEndpointAssignmentResponse` | `src/TwilioSdk/Models/ListCustomerProfileChannelEndpointAssignmentResponse.cs` |

