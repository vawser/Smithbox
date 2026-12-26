using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameBankMan</summary>
[GameClass("NS_SPRJ::GameBankMan", Vtable = 0x2A09588, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GameBankMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with argument rcx; set to 0; set to 1.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
