using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>AppScreenSpaceShadow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppScreenSpaceShadow", Vtable = 0xEE4704)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C)]
public unsafe struct AppScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public GXScreenSpaceShadow Base;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;
}
