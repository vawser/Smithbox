using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModelParamModifierModule</summary>
[GameClass("CS::CSChrModelParamModifierModule", Vtable = 0x2A3A618, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B66AD0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
