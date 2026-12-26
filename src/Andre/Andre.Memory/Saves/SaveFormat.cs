namespace Andre.Memory.Saves;

/// <summary>How the entries of a save file are protected.</summary>
public enum SaveProtection
{
    /// <summary>Stored as they are, with no checksum</summary>
    None,

    /// <summary>An MD5 hash, then the content</summary>
    Hashed,

    /// <summary>An MD5 hash of all that follows, the IV, then the content encrypted with AES-128-CBC</summary>
    EncryptedThenHashed,

    /// <summary>The IV, then the content and its MD5 hash, encrypted together with AES-128-CBC</summary>
    HashedThenEncrypted,
}

/// <summary>How one game stores its save files.</summary>
public sealed class SaveFormat
{
    /// <summary>The game's short name, the same as <see cref="GameExecutable.Name"/></summary>
    public string Game { get; }

    /// <summary>The usual name of the save file. Bloodborne has one file for each entry, and this is the first.</summary>
    public string FileName { get; }

    public SaveProtection Protection { get; }

    /// <summary>The entries are in a BND4 archive; otherwise the file is a single entry</summary>
    public bool IsArchive { get; }

    /// <summary>The content of an entry starts with its length</summary>
    internal bool HasLength { get; }

    /// <summary>
    /// Size of the first entry's content, for the games whose entries hold nothing else to tell them by: without it, another
    /// game's encrypted save would pass, because its checksum is in the same place. 0 where it isn't needed.
    /// </summary>
    internal int FirstSize { get; }

    internal byte[] Key { get; }

    SaveFormat(string game, string fileName, SaveProtection protection, bool hasLength, string key = "", bool isArchive = true, int firstSize = 0)
    {
        Game = game;
        FileName = fileName;
        Protection = protection;
        HasLength = hasLength;
        Key = Convert.FromHexString(key);
        IsArchive = isArchive;
        FirstSize = firstSize;
    }

    public static readonly SaveFormat DS1 = new("DS1", "DRAKS0005.sl2", SaveProtection.Hashed, true, firstSize: 0x60000);
    public static readonly SaveFormat DS1R = new("DS1R", "DRAKS0005.sl2", SaveProtection.EncryptedThenHashed, true, "0123456789ABCDEFFEDCBA9876543210");

    /// <summary>Not checked against a real save: the key is known, the structure is taken to be that of <see cref="DS2S"/>.</summary>
    public static readonly SaveFormat DS2 = new("DS2", "DARKSII0000.sl2", SaveProtection.EncryptedThenHashed, true, "B7FD463E4A9C1102DF1739E5F3B2A50F");
    public static readonly SaveFormat DS2S = new("DS2S", "DS2SOFS0000.sl2", SaveProtection.EncryptedThenHashed, true, "599F9B699640A55236EE2D70835EC744");
    public static readonly SaveFormat DS3 = new("DS3", "DS30000.sl2", SaveProtection.EncryptedThenHashed, true, "FD464D695E69A39A10E319A7ACE8B7FA");

    /// <summary>Decrypted PS4 saves, as an emulator or a save manager gives them. The console's own encryption isn't handled.</summary>
    public static readonly SaveFormat BB = new("BB", "userdata0000", SaveProtection.None, false, isArchive: false);
    public static readonly SaveFormat SDT = new("SDT", "S0000.sl2", SaveProtection.Hashed, false, firstSize: 0x100000);
    public static readonly SaveFormat ER = new("ER", "ER0000.sl2", SaveProtection.Hashed, false, firstSize: 0x280000);
    public static readonly SaveFormat AC6 = new("AC6", "AC60000.sl2", SaveProtection.HashedThenEncrypted, true, "B156879F134897987005C48700AEF879");
    public static readonly SaveFormat NR = new("NR", "NR0000.sl2", SaveProtection.HashedThenEncrypted, true, "18F6326605BD178A5524523AC0A0C609");

    /// <summary>The supported games, oldest first</summary>
    public static IReadOnlyList<SaveFormat> All { get; } = [DS1, DS2, DS2S, BB, DS3, DS1R, SDT, ER, AC6, NR];

    /// <summary>The format of a game by its short name, such as "ER"; null for a game whose saves aren't supported</summary>
    public static SaveFormat? For(string game) => All.FirstOrDefault(f => f.Game == game);

    public override string ToString() => Game;
}
