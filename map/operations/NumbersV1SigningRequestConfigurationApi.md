<!-- Generated file — do not edit; regenerated with the SDK. -->

# NumbersV1SigningRequestConfigurationApi — operations

Accessor: `client.NumbersV1SigningRequestConfigurationApi` · Source: `src/TwilioSdk/Api/NumbersV1SigningRequestConfigurationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSigningRequestConfiguration

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreateSigningRequestConfiguration(CreateSigningRequestConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NumbersV1SigningRequestConfiguration`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSigningRequestConfigurationRequest` | `src/TwilioSdk/Requests/NumbersV1SigningRequestConfigurationApi/CreateSigningRequestConfigurationRequest.cs` |
| `NumbersV1SigningRequestConfiguration` | `src/TwilioSdk/Models/NumbersV1SigningRequestConfiguration.cs` |

### ListSigningRequestConfiguration

- **Server group**: `Default5`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `ListSigningRequestConfiguration(ListSigningRequestConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `Country` ← `Country`, `Product` ← `Product`, `PageSize` ← `PageSize`, `Page` ← `Page`, `PageToken` ← `PageToken`
- **Returns**: `ListSigningRequestConfigurationResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSigningRequestConfigurationRequest` | `src/TwilioSdk/Requests/NumbersV1SigningRequestConfigurationApi/ListSigningRequestConfigurationRequest.cs` |
| `ListSigningRequestConfigurationResponse` | `src/TwilioSdk/Models/ListSigningRequestConfigurationResponse.cs` |

