using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorModule</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorModule", Vtable = 0x2A790A8, Size = 0xEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB0)]
public unsafe struct SprjChrBehaviorModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x930)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x950)]
    public ulong Unk_950;

    [FieldOffset(0xB00)]
    public ulong Unk_B00;

    [FieldOffset(0xB08)]
    public ulong Unk_B08;

    [FieldOffset(0xB18)]
    public ulong Unk_B18;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0xBF0)]
    public nint EasingValue;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0xC40)]
    public nint EasingValue_C40;

    [FieldOffset(0xCB0)]
    public ulong Unk_CB0;

    [FieldOffset(0xCB8)]
    public ulong Unk_CB8;

    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    [FieldOffset(0xD58)]
    public ulong Unk_D58;

    [FieldOffset(0xD60)]
    public ulong Unk_D60;

    [FieldOffset(0xD78)]
    public ulong Unk_D78;

    [FieldOffset(0xD88)]
    public ulong Unk_D88;

    [FieldOffset(0xD90)]
    public ulong Unk_D90;

    [FieldOffset(0xD98)]
    public ulong Unk_D98;

    [FieldOffset(0xDB8)]
    public ulong Unk_DB8;

    [FieldOffset(0xDC0)]
    public ulong Unk_DC0;

    [FieldOffset(0xDE8)]
    public ulong Unk_DE8;

    [FieldOffset(0xDF0)]
    public ulong Unk_DF0;

    [FieldOffset(0xE20)]
    public ulong Unk_E20;

    [FieldOffset(0xE28)]
    public ulong Unk_E28;

    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    [FieldOffset(0xE48)]
    public ulong Unk_E48;

    [FieldOffset(0xE50)]
    public ulong Unk_E50;
}
