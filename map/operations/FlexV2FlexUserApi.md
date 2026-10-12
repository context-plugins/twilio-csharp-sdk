<!-- Generated file — do not edit; regenerated with the SDK. -->

# FlexV2FlexUserApi — operations

Accessor: `client.FlexV2FlexUserApi` · Source: `src/TwilioSdk/Api/FlexV2FlexUserApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchFlexUser

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchFlexUser(FetchFlexUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceSid`, `FlexUserSid`
- **Returns**: `FlexV2FlexUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFlexUserRequest` | `src/TwilioSdk/Requests/FlexV2FlexUserApi/FetchFlexUserRequest.cs` |
| `FlexV2FlexUser` | `src/TwilioSdk/Models/FlexV2FlexUser.cs` |

### UpdateFlexUser

- **Server group**: `Default13`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateFlexUser(UpdateFlexUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceSid`, `FlexUserSid`
- **Returns**: `FlexV2FlexUser`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateFlexUserRequest` | `src/TwilioSdk/Requests/FlexV2FlexUserApi/UpdateFlexUserRequest.cs` |
| `FlexV2FlexUser` | `src/TwilioSdk/Models/FlexV2FlexUser.cs` |

