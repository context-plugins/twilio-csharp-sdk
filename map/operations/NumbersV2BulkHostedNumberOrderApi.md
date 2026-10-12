<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV2BulkHostedNumberOrderApi — operations

Accessor: `client.NumbersV2BulkHostedNumberOrderApi` · Source: `src/TwilioSdk/Api/NumbersV2BulkHostedNumberOrderApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBulkHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateBulkHostedNumberOrder(CreateBulkHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NumbersV2BulkHostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateBulkHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2BulkHostedNumberOrderApi/CreateBulkHostedNumberOrderRequest.cs` |
| `NumbersV2BulkHostedNumberOrder` | `src/TwilioSdk/Models/NumbersV2BulkHostedNumberOrder.cs` |

### FetchBulkHostedNumberOrder

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchBulkHostedNumberOrder(FetchBulkHostedNumberOrderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BulkHostingSid`
- **Query params (wire ← C#)**: `OrderStatus` ← `OrderStatus`
- **Returns**: `NumbersV2BulkHostedNumberOrder`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchBulkHostedNumberOrderRequest` | `src/TwilioSdk/Requests/NumbersV2BulkHostedNumberOrderApi/FetchBulkHostedNumberOrderRequest.cs` |
| `NumbersV2BulkHostedNumberOrder` | `src/TwilioSdk/Models/NumbersV2BulkHostedNumberOrder.cs` |

