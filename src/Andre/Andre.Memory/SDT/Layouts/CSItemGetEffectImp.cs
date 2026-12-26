using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSItemGetEffectImp. Its size isn't known: the struct ends at the last field found. Plays the item pickup effects that end in an item window</summary>
[GameClass("NS_SPRJ::CSItemGetEffectImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSItemGetEffectImp
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Table of the blocks with the effects</summary>
    [FieldOffset(0x10)]
    [Source("C3F970 stores the new effect in the block it finds here; a deque made of blocks of two")]
    public nint EffectBlocks;

    /// <summary>Blocks in EffectBlocks</summary>
    [FieldOffset(0x18)]
    [Source("C3F970 wraps the block number at it, C3F360 makes it larger")]
    public long EffectBlockCount;

    /// <summary>Place of the first effect in the blocks</summary>
    [FieldOffset(0x20)]
    [Source("C3F970 lowers it by one for a new effect, C3E7F0 starts at it")]
    public long FirstEffectIndex;

    /// <summary>Effects that are running</summary>
    [FieldOffset(0x28)]
    [Source("C3F970 adds one, C3E7F0 removes until it is 0")]
    public long EffectCount;

    /// <summary>True while a picked up item is shown in a window</summary>
    [FieldOffset(0x30)]
    [Source("set by the steps of an effect that opens the item window (C40EE0, C40F70, C41070); E8D0E0 then counts the game as paused")]
    public bool IsItemWindowOpen;

    [FieldOffset(0x38)]
    public SprjEzUpdateTask_SprjEzRabbitTask_CSItemGetEffectImp EzUpdateTask_SprjEzRabbitTask_CSItemGetEffectImp;
}
