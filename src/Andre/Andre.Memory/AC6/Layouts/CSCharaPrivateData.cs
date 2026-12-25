using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCharaPrivateData</summary>
[GameClass("CS::CSCharaPrivateData", Vtable = 0x37FC628, Size = 0x2E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E0)]
public unsafe struct CSCharaPrivateData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 7E0B00 virtual CS::CSCharaPrivateData[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;
}
