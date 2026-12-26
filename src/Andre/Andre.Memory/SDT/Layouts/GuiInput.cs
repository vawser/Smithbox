using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjGuiManagerImp points to at 0x18. It has no vtable, so the game doesn't tell its name. Keyboard and mouse input of the debug interface</summary>
[GameClass("NS_SPRJ::SprjGuiManagerImp+18", Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GuiInput
{
    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>
    /// Allocator of the message queue<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 26583C0; the queue 53B9E0 takes its blocks from it")]
    public nint MessageAllocator;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Table of the blocks with the messages</summary>
    [FieldOffset(0x18)]
    [Source("2658940 stores a new message in the block it finds here")]
    public nint MessageBlocks;

    /// <summary>Blocks in MessageBlocks</summary>
    [FieldOffset(0x20)]
    [Source("2658940 wraps the block number at it")]
    public long MessageBlockCount;

    /// <summary>Place of the oldest message in the blocks</summary>
    [FieldOffset(0x28)]
    [Source("2658040 takes the message at it and goes on by one")]
    public long FirstMessageIndex;

    /// <summary>Window messages waiting to be used, at most 8</summary>
    [FieldOffset(0x30)]
    [Source("2658940 adds one and throws away the oldest above 8; 2658040 takes one off")]
    public long MessageCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 53B1A0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Table of the blocks with the characters</summary>
    [FieldOffset(0x88)]
    [Source("2658A00 stores a typed character in the block it finds here")]
    public nint CharacterBlocks;

    /// <summary>Blocks in CharacterBlocks</summary>
    [FieldOffset(0x90)]
    [Source("2658A00 wraps the block number at it")]
    public long CharacterBlockCount;

    /// <summary>Place of the oldest character in the blocks</summary>
    [FieldOffset(0x98)]
    [Source("2658A00 goes on by one when it throws away the oldest")]
    public long FirstCharacterIndex;

    /// <summary>Typed characters waiting to be used, at most 8</summary>
    [FieldOffset(0xA0)]
    [Source("2658A00 adds one and throws away the oldest above 8")]
    public long CharacterCount;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::SprjGuiManagerImp+10 GuiSystem; set to NS_SPRJ::SprjGuiManagerImp+10 GuiSystem; passed as rcx to 123500.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>True when the debug interface takes input</summary>
    [FieldOffset(0xB1)]
    [Source("2607A20 sets it with SprjGuiManagerImp.IsVisible; 2658A00 and 26585A0 take no input without it")]
    public bool IsEnabled;

    /// <summary>Modifier keys held down: bit 3 Alt, 4 Ctrl, 5 Shift</summary>
    [FieldOffset(0xB4)]
    [Source("2657EB0 sets and clears bits for the keys Shift, Ctrl and Alt; 2658AF0 clears it")]
    public int ModifierKeys;
}
