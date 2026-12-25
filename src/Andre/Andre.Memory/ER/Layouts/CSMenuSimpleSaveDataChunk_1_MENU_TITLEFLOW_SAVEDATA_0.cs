using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuSimpleSaveDataChunk&lt;1,CS::MENU_TITLEFLOW_SAVEDATA,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMenuSimpleSaveDataChunk<1,CS::MENU_TITLEFLOW_SAVEDATA,0>", Vtable = 0x2AC76E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMenuSimpleSaveDataChunk_1_MENU_TITLEFLOW_SAVEDATA_0
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 81CF40 virtual CS::CSMenuSimpleSaveDataChunk&lt;1,CS::MENU_TITLEFLOW_SAVEDATA,0&gt;[0]; copied to another object.</summary>
    [FieldOffset(0x8)]
    public Vector4 Unk_8;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x18)]
    public Vector4 Unk_18;
}
