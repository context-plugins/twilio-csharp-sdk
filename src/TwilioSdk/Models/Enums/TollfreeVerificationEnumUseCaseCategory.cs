using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TollfreeVerificationEnumUseCaseCategory>))]
public sealed record TollfreeVerificationEnumUseCaseCategory : OpenStringEnum<TollfreeVerificationEnumUseCaseCategory>
{
    private TollfreeVerificationEnumUseCaseCategory(string value) : base(value)
    {
    }

    public static readonly TollfreeVerificationEnumUseCaseCategory TwoFactorAuthentication = new(
        "TWO_FACTOR_AUTHENTICATION");

    public static readonly TollfreeVerificationEnumUseCaseCategory AccountNotifications = new("ACCOUNT_NOTIFICATIONS");

    public static readonly TollfreeVerificationEnumUseCaseCategory CustomerCare = new("CUSTOMER_CARE");

    public static readonly TollfreeVerificationEnumUseCaseCategory CharityNonprofit = new("CHARITY_NONPROFIT");

    public static readonly TollfreeVerificationEnumUseCaseCategory DeliveryNotifications = new(
        "DELIVERY_NOTIFICATIONS");

    public static readonly TollfreeVerificationEnumUseCaseCategory FraudAlertMessaging = new("FRAUD_ALERT_MESSAGING");

    public static readonly TollfreeVerificationEnumUseCaseCategory Events = new("EVENTS");

    public static readonly TollfreeVerificationEnumUseCaseCategory HigherEducation = new("HIGHER_EDUCATION");

    public static readonly TollfreeVerificationEnumUseCaseCategory K12 = new("K12");

    public static readonly TollfreeVerificationEnumUseCaseCategory Marketing = new("MARKETING");

    public static readonly TollfreeVerificationEnumUseCaseCategory PollingAndVotingNonPolitical = new(
        "POLLING_AND_VOTING_NON_POLITICAL");

    public static readonly TollfreeVerificationEnumUseCaseCategory PoliticalElectionCampaigns = new(
        "POLITICAL_ELECTION_CAMPAIGNS");

    public static readonly TollfreeVerificationEnumUseCaseCategory PublicServiceAnnouncement = new(
        "PUBLIC_SERVICE_ANNOUNCEMENT");

    public static readonly TollfreeVerificationEnumUseCaseCategory SecurityAlert = new("SECURITY_ALERT");

    public TResult Match<TResult>(Func<TResult> onTwoFactorAuthentication,
        Func<TResult> onAccountNotifications,
        Func<TResult> onCustomerCare,
        Func<TResult> onCharityNonprofit,
        Func<TResult> onDeliveryNotifications,
        Func<TResult> onFraudAlertMessaging,
        Func<TResult> onEvents,
        Func<TResult> onHigherEducation,
        Func<TResult> onK12,
        Func<TResult> onMarketing,
        Func<TResult> onPollingAndVotingNonPolitical,
        Func<TResult> onPoliticalElectionCampaigns,
        Func<TResult> onPublicServiceAnnouncement,
        Func<TResult> onSecurityAlert,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TwoFactorAuthentication => onTwoFactorAuthentication(),
            _ when this == AccountNotifications => onAccountNotifications(),
            _ when this == CustomerCare => onCustomerCare(),
            _ when this == CharityNonprofit => onCharityNonprofit(),
            _ when this == DeliveryNotifications => onDeliveryNotifications(),
            _ when this == FraudAlertMessaging => onFraudAlertMessaging(),
            _ when this == Events => onEvents(),
            _ when this == HigherEducation => onHigherEducation(),
            _ when this == K12 => onK12(),
            _ when this == Marketing => onMarketing(),
            _ when this == PollingAndVotingNonPolitical => onPollingAndVotingNonPolitical(),
            _ when this == PoliticalElectionCampaigns => onPoliticalElectionCampaigns(),
            _ when this == PublicServiceAnnouncement => onPublicServiceAnnouncement(),
            _ when this == SecurityAlert => onSecurityAlert(),
            _ => otherwise(Value)
        };

    public void Match(Action onTwoFactorAuthentication,
        Action onAccountNotifications,
        Action onCustomerCare,
        Action onCharityNonprofit,
        Action onDeliveryNotifications,
        Action onFraudAlertMessaging,
        Action onEvents,
        Action onHigherEducation,
        Action onK12,
        Action onMarketing,
        Action onPollingAndVotingNonPolitical,
        Action onPoliticalElectionCampaigns,
        Action onPublicServiceAnnouncement,
        Action onSecurityAlert,
        Action<string> otherwise)
    {
        if (this == TwoFactorAuthentication) onTwoFactorAuthentication();
        else if (this == AccountNotifications) onAccountNotifications();
        else if (this == CustomerCare) onCustomerCare();
        else if (this == CharityNonprofit) onCharityNonprofit();
        else if (this == DeliveryNotifications) onDeliveryNotifications();
        else if (this == FraudAlertMessaging) onFraudAlertMessaging();
        else if (this == Events) onEvents();
        else if (this == HigherEducation) onHigherEducation();
        else if (this == K12) onK12();
        else if (this == Marketing) onMarketing();
        else if (this == PollingAndVotingNonPolitical) onPollingAndVotingNonPolitical();
        else if (this == PoliticalElectionCampaigns) onPoliticalElectionCampaigns();
        else if (this == PublicServiceAnnouncement) onPublicServiceAnnouncement();
        else if (this == SecurityAlert) onSecurityAlert();
        else otherwise(Value);
    }
}
