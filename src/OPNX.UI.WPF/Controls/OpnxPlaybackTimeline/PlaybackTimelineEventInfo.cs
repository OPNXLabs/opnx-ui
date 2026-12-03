using System.Windows.Media;

namespace OPNX.UI.WPF.Controls
{
    public class PlaybackTimelineEventInfo(
        long startTimeUnixMS,
        long endTimeUnixMS,
        string eventType,
        Brush? eventColor,
        string eventDescription,
        int mergeEventCount = 1)
    {
        #region Properties
        public long StartTimeUnixMS { get; set; } = startTimeUnixMS;
        public long EndTimeUnixMS { get; set; } = endTimeUnixMS;
        public string EventType { get; set; } = eventType;
        public Brush? EventColor { get; set; } = eventColor;
        public string EventDescription { get; set; } = eventDescription;
        public int MergeEventCount { get; set; } = mergeEventCount;

        public object? Tag { get; set; }

        public bool IsSelectable { get; set; }

        public int DrawWidth { get; set; } = 1;
        public int DrawHeightGap { get; set; } = 0;
        #endregion
    }
}

