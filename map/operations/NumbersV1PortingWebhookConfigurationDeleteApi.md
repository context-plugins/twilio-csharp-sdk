<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1PortingWebhookConfigurationDeleteApi — operations

Accessor: `client.NumbersV1PortingWebhookConfigurationDeleteApi` · Source: `src/TwilioSdk/Api/NumbersV1PortingWebhookConfigurationDeleteApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePortingWebhookConfigurationDelete

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `DeletePortingWebhookConfigurationDelete(DeletePortingWebhookConfigurationDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WebhookType`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeletePortingWebhookConfigurationDeleteRequest` | `src/TwilioSdk/Requests/NumbersV1PortingWebhookConfigurationDeleteApi/DeletePortingWebhookConfigurationDeleteRequest.cs` |
| `PortingWebhookConfigurationDeleteEnumWebhookType` | `src/TwilioSdk/Models/Enums/PortingWebhookConfigurationDeleteEnumWebhookType.cs` |

