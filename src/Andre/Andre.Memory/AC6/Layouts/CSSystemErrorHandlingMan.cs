using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSystemErrorHandlingManImp</summary>
[GameClass("CS::CSSystemErrorHandlingManImp", Vtable = 0x3B38DE8, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSSystemErrorHandlingMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSSystemErrorHandlingMan Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 16BFF60.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to the result of 16BFF60; points to an object: reads its +0 (UInt64); passed as r9 to 16C2420.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: set to the result of 16C2270; compared with CS::CSSystemErrorHandlingManImp+D8; compared with argument rdx.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSystemErrorHandlingManImp+D0; compared with CS::CSSystemErrorHandlingManImp+D0; compared with argument rdx.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1527EC5.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 16C2420.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}
