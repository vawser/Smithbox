using Andre.Formats;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace StudioCore.Editors.ParamEditor;

public static class ParamUtils
{
    /// <summary>
    ///     Map related params.
    /// </summary>
    public static readonly List<string> DS2MapParamlist = new()
    {
        "demopointlight",
        "demospotlight",
        "eventlocation",
        "eventparam",
        "GeneralLocationEventParam",
        "generatorparam",
        "generatorregistparam",
        "generatorlocation",
        "generatordbglocation",
        "hitgroupparam",
        "intrudepointparam",
        "mapobjectinstanceparam",
        "maptargetdirparam",
        "npctalkparam",
        "treasureboxparam"
    };

    public static readonly List<string> SystemParamPrefixes_ER = new List<string>()
    {
        "CameraFadeParam",
        "CommonSystemParam",
        "DefaultKeyAssign",
        "Gconfig",
        "ReverbAuxSendBusParam",
        "SoundCommonSystemParam"
    };

    public static readonly List<string> SystemParamPrefixes_AC6 = new List<string>()
    {
        "CameraFadeParam"
    };

    public static readonly List<string> GraphicsParamPrefixes_AC6 = new List<string>()
    {
        "GraphicsConfig"
    };

    public static readonly List<string> GraphicsParamPrefixes_SDT = new List<string>()
    {
        "GraphicsConfig",
        "Gconfig_"
    };

    public static readonly List<string> EventParamPrefixes_AC6 = new List<string>()
    {
        "EFID"
    };

    public static readonly List<string> SystemParamPrefixes_NR = new List<string>()
    {
        "CameraFadeParam",
        "CommonSystemParam",
        "DefaultKeyAssign",
        "Gconfig",
        "ReverbAuxSendBusParam",
        "SoundCommonSystemParam"
    };

    public static readonly List<string> EventParamPrefixes_NR = new List<string>()
    {
        "EFID"
    };

    public static readonly List<string> SystemParamPrefixes_DB = new List<string>()
    {
        "CameraFadeParam",
        "DefaultKeyAssign",
        "GameKey",
        "KeyRepeat",
        "MenuOffscrRendParam",
        "MenuViewParam",
        "ReverbAuxSendBusParam",
        "SoundCommonSystemParam",
        "SoundPerfParam"
    };

    public static readonly List<string> GraphicsParamPrefixes_DB = new List<string>()
    {
        "Gconfig_AAQuality",
        "Gconfig_DecalQuality",
        "Gconfig_DLSS",
        "Gconfig_DOFQuality",
        "Gconfig_EffectQuality",
        "Gconfig_LightingQuality",
        "Gconfig_MipLodBias",
        "Gconfig_MotionBlurQuality",
        "Gconfig_ReflectionQuality",
        "Gconfig_ShaderQuality",
        "Gconfig_ShadowQuality",
        "Gconfig_SSAOQuality",
        "Gconfig_TextureFilterQuality",
        "Gconfig_VolumetricEffectQuality",
        "Gconfig_WaterQuality",
        "GraphicsConfig_ver2",
    };

    public static bool IsSystemParamTouched(ProjectEntry project, ParamBank bank)
    {
        foreach (var param in bank.Params)
        {
            var key = param.Key;

            if (project.Descriptor.ProjectType is ProjectType.ER)
            {
                foreach (var entry in ParamUtils.SystemParamPrefixes_ER)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
            if (project.Descriptor.ProjectType is ProjectType.AC6)
            {
                foreach (var entry in ParamUtils.SystemParamPrefixes_AC6)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
            if (project.Descriptor.ProjectType is ProjectType.NR)
            {
                foreach (var entry in ParamUtils.SystemParamPrefixes_NR)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
            if (project.Descriptor.ProjectType is ProjectType.DB or ProjectType.DB_NT)
            {
                foreach (var entry in ParamUtils.SystemParamPrefixes_DB)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
        }

        return false;
    }

    public static bool IsGraphicsParamTouched(ProjectEntry project, ParamBank bank)
    {
        foreach (var param in bank.Params)
        {
            var key = param.Key;

            if (project.Descriptor.ProjectType is ProjectType.SDT)
            {
                foreach (var entry in ParamUtils.GraphicsParamPrefixes_SDT)
                {
                    if (key.Contains(entry) && bank.VanillaDiffCache.GetValueOrDefault(key, null) is { } primary && primary.Any())
                        return true;
                }
            }

            if (project.Descriptor.ProjectType is ProjectType.AC6)
            {
                foreach (var entry in ParamUtils.GraphicsParamPrefixes_AC6)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }

            if (project.Descriptor.ProjectType is ProjectType.DB or ProjectType.DB_NT)
            {
                foreach (var entry in ParamUtils.GraphicsParamPrefixes_DB)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
        }

        return false;
    }

    public static bool IsEventParamTouched(ProjectEntry project, ParamBank bank)
    {
        foreach (var param in bank.Params)
        {
            var key = param.Key;

            if (project.Descriptor.ProjectType is ProjectType.AC6)
            {
                foreach (var entry in ParamUtils.EventParamPrefixes_AC6)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
            if (project.Descriptor.ProjectType is ProjectType.NR)
            {
                foreach (var entry in EventParamPrefixes_NR)
                {
                    if (key.Contains(entry))
                    {
                        HashSet<Param.Row> primary = bank.VanillaDiffCache.GetValueOrDefault(key, null);

                        if (primary.Any())
                            return true;
                    }
                }
            }
        }

        return false;
    }

    public static string ParseRegulationVersion(ulong version)
    {
        string verStr = version.ToString();
        if (verStr.Length != 8)
        {
            return "Unknown Version";
        }
        char major = verStr[0];
        string minor = verStr[1..3];
        char patch = verStr[3];
        string rev = verStr[4..];

        return $"{major}.{minor}.{patch}.{rev}";
    }
    public static string Dummy8Write(byte[] dummy8)
    {
        string val = null;
        foreach (var b in dummy8)
        {
            if (val == null)
            {
                val = "[" + b;
            }
            else
            {
                val += "|" + b;
            }
        }

        if (val == null)
        {
            val = "[]";
        }
        else
        {
            val += "]";
        }

        return val;
    }

    public static byte[] Dummy8Read(string dummy8, int expectedLength)
    {
        var nval = new byte[expectedLength];
        if (!(dummy8.StartsWith('[') && dummy8.EndsWith(']')))
        {
            return null;
        }

        var spl = dummy8.Substring(1, dummy8.Length - 2).Split('|');
        if (nval.Length != spl.Length)
        {
            return null;
        }

        for (var i = 0; i < nval.Length; i++)
        {
            if (!byte.TryParse(spl[i], out nval[i]))
            {
                return null;
            }
        }

        return nval;
    }

    public static bool RowMatches(this Param.Row row, Param.Row vrow)
    {
        if (row.Def.ParamType != vrow.Def.ParamType || row.Def.DataVersion != vrow.Def.DataVersion)
        {
            return false;
        }

        return row.DataEquals(vrow);
    }

    public static bool ByteArrayEquals(byte[] v1, byte[] v2)
    {
        if (v1.Length != v2.Length)
        {
            return false;
        }

        for (var i = 0; i < v1.Length; i++)
        {
            if (v1[i] != v2[i])
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsValueDiff(ref object value, ref object valueBase, Type t)
    {
        return value != null && valueBase != null && !(value.Equals(valueBase) ||
                                                       t == typeof(byte[]) && ByteArrayEquals((byte[])value,
                                                           (byte[])valueBase));
    }

    public static string ToParamEditorString(this object val)
    {
        return val.GetType() == typeof(byte[]) ? Dummy8Write((byte[])val) : val.ToString();
    }

    public static object Get(this Param.Row row, (ParamEditorPseudoColumn, Param.Column) col)
    {
        if (col.Item1 == ParamEditorPseudoColumn.ID)
        {
            return row.ID;
        }

        if (col.Item1 == ParamEditorPseudoColumn.Name)
        {
            return row.Name == null ? "" : row.Name;
        }

        if (col.Item2 == null)
        {
            return row.ID;
        }

        return row[col.Item2].Value;
    }

    public static (ParamEditorPseudoColumn, Param.Column) GetCol(this Param param, string field)
    {
        ParamEditorPseudoColumn pc = field.Equals("ID") ? ParamEditorPseudoColumn.ID :
            field.Equals("Name") ? ParamEditorPseudoColumn.Name : ParamEditorPseudoColumn.None;
        Param.Column col = param?[field];
        return (pc, col);
    }

    public static (ParamEditorPseudoColumn, Param.Column) GetAs(this (ParamEditorPseudoColumn, Param.Column) col, Param newParam)
    {
        return (col.Item1,
            col.Item2 == null || newParam == null
                ? null
                : newParam.Columns.FirstOrDefault(x =>
                    x.Def.InternalName == col.Item2.Def.InternalName &&
                    x.GetByteOffset() == col.Item2.GetByteOffset()));
    }

    public static bool IsColumnValid(this (ParamEditorPseudoColumn, Param.Column) col)
    {
        return col.Item1 != ParamEditorPseudoColumn.None || col.Item2 != null;
    }

    public static Type GetColumnType(this (ParamEditorPseudoColumn, Param.Column) col)
    {
        if (col.Item1 == ParamEditorPseudoColumn.ID)
        {
            return typeof(int);
        }

        if (col.Item1 == ParamEditorPseudoColumn.Name)
        {
            return typeof(string);
        }

        return col.Item2.ValueType;
    }

    public static string GetColumnSfType(this (ParamEditorPseudoColumn, Param.Column) col)
    {
        if (col.Item1 == ParamEditorPseudoColumn.ID)
        {
            return "_int";
        }

        if (col.Item1 == ParamEditorPseudoColumn.Name)
        {
            return "_string";
        }

        return col.Item2.Def.InternalType;
    }

    public static IEnumerable<(object, int)> GetParamValueDistribution(IEnumerable<Param.Row> rows,
        (ParamEditorPseudoColumn, Param.Column) col)
    {
        IEnumerable<object> vals = rows.Select((row, i) => row.Get(col));
        return vals.GroupBy(val => val).Select(g => (g.Key, g.Count()));
    }

    public static (double[], int, double, double) getCalcCorrectedData(CalcCorrectDefinition ccd, Param.Row row)
    {
        var stageMaxVal = ccd.stageMaxVal.Select((x, i) => double.Parse($"{row[x].Value.Value}")).ToArray();
        var stageMaxGrowVal = ccd.stageMaxGrowVal.Select((x, i) => double.Parse($"{row[x].Value.Value}")).ToArray();

        double[] adjPoint_maxGrowVal = null;

        if (ccd.adjPoint_maxGrowVal != null)
        {
            adjPoint_maxGrowVal = ccd.adjPoint_maxGrowVal.Select((x, i) => double.Parse($"{row[x].Value.Value}")).ToArray();
        }

        var length = (int)(stageMaxVal[stageMaxVal.Length - 1] - stageMaxVal[0] + 1);
        if (length <= 0 || length > 1000000)
        {
            return (new double[0], 0, 0, 0);
        }

        if (ccd.fcsMaxdist != null)
            length = (int)(double)row[ccd.fcsMaxdist].Value.Value;

        var values = new double[length];
        for (var i = 0; i < values.Length; i++)
        {
            if (ccd.fcsMaxdist != null && i >= stageMaxVal[4])
            {
                values[i] = stageMaxGrowVal[4];
                continue;
            }

            var baseVal = i + stageMaxVal[0];
            var band = 0;
            while (band + 1 < stageMaxVal.Length && stageMaxVal[band + 1] < baseVal)
            {
                band++;
            }

            if (band + 1 >= stageMaxVal.Length)
            {
                values[i] = stageMaxGrowVal[stageMaxGrowVal.Length - 1];
            }
            else
            {
                var adjValRate = stageMaxVal[band] == stageMaxVal[band + 1]
                    ? 0
                    : (baseVal - stageMaxVal[band]) / (stageMaxVal[band + 1] - stageMaxVal[band]);

                double adjGrowValRate;

                if (adjPoint_maxGrowVal == null)
                {
                    adjGrowValRate = adjValRate;
                }
                else
                {
                    adjGrowValRate = adjPoint_maxGrowVal[band] >= 0
                        ? (double)Math.Pow(adjValRate, adjPoint_maxGrowVal[band])
                        : 1 - (double)Math.Pow(1 - adjValRate, -adjPoint_maxGrowVal[band]);
                }

                values[i] = adjGrowValRate * (stageMaxGrowVal[band + 1] - stageMaxGrowVal[band]) +
                            stageMaxGrowVal[band];
            }
        }

        double graphHeightFloor;
        double graphHeightCeil;

        if (ccd.fcsMaxdist == null)
        {
            graphHeightFloor = stageMaxGrowVal.Min() * -1.12f;
            graphHeightCeil = stageMaxGrowVal.Max() * 1.12f;
        }
        else
        {
            graphHeightFloor = 0.0f * -1.05f;
            graphHeightCeil = 1.0f * 1.05f;
        }

        return (values, (int)stageMaxVal[0], graphHeightFloor, graphHeightCeil);
    }

    public static (double[], double) getSoulCostData(SoulCostDefinition scd, Param.Row row)
    {
        var init_inclination_soul = double.Parse($"{row[scd.init_inclination_soul].Value.Value}");
        var adjustment_value = double.Parse($"{row[scd.adjustment_value].Value.Value}");
        var boundry_inclination_soul = double.Parse($"{row[scd.boundry_inclination_soul].Value.Value}");
        var boundry_value = double.Parse($"{row[scd.boundry_value].Value.Value}");

        var values = new double[scd.max_level_for_game + 1];

        for (var level = 0; level < values.Length; level++)
        {
            var level80 = level + 80;
            var level80S = level80 * level80;
            var boundry = Math.Max(0, level80 - boundry_value);
            var lateScaling = level80S * boundry_inclination_soul * boundry;
            var earlyScaling = level80S * init_inclination_soul;
            values[level] = double.Floor(lateScaling + earlyScaling + adjustment_value);
        }

        return (values, values[values.Length - 1]);
    }

    public static string GetFieldValue(Param.Row context, string fieldName)
    {
        var value = "";

        var field = context[fieldName];
        if (field != null)
        {
            var cell = field.Value;

            if (cell.Value != null)
            {
                value = cell.Value.ToString();
            }
        }

        return value;
    }

    public static string GetFieldExportString(Param.Row context, string fieldName)
    {
        var value = "";

        var field = context[fieldName];
        if (field != null)
        {
            var cell = field.Value;

            if (cell.Value != null)
            {
                value = cell.Value.ToParamEditorString();
            }
        }

        return value;
    }

    public static bool HasDeveloperRowNames(ProjectEntry curProject)
    {
        var dir = Path.Combine(AppContext.BaseDirectory,
            "Assets", "PARAM",
            ProjectUtils.GetGameDirectory(curProject), "Developer Row Names");

        if (Directory.Exists(dir))
        {
            return true;
        }

        return false;
    }

    public static bool IsFxrString(string value)
    {
        if (value.StartsWith("f"))
        {
            return true;
        }

        return false;
    }

    public static string GetFxrId(string value)
    {
        long newValue;

        var curValue = value;
        curValue = curValue.Replace("f", "");

        var res = long.TryParse(curValue, out newValue);
        if (res)
        {
            return newValue.ToString();
        }

        return value;
    }

    public static string ParseParamVersion(ulong version)
    {
        string verStr = version.ToString();
        if (verStr.Length == 7 || verStr.Length == 8)
        {
            char major = verStr[0];
            string minor = verStr[1..3];
            char patch = verStr[3];
            string rev = verStr[4..];
            return $"{major}.{minor}.{patch}.{rev}";
        }

        return "Unknown version format";
    }
    public static int ParseHexFromString(string str)
    {
        return int.Parse(str.Replace("0x", ""), System.Globalization.NumberStyles.HexNumber);
    }
}