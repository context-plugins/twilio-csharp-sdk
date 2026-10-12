<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioV2FlowTestUserApi — operations

Accessor: `client.StudioV2FlowTestUserApi` · Source: `src/TwilioSdk/Api/StudioV2FlowTestUserApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchTestUser

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchTestUser(FetchTestUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `StudioV2FlowTestUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchTestUserRequest` | `src/TwilioSdk/Requests/StudioV2FlowTestUserApi/FetchTestUserRequest.cs` |
| `StudioV2FlowTestUser` | `src/TwilioSdk/Models/StudioV2FlowTestUser.cs` |

### UpdateTestUser

- **Server group**: `Default11`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateTestUser(UpdateTestUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `TestUsers`
- **Returns**: `StudioV2FlowTestUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTestUserRequest` | `src/TwilioSdk/Requests/StudioV2FlowTestUserApi/UpdateTestUserRequest.cs` |
| `StudioV2FlowTestUser` | `src/TwilioSdk/Models/StudioV2FlowTestUser.cs` |

