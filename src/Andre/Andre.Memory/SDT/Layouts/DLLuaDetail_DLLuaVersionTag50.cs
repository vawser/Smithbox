using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;. One Lua 5.0 state and what is needed to run it</summary>
[GameClass("DLLU::DLLuaDetail<DLLU::DLLuaVersionTag50>", Vtable = 0x2E081C0, Size = 0xC0)]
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
    [Source("constructor 1B86E90 stores its argument; destructor 1B88300 frees the owned objects through it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); set through 1B86E90 to the result of 19DE730, by 25E3500 virtual FD4::ScriptLuaBase[8]; set to argument rcx.</summary>
    [FieldOffset(0x20)]
    public DLLuaDetail_DLLuaVersionTag50* Unk_20;

    /// <summary>The Lua state in use</summary>
    [FieldOffset(0x28)]
    [Source("constructor 1B86E90 stores the state it uses; the Lua calls take it")]
    public nint LuaState;

    /// <summary>The Lua state made by this object</summary>
    [FieldOffset(0x30)]
    [Source("1B86E90 makes it with 1B99BC0; destructor 1B88300 closes it only if LuaState is the same")]
    public nint OwnedLuaState;

    /// <summary>The object whose Lua state this one is a thread of; null for a state of its own</summary>
    [FieldOffset(0x38)]
    [Source("destructor 1B88300 locks it and takes ThreadRef out of its Children in place of closing the state")]
    public DLLuaDetail_DLLuaVersionTag50* Parent;

    /// <summary>Number under which the parent knows this thread</summary>
    [FieldOffset(0x40)]
    [Source("constructor 1B86E90 clears it; destructor 1B88300 passes it on to the parent")]
    public int ThreadRef;

    /// <summary>Ordered set of the threads that still use this state; null for none</summary>
    [FieldOffset(0x48)]
    [Source("destructor 1B88300 reports open descendant threads when its count is not 0, then frees it")]
    public nint Children;

    /// <summary>Lock of the state</summary>
    [FieldOffset(0x50)]
    [Source("constructor 1B86E90 builds it")]
    public DLPlainLightMutex Lock;

    /// <summary>List of the numbers of threads that were closed; null for none</summary>
    [FieldOffset(0x80)]
    [Source("destructor 1B88300 of a thread adds its ThreadRef to the list of the parent with 375A10")]
    public nint ClosedThreadRefs;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as rcx to 1B96110.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>The script debugger attached to the state, whose lock is held while a script runs; null for none</summary>
    [FieldOffset(0x90)]
    [Source("1B8CCD0 locks a mutex of the object at 18 of it before it runs a script and unlocks it after, and returns an error when it cannot; constructor 1B86E90 clears it; 1B89B00 sets it to the DLLuaDebugger that attaches to the state, 1B8C960 clears it when it lets go")]
    public nint RunLockOwner;

    /// <summary>Bit for each standard Lua library that is open</summary>
    [FieldOffset(0x9C)]
    [Source("1B947D0 opens the seven standard libraries by its bits")]
    public uint OpenedLibraries;

    /// <summary>Function that is told about script errors; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("1B8CCD0 and 1B917E0 call it with the error text when a script fails")]
    public nint ErrorCallback;

    /// <summary>Object that is told about script errors; null for none</summary>
    [FieldOffset(0xB0)]
    [Source("1B8CCD0 and 1B917E0 call its virtual 8 with the error text when a script fails")]
    public nint ErrorHandler;
}
