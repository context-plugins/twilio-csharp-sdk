<!-- Generated file — do not edit; regenerated with the SDK. -->

# Api20100401Payment — operations

Accessor: `client.Api20100401Payment` · Source: `src/TwilioSdk/Api/Api20100401Payment.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePayments

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `CreatePayments(CreatePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `IdempotencyKey`, `StatusCallback`
- **Returns**: `ApiV2010AccountCallPayments`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreatePaymentsRequest` | `src/TwilioSdk/Requests/Api20100401Payment/CreatePaymentsRequest.cs` |
| `PaymentsEnumBankAccountType` | `src/TwilioSdk/Models/Enums/PaymentsEnumBankAccountType.cs` |
| `PaymentsEnumPaymentMethod` | `src/TwilioSdk/Models/Enums/PaymentsEnumPaymentMethod.cs` |
| `PaymentsEnumTokenType` | `src/TwilioSdk/Models/Enums/PaymentsEnumTokenType.cs` |
| `Confirmation` | `src/TwilioSdk/Models/Enums/Confirmation.cs` |
| `ApiV2010AccountCallPayments` | `src/TwilioSdk/Models/ApiV2010AccountCallPayments.cs` |

### UpdatePayments

- **Auth**: `options.AccountSidAuthToken`
- **Signature**: `UpdatePayments(UpdatePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountSid`, `CallSid`, `Sid`, `IdempotencyKey`, `StatusCallback`
- **Returns**: `ApiV2010AccountCallPayments`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdatePaymentsRequest` | `src/TwilioSdk/Requests/Api20100401Payment/UpdatePaymentsRequest.cs` |
| `PaymentsEnumCapture` | `src/TwilioSdk/Models/Enums/PaymentsEnumCapture.cs` |
| `PaymentsEnumStatus` | `src/TwilioSdk/Models/Enums/PaymentsEnumStatus.cs` |
| `ApiV2010AccountCallPayments` | `src/TwilioSdk/Models/ApiV2010AccountCallPayments.cs` |

