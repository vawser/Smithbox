using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;1,NS_SPRJ::MENU_TITLEFLOW_SAVEDATA&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk<1,NS_SPRJ::MENU_TITLEFLOW_SAVEDATA>", Vtable = 0x29F2448)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SimpleDataChunk_1_MENU_TITLEFLOW_SAVEDATA
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 8C0190 virtual NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;1,NS_SPRJ::MENU_TITLEFLOW_SAVEDATA&gt;[0]; copied to another object.</summary>
    [FieldOffset(0x8)]
    public Vector4 Unk_8;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x18)]
    public Vector4 Unk_18;
}
