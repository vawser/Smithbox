#nullable enable

using Andre.Core;
using SoulsFormats;
using SoulsFormats.Util;

namespace Andre.Formats.GameRead;

/// <summary>
/// Opens the encrypted file a game keeps its params in, so that what is inside can be checked
/// </summary>
public static class GameRegulation
{
    /// <returns>The binder in it, compressed or not; the data as it is if this is no regulation or not encrypted</returns>
    public static ReadOnlyMemory<byte> Open(Game? game, string name, ReadOnlyMemory<byte> data)
    {
        name = name[(name.LastIndexOfAny(['/', '\\']) + 1)..];

        byte[]? key = game switch
        {
            Game.ER when Is("regulation.bin") => Keys.ER_REGULATION_KEY,
            Game.NR when Is("regulation.bin") => Keys.NR_REGULATION_KEY,
            Game.AC6 when Is("regulation.bin") => Keys.AC6_REGULATION_KEY,
            Game.DS3 when Is("Data0.bdt") => Keys.DS3_REGULATION_KEY,
            Game.DS2 or Game.DS2S when Is("enc_regulation.bnd.dcx") => Keys.DS2_REGULATION_KEY,
            _ => null,
        };

        if (key == null || data.Length <= 32 || data.Span[..4].SequenceEqual("BND4"u8) || data.Span[..4].SequenceEqual("DCX\0"u8))
            return data;

        if (game is not (Game.DS2 or Game.DS2S))
            return SFUtil.DecryptByteArray(key, data.ToArray());

        var iv = new byte[16];
        iv[0] = 0x80;
        data.Span[..11].CopyTo(iv.AsSpan(1));
        iv[15] = 1;
        using var encrypted = new MemoryStream(data[32..].ToArray());
        return CryptographyUtility.DecryptAesCtr(encrypted, key, iv);

        bool Is(string file) => name.Equals(file, StringComparison.OrdinalIgnoreCase);
    }
}
