using Andre.Core;
using Andre.Core.Util;
using Andre.Formats;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO.MemoryMappedFiles;

// Credit to GoogleBen (https://github.com/googleben/Smithbox/tree/VFS)
namespace Andre.IO.VFS
{
    /// <summary>
    /// A VirtualFileSystem that uses one or more BinderArchives (DVDBNDs) as its backing.
    /// </summary>
    public class ArchiveBinderVirtualFileSystem : VirtualFileSystem
    {
        private BinderArchive[] binders;
        private BhdDictionary dictionary;
        private List<BinderVirtualFile> fileList;
        private Dictionary<string, BinderVirtualFile> files;
        private BinderVirtualDirectory root;
        private List<(string, BHD5.FileHeader)> fileHeaders;

        public override bool IsReadOnly => true;
        public override VirtualDirectory FsRoot => root;

        public ArchiveBinderVirtualFileSystem(BinderArchive[] binders, BhdDictionary dictionary)
        {
            this.binders = binders;
            this.dictionary = dictionary;
            files = new();
            int numFiles = binders.Sum(b => b.Buckets.Sum(bucket => bucket.Count));
            fileHeaders = new();

            fileList = new(numFiles);
            root = new BinderVirtualDirectory("");

            //build file caches
            foreach (var b in binders)
            {
                foreach (var h in b.EnumerateFiles())
                {
                    BinderVirtualFile f;
                    if (this.dictionary.GetPath(h.FileNameHash, out string? p))
                    {
                        p = p.ToLower();
                        fileHeaders.Add((p, h));
                        if (this.files.ContainsKey(p))
                        {
#if DEBUG
                            AndreLogging.For(this).LogWarning("Duplicate file for name \"{}\"!", p);
#endif
                            continue;
                        }
                        string[] sp = p.Trim('/').Split('/');
                        string fileName = sp[^1];
                        f = new(fileName, h, b.BdtStream, b.BdtMmf);
                        files.Add(p!, f);
                        var currDir = root;
                        foreach (string dirName in sp[..^1])
                        {
                            if (currDir.directories.TryGetValue(dirName, out var d))
                            {
                                currDir = d;
                            }
                            else
                            {
                                var tmp = new BinderVirtualDirectory(dirName);
                                currDir.directories.Add(dirName, tmp);
                                currDir = tmp;
                            }
                        }
                        currDir.files.Add(fileName, f);
                    }
                    else
                    {
                        f = new(null, h, b.BdtStream, b.BdtMmf);
#if DEBUG
                        AndreLogging.For(this).LogWarning("Couldn't find name for file hash: {}", h.FileNameHash);
#endif
                    }
                    fileList.Add(f);
                }
            }
        }

        /// <param name="dictionaryFolder">
        /// The folder holding the UXM dictionaries. Default: "Assets/UXM Dictionaries" relative to the working directory,
        /// which the app sets to its program folder; tests and tools pass Smithbox.Data's folder.
        /// </param>
        public static BhdDictionary GetDictionaryForGame(Game game, string? dictionaryFolder = null)
        {
            dictionaryFolder ??= Path.Join("Assets", "UXM Dictionaries");
            string Read(string fileName) => File.ReadAllText(Path.Join(dictionaryFolder, fileName));

            return game switch
            {
                Game.DES => throw new NotImplementedException(),
                Game.DS1 => new(Read("DarkSoulsDictionary.txt"), BHD5.Game.DarkSouls1),
                Game.DS1R => new(Read("DarkSoulsDictionary.txt"), BHD5.Game.DarkSouls1),
                Game.DS2S => new(Read("DarkSouls2Dictionary.txt"), BHD5.Game.DarkSouls2),
                Game.DS3 => new(Read("DarkSouls3Dictionary.txt"), BHD5.Game.DarkSouls3),
                Game.BB => throw new NotImplementedException(),
                Game.SDT => new(Read("SekiroDictionary.txt"), BHD5.Game.DarkSouls3),
                Game.ER => new(Read("EldenRingDictionary.txt"), BHD5.Game.EldenRing),
                Game.NR => new(Read("EldenRingNightreignDictionary.txt"), BHD5.Game.EldenRing),
                Game.AC6 => new(Read("ArmoredCore6Dictionary.txt"), BHD5.Game.EldenRing),
                Game.DS2 => new(Read("ScholarDictionary.txt"), BHD5.Game.DarkSouls2),
                _ => throw new ArgumentOutOfRangeException(nameof(game), game, null)
            };
        }

        /// <summary>
        /// Constructs an ArchiveBinderVirtualFileSystem from a game folder and the type of game.
        /// Handles decryption of the bhds, if necessary.
        /// </summary>
        /// <param name="folder"></param>
        /// <param name="game"></param>
        /// <param name="dictionaryFolder">See <see cref="GetDictionaryForGame"/>; null for the default</param>
        /// <returns></returns>
        public static ArchiveBinderVirtualFileSystem FromGameFolder(string folder, Game game, string? dictionaryFolder = null)
            => FromGameFolder(folder, game, null, dictionaryFolder);

        /// <summary>
        /// As <see cref="FromGameFolder(string, Game, string?)"/>. With <paramref name="failures"/> given, an archive
        /// that can't be opened (a damaged or modded .bhd, a missing .bdt, a failed decrypt) is skipped and added to
        /// it, so the other archives are still mounted. Without it, the first failure throws.
        /// </summary>
        public static ArchiveBinderVirtualFileSystem FromGameFolder(string folder, Game game,
            List<(string Path, Exception Error)>? failures, string? dictionaryFolder = null)
        {
            BhdDictionary dictionary = GetDictionaryForGame(game, dictionaryFolder);
            var binders = new List<BinderArchive>();

            foreach (var bhdPath in BinderArchive.FindBHDs(folder, game))
            {
                try
                {
                    binders.Add(new BinderArchive(bhdPath, bhdPath.Replace(".bhd5", ".bdt").Replace(".bhd", ".bdt"), game));
                }
                catch (Exception e) when (failures != null)
                {
                    failures.Add((bhdPath, e));
                }
                catch
                {
                    // Release the archives already opened, so their files aren't left locked
                    foreach (var opened in binders)
                        opened.Dispose();
                    throw;
                }
            }

            return new(binders.ToArray(), dictionary);
        }

        public override bool TryGetFile(VirtualFileSystem.VFSPath path, [MaybeNullWhen(false)] out VirtualFile file)
        {
            if (TryGetFileInner(path.ToString().ToLower(), out var f))
            {
                file = f;
                return true;
            }
            file = null;
            return false;
        }

        /// <summary>
        /// The same as TryGetFile, but may only be used with a canonicalized path.
        /// No guarantees are made for behavior when using a non-canonical path, or in the case of hash collisions.
        /// </summary>
        /// <param name="canonicalPath">The canonical path of the file to find</param>
        /// <param name="file">The requested file, if it can be found. Null otherwise</param>
        /// <returns>true if the file was found, false otherwise</returns>
        private bool TryGetFileInner(string canonicalPath, [MaybeNullWhen(false)] out BinderVirtualFile file)
        {
            if (files.TryGetValue(canonicalPath, out file))
            {
                return true;
            }
            //The file wasn't found in our cache, so maybe something is wrong with our dictionary.
            //As a fallback, we'll do the hash lookup manually.
            ulong hash = dictionary.ComputeHash(canonicalPath);
            var tmp = fileList.Where(f => f.FileHeader.FileNameHash == hash).ToArray();
            switch (tmp.Length)
            {
                case 0:
                    file = null;
                    return false;
                case > 1:
                    //AndreLogging.For(this).LogWarning($"Warning: Found more than one file for path: \"{canonicalPath}\", hash: {hash}");
                    break;
            }
#if DEBUG
            AndreLogging.For(this).LogWarning("File for path \"{p}\" wasn't cached in the file lookup table correctly. Hash: {h}", canonicalPath, hash);
#endif
            file = tmp[0];
            return true;

        }

        public override bool FileExists(VirtualFileSystem.VFSPath path) => TryGetFile(path, out var _);

        public override bool DirectoryExists(VirtualFileSystem.VFSPath path)
        {
            return ((VirtualFileSystem)this).GetDirectory(path) != null;
        }

        public override IEnumerable<VirtualFile> EnumerateFiles()
        {
            return fileList;
        }

        public IEnumerable<(string, BHD5.FileHeader)> FileHeaders => fileHeaders;

        public override void Dispose()
        {
            base.Dispose();
            foreach (var a in binders)
            {
                a.Dispose();
            }
        }

        public class BinderVirtualFile(string? name, BHD5.FileHeader fileHeader, FileStream? bdt, MemoryMappedFile btfMmf) : VirtualFile
        {
            public string? Name { get; } = name;
            public override bool IsReadOnly => true;
            public BHD5.FileHeader FileHeader { get; } = fileHeader;
            public FileStream? Bdt { get; } = bdt;
            private MemoryMappedFile btfMmf = btfMmf;

            public override Memory<byte> GetData() => FileHeader.ReadFileThreaded(Bdt);
            public override IMemoryOwner<byte> MemoryMapData()
                => FileHeader.GetFile(btfMmf);
        }

        public class BinderVirtualDirectory(string name) : VirtualDirectory
        {
            /// <summary>
            /// The name of this directory
            /// </summary>
            public string Name { get; } = name;
            public override bool IsReadOnly => true;
            /// <summary>
            /// All directories contained by this directory
            /// </summary>
            internal readonly Dictionary<string, BinderVirtualDirectory> directories = new();
            /// <summary>
            /// All files contained by this directory
            /// </summary>
            internal readonly Dictionary<string, BinderVirtualFile> files = new();

            public override bool FileExists(string fileName)
            {
                return files.ContainsKey(fileName.ToLower());
            }

            public override bool TryGetFile(string fileName, [MaybeNullWhen(false)] out VirtualFile file)
            {
                if (files.TryGetValue(fileName.ToLower(), out var f))
                {
                    file = f;
                    return true;
                }
                file = null;
                return false;
            }

            public override bool DirectoryExists(string directoryName)
            {
                return directories.ContainsKey(directoryName.ToLower());
            }

            public override bool TryGetDirectory(string directoryName, [MaybeNullWhen(false)] out VirtualDirectory directory)
            {
                if (directories.TryGetValue(directoryName.ToLower(), out var d))
                {
                    directory = d;
                    return true;
                }
                directory = null;
                return false;
            }

            public override IEnumerable<(string, VirtualDirectory)> EnumerateDirectories()
                => directories.AsEnumerable().Select(p => (p.Key, p.Value as VirtualDirectory));

            public override IEnumerable<string> EnumerateDirectoryNames() => directories.Keys;

            public override IEnumerable<string> EnumerateFileNames() => files.Keys;

            public override IEnumerable<(string, VirtualFile)> EnumerateFiles()
                => files.AsEnumerable().Select(p => (p.Key, p.Value as VirtualFile));

            public override VirtualDirectory GetOrCreateDirectory(string directoryName)
            {
                if (TryGetDirectory(directoryName, out var dir))
                {
                    return dir;
                }
                throw ThrowWriteNotSupported();
            }

            public override VirtualFile GetOrCreateFile(string fileName)
            {
                if (TryGetFile(fileName, out var file))
                {
                    return file;
                }

                throw ThrowWriteNotSupported();
            }
        }
    }
}