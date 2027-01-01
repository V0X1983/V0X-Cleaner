using System.Diagnostics;
using V0XCleaner.Services.FileSystem;
using Xunit;

namespace V0XCleaner.Tests;

public sealed class LinkTests
{
    [Fact]
    public void Junction_IsNeitherScannedNorEmptied()
    {
        var root = Directory.CreateTempSubdirectory("v0x-link-").FullName;
        var temp = Directory.CreateDirectory(Path.Combine(root, "temp")).FullName;
        var outside = Directory.CreateDirectory(Path.Combine(root, "outside")).FullName;
        var kept = Path.Combine(outside, "important.txt");
        File.WriteAllText(kept, "x");
        var link = Path.Combine(temp, "link");
        using (var mklink = Process.Start(new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{outside}\"") { CreateNoWindow = true })!)
        {
            mklink.WaitForExit();
        }

        try
        {
            Assert.True(Directory.Exists(link));
            Assert.Empty(FileSystemHelpers.EnumerateFilesSafe(temp));
            FileSystemHelpers.DeleteDirectoryContents(temp);
            Assert.True(File.Exists(kept));
        }
        finally
        {
            Directory.Delete(link);
            Directory.Delete(root, recursive: true);
        }
    }
}
