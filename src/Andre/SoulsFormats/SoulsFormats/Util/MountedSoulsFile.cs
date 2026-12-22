using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using DotNext.IO.MemoryMappedFiles;

namespace SoulsFormats;

/// <summary>
/// A file that might be "mounted" and require IO mapped memory to be alive while it is being processed.
/// </summary>
public abstract class MountedSoulsFile<TFormat> : SoulsFile<TFormat>, IDisposable
    where TFormat : MountedSoulsFile<TFormat>, new()
{
    /// <summary>
    /// Loads file data while be given a memory owner object to keep the mapped memory alive
    /// </summary>
    protected virtual void Read(BinaryReaderEx br, IMappedMemory owner)
    {
        throw new NotImplementedException("Read is not implemented for this format.");
    }
    
    /// <summary>
    /// Loads a file from a byte array, automatically decompressing it if necessary.
    /// </summary>
    public new static TFormat Read(Memory<byte> bytes)
    {
        BinaryReaderEx br = new BinaryReaderEx(false, bytes);
        TFormat file = new TFormat();
        br = SFUtil.GetDecompressedBR(br, out DCX.Type compression);
        file.Compression = compression;
        file.Read(br, null);
        return file;
    }
    
    /// <summary>
    /// Loads a file from the specified path, automatically decompressing it if necessary.
    /// </summary>
    public new static TFormat Read(string path)
    {
        var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var file = MemoryMappedFile.CreateFromFile(fs, null, 0, MemoryMappedFileAccess.Read,
        HandleInheritability.None, leaveOpen: false);

        var accessor = file.CreateMemoryAccessor(0, 0, MemoryMappedFileAccess.Read);
        BinaryReaderEx br = new BinaryReaderEx(false, accessor.Memory);
        TFormat ret = new TFormat();
        br = SFUtil.GetDecompressedBR(br, out DCX.Type compression);
        if (compression != DCX.Type.None)
        {
            // We can safely dispose of the memory mapped file accessor,
            // because decompression produced a new reader to use going forward.
            // Keeping it open at this point only wastes RAM we'll never access.
            accessor.Dispose();
        }
        ret.Compression = compression;
        ret.Read(br, accessor);
        return ret;
    }
    
    // The versions of SoulsFile call its own Read, which these files don't have

    /// <summary>
    /// Loads a file from a byte array while ignoring compression.
    /// </summary>
    public new static TFormat ReadIgnoreCompression(Memory<byte> bytes)
    {
        TFormat file = new TFormat();
        file.Read(new BinaryReaderEx(false, bytes), null);
        return file;
    }

    /// <summary>
    /// Loads a file from the specified path while ignoring compression.
    /// </summary>
    public new static TFormat ReadIgnoreCompression(string path) => ReadIgnoreCompression(File.ReadAllBytes(path));

    /// <summary>
    /// Returns whether the bytes appear to be a file of this type and reads it if so.
    /// </summary>
    public new static bool IsRead(byte[] bytes, out TFormat file) => IsRead((Memory<byte>)bytes, out file);

    /// <summary>
    /// Returns whether the bytes appear to be a file of this type and reads it if so.
    /// </summary>
    public new static bool IsRead(Memory<byte> bytes, out TFormat file)
    {
        file = null;
        if (bytes.Length == 0)
            return false;

        var test = new TFormat();
        BinaryReaderEx br = SFUtil.GetDecompressedBR(new BinaryReaderEx(false, bytes), out DCX.Type compression);
        if (!test.Is(br))
            return false;

        br.Position = 0;
        test.Compression = compression;
        test.Read(br, null);
        file = test;
        return true;
    }

    /// <summary>
    /// Returns whether the file appears to be a file of this type and reads it if so.
    /// </summary>
    public new static bool IsRead(string path, out TFormat file) => IsRead(File.ReadAllBytes(path), out file);

    protected abstract void Dispose(bool disposing);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}