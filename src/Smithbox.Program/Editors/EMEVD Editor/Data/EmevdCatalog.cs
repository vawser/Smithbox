using StudioCore.Application;
using System.Text.Json;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>An arg's value type, numbered as SoulsFormats' EMEVD.Instruction.ArgType</summary>
public enum EmevdArgType { U8 = 0, U16 = 1, U32 = 2, S8 = 3, S16 = 4, S32 = 5, F32 = 6 }

/// <summary>
/// What an arg's value refers to (the layouts' Role field, from EmedfSurvey argroles): a map entity, an event flag, a
/// param row, a text entry, a whole map ID (AABBCCDD), one part of a map ID split over several args, or a cutscene ID
/// (RoleSource Name: the layouts name the arg "Cutscene ID")
/// </summary>
public enum EmevdArgRole { None, Entity, EventFlag, Param, Text, MapId, MapPart, Cutscene }

public class EmevdArgDef
{
    public int Offset;
    public EmevdArgType Type;
    public string Name;
    public string JapaneseName;
    public string EnumKey;
    public double Default;
    public string Format;
    /// <summary>Some vanilla uses stop before this arg</summary>
    public bool Optional;
    /// <summary>Not in a shipped definition: inferred from the data</summary>
    public bool Inferred;

    public EmevdArgRole Role;
    /// <summary>
    /// Entity kinds (comma list), the param or FMG name, the map part (Area/Block/Region/Index), or for a param picked
    /// by another arg, value:param pairs ("0:EquipParamWeapon,1:EquipParamProtector")
    /// </summary>
    public string RoleType;
    /// <summary>The offset of the arg whose value picks the param (Item Type for Item ID), or -1</summary>
    public int RoleSelector = -1;
    /// <summary>Reference (DarkScript3 meta types) or Shipped (the game's Japanese arg name)</summary>
    public string RoleSource;

    /// <summary>The param for this arg, given the selector arg's value when there is one</summary>
    public string ParamFor(long selectorValue)
    {
        if (Role != EmevdArgRole.Param || RoleType == null)
            return null;

        if (RoleSelector < 0)
            return RoleType;

        foreach (var pair in RoleType.Split(','))
        {
            var parts = pair.Split(':');
            if (parts.Length == 2 && long.TryParse(parts[0], out var v) && v == selectorValue)
                return parts[1];
        }

        return null;
    }

    /// <summary>The English name, else the shipped name, else the offset</summary>
    public string DisplayName => !string.IsNullOrEmpty(Name) ? Name
        : !string.IsNullOrEmpty(JapaneseName) ? JapaneseName
        : $"+{Offset:X2}";
}

public class EmevdInstrDef
{
    public EmevdClassDef Class;
    public int ID;
    public string Key;
    public string Name;
    public string JapaneseName;
    /// <summary>Own, Shared, Borrowed, Exe or Inferred (Claude/Documentation/EMEVD and ESD.md (Layouts))</summary>
    public string Confidence;
    public string Source;
    public string Exe;
    public string NameSource;
    public string Warnings;
    public int Uses;
    public List<int> Lengths = new();
    /// <summary>The last arg repeats to fill the instruction (Initialize Event's args)</summary>
    public bool RepeatLastArg;
    public List<EmevdArgDef> Args = new();

    public int Bank => Class.Bank;

    public bool HasName => !string.IsNullOrEmpty(Name);

    /// <summary>The English name, or the key for unnamed (inferred or exe-built) layouts</summary>
    public string DisplayName => HasName ? Name : Key;
}

public class EmevdClassDef
{
    public int Bank;
    public string Name;
    public string JapaneseName;
    public Dictionary<int, EmevdInstrDef> Instructions = new();

    public string DisplayName => !string.IsNullOrEmpty(Name) ? Name : $"Bank {Bank}";
}

public class EmevdEnumDef
{
    public string Key;
    public string Name;
    public Dictionary<long, string> Values = new();
    public Dictionary<long, string> JapaneseValues = new();

    public string DisplayName => !string.IsNullOrEmpty(Name) ? Name : Key;

    public string ValueName(long value)
    {
        if (Values.TryGetValue(value, out var name) && !string.IsNullOrEmpty(name))
            return name;

        return JapaneseValues.TryGetValue(value, out var jp) ? jp : null;
    }
}

/// <summary>
/// Smithbox's own instruction layouts for one game: Assets/EMEVD/Layouts/&lt;GAME&gt;.json, built by
/// Claude/Tools/EmedfSurvey from the games' shipped common.emedf files and every vanilla EMEVD.
/// </summary>
public class EmevdCatalog
{
    public string Game;
    public Dictionary<int, EmevdClassDef> Classes = new();
    public Dictionary<string, EmevdEnumDef> Enums = new();

    /// <summary>The layout file name for a project type, or null when the game has none</summary>
    public static string LayoutName(ProjectType type) => type switch
    {
        ProjectType.DS1 => "DS1",
        ProjectType.DS1R => "DS1R",
        ProjectType.DS2 => "DS2",
        ProjectType.DS2S => "DS2S",
        ProjectType.BB => "BB",
        ProjectType.DS3 => "DS3",
        ProjectType.SDT => "SDT",
        ProjectType.ER => "ER",
        ProjectType.NR => "NR",
        ProjectType.AC6 => "AC6",
        ProjectType.DB_NT => "DB_NT",
        _ => null
    };

    public EmevdInstrDef Find(int bank, int id)
    {
        return Classes.TryGetValue(bank, out var c) && c.Instructions.TryGetValue(id, out var i) ? i : null;
    }

    public EmevdEnumDef FindEnum(string key)
    {
        return key != null && Enums.TryGetValue(key, out var e) ? e : null;
    }

    public static EmevdCatalog Load(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var root = doc.RootElement;
        var catalog = new EmevdCatalog { Game = Str(root, "Game") };

        foreach (var c in root.GetProperty("Classes").EnumerateArray())
        {
            var cls = new EmevdClassDef
            {
                Bank = c.GetProperty("Bank").GetInt32(),
                Name = Str(c, "Name"),
                JapaneseName = Str(c, "JapaneseName"),
            };

            foreach (var i in c.GetProperty("Instructions").EnumerateArray())
            {
                var instr = new EmevdInstrDef
                {
                    Class = cls,
                    ID = i.GetProperty("ID").GetInt32(),
                    Key = Str(i, "Key"),
                    Name = Str(i, "Name"),
                    JapaneseName = Str(i, "JapaneseName"),
                    Confidence = Str(i, "Confidence"),
                    Source = Str(i, "Source"),
                    Exe = Str(i, "Exe"),
                    NameSource = Str(i, "NameSource"),
                    Warnings = Str(i, "Warnings"),
                    Uses = i.TryGetProperty("Uses", out var u) ? u.GetInt32() : 0,
                    RepeatLastArg = Bool(i, "RepeatLastArg"),
                };

                if (i.TryGetProperty("Lengths", out var lengths))
                {
                    foreach (var l in lengths.EnumerateArray())
                        instr.Lengths.Add(l.GetInt32());
                }

                foreach (var a in i.GetProperty("Args").EnumerateArray())
                {
                    instr.Args.Add(new EmevdArgDef
                    {
                        Offset = a.GetProperty("Offset").GetInt32(),
                        Type = ParseType(Str(a, "Type")),
                        Name = Str(a, "Name"),
                        JapaneseName = Str(a, "JapaneseName"),
                        EnumKey = Str(a, "Enum"),
                        Default = a.TryGetProperty("Default", out var d) && d.ValueKind == JsonValueKind.Number ? d.GetDouble() : 0,
                        Format = Str(a, "Format"),
                        Optional = Bool(a, "Optional"),
                        Inferred = Bool(a, "Inferred"),
                        Role = Enum.TryParse<EmevdArgRole>(Str(a, "Role"), out var role) ? role : EmevdArgRole.None,
                        RoleType = Str(a, "RoleType"),
                        RoleSelector = a.TryGetProperty("RoleSelector", out var sel) && sel.ValueKind == JsonValueKind.Number ? sel.GetInt32() : -1,
                        RoleSource = Str(a, "RoleSource"),
                    });
                }

                cls.Instructions[instr.ID] = instr;
            }

            catalog.Classes[cls.Bank] = cls;
        }

        if (root.TryGetProperty("Enums", out var enums))
        {
            foreach (var e in enums.EnumerateArray())
            {
                var def = new EmevdEnumDef { Key = Str(e, "Key"), Name = Str(e, "Name") };

                foreach (var v in e.GetProperty("Values").EnumerateArray())
                {
                    var value = v.GetProperty("Value").GetInt64();
                    def.Values[value] = Str(v, "Name");
                    def.JapaneseValues[value] = Str(v, "JapaneseName");
                }

                catalog.Enums[def.Key] = def;
            }
        }

        return catalog;
    }

    private static EmevdArgType ParseType(string type) => type switch
    {
        "u8" => EmevdArgType.U8,
        "u16" => EmevdArgType.U16,
        "u32" => EmevdArgType.U32,
        "s8" => EmevdArgType.S8,
        "s16" => EmevdArgType.S16,
        "s32" => EmevdArgType.S32,
        "f32" => EmevdArgType.F32,
        _ => throw new InvalidDataException($"Unknown EMEVD arg type '{type}'")
    };

    private static string Str(JsonElement e, string name)
    {
        return e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    }

    private static bool Bool(JsonElement e, string name)
    {
        return e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
    }
}
