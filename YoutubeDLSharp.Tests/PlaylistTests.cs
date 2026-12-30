using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace YoutubeDLSharp.Tests
{
    [TestClass]
    public class PlaylistTests
    {
        private class Capture : IProgress<string>
        {
            public string Arguments;
            public void Report(string value) => Arguments = Arguments ?? value;
        }

        [DataTestMethod]
        [DataRow(1, null, null, null)]
        [DataRow(2, null, null, "-I \"2:\"")]
        [DataRow(2, 5, null, "-I \"2:5\"")]
        [DataRow(1, 3, null, "-I \"1:3\"")]
        [DataRow(2, 5, new[] { 1, 4 }, "-I \"1,4\"")]
        public async Task TestPlaylistRange(int start, int? end, int[] items, string expected)
        {
            var output = new Capture();
            var ydl = new YoutubeDL { YoutubeDLPath = "not-there" };
            try
            {
                await ydl.RunVideoPlaylistDownload("url", start, end, items, output: output);
            }
            catch (Exception)
            {
                // There is no program to start; the arguments were reported before that.
            }
            if (expected == null)
                Assert.IsFalse(output.Arguments.Contains("-I "), output.Arguments);
            else
                StringAssert.Contains(output.Arguments, expected);
        }
    }
}
