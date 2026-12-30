using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace YoutubeDLSharp.Tests
{
    [TestClass]
    public class VersionTests
    {
        [TestMethod]
        public void TestVersionWithoutFileVersion()
        {
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            if (OperatingSystem.IsWindows())
            {
                path += ".cmd";
                File.WriteAllText(path, "@echo 2000.01.02\r\n");
            }
            else
            {
                File.WriteAllText(path, "#!/bin/sh\necho 2000.01.02\n");
                File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
            try
            {
                Assert.AreEqual("2000.01.02", new YoutubeDL { YoutubeDLPath = path }.Version);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
