using DotNext.IO.MemoryMappedFiles;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO.MemoryMappedFiles;

// Credit to GoogleBen (https://github.com/googleben/Smithbox/tree/VFS)
namespace Andre.IO.VFS
{
    public class RealVirtualFileSystem : VirtualFileSystem
    {
        private bool isReadOnly;
        public override bool IsReadOnly => isReadOnly;

        private string rootPath;
        private RealVirtualDirectory fsRoot;

        // Set by RedirectWrites: writes go here instead of rootPath, and reads look here first
        private volatile RealVirtualDirectory? redirect;

        public override VirtualDirectory FsRoot => redirect ?? fsRoot;

        public RealVirtualFileSystem(string rootPath, bool isReadOnly)
        {
            this.rootPath = rootPath;
            this.isReadOnly = isReadOnly;
            fsRoot = new RealVirtualDirectory(rootPath, this.isReadOnly);
        }

        /// <summary>
        /// From now on, writes to <paramref name="folder"/> and leaves the files under the root untouched. Files are
        /// read from the folder first, then from the root, so a save that updates a file it wrote just before still
        /// finds it. Used to save unsaved work after a crash without changing the mod's own files; everything that
        /// kept a reference to this file system is redirected too. A directory listing only shows the folder.
        /// </summary>
        public void RedirectWrites(string folder)
        {
            if (isReadOnly) throw ThrowWriteNotSupported();
            redirect = new RealVirtualDirectory(folder, false);
        }

        private static string FullPath(string root, string path)
            => Path.Combine(root, path.TrimStart('/').TrimStart('\\'));

        // The file to read: the redirected copy if there is one
        private string ReadPath(string path)
        {
            if (redirect is { } target)
            {
                var redirected = FullPath(target.path, path);
                if (File.Exists(redirected))
                    return redirected;
            }

            return FullPath(rootPath, path);
        }

        private string WritePath(string path) => FullPath(redirect?.path ?? rootPath, path);

        public override PendingWrite ReserveWrites(IEnumerable<string> paths) => new(paths.Select(WritePath));

        public override bool FileExists(VirtualFileSystem.VFSPath path)
        {
            // One a save is about to make counts as there, or a caller would go on to read the game's copy
            var file = ReadPath(path.ToString());
            PendingWrite.WaitFor(file);
            return File.Exists(file);
        }

        public override bool TryGetFile(VirtualFileSystem.VFSPath path, [MaybeNullWhen(false)] out VirtualFile file)
        {
            if (FileExists(path))
            {
                // While redirected, a file found here is for reading: writes go through WriteFile
                file = new RealVirtualFile(ReadPath(path.ToString()), isReadOnly || redirect != null);
                return true;
            }

            file = null;
            return false;
        }

        public override bool DirectoryExists(VirtualFileSystem.VFSPath path)
        {
            return Directory.Exists(FullPath(rootPath, path.ToString()))
                || redirect is { } target && Directory.Exists(FullPath(target.path, path.ToString()));
        }

        public override IEnumerable<VirtualFile> EnumerateFiles()
        {
            throw new NotImplementedException();
        }

        public override void Delete(string path)
        {
            if (isReadOnly) throw ThrowWriteNotSupported();
            var target = WritePath(path);
            PendingWrite.WaitFor(target);

            // While redirected, the folder may not exist, as nothing was written there
            if (redirect != null && !File.Exists(target))
                return;

            File.Delete(target);
        }

        public override void Copy(string from, string to)
        {
            if (isReadOnly) throw ThrowWriteNotSupported();
            from = from.TrimStart('/').TrimStart('\\');
            to = to.TrimStart('/').TrimStart('\\');
            CreateRedirectedFolder(to);
            PendingWrite.WaitFor(ReadPath(from));
            PendingWrite.WaitFor(WritePath(to));
            File.Copy(ReadPath(from), WritePath(to), true);
            OnFileWritten(to);
        }

        public override void Move(string from, string to)
        {
            if (isReadOnly) throw ThrowWriteNotSupported();
            from = from.TrimStart('/').TrimStart('\\');
            to = to.TrimStart('/').TrimStart('\\');
            CreateRedirectedFolder(to);
            PendingWrite.WaitFor(ReadPath(from));
            PendingWrite.WaitFor(WritePath(to));

            // While redirected, a file that is only under the root is copied, as the root must not change
            if (redirect != null && !File.Exists(WritePath(from)))
                File.Copy(ReadPath(from), WritePath(to), true);
            else
                File.Move(WritePath(from), WritePath(to), true);

            OnFileWritten(to);
        }

        public override void WritePair(string firstPath, byte[] firstData, string secondPath, byte[] secondData)
        {
            if (isReadOnly) throw ThrowWriteNotSupported();

            OnBeforeWrite([(firstPath, firstData), (secondPath, secondData)]);

            // Makes the folders, and follows RedirectWrites, as WriteFile does
            var first = ((RealVirtualFile)GetOrCreateFile(firstPath)).path;
            var second = ((RealVirtualFile)GetOrCreateFile(secondPath)).path;
            PendingWrite.WaitFor(first);
            PendingWrite.WaitFor(second);

            var firstTemp = first + ".tmp";
            var secondTemp = second + ".tmp";
            var firstOld = first + ".old.tmp";
            var hadFirst = File.Exists(first);
            var keepOld = false;

            try
            {
                File.WriteAllBytes(firstTemp, firstData);
                File.WriteAllBytes(secondTemp, secondData);

                if (hadFirst)
                    File.Copy(first, firstOld, true);

                File.Move(firstTemp, first, true);

                try
                {
                    File.Move(secondTemp, second, true);
                }
                catch
                {
                    // The second is still the old one (open in the game, say), so the first has to be as well
                    keepOld = hadFirst;
                    if (hadFirst)
                        File.Move(firstOld, first, true);
                    else
                        File.Delete(first);
                    keepOld = false;
                    throw;
                }
            }
            finally
            {
                TryDelete(firstTemp);
                TryDelete(secondTemp);
                // If putting it back failed, this is the only copy of the old file
                if (!keepOld)
                    TryDelete(firstOld);
            }

            OnFileWritten(firstPath);
            OnFileWritten(secondPath);
        }

        private static void TryDelete(string path)
        {
            // A leftover temporary file does no harm, and mustn't hide why the write failed
            try { File.Delete(path); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        // Callers make sure the folder exists under the root, which says nothing about the redirected one
        private void CreateRedirectedFolder(string path)
        {
            if (redirect != null && Path.GetDirectoryName(WritePath(path)) is { Length: > 0 } folder)
                Directory.CreateDirectory(folder);
        }

        public class RealVirtualDirectory(string path, bool isReadOnly) : VirtualDirectory
        {
            public string path = path;
            public bool isReadOnly = isReadOnly;

            public override bool IsReadOnly => isReadOnly;

            public override bool FileExists(string fileName)
            {
                var file = Path.Combine(path, fileName.TrimStart('/').TrimStart('\\'));
                PendingWrite.WaitFor(file);
                return File.Exists(file);
            }

            public override bool TryGetFile(string fileName, [MaybeNullWhen(false)] out VirtualFile file)
            {
                if (!FileExists(fileName))
                {
                    file = null;
                    return false;
                }

                file = new RealVirtualFile(Path.Combine(path, fileName.TrimStart('/').TrimStart('\\')), isReadOnly);
                return true;
            }

            public override bool DirectoryExists(string directoryName)
            {
                return Directory.Exists(Path.Combine(path, directoryName.TrimStart('/').TrimStart('\\')));
            }

            public override bool TryGetDirectory(string directoryName, [MaybeNullWhen(false)] out VirtualDirectory directory)
            {
                if (!DirectoryExists(directoryName))
                {
                    directory = null;
                    return false;
                }

                directory = new RealVirtualDirectory(Path.Combine(path, directoryName.TrimStart('/').TrimStart('\\')), isReadOnly);
                return true;
            }

            public override VirtualDirectory GetOrCreateDirectory(string directoryName)
            {
                directoryName = directoryName.TrimStart('/').TrimStart('\\');
                string newPath = Path.Combine(path, directoryName);
                if (!Directory.Exists(newPath))
                {
                    Directory.CreateDirectory(newPath);
                }

                return new RealVirtualDirectory(newPath, isReadOnly);
            }

            public override VirtualFile GetOrCreateFile(string fileName)
            {
                fileName = fileName.TrimStart('/').TrimStart('\\');
                string filePath = Path.Combine(path, fileName);
                if (TryGetFile(fileName, out var file))
                {
                    return file;
                }

                if (isReadOnly) 
                    throw ThrowWriteNotSupported();

                // Not created here: WriteData makes the file when it is complete. An empty file made first stayed
                // behind when the write failed (disk full, a kill), and overrode the game's copy.
                return new RealVirtualFile(filePath, isReadOnly);
            }

            public override IEnumerable<(string, VirtualDirectory)> EnumerateDirectories()
            {
                return EnumerateDirectoryNames().Select(s =>
                    (s, new RealVirtualDirectory(Path.Combine(path, s), isReadOnly) as VirtualDirectory));
            }

            public override IEnumerable<string> EnumerateDirectoryNames()
            {
                return Directory.EnumerateDirectories(path).Select(d => Path.GetFileNameWithoutExtension(d + ".dummy"));
            }

            public override IEnumerable<string> EnumerateFileNames()
            {
                return Directory.EnumerateFiles(path).Select(f => Path.GetFileName(f));
            }

            public override IEnumerable<(string, VirtualFile)> EnumerateFiles()
            {
                return EnumerateFileNames().Select(s => (s, new RealVirtualFile(Path.Combine(path, s), isReadOnly) as VirtualFile));
            }
        }

        public class RealVirtualFile(string path, bool isReadOnly) : VirtualFile
        {
            public string path = path;
            public bool isReadOnly = isReadOnly;
            public override bool IsReadOnly => isReadOnly;

            public FileStream GetFileStream()
            {
                PendingWrite.WaitFor(path);
                return File.OpenRead(path);
            }

            public override Memory<byte> GetData()
            {
                /*using var file = MemoryMappedFile.CreateFromFile(path, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
                using var accessor = file.CreateMemoryAccessor(0, 0, MemoryMappedFileAccess.Read);
                return accessor.Memory;*/
                PendingWrite.WaitFor(path);
                var data = File.ReadAllBytes(path);
                return new Memory<byte>(data);
            }

            public override IMemoryOwner<byte> MemoryMapData()
            {
                PendingWrite.WaitFor(path);

                // Mapped read-only: the default asked for write access, which fails on a read-only install and
                // stops anything else from writing the file while it is mapped
                var mmf = MemoryMappedFile.CreateFromFile(path, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
                try
                {
                    return new MappedFileMemory(mmf, mmf.CreateMemoryAccessor(access: MemoryMappedFileAccess.Read));
                }
                catch
                {
                    mmf.Dispose();
                    throw;
                }
            }

            /// <summary>The mapped memory, closing the mapping (and so the file) with it</summary>
            private sealed class MappedFileMemory(MemoryMappedFile file, IMemoryOwner<byte> accessor) : IMemoryOwner<byte>
            {
                public Memory<byte> Memory => accessor.Memory;

                public void Dispose()
                {
                    accessor.Dispose();
                    file.Dispose();
                }
            }

            public override void WriteData(byte[] data)
            {
                if (isReadOnly) throw ThrowWriteNotSupported();
                PendingWrite.WaitFor(path);

                // Written to a temporary file and then moved over the target, so a crash, a kill or a full disk
                // during the write can't leave the user's file truncated: either the old or the new file is there
                var temp = path + ".tmp";
                try
                {
                    File.WriteAllBytes(temp, data);
                    File.Move(temp, path, true);
                }
                catch
                {
                    try { File.Delete(temp); } catch { }
                    throw;
                }
            }

            public override void Delete()
            {
                if (isReadOnly) throw ThrowWriteNotSupported();
                PendingWrite.WaitFor(path);
                File.Delete(path);
            }
        }
    }
}