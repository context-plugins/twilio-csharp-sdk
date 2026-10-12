<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConversationsV1DeliveryReceipt — operations

Accessor: `client.ConversationsV1DeliveryReceipt` · Source: `src/TwilioSdk/Api/ConversationsV1DeliveryReceipt.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchConversationMessageReceipt

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchConversationMessageReceipt(FetchConversationMessageReceiptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `MessageSid`, `Sid`
- **Returns**: `ConversationsV1ConversationConversationMessageConversationMessageReceipt`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchConversationMessageReceiptRequest` | `src/TwilioSdk/Requests/ConversationsV1DeliveryReceipt/FetchConversationMessageReceiptRequest.cs` |
| `ConversationsV1ConversationConversationMessageConversationMessageReceipt` | `src/TwilioSdk/Models/ConversationsV1ConversationConversationMessageConversationMessageReceipt.cs` |

### FetchServiceConversationMessageReceipt

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchServiceConversationMessageReceipt(FetchServiceConversationMessageReceiptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `MessageSid`, `Sid`
- **Returns**: `ServiceConversationMessageReceipt`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchServiceConversationMessageReceiptRequest` | `src/TwilioSdk/Requests/ConversationsV1DeliveryReceipt/FetchServiceConversationMessageReceiptRequest.cs` |
| `ServiceConversationMessageReceipt` | `src/TwilioSdk/Models/ServiceConversationMessageReceipt.cs` |

### ListConversationMessageReceipt

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListConversationMessageReceipt(ListConversationMessageReceiptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConversationSid`, `MessageSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListConversationMessageReceiptResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListConversationMessageReceiptRequest` | `src/TwilioSdk/Requests/ConversationsV1DeliveryReceipt/ListConversationMessageReceiptRequest.cs` |
| `ListConversationMessageReceiptResponse` | `src/TwilioSdk/Models/ListConversationMessageReceiptResponse.cs` |

### ListServiceConversationMessageReceipt

- **Server group**: `Default7`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListServiceConversationMessageReceipt(ListServiceConversationMessageReceiptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChatServiceSid`, `ConversationSid`, `MessageSid`
- **Query params (wire ← C#)**: `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListServiceConversationMessageReceiptResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListServiceConversationMessageReceiptRequest` | `src/TwilioSdk/Requests/ConversationsV1DeliveryReceipt/ListServiceConversationMessageReceiptRequest.cs` |
| `ListServiceConversationMessageReceiptResponse` | `src/TwilioSdk/Models/ListServiceConversationMessageReceiptResponse.cs` |

