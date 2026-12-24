using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlaygoImp</summary>
[GameClass("CS::CSPlaygoImp", Vtable = 0x2CCB640, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSPlaygoImp
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>Points to a CS::CSPlaygoPlatformImp_forWIN64</summary>
    [FieldOffset(0x8)] public nint PlaygoPlatformImp_forWIN64;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSPlaygoImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)] public nint EzUpdateTask_CSEzRabbitTask_CSPlaygoImp;
    [FieldOffset(0x30)] public CSPlaygoImp* Unk_30;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x5B)] public byte Unk_5B;
    [FieldOffset(0x60)] public ulong Unk_60;
}
