using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBehaviorImp</summary>
[GameClass("CS::CSBehaviorImp", Vtable = 0x2C9C980, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSBehaviorImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); address passed as rdx to 214E8D0; passed as rcx to F61390.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public CSHkBehCharaCreaterThread* HkBehCharaCreaterThread;
}
