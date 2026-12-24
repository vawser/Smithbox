using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSEblFileManagerImpl</summary>
[GameClass("NS_SPRJ::CSEblFileManagerImpl", Vtable = 0x278FAE0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEblFileManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a DLEBL::DLEncryptedBinderLightUtility</summary>
    [FieldOffset(0x8)]
    public nint DLEncryptedBinderLightUtility;
}
