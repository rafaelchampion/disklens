using DiskLens.Core.Tree;

namespace DiskLens.Core.Classify;

public static class Classifier
{
    public static Category? CategoryOfName(string name)
    {
        string lower = name.ToLowerInvariant();
        return lower switch
        {
            "src" or "code" or "projects" or "repos" or "dev" or "work"
            or "workspace" or "workspaces" or "github.com" or "gitlab.com"
            or "sites" or "development" or "solutions" => Category.Code,

            ".codex" or ".claude" or ".herdr" or ".pi" or ".cursor" or ".aider"
            or ".gemini" or ".continue" or ".windsurf" or ".microsandbox" or ".omp"
            or ".agents" or ".openai" or "tries" or "worktrees" or "experiments"
            or "scratch" or "playground" or "copilot" => Category.AgentScratch,

            ".cargo" or ".rustup" or ".local" or ".npm" or ".pnpm-store" or "pnpm"
            or ".bun" or ".deno" or "go" or ".gradle" or ".m2" or ".platformio"
            or "mise" or ".mise" or ".pyenv" or ".nvm" or ".gem" or "gem" or ".rbenv"
            or ".espressif" or ".arduino15" or ".config" or ".vscode" or ".zig"
            or ".rye" or ".conda" or "anaconda3" or "miniconda3" or ".opam"
            or ".ghcup" or ".stack" or ".julia" or ".dotnet" or ".android"
            or ".sdkman" or ".volta" or ".yarn" or ".java" or "nuget"
            or ".nuget" or "pip" or "docker" => Category.Toolchain,

            "sync" or "dropbox" or "nextcloud" or "google drive" or "onedrive"
            or "pclouddrive" or "mega" or ".stversions" or "icloud" => Category.Synced,

            ".git" => Category.Git,

            "pictures" or "photos" or "music" or "videos" or "movies"
            or "models" or ".ollama" or ".lmstudio" or "huggingface" => Category.Media,

            "steam" or "steamapps" or "epic games" or "gog galaxy" or "xboxgames"
            or "riot games" or "ubisoft game launcher" or "ea games" or "battle.net"
            or "games" or "shadercache" => Category.Gaming,

            "chrome" or "edge" or "firefox" or "brave-browser" or "brave"
            or "opera software" or "vivaldi" or "mozilla" or "chromium" => Category.Browser,

            "windows" or "winsxs" or "system32" or "syswow64" or "windows.old"
            or "softwaredistribution" or "deliveryoptimization" or "program files"
            or "program files (x86)" or "programdata" or "prefetch" => Category.System,

            "documents" or "desktop" or "downloads" or "books" or "notes"
            or "obsidian" or "public" or "templates" or "saved games" => Category.Documents,

            ".cache" or "cache" or "caches" or ".ccache" or ".sccache" or "_cacache"
            or "__pycache__" or "node_modules" or "trash" or ".trash" or "$recycle.bin"
            or "tmp" or ".tmp" or "temp" or "crashdumps" or ".vs"
            or "glcache" or "dxcache" or "d3dscache" or "nv_cache" or "fontcache"
            or "inetcache" or "webcache" or "componentmodelcache" => Category.Cache,

            _ => null
        };
    }

    public static Reclaim? ReclaimOf(string name, Category parent, Func<string, bool> hasSibling)
        => ReclaimOf(name, name, parent, hasSibling, isDirectory: true);

    public static Reclaim? ReclaimOf(
        string name,
        string fullPath,
        Category parent,
        Func<string, bool> hasSibling,
        bool isDirectory = true)
    {
        string lower = name.ToLowerInvariant();
        string normPath = fullPath.Replace('/', '\\').ToLowerInvariant();

        if (!isDirectory)
        {
            if (lower.StartsWith("thumbcache_", StringComparison.Ordinal) && lower.EndsWith(".db", StringComparison.Ordinal))
                return Reclaim.ThumbnailCache;

            if (lower.EndsWith(".dmp", StringComparison.Ordinal) || lower.EndsWith(".mdmp", StringComparison.Ordinal))
                return Reclaim.CrashDump;

            if (normPath.Contains(@"\wsl") && lower.EndsWith(".vhdx", StringComparison.Ordinal))
                return Reclaim.WslDistribution;

            if (normPath.Contains(@"\docker\") && lower.EndsWith(".vhdx", StringComparison.Ordinal))
                return Reclaim.ContainerData;

            return null;
        }

        // Windows-specific multi-segment path patterns
        if (normPath.EndsWith(@"\softwaredistribution\download", StringComparison.Ordinal) ||
            lower == "deliveryoptimization")
        {
            return Reclaim.WindowsUpdate;
        }

        if (lower == "windows.old")
            return Reclaim.PreviousWindows;

        if (normPath.EndsWith(@"\microsoft\search\data", StringComparison.Ordinal))
            return Reclaim.SearchIndex;

        if (normPath.EndsWith(@"\microsoft\windows\explorer", StringComparison.Ordinal))
            return Reclaim.ThumbnailCache;

        if (normPath.EndsWith(@"\microsoft\fontcache", StringComparison.Ordinal) || lower == "fontcache")
            return Reclaim.FontCache;

        if (lower is "crashdumps" or "wer" && (normPath.Contains(@"\appdata\") || normPath.Contains(@"\programdata\")))
            return Reclaim.CrashDump;

        // Browser caches (Chrome / Edge / Brave / Opera / Firefox)
        if (lower is "cache2" or "code cache" or "gpucache" or "dawncache" or "dawngraphitecache" or "cachestorage"
            || (lower is "cache" or "shadercache" && (parent == Category.Browser || IsBrowserPath(normPath))))
        {
            return Reclaim.BrowserCache;
        }

        // GPU / Game shader caches
        if (lower is "glcache" or "dxcache" or "d3dscache" or "nv_cache" or "computeCache" or "computecache" or "shadercache")
            return Reclaim.ShaderCache;

        // IDE & AI tooling caches
        if (lower == "componentmodelcache"
            || (lower is "caches" or "cache" && normPath.Contains("jetbrains"))
            || (lower is "cache" or "cacheddata" or "logs" && normPath.Contains("copilot")))
        {
            return Reclaim.IdeCache;
        }

        // Package caches (NuGet, pip, npm, pnpm, cargo registry)
        if (lower is ".pnpm-store" or "pnpm" or "http-cache" or "v3-cache"
            || (lower is "cache" or "caches" && (normPath.Contains(@"\pip\") || normPath.Contains(@"\npm\") || normPath.Contains(@"\yarn\")))
            || (lower == "registry" && normPath.Contains(@"\.cargo\"))
            || (lower == "packages" && normPath.Contains(@"\.nuget\")))
        {
            return Reclaim.PackageStore;
        }

        // Docker / WSL
        if (lower is "dockerdesktopwsl" || (lower == "vms" && normPath.Contains("docker")))
            return Reclaim.ContainerData;

        // Application logs under AppData or Common AppData
        if (lower == "logs" && (normPath.Contains(@"\appdata\") || normPath.Contains(@"\programdata\")))
            return Reclaim.ApplicationLog;

        // Office / Adobe / general app temporary caches
        if ((lower is "temp" or "tmp" or ".tmp" or "inetcache" or "webcache")
            || (lower == "officefilecache" || (lower.Contains("cache") && normPath.Contains(@"\adobe\"))))
        {
            return lower.Contains("cache") ? Reclaim.Regenerable : Reclaim.Temporary;
        }

        return lower switch
        {
            ".cache" or "cache" or "caches" or ".ccache" or ".sccache" or "_cacache" => Reclaim.Regenerable,
            ".stversions" => Reclaim.SyncHistory,
            "__pycache__" or ".pytest_cache" or ".mypy_cache" or ".ruff_cache"
            or ".next" or ".turbo" or ".parcel-cache" or ".vs" => Reclaim.BuildOutput,

            "target" when hasSibling("Cargo.toml") => Reclaim.BuildOutput,
            "bin" or "obj" when hasSibling(".sln") || hasSibling(".slnx") || hasSibling(".csproj") => Reclaim.BuildOutput,
            "node_modules" when hasSibling("package.json") => Reclaim.Reinstallable,
            "packages" when hasSibling(".sln") || hasSibling(".slnx") || hasSibling("packages.config") => Reclaim.Reinstallable,

            "layers" when parent == Category.AgentScratch => Reclaim.SandboxLayers,
            "snapshots" when parent == Category.AgentScratch => Reclaim.Snapshots,

            "trash" or ".trash" or "$recycle.bin" => Reclaim.Trash,

            _ => null
        };
    }

    private static bool IsBrowserPath(string normPath) =>
        normPath.Contains(@"\google\chrome")
        || normPath.Contains(@"\microsoft\edge")
        || normPath.Contains(@"\bravesoftware\")
        || normPath.Contains(@"\mozilla\firefox")
        || normPath.Contains(@"\opera software\")
        || normPath.Contains(@"\vivaldi\");

    public static void Classify(Node root, string? rootPath = null)
    {
        root.Category = CategoryOfName(root.Name) ?? Category.Other;
        root.Reclaim = null;

        string basePath = string.IsNullOrWhiteSpace(rootPath) ? root.Name : rootPath;
        var siblingNames = new HashSet<string>(root.Children.Select(c => c.Name), StringComparer.OrdinalIgnoreCase);

        foreach (var child in root.Children)
        {
            bool HasSibling(string wanted) => siblingNames.Contains(wanted) ||
                siblingNames.Any(s => s.EndsWith(wanted, StringComparison.OrdinalIgnoreCase));

            string childPath = Path.Combine(basePath, child.Name);

            var category = child.IsDirectory
                ? (CategoryOfName(child.Name)
                    ?? (IsGitStore(child) ? (Category?)Category.Git : null)
                    ?? DominantChildCategory(child)
                    ?? Category.Other)
                : CategoryOfExtension(Path.GetExtension(child.Name), Category.Other);

            var reclaim = ReclaimOf(child.Name, childPath, root.Category, HasSibling, child.IsDirectory);

            ClassifyBelow(child, childPath, category, reclaim);
        }
    }

    private static void ClassifyBelow(Node node, string currentPath, Category category, Reclaim? reclaim)
    {
        node.Category = category;
        node.Reclaim = reclaim;

        if (node.Children.Count == 0)
            return;

        var siblingNames = new HashSet<string>(node.Children.Select(c => c.Name), StringComparer.OrdinalIgnoreCase);

        foreach (var child in node.Children)
        {
            bool HasSibling(string wanted) => siblingNames.Contains(wanted) ||
                siblingNames.Any(s => s.EndsWith(wanted, StringComparison.OrdinalIgnoreCase));

            string childPath = Path.Combine(currentPath, child.Name);

            var childCategory = child.IsDirectory
                ? (CategoryOfName(child.Name)
                    ?? (IsGitStore(child) ? (Category?)Category.Git : null)
                    ?? category)
                : CategoryOfExtension(Path.GetExtension(child.Name), category);

            var childReclaim = reclaim ?? ReclaimOf(child.Name, childPath, childCategory, HasSibling, child.IsDirectory);

            ClassifyBelow(child, childPath, childCategory, childReclaim);
        }
    }

    public static Category CategoryOfExtension(string extension, Category fallback = Category.Other)
    {
        if (string.IsNullOrEmpty(extension)) return fallback;
        string ext = extension.TrimStart('.').ToLowerInvariant();
        return ext switch
        {
            // Media (Images, Video, Audio, 3D)
            "png" or "jpg" or "jpeg" or "gif" or "bmp" or "webp" or "svg"
            or "ico" or "tiff" or "tif" or "psd" or "ai" or "raw" or "xcf"
            or "mp4" or "mkv" or "avi" or "mov" or "wmv" or "flv" or "webm" or "m4v"
            or "mp3" or "wav" or "flac" or "aac" or "ogg" or "wma" or "m4a" or "mid"
            or "blend" or "fbx" or "obj" or "stl" or "3ds" => Category.Media,

            // Gaming assets & packages
            "pak" or "vpk" or "wad" or "bsp" or "sav" or "umap" or "uasset" => Category.Gaming,

            // Documents
            "pdf" or "doc" or "docx" or "xls" or "xlsx" or "ppt" or "pptx"
            or "txt" or "md" or "rtf" or "epub" or "csv" or "odt" or "ods" or "odp" => Category.Documents,

            // Code
            "cs" or "rs" or "py" or "js" or "ts" or "jsx" or "tsx" or "cpp" or "c"
            or "h" or "hpp" or "java" or "go" or "html" or "css" or "scss" or "sass"
            or "json" or "xml" or "yaml" or "yml" or "toml" or "sql" or "sh" or "bat"
            or "ps1" or "lua" or "rb" or "php" or "swift" or "kt" or "dart" or "zig" => Category.Code,

            // System binaries & Windows packages
            "sys" or "drv" or "cpl" or "msc" or "etl" or "evtx" or "mui" => Category.System,

            // Toolchain / Binaries / Archives
            "exe" or "dll" or "bin" or "msi" or "iso" or "img" or "vmdk" or "vhd" or "vhdx"
            or "zip" or "rar" or "7z" or "tar" or "gz" or "bz2" or "xz" or "cab"
            or "deb" or "rpm" or "apk" or "nupkg" or "whl" => Category.Toolchain,

            // Cache / Temp
            "cache" or "tmp" or "temp" or "log" or "bak" or "dmp" or "mdmp" or "old" or "crdownload" => Category.Cache,

            _ => fallback
        };
    }

    private static bool IsGitStore(Node node)
    {
        if (!node.IsDirectory) return false;
        return node.ChildNamed("HEAD") != null && node.ChildNamed("objects") != null;
    }

    private static Category? DominantChildCategory(Node node)
    {
        Node current = node;
        for (int depth = 0; depth < 3; depth++)
        {
            foreach (var child in current.Children)
            {
                if (!child.IsDirectory) continue;

                var cat = CategoryOfName(child.Name);
                if (cat.HasValue) return cat;

                if (IsGitStore(child)) return Category.Git;
            }

            if (current.Children.Count > 0 && current.Children[0].IsDirectory)
                current = current.Children[0];
            else
                break;
        }
        return null;
    }
}
