using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;. One Lua 5.0 state and what is needed to run it</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>", Vtable = 0x407F500, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct DLLuaDetail_DLLuaVersionTag50
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator of the state<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 2AA13D0 stores its argument; destructor 2AA2F80 frees the owned objects through it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); set to argument rcx; set through 2AA13D0 to the result of 2923280, by 323AF50 virtual LuaConsoleManager[18].</summary>
    [FieldOffset(0x20)]
    public DLLuaDetail_DLLuaVersionTag50* Unk_20;

    /// <summary>The Lua state in use</summary>
    [FieldOffset(0x28)]
    [Source("constructor 2AA13D0 stores the state it uses; the Lua calls take it")]
    public nint LuaState;

    /// <summary>The Lua state made by this object</summary>
    [FieldOffset(0x30)]
    [Source("2AB7450 makes it; destructor 2AA2F80 closes it only if LuaState is the same and Parent is null")]
    public nint OwnedLuaState;

    /// <summary>The object this one was split off from as a thread; null for a main state</summary>
    [FieldOffset(0x38)]
    [Source("destructor 2AA2F80 takes the Lock of this object and removes its own reference from it; it only closes the Lua state itself when this is null")]
    public DLLuaDetail_DLLuaVersionTag50* Parent;

    /// <summary>Set of the threads made from this state</summary>
    [FieldOffset(0x48)]
    [Source("destructor 2AA2F80 stops with \"Decendant thread(s) not closed\" if it still has entries, and takes a thread out of the list of its Parent")]
    public nint Threads;

    /// <summary>Lock of the state</summary>
    [FieldOffset(0x50)]
    [Source("constructor 2AA13D0 builds it")]
    public DLPlainLightMutex Lock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); passed as rdx to virtual 68 of DLKR::DLAllocator.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as rcx to 2AB3620.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 65A6221; tested for 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Result of the last run: 0 done, 1 error in the script, 2 syntax error, 3 out of memory, 4 error in the error handler, 5 any other</summary>
    [FieldOffset(0x98)]
    [Source("2AB0CD0 stores what became of the protected call, from the result of the Lua library")]
    public int LastResult;

    /// <summary>Bit for each standard Lua library that is open</summary>
    [FieldOffset(0x9C)]
    [Source("2AB1910 opens the seven standard libraries by its bits")]
    public uint OpenedLibraries;

    /// <summary>Not named yet. Seen: passed as rdx to a function pointer; tested for 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
