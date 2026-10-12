using System;
using System.Text.Json.Serialization;
using TwilioSdk.Core.Enum;

namespace TwilioSdk.Models.Enums;

/// <summary>
/// The language key/identifier (typically uppercase)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Key>))]
public sealed record Key : OpenStringEnum<Key>
{
    private Key(string value) : base(value)
    {
    }

    public static readonly Key All = new("ALL");

    public static readonly Key Afrikaans = new("AFRIKAANS");

    public static readonly Key Arabic = new("ARABIC");

    public static readonly Key Bengali = new("BENGALI");

    public static readonly Key Chinese = new("CHINESE");

    public static readonly Key Croatian = new("CROATIAN");

    public static readonly Key Czech = new("CZECH");

    public static readonly Key Danish = new("DANISH");

    public static readonly Key Dutch = new("DUTCH");

    public static readonly Key English = new("ENGLISH");

    public static readonly Key Estonian = new("ESTONIAN");

    public static readonly Key Finnish = new("FINNISH");

    public static readonly Key French = new("FRENCH");

    public static readonly Key German = new("GERMAN");

    public static readonly Key Greek = new("GREEK");

    public static readonly Key Hebrew = new("HEBREW");

    public static readonly Key Hindi = new("HINDI");

    public static readonly Key Hungarian = new("HUNGARIAN");

    public static readonly Key Italian = new("ITALIAN");

    public static readonly Key Japanese = new("JAPANESE");

    public static readonly Key Korean = new("KOREAN");

    public static readonly Key Latvian = new("LATVIAN");

    public static readonly Key Lithuanian = new("LITHUANIAN");

    public static readonly Key Malay = new("MALAY");

    public static readonly Key Malaysian = new("MALAYSIAN");

    public static readonly Key Norwegian = new("NORWEGIAN");

    public static readonly Key Polish = new("POLISH");

    public static readonly Key Portuguese = new("PORTUGUESE");

    public static readonly Key Russian = new("RUSSIAN");

    public static readonly Key Slovak = new("SLOVAK");

    public static readonly Key Slovene = new("SLOVENE");

    public static readonly Key Spanish = new("SPANISH");

    public static readonly Key SouthernNdebele = new("SOUTHERN_NDEBELE");

    public static readonly Key SouthernSotho = new("SOUTHERN_SOTHO");

    public static readonly Key Swati = new("SWATI");

    public static readonly Key Swedish = new("SWEDISH");

    public static readonly Key Tamil = new("TAMIL");

    public static readonly Key Tswana = new("TSWANA");

    public static readonly Key Tsonga = new("TSONGA");

    public static readonly Key Venda = new("VENDA");

    public static readonly Key Xhosa = new("XHOSA");

    public static readonly Key Zulu = new("ZULU");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAfrikaans,
        Func<TResult> onArabic,
        Func<TResult> onBengali,
        Func<TResult> onChinese,
        Func<TResult> onCroatian,
        Func<TResult> onCzech,
        Func<TResult> onDanish,
        Func<TResult> onDutch,
        Func<TResult> onEnglish,
        Func<TResult> onEstonian,
        Func<TResult> onFinnish,
        Func<TResult> onFrench,
        Func<TResult> onGerman,
        Func<TResult> onGreek,
        Func<TResult> onHebrew,
        Func<TResult> onHindi,
        Func<TResult> onHungarian,
        Func<TResult> onItalian,
        Func<TResult> onJapanese,
        Func<TResult> onKorean,
        Func<TResult> onLatvian,
        Func<TResult> onLithuanian,
        Func<TResult> onMalay,
        Func<TResult> onMalaysian,
        Func<TResult> onNorwegian,
        Func<TResult> onPolish,
        Func<TResult> onPortuguese,
        Func<TResult> onRussian,
        Func<TResult> onSlovak,
        Func<TResult> onSlovene,
        Func<TResult> onSpanish,
        Func<TResult> onSouthernNdebele,
        Func<TResult> onSouthernSotho,
        Func<TResult> onSwati,
        Func<TResult> onSwedish,
        Func<TResult> onTamil,
        Func<TResult> onTswana,
        Func<TResult> onTsonga,
        Func<TResult> onVenda,
        Func<TResult> onXhosa,
        Func<TResult> onZulu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Afrikaans => onAfrikaans(),
            _ when this == Arabic => onArabic(),
            _ when this == Bengali => onBengali(),
            _ when this == Chinese => onChinese(),
            _ when this == Croatian => onCroatian(),
            _ when this == Czech => onCzech(),
            _ when this == Danish => onDanish(),
            _ when this == Dutch => onDutch(),
            _ when this == English => onEnglish(),
            _ when this == Estonian => onEstonian(),
            _ when this == Finnish => onFinnish(),
            _ when this == French => onFrench(),
            _ when this == German => onGerman(),
            _ when this == Greek => onGreek(),
            _ when this == Hebrew => onHebrew(),
            _ when this == Hindi => onHindi(),
            _ when this == Hungarian => onHungarian(),
            _ when this == Italian => onItalian(),
            _ when this == Japanese => onJapanese(),
            _ when this == Korean => onKorean(),
            _ when this == Latvian => onLatvian(),
            _ when this == Lithuanian => onLithuanian(),
            _ when this == Malay => onMalay(),
            _ when this == Malaysian => onMalaysian(),
            _ when this == Norwegian => onNorwegian(),
            _ when this == Polish => onPolish(),
            _ when this == Portuguese => onPortuguese(),
            _ when this == Russian => onRussian(),
            _ when this == Slovak => onSlovak(),
            _ when this == Slovene => onSlovene(),
            _ when this == Spanish => onSpanish(),
            _ when this == SouthernNdebele => onSouthernNdebele(),
            _ when this == SouthernSotho => onSouthernSotho(),
            _ when this == Swati => onSwati(),
            _ when this == Swedish => onSwedish(),
            _ when this == Tamil => onTamil(),
            _ when this == Tswana => onTswana(),
            _ when this == Tsonga => onTsonga(),
            _ when this == Venda => onVenda(),
            _ when this == Xhosa => onXhosa(),
            _ when this == Zulu => onZulu(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onAfrikaans,
        Action onArabic,
        Action onBengali,
        Action onChinese,
        Action onCroatian,
        Action onCzech,
        Action onDanish,
        Action onDutch,
        Action onEnglish,
        Action onEstonian,
        Action onFinnish,
        Action onFrench,
        Action onGerman,
        Action onGreek,
        Action onHebrew,
        Action onHindi,
        Action onHungarian,
        Action onItalian,
        Action onJapanese,
        Action onKorean,
        Action onLatvian,
        Action onLithuanian,
        Action onMalay,
        Action onMalaysian,
        Action onNorwegian,
        Action onPolish,
        Action onPortuguese,
        Action onRussian,
        Action onSlovak,
        Action onSlovene,
        Action onSpanish,
        Action onSouthernNdebele,
        Action onSouthernSotho,
        Action onSwati,
        Action onSwedish,
        Action onTamil,
        Action onTswana,
        Action onTsonga,
        Action onVenda,
        Action onXhosa,
        Action onZulu,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Afrikaans) onAfrikaans();
        else if (this == Arabic) onArabic();
        else if (this == Bengali) onBengali();
        else if (this == Chinese) onChinese();
        else if (this == Croatian) onCroatian();
        else if (this == Czech) onCzech();
        else if (this == Danish) onDanish();
        else if (this == Dutch) onDutch();
        else if (this == English) onEnglish();
        else if (this == Estonian) onEstonian();
        else if (this == Finnish) onFinnish();
        else if (this == French) onFrench();
        else if (this == German) onGerman();
        else if (this == Greek) onGreek();
        else if (this == Hebrew) onHebrew();
        else if (this == Hindi) onHindi();
        else if (this == Hungarian) onHungarian();
        else if (this == Italian) onItalian();
        else if (this == Japanese) onJapanese();
        else if (this == Korean) onKorean();
        else if (this == Latvian) onLatvian();
        else if (this == Lithuanian) onLithuanian();
        else if (this == Malay) onMalay();
        else if (this == Malaysian) onMalaysian();
        else if (this == Norwegian) onNorwegian();
        else if (this == Polish) onPolish();
        else if (this == Portuguese) onPortuguese();
        else if (this == Russian) onRussian();
        else if (this == Slovak) onSlovak();
        else if (this == Slovene) onSlovene();
        else if (this == Spanish) onSpanish();
        else if (this == SouthernNdebele) onSouthernNdebele();
        else if (this == SouthernSotho) onSouthernSotho();
        else if (this == Swati) onSwati();
        else if (this == Swedish) onSwedish();
        else if (this == Tamil) onTamil();
        else if (this == Tswana) onTswana();
        else if (this == Tsonga) onTsonga();
        else if (this == Venda) onVenda();
        else if (this == Xhosa) onXhosa();
        else if (this == Zulu) onZulu();
        else otherwise(Value);
    }
}
