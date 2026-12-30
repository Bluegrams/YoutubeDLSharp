using System;
using System.IO;
using System.Linq;
using System.Reflection;
using YoutubeDLSharp;
using YoutubeDLSharp.Metadata;
using YoutubeDLSharp.Options;

// Given arguments, this program stands in for yt-dlp and prints a saved reply. The check then
// runs the library's real process and parsing code without depending on any video site.
if (args.Length > 0)
{
    using var sample = Assembly.GetExecutingAssembly().GetManifestResourceStream("sample.json");
    Console.WriteLine(new StreamReader(sample).ReadToEnd().Trim());
    return 0;
}

var failures = 0;
void Check(string name, bool ok)
{
    Console.WriteLine((ok ? "ok    " : "FAIL  ") + name);
    if (!ok) failures++;
}

var live = Environment.GetEnvironmentVariable("AOT_CHECK_LIVE") == "1";
var ydl = new YoutubeDL();
if (live)
    await Utils.DownloadBinaries(false);
else
    ydl.YoutubeDLPath = Environment.ProcessPath;

var parsed = OptionSet.FromString(new[] { "--retries 5", "--audio-format mp3", "--date 20260101", "-x" });
var merged = OptionSet.Default.OverrideOptions(parsed).ToString();
Check("options are parsed and merged: " + merged,
    new[] { "-R 5", "-x", "--audio-format \"mp3\"", "--date 20260101" }.All(merged.Contains));

var result = await ydl.RunVideoDataFetch("https://www.youtube.com/watch?v=C0DPdy98e4c");
if (!result.Success || result.Data == null)
{
    Console.WriteLine(string.Join(Environment.NewLine, result.ErrorOutput));
    Check("video data is fetched", false);
    return 1;
}

var video = result.Data;
Check("title: " + video.Title, video.Title == "TEST VIDEO");
Check("type: " + video.ResultType, video.ResultType == MetadataType.Video);
Check("availability: " + video.Availability, video.Availability == Availability.Public);
Check("upload date: " + video.UploadDate, video.UploadDate == new DateTime(2007, 2, 21));
Check("formats: " + video.Formats?.Length, video.Formats?.Length > 0 && video.Formats.All(f => f.Width > 0 || f.Height == null || live));
Check("video data serializes", video.ToString().Contains("\"title\""));

return failures == 0 ? 0 : 1;
