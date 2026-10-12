<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Account — operations

Accessor: `client.Api20100401Account` · Source: `src/TwilioSdk/Api/Api20100401Account.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccount

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateAccount(CreateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2010Account`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateAccountRequest` | `src/TwilioSdk/Requests/Api20100401Account/CreateAccountRequest.cs` |
| `ApiV2010Account` | `src/TwilioSdk/Models/ApiV2010Account.cs` |

### FetchAccount

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchAccount(FetchAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ApiV2010Account`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchAccountRequest` | `src/TwilioSdk/Requests/Api20100401Account/FetchAccountRequest.cs` |
| `ApiV2010Account` | `src/TwilioSdk/Models/ApiV2010Account.cs` |

### ListAccount

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListAccount(ListAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `FriendlyName` ← `FriendlyName`, `Status` ← `Status`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListAccountResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListAccountRequest` | `src/TwilioSdk/Requests/Api20100401Account/ListAccountRequest.cs` |
| `AccountEnumStatus` | `src/TwilioSdk/Models/Enums/AccountEnumStatus.cs` |
| `ListAccountResponse` | `src/TwilioSdk/Models/ListAccountResponse.cs` |

### UpdateAccount

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateAccount(UpdateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `ApiV2010Account`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateAccountRequest` | `src/TwilioSdk/Requests/Api20100401Account/UpdateAccountRequest.cs` |
| `AccountEnumStatus` | `src/TwilioSdk/Models/Enums/AccountEnumStatus.cs` |
| `ApiV2010Account` | `src/TwilioSdk/Models/ApiV2010Account.cs` |

