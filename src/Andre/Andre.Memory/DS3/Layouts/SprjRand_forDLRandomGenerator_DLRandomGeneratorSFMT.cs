using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorSFMT&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjRand_forDLRandomGenerator<DLUTD::DLRandomGeneratorSFMT>", Vtable = 0x27AB1E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9E8)]
public unsafe struct SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x9D0)]
    public uint Unk_9D0;

    [FieldOffset(0x9D8)]
    public ulong Unk_9D8;

    [FieldOffset(0x9E0)]
    public ulong Unk_9E0;
}
