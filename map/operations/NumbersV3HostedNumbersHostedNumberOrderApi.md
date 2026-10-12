<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV3HostedNumbersHostedNumberOrderApi — operations

Accessor: `client.NumbersV3HostedNumbersHostedNumberOrderApi` · Source: `src/TwilioSdk/Api/NumbersV3HostedNumbersHostedNumberOrderApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateHostedNumbersHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateHostedNumbersHostedNumberOrder(CreateHostedNumbersHostedNumberOrderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PhoneNumber`, `SmsCapability`
- **Returns**: `NumbersV3HostedNumbersHostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateHostedNumbersHostedNumberOrderOperationRequest` | `src/TwilioSdk/Requests/NumbersV3HostedNumbersHostedNumberOrderApi/CreateHostedNumbersHostedNumberOrderOperationRequest.cs` |
| `AmdStatusCallbackMethod` | `src/TwilioSdk/Models/Enums/AmdStatusCallbackMethod.cs` |
| `DependentOrderEnumVerificationType` | `src/TwilioSdk/Models/Enums/DependentOrderEnumVerificationType.cs` |
| `NumbersV3HostedNumbersHostedNumberOrder` | `src/TwilioSdk/Models/NumbersV3HostedNumbersHostedNumberOrder.cs` |

