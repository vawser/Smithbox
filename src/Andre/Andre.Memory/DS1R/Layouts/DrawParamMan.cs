using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DrawParamManImp</summary>
[GameClass("NS_FRPG::DrawParamManImp", Vtable = 0x137DC48, Size = 0x1E98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E98)]
public unsafe struct DrawParamMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x1E18)]
    public ulong Unk_1E18;

    [FieldOffset(0x1E78)]
    public ulong Unk_1E78;
}
