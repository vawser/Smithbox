using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFlverDrawSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFlverDrawSystem", Vtable = 0x2C90F78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10A8)]
public unsafe struct CSFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    [FieldOffset(0x1080)]
    public ulong Unk_1080;

    [FieldOffset(0x1088)]
    public ulong Unk_1088;

    [FieldOffset(0x1090)]
    public ulong Unk_1090;

    [FieldOffset(0x1098)]
    public ulong Unk_1098;

    [FieldOffset(0x10A0)]
    public ulong Unk_10A0;
}
