using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBackRead</summary>
[GameClass("CS::WorldBackRead", Vtable = 0x38A7B30, Size = 0x1E00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E00)]
public unsafe struct WorldBackRead
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x28)]
    public float Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 175C210; passed as rcx to 175C130; tested for 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B61760.</summary>
    [FieldOffset(0x1DB0)]
    public ulong Unk_1DB0;

    /// <summary>Not named yet. Seen: set to the result of B5FDC0; points to an object: reads its +0 (UInt64); passed as r9 to B61760.</summary>
    [FieldOffset(0x1DB8)]
    public ulong Unk_1DB8;

    /// <summary>vtable of an embedded CS::CSEzRabbitNoUpdateTask, whose own fields aren't traced</summary>
    [FieldOffset(0x1DC8)]
    public nint EzRabbitNoUpdateTask;

    /// <summary>Not named yet. Seen: set through B5EE30 to the result of 2923280, by B29050 sets up or destroys CS::FieldArea; set to argument rcx.</summary>
    [FieldOffset(0x1DE8)]
    public WorldBackRead* Unk_1DE8;
}
