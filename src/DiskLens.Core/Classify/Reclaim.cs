namespace DiskLens.Core.Classify;

/// <summary>
/// Safety classification guiding cleanup decisions for reclaimable items.
/// </summary>
public enum SafetyTier : byte
{
    /// <summary>
    /// Green: safe to delete; automatically regenerated on demand.
    /// </summary>
    Safe,

    /// <summary>
    /// Yellow: probably safe; may require rebuilding or re-downloading packages.
    /// </summary>
    ProbablySafe,

    /// <summary>
    /// Red: needs judgment; contains user data, system backups, or OS installers.
    /// </summary>
    NeedsJudgment,

    /// <summary>
    /// Guarded: critical OS or root path; blocked from removal.
    /// </summary>
    Protected
}

/// <summary>
/// Why a directory or file's space can be had back (drawn with diagonal hatching).
/// </summary>
public enum Reclaim : byte
{
    /// <summary>
    /// A cache: whatever wrote it will regenerate it on demand.
    /// </summary>
    Regenerable,

    /// <summary>
    /// A sync client's old versions of files.
    /// </summary>
    SyncHistory,

    /// <summary>
    /// A package manager's content store (e.g. NuGet, npm, pip, cargo).
    /// </summary>
    PackageStore,

    /// <summary>
    /// Compiler, bundler or IDE output beside its sources (bin, obj, target, dist, build, .vs).
    /// </summary>
    BuildOutput,

    /// <summary>
    /// Installed dependencies beside their manifest (node_modules, packages).
    /// </summary>
    Reinstallable,

    /// <summary>
    /// Container or sandbox image layers.
    /// </summary>
    SandboxLayers,

    /// <summary>
    /// Sandbox or VM snapshots.
    /// </summary>
    Snapshots,

    /// <summary>
    /// Already deleted, still on disk (Recycle Bin / trash).
    /// </summary>
    Trash,

    /// <summary>
    /// Scratch space meant to be thrown away (temp / tmp).
    /// </summary>
    Temporary,

    /// <summary>
    /// Web browser HTTP, code, or GPU caches (Chrome, Edge, Firefox, Brave).
    /// </summary>
    BrowserCache,

    /// <summary>
    /// GPU and game shader caches (NVIDIA GLCache, AMD DxCache, DirectX, Steam/Epic).
    /// </summary>
    ShaderCache,

    /// <summary>
    /// Windows Explorer thumbnail cache databases (thumbcache_*.db).
    /// </summary>
    ThumbnailCache,

    /// <summary>
    /// Windows font cache files.
    /// </summary>
    FontCache,

    /// <summary>
    /// Application or system crash dumps (.dmp, CrashDumps, WER).
    /// </summary>
    CrashDump,

    /// <summary>
    /// Application diagnostic logs.
    /// </summary>
    ApplicationLog,

    /// <summary>
    /// IDE internal caches (JetBrains caches, Visual Studio ComponentModelCache).
    /// </summary>
    IdeCache,

    /// <summary>
    /// Docker virtual disks, unused images, or container volumes.
    /// </summary>
    ContainerData,

    /// <summary>
    /// Downloaded Windows Update and Delivery Optimization caches.
    /// </summary>
    WindowsUpdate,

    /// <summary>
    /// Previous Windows installation backup (Windows.old).
    /// </summary>
    PreviousWindows,

    /// <summary>
    /// Windows Subsystem for Linux virtual disks/distributions.
    /// </summary>
    WslDistribution,

    /// <summary>
    /// Windows Search index database (rebuilds automatically).
    /// </summary>
    SearchIndex
}

public static class SafetyTierExtensions
{
    public static string Label(this SafetyTier tier) => tier switch
    {
        SafetyTier.Safe => "Safe (Green)",
        SafetyTier.ProbablySafe => "Review (Yellow)",
        SafetyTier.NeedsJudgment => "Caution (Red)",
        SafetyTier.Protected => "Protected",
        _ => "Review"
    };

    public static string ShortLabel(this SafetyTier tier) => tier switch
    {
        SafetyTier.Safe => "Safe",
        SafetyTier.ProbablySafe => "Probably safe",
        SafetyTier.NeedsJudgment => "Needs judgment",
        SafetyTier.Protected => "Protected",
        _ => "Review"
    };
}

public static class ReclaimExtensions
{
    public static string Label(this Reclaim reclaim) => reclaim switch
    {
        Reclaim.Regenerable => "regenerable cache",
        Reclaim.SyncHistory => "sync history",
        Reclaim.PackageStore => "package store",
        Reclaim.BuildOutput => "build output",
        Reclaim.Reinstallable => "reinstallable deps",
        Reclaim.SandboxLayers => "sandbox layers",
        Reclaim.Snapshots => "snapshots",
        Reclaim.Trash => "recycle bin / trash",
        Reclaim.Temporary => "temporary files",
        Reclaim.BrowserCache => "browser cache",
        Reclaim.ShaderCache => "shader cache",
        Reclaim.ThumbnailCache => "thumbnail cache",
        Reclaim.FontCache => "font cache",
        Reclaim.CrashDump => "crash dump",
        Reclaim.ApplicationLog => "application logs",
        Reclaim.IdeCache => "IDE cache",
        Reclaim.ContainerData => "container data",
        Reclaim.WindowsUpdate => "Windows Update cache",
        Reclaim.PreviousWindows => "previous Windows install",
        Reclaim.WslDistribution => "WSL distribution",
        Reclaim.SearchIndex => "Windows Search index",
        _ => "reclaimable"
    };

    public static SafetyTier SafetyTier(this Reclaim reclaim) => reclaim switch
    {
        Reclaim.Regenerable
        or Reclaim.Temporary
        or Reclaim.BrowserCache
        or Reclaim.ThumbnailCache
        or Reclaim.FontCache
        or Reclaim.ShaderCache
        or Reclaim.CrashDump
        or Reclaim.ApplicationLog
        or Reclaim.SearchIndex => Classify.SafetyTier.Safe,

        Reclaim.BuildOutput
        or Reclaim.Reinstallable
        or Reclaim.PackageStore
        or Reclaim.IdeCache
        or Reclaim.SandboxLayers
        or Reclaim.ContainerData
        or Reclaim.SyncHistory => Classify.SafetyTier.ProbablySafe,

        Reclaim.WindowsUpdate
        or Reclaim.PreviousWindows
        or Reclaim.WslDistribution
        or Reclaim.Snapshots
        or Reclaim.Trash => Classify.SafetyTier.NeedsJudgment,

        _ => Classify.SafetyTier.ProbablySafe
    };
}
