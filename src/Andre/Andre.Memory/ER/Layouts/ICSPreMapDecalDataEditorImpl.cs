using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DecalManager::ICSPreMapDecalDataEditorImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::DecalManager::ICSPreMapDecalDataEditorImpl", Vtable = 0x2B6DF40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ICSPreMapDecalDataEditorImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
