<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1RoleApi — operations

Accessor: `client.ConversationsV1RoleApi` · Source: `src/TwilioSdk/Api/ConversationsV1RoleApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateRole(CreateRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FriendlyName`, `Type`, `Permission`
- **Returns**: `ConversationsV1Role`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/CreateRoleRequest.cs` |
| `RoleEnumRoleType` | `src/TwilioSdk/Models/Enums/RoleEnumRoleType.cs` |
| `ConversationsV1Role` | `src/TwilioSdk/Models/ConversationsV1Role.cs` |

### CreateServiceRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceRole(CreateServiceRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `FriendlyName`, `Type`, `Permission`
- **Returns**: `ConversationsV1ServiceServiceRole`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/CreateServiceRoleRequest.cs` |
| `ServiceRoleEnumRoleType` | `src/TwilioSdk/Models/Enums/ServiceRoleEnumRoleType.cs` |
| `ConversationsV1ServiceServiceRole` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceRole.cs` |

### DeleteRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteRole(DeleteRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/DeleteRoleRequest.cs` |

### DeleteServiceRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceRole(DeleteServiceRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/DeleteServiceRoleRequest.cs` |

### FetchRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchRole(FetchRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1Role`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/FetchRoleRequest.cs` |
| `ConversationsV1Role` | `src/TwilioSdk/Models/ConversationsV1Role.cs` |

### FetchServiceRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceRole(FetchServiceRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceRole`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/FetchServiceRoleRequest.cs` |
| `ConversationsV1ServiceServiceRole` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceRole.cs` |

### ListRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListRole(ListRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListRoleResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/ListRoleRequest.cs` |
| `ListRoleResponse` | `src/TwilioSdk/Models/ListRoleResponse.cs` |

### ListServiceRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceRole(ListServiceRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceRoleResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/ListServiceRoleRequest.cs` |
| `ListServiceRoleResponse` | `src/TwilioSdk/Models/ListServiceRoleResponse.cs` |

### UpdateRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateRole(UpdateRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Permission`
- **Returns**: `ConversationsV1Role`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/UpdateRoleRequest.cs` |
| `ConversationsV1Role` | `src/TwilioSdk/Models/ConversationsV1Role.cs` |

### UpdateServiceRole

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceRole(UpdateServiceRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`, `Permission`
- **Returns**: `ConversationsV1ServiceServiceRole`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceRoleRequest` | `src/TwilioSdk/Requests/ConversationsV1RoleApi/UpdateServiceRoleRequest.cs` |
| `ConversationsV1ServiceServiceRole` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceRole.cs` |

