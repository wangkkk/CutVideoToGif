using System;
using System.Collections.Generic;

namespace CutVideoToGif.Helper
{
    public sealed class VideoSegment
    {
        public double StartSeconds { get; private set; }
        public double DurationSeconds { get; private set; }

        public VideoSegment(double startSeconds, double durationSeconds)
        {
            StartSeconds = startSeconds;
            DurationSeconds = durationSeconds;
        }
    }

    public static class VideoSegmentPlanner
    {
        public static IList<VideoSegment> Create(double videoDurationSeconds, double segmentDurationSeconds)
        {
            if (double.IsNaN(videoDurationSeconds) || double.IsInfinity(videoDurationSeconds) ||
                videoDurationSeconds <= 0 || videoDurationSeconds > (double)decimal.MaxValue)
            {
                throw new ArgumentOutOfRangeException("videoDurationSeconds", "视频时长必须是大于零的有限数值。");
            }

            if (double.IsNaN(segmentDurationSeconds) || double.IsInfinity(segmentDurationSeconds) ||
                segmentDurationSeconds <= 0 || segmentDurationSeconds > (double)decimal.MaxValue)
            {
                throw new ArgumentOutOfRangeException("segmentDurationSeconds", "分段时长必须是大于零的有限数值。");
            }

            decimal videoDuration = Convert.ToDecimal(videoDurationSeconds);
            decimal segmentDuration = Convert.ToDecimal(segmentDurationSeconds);
            var segments = new List<VideoSegment>();
            decimal start = 0;

            while (start < videoDuration)
            {
                decimal duration = Math.Min(segmentDuration, videoDuration - start);
                segments.Add(new VideoSegment((double)start, (double)duration));
                start += duration;
            }

            return segments;
        }
    }
}
