namespace StudioCore.Application;
public static class FilterStrings
{
    // These patterns are meant to be passed directly into PlatformUtils.
    // Everything about their handling should be done there.

    // Game Executable (.EXE, EBOOT.BIN)|*.EXE*;*EBOOT.BIN*
    // Windows executable (*.EXE)|*.EXE*
    // Playstation executable (*.BIN)|*.BIN*
    public static readonly string GameExecutableFilter = "exe,bin";

    // Project file (project.json)|PROJECT.JSON
    public static readonly string ProjectJsonFilter = "json";

    // Gparam transfer payload (*.json)
    public static readonly string GparamJsonFilter = "json";

    // Regulation file (regulation.bin)|REGULATION.BIN
    public static readonly string RegulationBinFilter = "bin";

    // Data file (Data0.bdt)|DATA0.BDT
    public static readonly string Data0Filter = "bdt";

    // ParamBndDcx (gameparam.parambnd.dcx)|GAMEPARAM.PARAMBND.DCX
    public static readonly string ParamBndDcxFilter = "parambnd.dcx";

    // ParamBnd (gameparam.parambnd)|GAMEPARAM.PARAMBND
    public static readonly string ParamBndFilter = "parambnd";

    // Enc_RegBndDcx (enc_regulation.bnd.dcx)|ENC_REGULATION.BND.DCX
    public static readonly string EncRegulationFilter = "bnd.dcx";

    // Loose Param file (*.Param)|*.Param
    public static readonly string ParamLooseFilter = "param";

    // CSV file (*.csv)|*.csv
    public static readonly string CsvFilter = "csv";

    // Text file (*.txt)|*.txt
    public static readonly string TxtFilter = "txt";

    // Exported FMGs (*.fmg.json)|*.fmg.json
    public static readonly string FmgJsonFilter = "fmg.json";

    // Exported FMGs (*.fmg.json)|*.fmg.json
    public static readonly string FmgMergeJsonFilter = "fmgmerge.json";


    // All file filter is implicitly added by NFD. Ideally this is used explicitly.
    // All files|*.*
}
