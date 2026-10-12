<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2DependentHostedNumberOrder — operations

Accessor: `client.NumbersV2DependentHostedNumberOrder` · Source: `src/TwilioSdk/Api/NumbersV2DependentHostedNumberOrder.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDependentHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListDependentHostedNumberOrder(ListDependentHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SigningDocumentSid`
- **Query params (wire ← C#)**: `Status` ← `Status`, `PhoneNumber` ← `PhoneNumber`, `IncomingPhoneNumberSid` ← `IncomingPhoneNumberSid`, `FriendlyName` ← `FriendlyName`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListDependentHostedNumberOrderResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListDependentHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2DependentHostedNumberOrder/ListDependentHostedNumberOrderRequest.cs` |
| `DependentHostedNumberOrderEnumStatus` | `src/TwilioSdk/Models/Enums/DependentHostedNumberOrderEnumStatus.cs` |
| `ListDependentHostedNumberOrderResponse` | `src/TwilioSdk/Models/ListDependentHostedNumberOrderResponse.cs` |

