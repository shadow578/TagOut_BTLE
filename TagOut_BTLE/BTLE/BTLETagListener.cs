using Windows.Devices.Bluetooth.Advertisement;
using Windows.Storage.Streams;

namespace TagOut_BTLE.BTLE
{
    enum BatteryLevel
    {
        Unsupported = 0,
        Normal = 1,
        Low = 2,
        Critical = 3,
    }

    struct TagInfo
    {

        /// <summary>
        /// Reported battery level of the tag.
        /// </summary>
        public BatteryLevel BatteryLevel;

        /// <summary>
        /// Is the tag currently in unwanted tracking protection mode?
        /// </summary>
        public bool UnwantedTrackingProtectionEnabled;

        /// <summary>
        /// 20 byte ephemeral identifier / key.
        /// unique per tag.
        /// </summary>
        public string EphemeralIdentifier;

        /// <summary>
        /// RSSI (signal strength) of the tag advertisement, in percent (0 - 100).
        /// </summary>
        public int RSSI;
        public int RSSIdBm;

        public override string ToString()
        {
            return $"Tag (Battery: {BatteryLevel}, UnwantedTracking: {UnwantedTrackingProtectionEnabled}, EphemeralId: {EphemeralIdentifier}, RSSI: {RSSI}% ({RSSIdBm} dBm)";
        }
    }

    /// <summary>
    /// Google FindMy Bluetooth LE Tag tracker.
    /// based on information found in https://github.com/leonboe1/GoogleFindMyTools/blob/main/ESP32Firmware/main/main.c
    /// and https://developers.google.com/nearby/fast-pair/specifications/extensions/fmdn
    /// </summary>
    internal class BTLETagListener : IDisposable
    {
        public BTLETagListener(bool active = false)
        {
            watcher = new BluetoothLEAdvertisementWatcher
            {
                ScanningMode = active ? BluetoothLEScanningMode.Active : BluetoothLEScanningMode.Passive
            };
            watcher.Received += OnAdvertisementReceived;
        }

        public void Dispose()
        {
            Stop();
        }

        /// <summary>
        /// Start listening for Bluetooth LE tags.
        /// Note that this method does NOT block, so you must keep the application running manually.
        /// </summary>
        public void Start()
        {
            watcher?.Start();
        }

        /// <summary>
        /// Stop listening for Bluetooth LE tags.
        /// </summary>
        public void Stop()
        {
            watcher?.Stop();
        }

        public delegate void OnTagFoundHandler(DateTimeOffset timestamp, TagInfo tag);
        public event OnTagFoundHandler? OnTagFound;

        private void OnAdvertisementReceived(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
        {
            foreach (var section in args.Advertisement.DataSections)
            {
                // 0x16 = Service Data
                if (section.DataType != 0x16)
                    continue;

                var reader = DataReader.FromBuffer(section.Data);
                byte[] data = new byte[section.Data.Length];
                reader.ReadBytes(data);
                if (data.Length < 24)
                    continue;

                // FMDN service UUID
                ushort uuid = BitConverter.ToUInt16(data, 0);
                if (uuid != 0xFEAA)
                    continue;

                // FHN frame type must either be 0x40 or 0x41, depending on
                // unwanted tracking protection mode
                byte frameType = data[2];
                if (frameType != 0x40 && frameType != 0x41)
                    continue;

                // 20 byte ephemeral ID, unique per tag
                byte[] ephemeralId = data.Skip(3).Take(20).ToArray();

                // (hashed) flags:
                // bits 0-4: reserved
                // bits 5-6: battery level, where 00 = unsupported, 01 = normal, 10 = low, 11 = critical
                // bit  7  : unwanted tracking mode enabled?
                byte flags = data[23];
                BatteryLevel batteryLevel = (BatteryLevel)((flags >> 5) & 0x3);
                bool unwantedTrackingEnabled = ((flags >> 7) & 0x1) == 1;

                TagInfo tag = new TagInfo
                {
                    BatteryLevel = batteryLevel,
                    UnwantedTrackingProtectionEnabled = unwantedTrackingEnabled,
                    EphemeralIdentifier = BitConverter.ToString(ephemeralId),
                    RSSIdBm = args.RawSignalStrengthInDBm,
                    RSSI = RssiToPercent(args.RawSignalStrengthInDBm),
                };
                OnTagFound?.Invoke(args.Timestamp, tag);
            }
        }

        private int RssiToPercent(int rssi, int minRssi = -100, int maxRssi = -50)
        {
            if (rssi <= minRssi) return 0;
            if (rssi >= maxRssi) return 100;

            return (int)((rssi - minRssi) * 100.0 / (maxRssi - minRssi));
        }

        private BluetoothLEAdvertisementWatcher watcher;
    }
}
