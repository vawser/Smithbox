using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;. Its size isn't known: the struct ends at the last field found. One Lua 5.0 state and what is needed to run it</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLLuaDetail_DLLuaVersionTag50
{
    /// <summary>
    /// Allocator of the state<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("22AE560 allocates with it; destructor 22ABD00 frees the owned objects through it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: address passed as rdx to 728B661 sets up or destroys DLUT::DLReferenceCountObject; address passed as rcx to virtual 10 of DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>The Lua state in use</summary>
    [FieldOffset(0x28)]
    [Source("the Lua calls in 22AE560 take it")]
    public nint LuaState;

    /// <summary>The Lua state made by this object</summary>
    [FieldOffset(0x30)]
    [Source("destructor 22ABD00 closes the state only if LuaState is the same")]
    public nint OwnedLuaState;

    /// <summary>Not named yet. Seen: points to an object: reads its +80 (UInt64); points to an object: reads its +48 (UInt64); add 50h.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: address passed as r8 to 1DDB90; copied to another object.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt64); passed as rcx to 1E2050; tested for 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Lock of the state</summary>
    [FieldOffset(0x50)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint Lock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); tested for 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: passed as rcx to 6B41F2B; tested for 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 2A30E1; tested for 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Bit for each standard Lua library that is open</summary>
    [FieldOffset(0x9C)]
    [Source("22BAD80 opens the standard libraries that are asked for and not yet in it, then adds their bits")]
    public uint OpenedLibraries;

    /// <summary>Not named yet. Seen: passed as rdx to FA30E9; passed as rdx to a function pointer; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
