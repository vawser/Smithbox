using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DecalManager::ICSPreMapDecalDataEditorImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::DecalManager::ICSPreMapDecalDataEditorImpl", Vtable = 0x2B6DF40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ICSPreMapDecalDataEditorImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); passed as rcx to B2EB30; passed as rcx to B2F5C0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
