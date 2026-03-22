using TagOut_BTLE.BTLE;

namespace TagOut_BTLE
{
    public partial class MainForm : Form
    {
        private BTLETagListener tagListener = new BTLETagListener(true);
        private Dictionary<string, TagInfo> seenTags = new Dictionary<string, TagInfo>();
        private string? trackedTagEid;
        private TagInfo? trackedTag;

        public MainForm()
        {
            InitializeComponent();

            tagListener.OnTagFound += OnTagFound;
            tagListener.Start();
        }

        private void OnTagFound(TagInfo tag)
        {
            Console.WriteLine($"[{tag.Timestamp.ToString("HH:mm:ss:ffff")}] {tag.ToString()}");

            // record seen tags list
            if (seenTags.ContainsKey(tag.EphemeralIdentifier))
            {
                seenTags[tag.EphemeralIdentifier] = tag;
            }
            else
            {
                seenTags.Add(tag.EphemeralIdentifier, tag);
            }

            // record tracked tag info if eid matches and RSSI is above threshold
            if (tag.EphemeralIdentifier == trackedTagEid && RssiToPercent(tag.RSSI) >= (int)tagRssiThresholdInput.Value)
            {
                trackedTag = tag;
            }

            Invoke(() => UpdateTagUI(true));
        }

        private void UpdateTagUI(bool allowUpdateTagSelection)
        {
            tagSelectionCombo.Items.Clear();
            tagSelectionCombo.Items.AddRange(seenTags.Values.Select(t => $"{t.EphemeralIdentifier} ({RssiToPercent(t.RSSI)}%)").ToArray());

            if (allowUpdateTagSelection && trackedTagEid != null)
            {
                int wantedIndex = seenTags.Keys.ToList().IndexOf(trackedTagEid);
                if (wantedIndex != -1 && tagSelectionCombo.SelectedIndex != wantedIndex)
                {
                    tagSelectionCombo.SelectedIndex = wantedIndex;
                }
            }

            if (trackedTag != null)
            {
                TagInfo tag = (TagInfo)trackedTag;

                tagEid.Text = tag.EphemeralIdentifier;
                tagBatteryLevel.Text = tag.BatteryLevel.ToString();
                tagLastSeen.Text = tag.Timestamp.ToString("HH:mm:ss:fff");
                tagRssi.Text = $"{RssiToPercent(tag.RSSI)}% ({tag.RSSI} dBm)";
            }
        }

        private int RssiToPercent(int rssi, int minRssi = -100, int maxRssi = -50)
        {
            if (rssi <= minRssi) return 0;
            if (rssi >= maxRssi) return 100;

            return (int)((rssi - minRssi) * 100.0 / (maxRssi - minRssi));
        }

        private void OnSelectedTagComboChanged(object sender, EventArgs e)
        {
            trackedTag = seenTags.Values.ElementAtOrDefault(tagSelectionCombo.SelectedIndex);
            trackedTagEid = trackedTag?.EphemeralIdentifier;
            Invoke(() => UpdateTagUI(false));
        }

        private void OnLockUpdateTimerTick(object sender, EventArgs e)
        {
            if (trackedTag == null)
            {
                timeToLockBar.Value = timeToLockBar.Maximum;
                return;
            }

            var now = DateTime.Now;
            var timeSinceLastSeen = now - ((TagInfo)trackedTag).Timestamp;

            var lockAfterSeconds = (int)lockAfterSecondsInput.Value;

            timeToLockBar.Minimum = 0;
            timeToLockBar.Maximum = lockAfterSeconds;
            timeToLockBar.Value = Math.Clamp((lockAfterSeconds - (int)(timeSinceLastSeen.TotalSeconds)), 0, lockAfterSeconds);


            if (lockPcCheckbox.Checked && timeSinceLastSeen.TotalSeconds > lockAfterSeconds)
            {
                Console.WriteLine("LOCK PC NOW!!");
            }
        }
    }
}
