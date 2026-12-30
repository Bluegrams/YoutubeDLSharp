using System.Text.Json;
using System.Text.Json.Serialization;
using YoutubeDLSharp.Metadata;

namespace YoutubeDLSharp
{
    // Serialization code generated at compile time, so trimmed and native AOT apps need no reflection.
    [JsonSerializable(typeof(VideoData))]
    [JsonSerializable(typeof(Utils.FFmpegApi.Root))]
    internal partial class YoutubeDLJsonContext : JsonSerializerContext
    {
        public static YoutubeDLJsonContext Indented { get; } =
            new YoutubeDLJsonContext(new JsonSerializerOptions { WriteIndented = true });
    }
}
