using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTeamSessionManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTeamSessionManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSTeamSessionManager
{
    [FieldOffset(0x0)] public uint Unk_0;
    [FieldOffset(0x4)] public uint Unk_4;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public byte Unk_70;
    [FieldOffset(0x71)] public byte Unk_71;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)] public nint FD4TimeTemplate_float;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x88)] public nint FD4TimeTemplate_float_88;
    [FieldOffset(0x9C)] public byte Unk_9C;
    [FieldOffset(0x9D)] public byte Unk_9D;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0xDE)] public byte Unk_DE;
    [FieldOffset(0xDF)] public byte Unk_DF;
}
