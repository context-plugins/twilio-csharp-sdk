<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifyV2FormApi — operations

Accessor: `client.VerifyV2FormApi` · Source: `src/TwilioSdk/Api/VerifyV2FormApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### FetchForm

- **Server group**: `Default3`
- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `FetchForm(FetchFormRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FormType`
- **Returns**: `VerifyV2Form`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `FetchFormRequest` | `src/TwilioSdk/Requests/VerifyV2FormApi/FetchFormRequest.cs` |
| `FormEnumFormTypes` | `src/TwilioSdk/Models/Enums/FormEnumFormTypes.cs` |
| `VerifyV2Form` | `src/TwilioSdk/Models/VerifyV2Form.cs` |

