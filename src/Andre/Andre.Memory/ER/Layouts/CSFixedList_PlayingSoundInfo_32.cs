using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;CS::MoWwiseSoundObj::PlayingSoundInfo,32&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFixedList<CS::MoWwiseSoundObj::PlayingSoundInfo,32>", Vtable = 0x2BCB8C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x518)]
public unsafe struct CSFixedList_PlayingSoundInfo_32
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x50C)] public uint Unk_50C;
    [FieldOffset(0x510)] public ulong Unk_510;
}
