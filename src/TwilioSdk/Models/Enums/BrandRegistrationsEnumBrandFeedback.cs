using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// DEPRECATED. Feedback on how to improve brand score
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BrandRegistrationsEnumBrandFeedback>))]
public sealed record BrandRegistrationsEnumBrandFeedback : OpenStringEnum<BrandRegistrationsEnumBrandFeedback>
{
    private BrandRegistrationsEnumBrandFeedback(string value) : base(value)
    {
    }

    public static readonly BrandRegistrationsEnumBrandFeedback TaxId = new("TAX_ID");

    public static readonly BrandRegistrationsEnumBrandFeedback StockSymbol = new("STOCK_SYMBOL");

    public static readonly BrandRegistrationsEnumBrandFeedback Nonprofit = new("NONPROFIT");

    public static readonly BrandRegistrationsEnumBrandFeedback GovernmentEntity = new("GOVERNMENT_ENTITY");

    public static readonly BrandRegistrationsEnumBrandFeedback Others = new("OTHERS");

    public TResult Match<TResult>(Func<TResult> onTaxId,
        Func<TResult> onStockSymbol,
        Func<TResult> onNonprofit,
        Func<TResult> onGovernmentEntity,
        Func<TResult> onOthers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TaxId => onTaxId(),
            _ when this == StockSymbol => onStockSymbol(),
            _ when this == Nonprofit => onNonprofit(),
            _ when this == GovernmentEntity => onGovernmentEntity(),
            _ when this == Others => onOthers(),
            _ => otherwise(Value)
        };

    public void Match(Action onTaxId,
        Action onStockSymbol,
        Action onNonprofit,
        Action onGovernmentEntity,
        Action onOthers,
        Action<string> otherwise)
    {
        if (this == TaxId) onTaxId();
        else if (this == StockSymbol) onStockSymbol();
        else if (this == Nonprofit) onNonprofit();
        else if (this == GovernmentEntity) onGovernmentEntity();
        else if (this == Others) onOthers();
        else otherwise(Value);
    }
}
