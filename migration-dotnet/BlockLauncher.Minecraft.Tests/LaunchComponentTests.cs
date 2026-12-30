using BlockLauncher.Minecraft.Launch;
using Xunit;

namespace BlockLauncher.Minecraft.Tests;

public sealed class LaunchComponentTests
{
    [Theory]
    [InlineData("${version}", "1.21.1")]
    [InlineData("{version}", "1.21.1")]
    public void TokenReplacer_ReplacesSupportedSyntax(string template, string expected)
    {
        var result = LaunchTokenReplacer.Replace(template,
            new Dictionary<string, string> { ["version"] = "1.21.1" });
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TokenReplacer_PreservesUnknownTokens()
    {
        Assert.Equal("${unknown} {missing}", LaunchTokenReplacer.Replace(
            "${unknown} {missing}", new Dictionary<string, string>()));
    }

    [Fact]
    public void TokenReplacer_AcceptsDelimitedDictionaryKeys()
    {
        Assert.Equal("java", LaunchTokenReplacer.Replace("{executable}",
            new Dictionary<string, string> { ["${executable}"] = "java" }));
    }

    [Fact]
    public void MemorySettings_AcceptsValidRange()
    {
        var settings = new MemorySettings(512, 4096);
        Assert.Same(settings, settings.Validate());
    }

    [Theory]
    [InlineData(128, 1024)]
    [InlineData(1024, 512)]
    public void MemorySettings_RejectsInvalidRange(int minimum, int maximum)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MemorySettings(minimum, maximum).Validate());
    }

    [Fact]
    public void LaunchArgumentBuilder_FiltersEmptyValuesAndPreservesOrder()
    {
        var result = new LaunchArgumentBuilder()
            .Add("-Xmx2G")
            .Add("")
            .AddRange(new[] { "--username", "Player", " " })
            .Build();

        Assert.Equal(new[] { "-Xmx2G", "--username", "Player" }, result);
    }

    [Fact]
    public void LaunchDirectoryResolver_RejectsPathOutsideRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "blocklauncher-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            Assert.Throws<InvalidDataException>(() =>
                LaunchDirectoryResolver.Resolve(root, Path.Combine("..", "outside")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void JavaProcessStartInfo_UsesArgumentListWithoutShell()
    {
        var root = Path.Combine(Path.GetTempPath(), "blocklauncher-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var executable = Path.Combine(root, OperatingSystem.IsWindows() ? "java.exe" : "java");
        File.WriteAllText(executable, string.Empty);
        try
        {
            var info = JavaProcessStartInfo.Create(executable, root,
                new[] { "-Dname=Player One", "net.example.Main" });

            Assert.False(info.UseShellExecute);
            Assert.True(info.RedirectStandardOutput);
            Assert.True(info.RedirectStandardError);
            Assert.Equal(new[] { "-Dname=Player One", "net.example.Main" }, info.ArgumentList);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void JavaProcessStartInfo_RejectsInvalidEnvironmentName()
    {
        var root = Path.Combine(Path.GetTempPath(), "blocklauncher-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var executable = Path.Combine(root, OperatingSystem.IsWindows() ? "java.exe" : "java");
        File.WriteAllText(executable, string.Empty);
        try
        {
            Assert.Throws<ArgumentException>(() => JavaProcessStartInfo.Create(
                executable, root, Array.Empty<string>(),
                new Dictionary<string, string> { ["BAD=NAME"] = "value" }));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
    [Fact]
    public void LaunchCoordinator_RejectsProfileWithoutMainClass()
    {
        var root = Path.Combine(Path.GetTempPath(), "blocklauncher-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var executable = Path.Combine(root, OperatingSystem.IsWindows() ? "java.exe" : "java");
        File.WriteAllText(executable, string.Empty);
        try
        {
            var request = new LaunchRequest(root, "1.21.1", executable, 512, 2048,
                Array.Empty<string>(), new Dictionary<string, string>());
            var profile = new LaunchProfile("test", root, root, "index", "1.21.1", "",
                new[] { Path.Combine(root, "client.jar") }, Array.Empty<string>());

            Assert.Throws<LaunchException>(() => new LaunchCoordinator().Start(
                request, profile, new Dictionary<string, string>()));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void LaunchCoordinator_RejectsEmptyClasspath()
    {
        var root = Path.Combine(Path.GetTempPath(), "blocklauncher-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var executable = Path.Combine(root, OperatingSystem.IsWindows() ? "java.exe" : "java");
        File.WriteAllText(executable, string.Empty);
        try
        {
            var request = new LaunchRequest(root, "1.21.1", executable, 512, 2048,
                Array.Empty<string>(), new Dictionary<string, string>());
            var profile = new LaunchProfile("test", root, root, "index", "1.21.1", "net.minecraft.client.main.Main",
                Array.Empty<string>(), Array.Empty<string>());

            Assert.Throws<LaunchException>(() => new LaunchCoordinator().Start(
                request, profile, new Dictionary<string, string>()));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

}
