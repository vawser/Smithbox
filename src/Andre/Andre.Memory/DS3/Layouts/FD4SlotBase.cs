using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4SlotBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4SlotBase", Vtable = 0x27C9558)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4SlotBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    /// <summary>vtable of an embedded FD4::FD4SlotBase, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint FD4SlotBase_50;
}
