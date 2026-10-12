using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The Category of this WhatsApp Template. One of <c>ACCOUNT_UPDATE</c>, <c>ALERT_UPDATE</c>, <c>APPOINTMENT_UPDATE</c>, <c>AUTO_REPLY</c>, <c>ISSUE_RESOLUTION</c>, <c>PAYMENT_UPDATE</c>, <c>PERSONAL_FINANCE_UPDATE</c>, <c>RESERVATION_UPDATE</c>, <c>SHIPPING_UPDATE</c>, <c>TICKET_UPDATE</c>, <c>TRANSPORTATION_UPDATE</c>, <c>MARKETING</c>, <c>AUTHENTICATION</c>, <c>UTILITY</c>, <c>OTP</c> or <c>TRANSACTIONAL</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WhatsappTemplateEnumCategory>))]
public sealed record WhatsappTemplateEnumCategory : OpenStringEnum<WhatsappTemplateEnumCategory>
{
    private WhatsappTemplateEnumCategory(string value) : base(value)
    {
    }

    public static readonly WhatsappTemplateEnumCategory AccountUpdate = new("ACCOUNT_UPDATE");

    public static readonly WhatsappTemplateEnumCategory AlertUpdate = new("ALERT_UPDATE");

    public static readonly WhatsappTemplateEnumCategory AutoReply = new("AUTO_REPLY");

    public static readonly WhatsappTemplateEnumCategory AppointmentUpdate = new("APPOINTMENT_UPDATE");

    public static readonly WhatsappTemplateEnumCategory IssueResolution = new("ISSUE_RESOLUTION");

    public static readonly WhatsappTemplateEnumCategory PaymentUpdate = new("PAYMENT_UPDATE");

    public static readonly WhatsappTemplateEnumCategory PersonalFinanceUpdate = new("PERSONAL_FINANCE_UPDATE");

    public static readonly WhatsappTemplateEnumCategory ReservationUpdate = new("RESERVATION_UPDATE");

    public static readonly WhatsappTemplateEnumCategory ShippingUpdate = new("SHIPPING_UPDATE");

    public static readonly WhatsappTemplateEnumCategory TicketUpdate = new("TICKET_UPDATE");

    public static readonly WhatsappTemplateEnumCategory TransportationUpdate = new("TRANSPORTATION_UPDATE");

    public static readonly WhatsappTemplateEnumCategory Marketing = new("MARKETING");

    public static readonly WhatsappTemplateEnumCategory Otp = new("OTP");

    public static readonly WhatsappTemplateEnumCategory Transactional = new("TRANSACTIONAL");

    public static readonly WhatsappTemplateEnumCategory Authentication = new("AUTHENTICATION");

    public static readonly WhatsappTemplateEnumCategory Utility = new("UTILITY");

    public TResult Match<TResult>(Func<TResult> onAccountUpdate,
        Func<TResult> onAlertUpdate,
        Func<TResult> onAutoReply,
        Func<TResult> onAppointmentUpdate,
        Func<TResult> onIssueResolution,
        Func<TResult> onPaymentUpdate,
        Func<TResult> onPersonalFinanceUpdate,
        Func<TResult> onReservationUpdate,
        Func<TResult> onShippingUpdate,
        Func<TResult> onTicketUpdate,
        Func<TResult> onTransportationUpdate,
        Func<TResult> onMarketing,
        Func<TResult> onOtp,
        Func<TResult> onTransactional,
        Func<TResult> onAuthentication,
        Func<TResult> onUtility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountUpdate => onAccountUpdate(),
            _ when this == AlertUpdate => onAlertUpdate(),
            _ when this == AutoReply => onAutoReply(),
            _ when this == AppointmentUpdate => onAppointmentUpdate(),
            _ when this == IssueResolution => onIssueResolution(),
            _ when this == PaymentUpdate => onPaymentUpdate(),
            _ when this == PersonalFinanceUpdate => onPersonalFinanceUpdate(),
            _ when this == ReservationUpdate => onReservationUpdate(),
            _ when this == ShippingUpdate => onShippingUpdate(),
            _ when this == TicketUpdate => onTicketUpdate(),
            _ when this == TransportationUpdate => onTransportationUpdate(),
            _ when this == Marketing => onMarketing(),
            _ when this == Otp => onOtp(),
            _ when this == Transactional => onTransactional(),
            _ when this == Authentication => onAuthentication(),
            _ when this == Utility => onUtility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountUpdate,
        Action onAlertUpdate,
        Action onAutoReply,
        Action onAppointmentUpdate,
        Action onIssueResolution,
        Action onPaymentUpdate,
        Action onPersonalFinanceUpdate,
        Action onReservationUpdate,
        Action onShippingUpdate,
        Action onTicketUpdate,
        Action onTransportationUpdate,
        Action onMarketing,
        Action onOtp,
        Action onTransactional,
        Action onAuthentication,
        Action onUtility,
        Action<string> otherwise)
    {
        if (this == AccountUpdate) onAccountUpdate();
        else if (this == AlertUpdate) onAlertUpdate();
        else if (this == AutoReply) onAutoReply();
        else if (this == AppointmentUpdate) onAppointmentUpdate();
        else if (this == IssueResolution) onIssueResolution();
        else if (this == PaymentUpdate) onPaymentUpdate();
        else if (this == PersonalFinanceUpdate) onPersonalFinanceUpdate();
        else if (this == ReservationUpdate) onReservationUpdate();
        else if (this == ShippingUpdate) onShippingUpdate();
        else if (this == TicketUpdate) onTicketUpdate();
        else if (this == TransportationUpdate) onTransportationUpdate();
        else if (this == Marketing) onMarketing();
        else if (this == Otp) onOtp();
        else if (this == Transactional) onTransactional();
        else if (this == Authentication) onAuthentication();
        else if (this == Utility) onUtility();
        else otherwise(Value);
    }
}
