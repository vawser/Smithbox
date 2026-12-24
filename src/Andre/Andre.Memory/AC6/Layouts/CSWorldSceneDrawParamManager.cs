using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldSceneDrawParamManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldSceneDrawParamManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x65C)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x628)]
    public uint Unk_628;

    [FieldOffset(0x658)]
    public float Unk_658;
}
