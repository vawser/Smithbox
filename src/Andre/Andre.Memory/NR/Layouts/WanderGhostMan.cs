using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WanderGhostManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WanderGhostManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x112)]
public unsafe struct WanderGhostMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x38)] public float Unk_38;
    [FieldOffset(0x3C)] public uint Unk_3C;

    /// <summary>vtable of an embedded FD4::FD4StepBase&lt;CS::WanderGhostDrawSwitcher&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x40)] public nint FD4StepBase_WanderGhostDrawSwitcher;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public byte Unk_110;
    [FieldOffset(0x111)] public byte Unk_111;
}
