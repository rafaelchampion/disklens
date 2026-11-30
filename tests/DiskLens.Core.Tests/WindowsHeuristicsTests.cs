using DiskLens.Core.Classify;
using DiskLens.Core.Insights;
using DiskLens.Core.Removal;
using DiskLens.Core.Tree;

namespace DiskLens.Core.Tests;

[TestClass]
public class WindowsHeuristicsTests
{
    [TestMethod]
    public void Classifier_IdentifiesGamingBrowserAndSystemCategories()
    {
        var root = Node.CreateDirectory("C");

        var steam = Node.CreateDirectory("Steam");
        steam.Children.Add(Node.CreateEntry("game.pak", NodeKind.File, 10_000));

        var chrome = Node.CreateDirectory("Chrome");
        chrome.Children.Add(Node.CreateEntry("History", NodeKind.File, 5_000));

        var winDir = Node.CreateDirectory("Windows");
        var winsxs = Node.CreateDirectory("WinSxS");
        winsxs.Children.Add(Node.CreateEntry("core.sys", NodeKind.File, 20_000));
        winDir.Children.Add(winsxs);

        root.Children.Add(steam);
        root.Children.Add(chrome);
        root.Children.Add(winDir);

        TreeAggregation.Aggregate(root, Metric.Bytes);
        Classifier.Classify(root, @"C:\");

        Assert.AreEqual(Category.Gaming, steam.Category);
        Assert.AreEqual(Category.Browser, chrome.Category);
        Assert.AreEqual(Category.System, winDir.Category);
        Assert.AreEqual(Category.System, winsxs.Category);
    }

    [TestMethod]
    [DataRow(@"C:\Users\Dev\AppData\Local\Google\Chrome\User Data\Default\Cache", "Cache", Category.Browser, true, Reclaim.BrowserCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Microsoft\Edge\User Data\Default\Code Cache", "Code Cache", Category.Browser, true, Reclaim.BrowserCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Mozilla\Firefox\Profiles\abc\cache2", "cache2", Category.Browser, true, Reclaim.BrowserCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\NVIDIA\GLCache", "GLCache", Category.Cache, true, Reclaim.ShaderCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\AMD\DxCache", "DxCache", Category.Cache, true, Reclaim.ShaderCache, SafetyTier.Safe)]
    [DataRow(@"C:\Program Files (x86)\Steam\steamapps\shadercache", "shadercache", Category.Gaming, true, Reclaim.ShaderCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Temp", "Temp", Category.Cache, true, Reclaim.Temporary, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Microsoft\Windows\Explorer\thumbcache_256.db", "thumbcache_256.db", Category.System, false, Reclaim.ThumbnailCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Microsoft\FontCache", "FontCache", Category.Cache, true, Reclaim.FontCache, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\CrashDumps", "CrashDumps", Category.Cache, true, Reclaim.CrashDump, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\CrashDumps\app.dmp", "app.dmp", Category.Cache, false, Reclaim.CrashDump, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\MyApp\Logs", "Logs", Category.Other, true, Reclaim.ApplicationLog, SafetyTier.Safe)]
    [DataRow(@"C:\ProgramData\Microsoft\Search\Data", "Data", Category.System, true, Reclaim.SearchIndex, SafetyTier.Safe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Microsoft\VisualStudio\17.0\ComponentModelCache", "ComponentModelCache", Category.Cache, true, Reclaim.IdeCache, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\JetBrains\Rider2025.1\caches", "caches", Category.Other, true, Reclaim.IdeCache, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\.nuget\packages", "packages", Category.Toolchain, true, Reclaim.PackageStore, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\pip\cache", "cache", Category.Toolchain, true, Reclaim.PackageStore, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\.cargo\registry", "registry", Category.Toolchain, true, Reclaim.PackageStore, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Docker\wsl\data\ext4.vhdx", "ext4.vhdx", Category.Toolchain, false, Reclaim.WslDistribution, SafetyTier.NeedsJudgment)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Docker\DockerDesktopWSL", "DockerDesktopWSL", Category.Toolchain, true, Reclaim.ContainerData, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Windows\SoftwareDistribution\Download", "Download", Category.System, true, Reclaim.WindowsUpdate, SafetyTier.NeedsJudgment)]
    [DataRow(@"C:\Windows\DeliveryOptimization", "DeliveryOptimization", Category.System, true, Reclaim.WindowsUpdate, SafetyTier.NeedsJudgment)]
    [DataRow(@"C:\Windows.old", "Windows.old", Category.System, true, Reclaim.PreviousWindows, SafetyTier.NeedsJudgment)]
    [DataRow(@"C:\Users\Dev\AppData\Local\GitHub\Copilot\cache", "cache", Category.AgentScratch, true, Reclaim.IdeCache, SafetyTier.ProbablySafe)]
    [DataRow(@"C:\Users\Dev\AppData\Local\Adobe\Common\Media Cache", "Media Cache", Category.Other, true, Reclaim.Regenerable, SafetyTier.Safe)]
    public void ReclaimOf_RecognizesWindowsPatternsAndSafetyTiers(
        string fullPath,
        string name,
        Category parent,
        bool isDirectory,
        Reclaim expectedReclaim,
        SafetyTier expectedTier)
    {
        var reclaim = Classifier.ReclaimOf(name, fullPath, parent, _ => false, isDirectory);

        Assert.IsNotNull(reclaim, $"Expected reclaim classification for {fullPath}");
        Assert.AreEqual(expectedReclaim, reclaim.Value);
        Assert.AreEqual(expectedTier, reclaim.Value.SafetyTier());
    }

    [TestMethod]
    public void RemovalEngine_RefusesCriticalWindowsComponentDirectories()
    {
        const string root = @"D:\Backup\WindowsClone";

        Assert.IsNotNull(RemovalEngine.Refuse(@"D:\Backup\WindowsClone\Windows\WinSxS", root));
        Assert.IsNotNull(RemovalEngine.Refuse(@"D:\Backup\WindowsClone\Windows\System32", root));
        Assert.IsNotNull(RemovalEngine.Refuse(@"D:\Backup\WindowsClone\Windows\SysWOW64", root));
        Assert.AreEqual(
            SafetyTier.Protected,
            RemovalEngine.GetSafetyTier(Node.CreateDirectory("WinSxS"), @"D:\Backup\WindowsClone\Windows\WinSxS", root));
    }

    [TestMethod]
    public void InsightFinder_IncludesSafetyTierInDescription()
    {
        var root = Node.CreateDirectory("User");
        var temp = Node.CreateDirectory("Temp");
        temp.Children.Add(Node.CreateEntry("dump.tmp", NodeKind.File, 128UL * 1024 * 1024));
        root.Children.Add(temp);

        TreeAggregation.Aggregate(root, Metric.Bytes);
        Classifier.Classify(root);

        var insights = InsightFinder.WorthALook(root, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        Assert.AreEqual(1, insights.Count);
        StringAssert.Contains(insights[0].Finding.Description, "Safe");
    }
}
