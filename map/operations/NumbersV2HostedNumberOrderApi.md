<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2HostedNumberOrderApi — operations

Accessor: `client.NumbersV2HostedNumberOrderApi` · Source: `src/TwilioSdk/Api/NumbersV2HostedNumberOrderApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateHostedNumberOrder(CreateHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`, `ContactPhoneNumber`, `AddressSid`, `Email`
- **Returns**: `NumbersV2HostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2HostedNumberOrderApi/CreateHostedNumberOrderRequest.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `NumbersV2HostedNumberOrder` | `src/TwilioSdk/Models/NumbersV2HostedNumberOrder.cs` |

### DeleteHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeleteHostedNumberOrder(DeleteHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2HostedNumberOrderApi/DeleteHostedNumberOrderRequest.cs` |

### FetchHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchHostedNumberOrder(FetchHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`
- **Returns**: `NumbersV2HostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2HostedNumberOrderApi/FetchHostedNumberOrderRequest.cs` |
| `NumbersV2HostedNumberOrder` | `src/TwilioSdk/Models/NumbersV2HostedNumberOrder.cs` |

### ListHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListHostedNumberOrder(ListHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Status` ← `Status`, `SmsCapability` ← `SmsCapability`, `PhoneNumber` ← `PhoneNumber`, `IncomingPhoneNumberSid` ← `IncomingPhoneNumberSid`, `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListHostedNumberOrderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2HostedNumberOrderApi/ListHostedNumberOrderRequest.cs` |
| `DependentOrderEnumStatus` | `src/TwilioSdk/Models/Enums/DependentOrderEnumStatus.cs` |
| `ListHostedNumberOrderResponse` | `src/TwilioSdk/Models/ListHostedNumberOrderResponse.cs` |

### UpdateHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdateHostedNumberOrder(UpdateHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Sid`, `Status`
- **Returns**: `NumbersV2HostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2HostedNumberOrderApi/UpdateHostedNumberOrderRequest.cs` |
| `DependentOrderEnumStatus` | `src/TwilioSdk/Models/Enums/DependentOrderEnumStatus.cs` |
| `NumbersV2HostedNumberOrder` | `src/TwilioSdk/Models/NumbersV2HostedNumberOrder.cs` |

