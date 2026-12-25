using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldBlockTalk</summary>
[GameClass("CS::CSWorldBlockTalk", Vtable = 0x3B86718, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSWorldBlockTalk
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: address passed as rcx to 323F0B0; address passed as rcx to 323F330; address passed as rcx to 323F530.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded CS::CSEzRabbitNoUpdateTask, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint EzRabbitNoUpdateTask;

    /// <summary>Not named yet. Seen: set through 17ACD20 to the result of 2923280, by 17C1B10; set through 17ACD20 to the result of 2923280, by 17BE610; set through 17ACD20 to the result of 2923280, by 17BFE20.</summary>
    [FieldOffset(0x98)]
    public CSWorldBlockTalk* Unk_98;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; sub 1.</summary>
    [FieldOffset(0xB0)]
    public uint Unk_B0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
