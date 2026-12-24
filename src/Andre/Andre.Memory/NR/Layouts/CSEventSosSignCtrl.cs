using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventSosSignCtrl. What is left of the summon sign control: the role of the player's last join</summary>
[GameClass("CS::CSEventSosSignCtrl", Vtable = 0x2C2E008, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Role of the player's last join.</summary>
    [FieldOffset(0x18)]
    [Source("61E1F0 copies it from GameMan's join role, 61E220 clears it")]
    public int JoinRoleId;
}
