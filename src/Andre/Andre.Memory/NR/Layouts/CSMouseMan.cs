using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMouseManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x31)]
public unsafe struct CSMouseMan
{
    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSPcKeyConfigImp+40 MouseSensitivity; used in mulss with a calculation with CS::CSPcKeyConfigImp+45 AnalyzeMouseSensitivity; used in mulss with a calculation with CS::CSPcKeyConfigImp+44 AimMouseSensitivity.</summary>
    [FieldOffset(0x10)]
    public float Unk_10;

    /// <summary>Not named yet. Seen: used in subss with CS::CSMouseManImp+18; used in addss with a calculation with CS::CSPcKeyConfigImp+45 AnalyzeMouseSensitivity; used in addss with a calculation with CS::CSPcKeyConfigImp+40 MouseSensitivity.</summary>
    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Not named yet. Seen: subss CS::CSMouseManImp+14.</summary>
    [FieldOffset(0x18)]
    public float Unk_18;

    /// <summary>Not named yet. Seen: returned by F66F70; asked for through F66F70 by 7A4560.</summary>
    [FieldOffset(0x30)]
    public byte Unk_30;
}
