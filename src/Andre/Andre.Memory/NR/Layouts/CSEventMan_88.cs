using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSEventManImp points to at 0x88. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSEventManImp+88")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct CSEventMan_88
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 50 of CS::CSEventManImp+88; address passed as rcx to 6151C0; address passed as rcx to 615260.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x1A0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
}
