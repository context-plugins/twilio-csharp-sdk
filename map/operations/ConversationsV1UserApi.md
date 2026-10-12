<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1UserApi — operations

Accessor: `client.ConversationsV1UserApi` · Source: `src/TwilioSdk/Api/ConversationsV1UserApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServiceUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateServiceUser(CreateServiceUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Identity`
- **Returns**: `ConversationsV1ServiceServiceUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateServiceUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/CreateServiceUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceUser` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceUser.cs` |

### CreateUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Identity`
- **Returns**: `ConversationsV1User`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/CreateUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1User` | `src/TwilioSdk/Models/ConversationsV1User.cs` |

### DeleteServiceUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteServiceUser(DeleteServiceUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteServiceUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/DeleteServiceUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### DeleteUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/DeleteUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |

### FetchServiceUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceUser(FetchServiceUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/FetchServiceUserRequest.cs` |
| `ConversationsV1ServiceServiceUser` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceUser.cs` |

### FetchUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchUser(FetchUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1User`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/FetchUserRequest.cs` |
| `ConversationsV1User` | `src/TwilioSdk/Models/ConversationsV1User.cs` |

### ListServiceUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceUser(ListServiceUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceUserResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/ListServiceUserRequest.cs` |
| `ListServiceUserResponse` | `src/TwilioSdk/Models/ListServiceUserResponse.cs` |

### ListUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListUser(ListUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListUserResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/ListUserRequest.cs` |
| `ListUserResponse` | `src/TwilioSdk/Models/ListUserResponse.cs` |

### UpdateServiceUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateServiceUser(UpdateServiceUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `Sid`
- **Returns**: `ConversationsV1ServiceServiceUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateServiceUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/UpdateServiceUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1ServiceServiceUser` | `src/TwilioSdk/Models/ConversationsV1ServiceServiceUser.cs` |

### UpdateUser

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateUser(UpdateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ConversationsV1User`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateUserRequest` | `src/TwilioSdk/Requests/ConversationsV1UserApi/UpdateUserRequest.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ConversationsV1User` | `src/TwilioSdk/Models/ConversationsV1User.cs` |

