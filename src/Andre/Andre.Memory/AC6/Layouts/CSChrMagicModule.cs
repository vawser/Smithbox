using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrMagicModule</summary>
[GameClass("CS::CSChrMagicModule", Vtable = 0x381F000, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrMagicModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: returned by 8BF740 virtual CS::CSChrMagicModule[18]; passed as rdx to 15A49A0; set to -1.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;
}
