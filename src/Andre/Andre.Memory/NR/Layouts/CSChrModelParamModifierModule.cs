using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelParamModifierModule</summary>
[GameClass("CS::CSChrModelParamModifierModule", Vtable = 0x2C11230, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to CA9610.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x41)]
    public byte Unk_41;
}
