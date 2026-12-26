using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Andre.Memory.Saves;

/// <summary>One part of a save file, such as a character slot, decrypted.</summary>
public sealed class SaveEntry
{
    const int HashSize = 16, IvSize = 16, LengthSize = 4;

    readonly SaveFormat format;
    readonly byte[] iv;        // empty when the entry isn't encrypted
    readonly byte[] plain;     // everything the hash and the IV leave: the length, the content, padding
    readonly int start, length;

    /// <summary>The entry's name in the archive (USER_DATA000), or the file's name when there is no archive</summary>
    public string Name { get; }

    /// <summary>The content, without length, hash and padding. Change it in place: its size is fixed, as the game expects it.</summary>
    public Span<byte> Data => plain.AsSpan(start, length);

    /// <summary>Only zeros, as unused character slots are in most games. A deleted character may leave data behind.</summary>
    public bool IsEmpty => !Data.ContainsAnyExcept((byte)0);

    /// <summary>The value at <paramref name="offset"/> in <see cref="Data"/></summary>
    public T Read<T>(int offset) where T : unmanaged => MemoryMarshal.Read<T>(Data[offset..]);

    /// <summary>Sets the value at <paramref name="offset"/> in <see cref="Data"/></summary>
    public void Write<T>(int offset, T value) where T : unmanaged => MemoryMarshal.Write(Data[offset..], in value);

    internal SaveEntry(SaveFormat format, string name, ReadOnlySpan<byte> stored)
    {
        this.format = format;
        Name = name;
        iv = [];

        switch (format.Protection)
        {
            case SaveProtection.None:
                plain = stored.ToArray();
                break;
            case SaveProtection.Hashed:
                CheckSize(stored.Length, HashSize);
                CheckHash(stored[HashSize..], stored[..HashSize]);
                plain = stored[HashSize..].ToArray();
                break;
            case SaveProtection.EncryptedThenHashed:
                CheckSize(stored.Length, HashSize + IvSize);
                CheckHash(stored[HashSize..], stored[..HashSize]);
                iv = stored.Slice(HashSize, IvSize).ToArray();
                plain = Decrypt(stored[(HashSize + IvSize)..]);
                break;
            default:
                CheckSize(stored.Length, IvSize);
                iv = stored[..IvSize].ToArray();
                plain = Decrypt(stored[IvSize..]);
                break;
        }

        length = plain.Length;
        if (format.HasLength)
        {
            CheckSize(plain.Length, LengthSize);
            start = LengthSize;
            length = BinaryPrimitives.ReadInt32LittleEndian(plain);
        }

        var hash = format.Protection == SaveProtection.HashedThenEncrypted ? HashSize : 0;
        if (length < hash || length > plain.Length - start)
            throw new InvalidDataException($"{name} has a wrong length: this isn't a {format.Game} save, or it is damaged.");

        length -= hash;
        if (hash > 0)
            CheckHash(Data, plain.AsSpan(start + length, HashSize));
    }

    /// <summary>The entry as the file stores it: the same bytes it was read from when nothing changed</summary>
    internal void Store(Span<byte> stored)
    {
        switch (format.Protection)
        {
            case SaveProtection.None:
                plain.CopyTo(stored);
                break;
            case SaveProtection.Hashed:
                plain.CopyTo(stored[HashSize..]);
                MD5.HashData(stored[HashSize..], stored);
                break;
            case SaveProtection.EncryptedThenHashed:
                iv.CopyTo(stored[HashSize..]);
                Encrypt(stored[(HashSize + IvSize)..]);
                MD5.HashData(stored[HashSize..], stored);
                break;
            default:
                MD5.HashData(Data, plain.AsSpan(start + length, HashSize));
                iv.CopyTo(stored);
                Encrypt(stored[IvSize..]);
                break;
        }
    }

    byte[] Decrypt(ReadOnlySpan<byte> encrypted)
    {
        if (encrypted.Length % IvSize != 0)
            throw new InvalidDataException($"{Name} can't be decrypted: this isn't a {format.Game} save, or it is damaged.");

        using var aes = Aes.Create();
        aes.Key = format.Key;
        return aes.DecryptCbc(encrypted, iv, PaddingMode.None);
    }

    void Encrypt(Span<byte> target)
    {
        using var aes = Aes.Create();
        aes.Key = format.Key;
        aes.EncryptCbc(plain, iv, target, PaddingMode.None);
    }

    void CheckSize(int size, int least)
    {
        if (size < least)
            throw new InvalidDataException($"{Name} is too short for a {format.Game} save.");
    }

    void CheckHash(ReadOnlySpan<byte> content, ReadOnlySpan<byte> expected)
    {
        if (!MD5.HashData(content).AsSpan().SequenceEqual(expected))
            throw new InvalidDataException($"{Name} doesn't match its checksum: this isn't a {format.Game} save, or it is damaged.");
    }

    public override string ToString() => Name;
}
