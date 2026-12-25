using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXDecalManager</summary>
[GameClass("GXSR::GXDecalManager", Vtable = 0x2F1DE60, Size = 0x530)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x530)]
public unsafe struct GXDecalManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXWorld* GXWorld;

    /// <summary>Not named yet. Seen: passed as r8 to 1C34420 sets up or destroys GXSR::GXDecalTraverser; set to 1.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 48.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: copied to GXSR::GXDecalManager+80; set to the result of 1A860D0; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSR::GXDecalManager+78; compared with GXSR::GXDecalManager+78; compared with argument rdx.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: passed as rcx to 1A989B0; address passed as rdx to 1E8A230; tested for 0.</summary>
    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    /// <summary>Not named yet. Seen: passed as rcx to 1A989B0; address passed as rdx to 1E8A230; tested for 0.</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: address passed as rcx to 2520290; passed as rcx to 1AF1CA0; tested for 0.</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Not named yet. Seen: passed as rcx to 1AF1D90; address passed as rdx to 19F2210; tested for 0.</summary>
    [FieldOffset(0x368)]
    public ulong Unk_368;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt64); passed as rcx to 2520290.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); passed as rcx to 2520290; tested for 0.</summary>
    [FieldOffset(0x390)]
    public ulong Unk_390;

    /// <summary>Not named yet. Seen: add GXSR::GXDecalManager+398; used in add with GXSR::GXDecalManager+398; shl 3.</summary>
    [FieldOffset(0x398)]
    public uint Unk_398;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;
}
