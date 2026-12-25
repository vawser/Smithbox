using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerPadManipulator</summary>
[GameClass("CS::PlayerPadManipulator", Vtable = 0x2C0A9C0, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct PlayerPadManipulator
{
    [FieldOffset(0x0)]
    public PadManipulator Base;

    /// <summary>Not named yet. Seen: set to a new object of 190h bytes; passed as rdx to 4F5F30; passed as r8 to 40A420.</summary>
    [FieldOffset(0x1E0)]
    public nint Unk_1E0;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to 4F5F30; set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F0)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: set to the result of 4F6D40; passed as rdx to 3BC3F5; passed as rcx to 4F7CA0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::PlayerPadManipulator+200); passed as xmm1 to 4F6590; used in addss with argument xmm1.</summary>
    [FieldOffset(0x200)]
    public float Unk_200;
}
