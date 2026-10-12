using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1CredentialApi;

/// <summary>
/// The inputs of the UpdateCredential operation.
/// </summary>
public sealed record UpdateCredentialRequest
{
    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The type of push-notification service the credential is for. Can be: <c>fcm</c>, <c>gcm</c>, or <c>apn</c>.
    /// </summary>
    public CredentialEnumPushType? Type { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the new resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// [APN only] The URL encoded representation of the certificate. For example,
    /// `-----BEGIN CERTIFICATE-----
    /// MIIFnTCCBIWgAwIBAgIIAjy9H849+E8wDQYJKoZIhvcNAQEF.....A==
    /// -----END CERTIFICATE-----`.
    /// </summary>
    public string? Certificate { get; init; }

    /// <summary>
    /// [APN only] The URL encoded representation of the private key. For example,
    /// `-----BEGIN RSA PRIVATE KEY-----
    /// MIIEpQIBAAKCAQEAuyf/lNrH9ck8DmNyo3fG...
    /// -----END RSA PRIVATE KEY-----`.
    /// </summary>
    public string? PrivateKey { get; init; }

    /// <summary>
    /// [APN only] Whether to send the credential to sandbox APNs. Can be <c>true</c> to send to sandbox APNs or <c>false</c> to send to production.
    /// </summary>
    public bool? Sandbox { get; init; }

    /// <summary>
    /// [GCM only] The API key for the project that was obtained from the Google Developer console for your GCM Service application credential.
    /// </summary>
    public string? ApiKey { get; init; }

    /// <summary>
    /// [FCM only] The <b>Server key</b> of your project from the Firebase console, found under Settings / Cloud messaging.
    /// </summary>
    public string? Secret { get; init; }
}
