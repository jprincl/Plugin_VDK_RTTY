namespace SDRSharp.RTTY
{
    partial class ProcessorPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            enableCheckBox = new System.Windows.Forms.CheckBox();
            statusLabel = new System.Windows.Forms.Label();
            presetLabel = new System.Windows.Forms.Label();
            presetComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            shiftLabel = new System.Windows.Forms.Label();
            shiftNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            speedLabel = new System.Windows.Forms.Label();
            speedNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            centerLabel = new System.Windows.Forms.Label();
            centerNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            afcCheckBox = new System.Windows.Forms.CheckBox();
            reverseCheckBox = new System.Windows.Forms.CheckBox();
            usosCheckBox = new System.Windows.Forms.CheckBox();
            squelchCheckBox = new System.Windows.Forms.CheckBox();
            spectrumGraph = new SDRSharp.RTTY.SpectrumGraph();
            messageTextBox = new SDRSharp.RTTY.MessageTextBox();
            messagesCheckBox = new System.Windows.Forms.CheckBox();
            clearButton = new System.Windows.Forms.Button();
            togglesTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)shiftNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)speedNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)centerNumericUpDown).BeginInit();
            togglesTableLayoutPanel.SuspendLayout();
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Location = new System.Drawing.Point(3, 3);
            enableCheckBox.Margin = new System.Windows.Forms.Padding(3);
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.Size = new System.Drawing.Size(68, 19);
            enableCheckBox.TabIndex = 0;
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // statusLabel
            //
            statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            statusLabel.AutoSize = true;
            statusLabel.Location = new System.Drawing.Point(260, 5);
            statusLabel.Margin = new System.Windows.Forms.Padding(3);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(24, 15);
            statusLabel.TabIndex = 1;
            statusLabel.Text = "Off";
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // presetLabel
            //
            presetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            presetLabel.AutoSize = true;
            presetLabel.Margin = new System.Windows.Forms.Padding(3);
            presetLabel.Name = "presetLabel";
            presetLabel.TabIndex = 2;
            presetLabel.Text = "Preset";
            presetLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // presetComboBox
            //
            presetComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            presetComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            presetComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            presetComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            presetComboBox.Margin = new System.Windows.Forms.Padding(3);
            presetComboBox.Name = "presetComboBox";
            presetComboBox.TabIndex = 3;
            presetComboBox.SelectedIndexChanged += presetComboBox_SelectedIndexChanged;
            //
            // shiftLabel
            //
            shiftLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            shiftLabel.AutoSize = true;
            shiftLabel.Margin = new System.Windows.Forms.Padding(3);
            shiftLabel.Name = "shiftLabel";
            shiftLabel.TabIndex = 4;
            shiftLabel.Text = "Shift (Hz)";
            shiftLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // shiftNumericUpDown
            //
            shiftNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            shiftNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            shiftNumericUpDown.Margin = new System.Windows.Forms.Padding(3);
            shiftNumericUpDown.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            shiftNumericUpDown.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            shiftNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            shiftNumericUpDown.Name = "shiftNumericUpDown";
            shiftNumericUpDown.TabIndex = 5;
            shiftNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            shiftNumericUpDown.Value = new decimal(new int[] { 170, 0, 0, 0 });
            shiftNumericUpDown.ValueChanged += shiftNumericUpDown_ValueChanged;
            //
            // speedLabel
            //
            speedLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            speedLabel.AutoSize = true;
            speedLabel.Margin = new System.Windows.Forms.Padding(3);
            speedLabel.Name = "speedLabel";
            speedLabel.TabIndex = 6;
            speedLabel.Text = "Speed (Bd)";
            speedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // speedNumericUpDown
            //
            speedNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            speedNumericUpDown.DecimalPlaces = 2;
            speedNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            speedNumericUpDown.Margin = new System.Windows.Forms.Padding(3);
            speedNumericUpDown.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            speedNumericUpDown.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            speedNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            speedNumericUpDown.Name = "speedNumericUpDown";
            speedNumericUpDown.TabIndex = 7;
            speedNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            speedNumericUpDown.Value = new decimal(new int[] { 4545, 0, 0, 131072 });
            speedNumericUpDown.ValueChanged += speedNumericUpDown_ValueChanged;
            //
            // centerLabel
            //
            centerLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            centerLabel.AutoSize = true;
            centerLabel.Margin = new System.Windows.Forms.Padding(3);
            centerLabel.Name = "centerLabel";
            centerLabel.TabIndex = 8;
            centerLabel.Text = "Center (Hz)";
            centerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // centerNumericUpDown
            //
            centerNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            centerNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            centerNumericUpDown.Margin = new System.Windows.Forms.Padding(3);
            centerNumericUpDown.Maximum = new decimal(new int[] { 7000, 0, 0, 0 });
            centerNumericUpDown.Minimum = new decimal(new int[] { 7000, 0, 0, -2147483648 });
            centerNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            centerNumericUpDown.Name = "centerNumericUpDown";
            centerNumericUpDown.TabIndex = 9;
            centerNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            centerNumericUpDown.ThousandsSeparator = true;
            centerNumericUpDown.ValueChanged += centerNumericUpDown_ValueChanged;
            //
            // afcCheckBox
            //
            afcCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            afcCheckBox.AutoSize = true;
            afcCheckBox.Margin = new System.Windows.Forms.Padding(3);
            afcCheckBox.Name = "afcCheckBox";
            afcCheckBox.TabIndex = 10;
            afcCheckBox.Text = "AFC";
            afcCheckBox.CheckedChanged += afcCheckBox_CheckedChanged;
            //
            // reverseCheckBox
            //
            reverseCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            reverseCheckBox.AutoSize = true;
            reverseCheckBox.Margin = new System.Windows.Forms.Padding(3);
            reverseCheckBox.Name = "reverseCheckBox";
            reverseCheckBox.TabIndex = 11;
            reverseCheckBox.Text = "Reverse";
            reverseCheckBox.CheckedChanged += reverseCheckBox_CheckedChanged;
            //
            // usosCheckBox
            //
            usosCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            usosCheckBox.AutoSize = true;
            usosCheckBox.Margin = new System.Windows.Forms.Padding(3);
            usosCheckBox.Name = "usosCheckBox";
            usosCheckBox.TabIndex = 12;
            usosCheckBox.Text = "Unshift On Space";
            usosCheckBox.CheckedChanged += usosCheckBox_CheckedChanged;
            //
            // squelchCheckBox
            //
            squelchCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            squelchCheckBox.AutoSize = true;
            squelchCheckBox.Margin = new System.Windows.Forms.Padding(3);
            squelchCheckBox.Name = "squelchCheckBox";
            squelchCheckBox.TabIndex = 13;
            squelchCheckBox.Text = "Squelch";
            squelchCheckBox.CheckedChanged += squelchCheckBox_CheckedChanged;
            //
            // spectrumGraph
            //
            spectrumGraph.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(spectrumGraph, 2);
            spectrumGraph.Margin = new System.Windows.Forms.Padding(3);
            spectrumGraph.Name = "spectrumGraph";
            spectrumGraph.TabIndex = 13;
            spectrumGraph.FrequencyClicked += spectrumGraph_FrequencyClicked;
            //
            // messageTextBox
            //
            messageTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(messageTextBox, 2);
            messageTextBox.Font = new System.Drawing.Font("Consolas", 11F);
            messageTextBox.Margin = new System.Windows.Forms.Padding(3);
            messageTextBox.Name = "messageTextBox";
            messageTextBox.TabIndex = 14;
            //
            // messagesCheckBox
            //
            messagesCheckBox.Appearance = System.Windows.Forms.Appearance.Button;
            messagesCheckBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            messagesCheckBox.FlatAppearance.BorderSize = 0;
            messagesCheckBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            messagesCheckBox.Margin = new System.Windows.Forms.Padding(3);
            messagesCheckBox.Name = "messagesCheckBox";
            messagesCheckBox.Size = new System.Drawing.Size(40, 40);
            messagesCheckBox.TabIndex = 0;
            messagesCheckBox.Text = "";
            messagesCheckBox.CheckedChanged += messagesCheckBox_CheckedChanged;
            //
            // clearButton
            //
            clearButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            clearButton.FlatAppearance.BorderSize = 0;
            clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearButton.Margin = new System.Windows.Forms.Padding(3);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(40, 40);
            clearButton.TabIndex = 1;
            clearButton.Text = "";
            clearButton.Click += clearButton_Click;
            //
            // togglesTableLayoutPanel
            //
            togglesTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            togglesTableLayoutPanel.AutoSize = true;
            togglesTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            togglesTableLayoutPanel.ColumnCount = 2;
            togglesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            togglesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            togglesTableLayoutPanel.Controls.Add(messagesCheckBox, 0, 0);
            togglesTableLayoutPanel.Controls.Add(clearButton, 1, 0);
            mainTableLayoutPanel.SetColumnSpan(togglesTableLayoutPanel, 2);
            togglesTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            togglesTableLayoutPanel.Name = "togglesTableLayoutPanel";
            togglesTableLayoutPanel.RowCount = 1;
            togglesTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            togglesTableLayoutPanel.TabIndex = 15;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(statusLabel, 1, 0);
            mainTableLayoutPanel.Controls.Add(presetLabel, 0, 1);
            mainTableLayoutPanel.Controls.Add(presetComboBox, 1, 1);
            mainTableLayoutPanel.Controls.Add(shiftLabel, 0, 2);
            mainTableLayoutPanel.Controls.Add(shiftNumericUpDown, 1, 2);
            mainTableLayoutPanel.Controls.Add(speedLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(speedNumericUpDown, 1, 3);
            mainTableLayoutPanel.Controls.Add(centerLabel, 0, 4);
            mainTableLayoutPanel.Controls.Add(centerNumericUpDown, 1, 4);
            mainTableLayoutPanel.Controls.Add(afcCheckBox, 0, 5);
            mainTableLayoutPanel.Controls.Add(reverseCheckBox, 1, 5);
            mainTableLayoutPanel.Controls.Add(usosCheckBox, 0, 6);
            mainTableLayoutPanel.Controls.Add(squelchCheckBox, 1, 6);
            mainTableLayoutPanel.Controls.Add(spectrumGraph, 0, 7);
            mainTableLayoutPanel.Controls.Add(messageTextBox, 0, 8);
            mainTableLayoutPanel.Controls.Add(togglesTableLayoutPanel, 0, 9);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 10;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(300, 600);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(300, 600);
            ((System.ComponentModel.ISupportInitialize)shiftNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)speedNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)centerNumericUpDown).EndInit();
            togglesTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.CheckBox enableCheckBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label presetLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox presetComboBox;
        private System.Windows.Forms.Label shiftLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown shiftNumericUpDown;
        private System.Windows.Forms.Label speedLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown speedNumericUpDown;
        private System.Windows.Forms.Label centerLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown centerNumericUpDown;
        private System.Windows.Forms.CheckBox afcCheckBox;
        private System.Windows.Forms.CheckBox reverseCheckBox;
        private System.Windows.Forms.CheckBox usosCheckBox;
        private System.Windows.Forms.CheckBox squelchCheckBox;
        private SDRSharp.RTTY.SpectrumGraph spectrumGraph;
        private SDRSharp.RTTY.MessageTextBox messageTextBox;
        private System.Windows.Forms.CheckBox messagesCheckBox;
        private System.Windows.Forms.Button clearButton;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel togglesTableLayoutPanel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
