using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehStartSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehStartSceneModifier", Vtable = 0x2B8B5A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehStartSceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
