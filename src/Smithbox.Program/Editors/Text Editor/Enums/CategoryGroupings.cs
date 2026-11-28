using System.Collections.Generic;

namespace StudioCore.Editors.TextEditor;

public static class CategoryGroupings
{
    public static readonly List<TextContainerCategory> DES_Languages = new()
    {
        TextContainerCategory.Japanese,
        TextContainerCategory.English
    };

    public static readonly List<TextContainerCategory> DS1_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.TraditionalChinese
    };

    public static readonly List<TextContainerCategory> DS1R_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Portuguese,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese
    };

    public static readonly List<TextContainerCategory> DS2_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SpanishNeutral,
        TextContainerCategory.Portuguese,
    };

    public static readonly List<TextContainerCategory> BB_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.Portuguese,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Danish,
        TextContainerCategory.EnglishUK,
        TextContainerCategory.Finnish,
        TextContainerCategory.Dutch,
        TextContainerCategory.Norwegian,
        TextContainerCategory.PortugueseLatin,
        TextContainerCategory.Swedish,
        TextContainerCategory.Turkish
    };

    public static readonly List<TextContainerCategory> DS3_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Portuguese,
    };


    public static readonly List<TextContainerCategory> SDT_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.Portuguese,
    };

    public static readonly List<TextContainerCategory> ER_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.PortugueseLatin,
        TextContainerCategory.Arabic,
    };

    public static readonly List<TextContainerCategory> NR_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.Arabic,
        TextContainerCategory.PortugueseLatin,
    };

    public static readonly List<TextContainerCategory> AC6_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.Portuguese,
        TextContainerCategory.Arabic,
    };

    public static readonly List<TextContainerCategory> DB_NT_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.FrenchCanadian,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Dutch,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.Arabic,
        TextContainerCategory.PortugueseLatin,
    };

    public static readonly List<TextContainerCategory> DB_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.FrenchCanadian,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Dutch,
        TextContainerCategory.Polish,
        TextContainerCategory.Russian,
        TextContainerCategory.Spanish,
        TextContainerCategory.SpanishLatin,
        TextContainerCategory.TraditionalChinese,
        TextContainerCategory.SimplifiedChinese,
        TextContainerCategory.Thai,
        TextContainerCategory.Arabic,
        TextContainerCategory.PortugueseLatin,
    };

    public static readonly List<TextContainerCategory> AC4_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.EnglishUK, // I remember seeing a UK lang in an old AC4 regulation, but I forget where...
        TextContainerCategory.French,
        TextContainerCategory.Japanese,
        TextContainerCategory.Spanish
    };

    public static readonly List<TextContainerCategory> ACFA_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.EnglishUK, // I remember seeing a UK lang in an old AC4 regulation, but I forget where...
        TextContainerCategory.French,
        TextContainerCategory.Japanese,
        TextContainerCategory.Spanish
    };

    public static readonly List<TextContainerCategory> ACV_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Spanish,
        TextContainerCategory.TraditionalChinese
    };

    public static readonly List<TextContainerCategory> ACVD_Languages = new()
    {
        TextContainerCategory.English,
        TextContainerCategory.French,
        TextContainerCategory.German,
        TextContainerCategory.Italian,
        TextContainerCategory.Japanese,
        TextContainerCategory.Korean,
        TextContainerCategory.Spanish,
        TextContainerCategory.TraditionalChinese
    };

    public static readonly List<TextContainerCategory> NonLanguages = new()
    {
        TextContainerCategory.None,
        TextContainerCategory.Common,
        TextContainerCategory.SellRegion
    };
}
