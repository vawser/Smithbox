using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>AppFileChunkManager</summary>
[GameClass("AppFileChunkManager", Vtable = 0x10D8AD0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct AppFileChunkManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public uint Unk_38;
}
