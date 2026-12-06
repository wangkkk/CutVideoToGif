using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace CutVideoToGif.Helper
{
    public sealed class GenerationSummary
    {
        public int ProcessedVideoCount { get; internal set; }
        public int GeneratedGifCount { get; internal set; }
        public IList<string> Errors { get; private set; }

        public GenerationSummary()
        {
            Errors = new List<string>();
        }
    }

    public static class VideoHelper
    {
        public static GenerationSummary GenerateGif(
            string directoryPath,
            string extension,
            double segmentDurationSeconds,
            int outputWidth)
        {
            if (segmentDurationSeconds <= 0 || double.IsNaN(segmentDurationSeconds) ||
                double.IsInfinity(segmentDurationSeconds))
            {
                throw new ArgumentOutOfRangeException("segmentDurationSeconds", "分段时长必须是大于零的有限数值。");
            }

            if (outputWidth <= 0)
                throw new ArgumentOutOfRangeException("outputWidth", "输出宽度必须大于零。");

            List<string> videoFiles = FileHelper.GetAllFile(directoryPath, extension);
            if (videoFiles.Count == 0)
                throw new InvalidOperationException("指定目录中没有符合扩展名的视频文件。");

            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg", "ffmpeg.exe");
            string ffprobePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg", "ffprobe.exe");

            if (!File.Exists(ffmpegPath))
                throw new FileNotFoundException("找不到 FFmpeg，请确认 ffmpeg 目录随程序一起部署。", ffmpegPath);

            if (!File.Exists(ffprobePath))
                throw new FileNotFoundException("找不到 FFprobe，请确认 ffprobe.exe 位于 ffmpeg 目录中。", ffprobePath);

            var summary = new GenerationSummary();
            string outputRoot = Path.Combine(directoryPath, "gif");

            foreach (string videoPath in videoFiles)
            {
                try
                {
                    double videoDuration = GetVideoInfo(videoPath, ffprobePath);
                    IList<VideoSegment> segments =
                        VideoSegmentPlanner.Create(videoDuration, segmentDurationSeconds);

                    string videoName = Path.GetFileNameWithoutExtension(videoPath);
                    string outputDirectory = Path.Combine(outputRoot, videoName);
                    Directory.CreateDirectory(outputDirectory);

                    for (int index = 0; index < segments.Count; index++)
                    {
                        VideoSegment segment = segments[index];
                        string outputPath = Path.Combine(
                            outputDirectory,
                            string.Format(CultureInfo.InvariantCulture, "{0}_{1:D4}.gif", videoName, index + 1));

                        try
                        {
                            ExecuteHelper.Execute(ffmpegPath, BuildFfmpegArguments(
                                videoPath, outputPath, segment, outputWidth));

                            if (!File.Exists(outputPath) || new FileInfo(outputPath).Length == 0)
                                throw new InvalidOperationException("FFmpeg 未生成有效的 GIF 文件。");

                            summary.GeneratedGifCount++;
                        }
                        catch
                        {
                            if (File.Exists(outputPath))
                                File.Delete(outputPath);

                            throw;
                        }
                    }

                    summary.ProcessedVideoCount++;
                }
                catch (Exception exception)
                {
                    summary.Errors.Add(Path.GetFileName(videoPath) + "：" + exception.Message);
                }
            }

            return summary;
        }

        public static double GetVideoInfo(string fileName)
        {
            string ffprobePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg", "ffprobe.exe");
            return GetVideoInfo(fileName, ffprobePath);
        }

        private static double GetVideoInfo(string fileName, string ffprobePath)
        {
            string arguments = "-v error -show_entries format=duration " +
                "-of default=noprint_wrappers=1:nokey=1 " + QuoteArgument(fileName);

            ProcessResult result = ExecuteHelper.Execute(ffprobePath, arguments);
            double duration;

            if (!double.TryParse(result.StandardOutput.Trim(), NumberStyles.Float,
                CultureInfo.InvariantCulture, out duration) ||
                double.IsNaN(duration) || double.IsInfinity(duration) || duration <= 0)
            {
                throw new InvalidDataException("无法读取有效的视频时长。");
            }

            return duration;
        }

        private static string BuildFfmpegArguments(
            string inputPath,
            string outputPath,
            VideoSegment segment,
            int outputWidth)
        {
            string start = segment.StartSeconds.ToString("0.###", CultureInfo.InvariantCulture);
            string duration = segment.DurationSeconds.ToString("0.###", CultureInfo.InvariantCulture);
            string filter = string.Format(
                CultureInfo.InvariantCulture,
                "[0:v]fps=10,scale={0}:-1:flags=lanczos,split[s0][s1];[s0]palettegen[p];[s1][p]paletteuse[v]",
                outputWidth);

            var arguments = new StringBuilder();
            arguments.Append("-hide_banner -loglevel error ");
            arguments.Append("-ss ").Append(start).Append(' ');
            arguments.Append("-i ").Append(QuoteArgument(inputPath)).Append(' ');
            arguments.Append("-t ").Append(duration).Append(' ');
            arguments.Append("-an -filter_complex ").Append(QuoteArgument(filter)).Append(' ');
            arguments.Append("-map ").Append(QuoteArgument("[v]")).Append(' ');
            arguments.Append("-loop 0 -y ").Append(QuoteArgument(outputPath));

            return arguments.ToString();
        }

        private static string QuoteArgument(string value)
        {
            return "\"" + value + "\"";
        }
    }
}
