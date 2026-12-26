using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FieldBackread</summary>
[GameClass("NS_SPRJ::FieldBackread", Vtable = 0x2A6D410, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FieldBackread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a NS_SPRJ::WorldBackRead</summary>
    [FieldOffset(0x18)]
    public nint WorldBackRead;
}
