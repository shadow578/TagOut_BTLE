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
            Label TagSelectionLabel;
            Label CurrentTagLabel;
            TagSelectionCombo = new ComboBox();
            LockOnAwayCheckbox = new CheckBox();
            CurrentTagInfo = new Label();
            TagSelectionLabel = new Label();
            CurrentTagLabel = new Label();
            SuspendLayout();
            // 
            // TagSelectionLabel
            // 
            TagSelectionLabel.AutoSize = true;
            TagSelectionLabel.Location = new Point(12, 54);
            TagSelectionLabel.Name = "TagSelectionLabel";
            TagSelectionLabel.Size = new Size(82, 15);
            TagSelectionLabel.TabIndex = 1;
            TagSelectionLabel.Text = "Available Tags";
            // 
            // CurrentTagLabel
            // 
            CurrentTagLabel.AutoSize = true;
            CurrentTagLabel.Location = new Point(12, 127);
            CurrentTagLabel.Name = "CurrentTagLabel";
            CurrentTagLabel.Size = new Size(125, 15);
            CurrentTagLabel.TabIndex = 2;
            CurrentTagLabel.Text = "Currently Tracked Tag:";
            // 
            // TagSelectionCombo
            // 
            TagSelectionCombo.FormattingEnabled = true;
            TagSelectionCombo.Location = new Point(12, 72);
            TagSelectionCombo.Name = "TagSelectionCombo";
            TagSelectionCombo.Size = new Size(174, 23);
            TagSelectionCombo.TabIndex = 0;
            // 
            // LockOnAwayCheckbox
            // 
            LockOnAwayCheckbox.AutoSize = true;
            LockOnAwayCheckbox.Location = new Point(12, 189);
            LockOnAwayCheckbox.Name = "LockOnAwayCheckbox";
            LockOnAwayCheckbox.Size = new Size(69, 19);
            LockOnAwayCheckbox.TabIndex = 3;
            LockOnAwayCheckbox.Text = "Lock PC";
            LockOnAwayCheckbox.UseVisualStyleBackColor = true;
            // 
            // CurrentTagInfo
            // 
            CurrentTagInfo.AutoSize = true;
            CurrentTagInfo.Location = new Point(12, 151);
            CurrentTagInfo.Name = "CurrentTagInfo";
            CurrentTagInfo.Size = new Size(29, 15);
            CurrentTagInfo.TabIndex = 4;
            CurrentTagInfo.Text = "N/A";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CurrentTagInfo);
            Controls.Add(LockOnAwayCheckbox);
            Controls.Add(CurrentTagLabel);
            Controls.Add(TagSelectionLabel);
            Controls.Add(TagSelectionCombo);
            Name = "MainForm";
            Text = "TagOut";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox TagSelectionCombo;
        private Label TagSelectionLabel;
        private Label CurrentTagLabel;
        private CheckBox LockOnAwayCheckbox;
        private Label CurrentTagInfo;
    }
}
