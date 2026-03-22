namespace TagOut_BTLE
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Label _tagSelectionLabel;
            Label _currentTagInfoLabel;
            Label _tagLastSeenLabel;
            Label _tagBatteryLevelLabel;
            Label _tagEidLabel;
            System.Windows.Forms.Timer _lockUpdateTimer;
            Label _tagRssiLabel;
            tagSelectionCombo = new ComboBox();
            lockPcCheckbox = new CheckBox();
            tagEid = new Label();
            tagLastSeen = new Label();
            tagBatteryLevel = new Label();
            lockAfterSecondsInput = new NumericUpDown();
            timeToLockBar = new ProgressBar();
            tagRssiThresholdInput = new NumericUpDown();
            tagRssi = new Label();
            _tagSelectionLabel = new Label();
            _currentTagInfoLabel = new Label();
            _tagLastSeenLabel = new Label();
            _tagBatteryLevelLabel = new Label();
            _tagEidLabel = new Label();
            _lockUpdateTimer = new System.Windows.Forms.Timer(components);
            _tagRssiLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)lockAfterSecondsInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tagRssiThresholdInput).BeginInit();
            SuspendLayout();
            // 
            // _tagSelectionLabel
            // 
            _tagSelectionLabel.AutoSize = true;
            _tagSelectionLabel.Location = new Point(12, 30);
            _tagSelectionLabel.Name = "_tagSelectionLabel";
            _tagSelectionLabel.Size = new Size(82, 15);
            _tagSelectionLabel.TabIndex = 1;
            _tagSelectionLabel.Text = "Available Tags";
            // 
            // _currentTagInfoLabel
            // 
            _currentTagInfoLabel.AutoSize = true;
            _currentTagInfoLabel.Location = new Point(382, 105);
            _currentTagInfoLabel.Name = "_currentTagInfoLabel";
            _currentTagInfoLabel.Size = new Size(125, 15);
            _currentTagInfoLabel.TabIndex = 2;
            _currentTagInfoLabel.Text = "Currently Tracked Tag:";
            // 
            // _tagLastSeenLabel
            // 
            _tagLastSeenLabel.AutoSize = true;
            _tagLastSeenLabel.Location = new Point(408, 189);
            _tagLastSeenLabel.Name = "_tagLastSeenLabel";
            _tagLastSeenLabel.Size = new Size(59, 15);
            _tagLastSeenLabel.TabIndex = 5;
            _tagLastSeenLabel.Text = "Last Seen:";
            // 
            // _tagBatteryLevelLabel
            // 
            _tagBatteryLevelLabel.AutoSize = true;
            _tagBatteryLevelLabel.Location = new Point(395, 159);
            _tagBatteryLevelLabel.Name = "_tagBatteryLevelLabel";
            _tagBatteryLevelLabel.Size = new Size(77, 15);
            _tagBatteryLevelLabel.TabIndex = 8;
            _tagBatteryLevelLabel.Text = "Battery Level:";
            // 
            // _tagEidLabel
            // 
            _tagEidLabel.AutoSize = true;
            _tagEidLabel.Location = new Point(440, 133);
            _tagEidLabel.Name = "_tagEidLabel";
            _tagEidLabel.Size = new Size(27, 15);
            _tagEidLabel.TabIndex = 9;
            _tagEidLabel.Text = "EID:";
            // 
            // _lockUpdateTimer
            // 
            _lockUpdateTimer.Enabled = true;
            _lockUpdateTimer.Interval = 500;
            _lockUpdateTimer.Tick += OnLockUpdateTimerTick;
            // 
            // tagSelectionCombo
            // 
            tagSelectionCombo.FormattingEnabled = true;
            tagSelectionCombo.Location = new Point(12, 48);
            tagSelectionCombo.Name = "tagSelectionCombo";
            tagSelectionCombo.Size = new Size(552, 23);
            tagSelectionCombo.TabIndex = 0;
            tagSelectionCombo.SelectedIndexChanged += OnSelectedTagComboChanged;
            // 
            // lockPcCheckbox
            // 
            lockPcCheckbox.AutoSize = true;
            lockPcCheckbox.Location = new Point(12, 250);
            lockPcCheckbox.Name = "lockPcCheckbox";
            lockPcCheckbox.Size = new Size(69, 19);
            lockPcCheckbox.TabIndex = 3;
            lockPcCheckbox.Text = "Lock PC";
            lockPcCheckbox.UseVisualStyleBackColor = true;
            // 
            // tagEid
            // 
            tagEid.AutoSize = true;
            tagEid.Location = new Point(478, 133);
            tagEid.Name = "tagEid";
            tagEid.Size = new Size(29, 15);
            tagEid.TabIndex = 4;
            tagEid.Text = "N/A";
            // 
            // tagLastSeen
            // 
            tagLastSeen.AutoSize = true;
            tagLastSeen.Location = new Point(478, 189);
            tagLastSeen.Name = "tagLastSeen";
            tagLastSeen.Size = new Size(29, 15);
            tagLastSeen.TabIndex = 6;
            tagLastSeen.Text = "N/A";
            // 
            // tagBatteryLevel
            // 
            tagBatteryLevel.AutoSize = true;
            tagBatteryLevel.Location = new Point(478, 159);
            tagBatteryLevel.Name = "tagBatteryLevel";
            tagBatteryLevel.Size = new Size(29, 15);
            tagBatteryLevel.TabIndex = 7;
            tagBatteryLevel.Text = "N/A";
            // 
            // lockAfterSecondsInput
            // 
            lockAfterSecondsInput.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            lockAfterSecondsInput.Location = new Point(133, 246);
            lockAfterSecondsInput.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            lockAfterSecondsInput.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            lockAfterSecondsInput.Name = "lockAfterSecondsInput";
            lockAfterSecondsInput.Size = new Size(120, 23);
            lockAfterSecondsInput.TabIndex = 10;
            lockAfterSecondsInput.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // timeToLockBar
            // 
            timeToLockBar.ForeColor = SystemColors.Info;
            timeToLockBar.Location = new Point(12, 300);
            timeToLockBar.Name = "timeToLockBar";
            timeToLockBar.Size = new Size(683, 23);
            timeToLockBar.TabIndex = 11;
            // 
            // tagRssiThresholdInput
            // 
            tagRssiThresholdInput.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            tagRssiThresholdInput.Location = new Point(505, 243);
            tagRssiThresholdInput.Name = "tagRssiThresholdInput";
            tagRssiThresholdInput.Size = new Size(120, 23);
            tagRssiThresholdInput.TabIndex = 12;
            tagRssiThresholdInput.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // _tagRssiLabel
            // 
            _tagRssiLabel.AutoSize = true;
            _tagRssiLabel.Location = new Point(410, 214);
            _tagRssiLabel.Name = "_tagRssiLabel";
            _tagRssiLabel.Size = new Size(32, 15);
            _tagRssiLabel.TabIndex = 13;
            _tagRssiLabel.Text = "RSSI:";
            _tagRssiLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tagRssi
            // 
            tagRssi.AutoSize = true;
            tagRssi.Location = new Point(478, 214);
            tagRssi.Name = "tagRssi";
            tagRssi.Size = new Size(29, 15);
            tagRssi.TabIndex = 14;
            tagRssi.Text = "N/A";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tagRssi);
            Controls.Add(_tagRssiLabel);
            Controls.Add(tagRssiThresholdInput);
            Controls.Add(timeToLockBar);
            Controls.Add(lockAfterSecondsInput);
            Controls.Add(_tagEidLabel);
            Controls.Add(_tagBatteryLevelLabel);
            Controls.Add(tagBatteryLevel);
            Controls.Add(tagLastSeen);
            Controls.Add(_tagLastSeenLabel);
            Controls.Add(tagEid);
            Controls.Add(lockPcCheckbox);
            Controls.Add(_currentTagInfoLabel);
            Controls.Add(_tagSelectionLabel);
            Controls.Add(tagSelectionCombo);
            Name = "MainForm";
            Text = "TagOut";
            ((System.ComponentModel.ISupportInitialize)lockAfterSecondsInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)tagRssiThresholdInput).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox tagSelectionCombo;
        private Label _tagSelectionLabel;
        private Label _currentTagInfoLabel;
        private CheckBox lockPcCheckbox;
        private Label tagEid;
        private Label tagLastSeen;
        private Label tagBatteryLevel;
        private NumericUpDown lockAfterSecondsInput;
        private ProgressBar timeToLockBar;
        private NumericUpDown tagRssiThresholdInput;
        private Label tagRssi;
    }
}
