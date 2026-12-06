using System;
using System.Collections.Generic;
using CutVideoToGif.Helper;
using Xunit;

namespace CutVideoToGif.Tests
{
    public class VideoSegmentPlannerTests
    {
        [Fact]
        public void Create_SplitsDurationIntoEqualSegments()
        {
            IList<VideoSegment> segments = VideoSegmentPlanner.Create(6, 2);

            Assert.Equal(3, segments.Count);
            Assert.Equal(0, segments[0].StartSeconds);
            Assert.Equal(2, segments[0].DurationSeconds);
            Assert.Equal(2, segments[1].StartSeconds);
            Assert.Equal(2, segments[1].DurationSeconds);
            Assert.Equal(4, segments[2].StartSeconds);
            Assert.Equal(2, segments[2].DurationSeconds);
        }

        [Fact]
        public void Create_PreservesFinalPartialSegment()
        {
            IList<VideoSegment> segments = VideoSegmentPlanner.Create(5.5, 2);

            Assert.Equal(3, segments.Count);
            Assert.Equal(4, segments[2].StartSeconds);
            Assert.Equal(1.5, segments[2].DurationSeconds, 6);
        }

        [Fact]
        public void Create_DoesNotAddAnEmptySegmentAtExactBoundary()
        {
            IList<VideoSegment> segments = VideoSegmentPlanner.Create(4.4, 2.2);

            Assert.Equal(2, segments.Count);
            Assert.Equal(2.2, segments[1].StartSeconds, 6);
            Assert.Equal(2.2, segments[1].DurationSeconds, 6);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-1, 1)]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        [InlineData(double.NaN, 1)]
        [InlineData(1, double.NaN)]
        [InlineData(double.PositiveInfinity, 1)]
        [InlineData(1, double.PositiveInfinity)]
        public void Create_RejectsInvalidDurations(double videoDuration, double segmentDuration)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VideoSegmentPlanner.Create(videoDuration, segmentDuration));
        }
    }
}
