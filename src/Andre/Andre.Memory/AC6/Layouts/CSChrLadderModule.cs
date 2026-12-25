using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrLadderModule. Ladder the character is on</summary>
[GameClass("CS::CSChrLadderModule", Vtable = 0x381D8A8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrLadderModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Handle of the ladder; -1 is none.</summary>
    [FieldOffset(0x10)]
    [Source("8AE450 stores it and looks the asset up with it in CSWorldGeomManImp")]
    public ulong LadderHandle;

    /// <summary>Not named yet. Seen: compared with FFh; set to FFh.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Not named yet. Seen: returned by 8AF020 virtual CS::CSPlayerLadderModule[18]; returned by 8AD870 virtual CS::CSChrLadderModule[18]; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 8AD9B0 virtual CS::CSChrLadderModule[20]; returned by 8AF060 virtual CS::CSPlayerLadderModule[20]; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
