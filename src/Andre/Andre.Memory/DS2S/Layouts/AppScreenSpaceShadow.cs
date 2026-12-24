using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>AppScreenSpaceShadow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppScreenSpaceShadow", Vtable = 0x10F5148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C)]
public unsafe struct AppScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public GXScreenSpaceShadow Base;

    [FieldOffset(0x90)]
    public float Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public uint Unk_98;
}
