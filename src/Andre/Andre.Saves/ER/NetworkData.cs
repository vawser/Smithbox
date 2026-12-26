using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>The words of a message. All are IDs of the game's message texts.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedMessageText
{
    /// <summary>The sentence, with a gap for the word</summary>
    public ushort Template;

    /// <summary>Probably the gesture shown with the message; 0xFF for none</summary>
    public byte Gesture;
    public byte Unk_3;

    /// <summary>The word in the gap</summary>
    public ushort Word;

    /// <summary>The second half of longer messages. Only zeros were seen.</summary>
    public ushort Unk_6, Unk_8, Unk_A;
}

/// <summary>How another player looked. Only the face is described.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct SavedAppearance
{
    /// <summary>The face, 0x120 bytes that start with "FACE"</summary>
    [FieldOffset(0x70)]
    public fixed byte Face[0x120];
}

/// <summary>A message of another player that was near the character</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x25A)]
public unsafe struct SavedMessage
{
    [FieldOffset(0x0)]
    public SavedAppearance Appearance;

    [FieldOffset(0x190)]
    public fixed ushort AuthorName[17];

    [FieldOffset(0x1B4)]
    public int Unk_1B4;

    [FieldOffset(0x1B8)]
    public ulong MessageId;

    /// <summary>Packed ID of the map the message is in</summary>
    [FieldOffset(0x1C0)]
    public uint MapId;

    /// <summary>Play region, such as 11100</summary>
    [FieldOffset(0x1C4)]
    public int PlayRegionId;

    /// <summary>Position in the map</summary>
    [FieldOffset(0x1C8)]
    public Vector3 Position;

    /// <summary>Direction in radians</summary>
    [FieldOffset(0x1D4)]
    public float Angle;

    [FieldOffset(0x1D8)]
    public SavedMessageText Text;

    /// <summary>Two counts of which the game keeps the higher value when it hears of the message again: probably good and poor ratings</summary>
    [FieldOffset(0x1E4)]
    public ushort Unk_1E4;

    [FieldOffset(0x1E6)]
    public ushort Unk_1E6;

    [FieldOffset(0x1E8)]
    public ushort Unk_1E8;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public int Unk_1F8;

    /// <summary>Five group passwords of the author, 9 characters each with the zero at the end</summary>
    [FieldOffset(0x200)]
    public fixed ushort GroupPasswords[45];

    public string Author
    {
        get { fixed (ushort* name = AuthorName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = AuthorName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>A message the player wrote. Known from the game's code only: no save with one was at hand.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct SavedOwnMessage
{
    [FieldOffset(0x0)]
    public int Unk_0;

    [FieldOffset(0x4)]
    public ulong MessageId;

    /// <summary>Packed ID of the map the message is in</summary>
    [FieldOffset(0xC)]
    public uint MapId;

    [FieldOffset(0x10)]
    public int PlayRegionId;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public int Unk_20;

    /// <summary>Position in the map</summary>
    [FieldOffset(0x24)]
    public Vector3 Position;

    /// <summary>Direction in radians</summary>
    [FieldOffset(0x30)]
    public float Angle;

    [FieldOffset(0x34)]
    public SavedMessageText Text;

    /// <summary>As <see cref="SavedMessage.Unk_1E4"/> and the two after it</summary>
    [FieldOffset(0x40)]
    public ushort Unk_40;

    [FieldOffset(0x42)]
    public ushort Unk_42;

    [FieldOffset(0x44)]
    public ushort Unk_44;

    [FieldOffset(0x46)]
    public byte Unk_46;

    [FieldOffset(0x48)]
    public SavedAppearance Appearance;

    [FieldOffset(0x1D8)]
    public fixed ushort AuthorName[17];

    /// <summary>Five group passwords, 9 characters each with the zero at the end</summary>
    [FieldOffset(0x1FA)]
    public fixed ushort GroupPasswords[45];

    public string Author
    {
        get { fixed (ushort* name = AuthorName) return SavedText.Get(new Span<ushort>(name, 17)); }
        set { fixed (ushort* name = AuthorName) SavedText.Set(new Span<ushort>(name, 17), value); }
    }
}

/// <summary>A grace the character has come across. Which graces can be warped to are event flags instead.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedGrace
{
    /// <summary>Entity ID of the grace, 1000 lower than in <see cref="SavedProgress.LastGraceEntityId"/></summary>
    public int EntityId;

    /// <summary>10 for a grace that is lit, 0 for others</summary>
    public short Level;

    /// <summary>A second level that counts on top. Only 0 was seen.</summary>
    public short ExtraLevel;
    public byte Unk_8;
    public bool Unk_9;
    public bool IsLit;
    public byte Unk_B;
}

/// <summary>
/// What the character keeps of multiplayer: messages of others, own messages and graces. Summon signs, bloodstains, ghosts and
/// spirit statues have a place too, but the game leaves it empty.
/// </summary>
public sealed class NetworkData
{
    // Types of the parts, and of what is in them
    const int MessagePart = 6, GracePart = 8;
    const int OwnMessage = 0, OtherMessage = 1, RecentMessage = 2;
    const int Grace = 0;

    internal const int Size = 0x20000;

    internal NetworkData(SaveEntry entry, int offset)
    {
        Parts = SavedChunk.Read(entry, new SavedRange(offset, Size));
        OwnMessages = Records<SavedOwnMessage>(MessagePart, OwnMessage);
        Messages = Records<SavedMessage>(MessagePart, OtherMessage);
        RecentMessageIds = Records<ulong>(MessagePart, RecentMessage);
        Graces = Records<SavedGrace>(GracePart, Grace);

        SavedRecords<T> Records<T>(int part, int type) where T : unmanaged => new(entry,
            Parts.Where(p => p.Type == part).SelectMany(p => p.Children()).Where(c => c.Type == type).Select(c => c.Single<T>()));
    }

    /// <summary>All parts as they are: 2 summon signs, 5 ghosts, 6 messages, 7 bloodstains, 8 graces, 9 spirit statues</summary>
    public IReadOnlyList<SavedChunk> Parts { get; }

    /// <summary>Messages the player wrote, at most 10</summary>
    public SavedRecords<SavedOwnMessage> OwnMessages { get; }

    /// <summary>Messages of other players, at most 128</summary>
    public SavedRecords<SavedMessage> Messages { get; }

    /// <summary>IDs of the messages read last, at most 10</summary>
    public SavedRecords<ulong> RecentMessageIds { get; }

    public SavedRecords<SavedGrace> Graces { get; }
}

partial class CharacterSlot
{
    NetworkData? networkData;

    /// <summary>Messages of other players, own messages and graces</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public NetworkData Network => networkData ??= new NetworkData(entry, network);
}
