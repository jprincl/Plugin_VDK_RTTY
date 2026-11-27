using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.RTTY
{
    public partial class ProcessorPanel : UserControl
    {
        private const int NoInputTimeout = 1000; // ms without a buffer from the host

        // Common shift / speed pairs (Hz, Bd); the last combo item is "Custom".
        private static readonly double[] PresetShifts = { 170, 170, 170, 425, 450, 850, 850 };
        private static readonly double[] PresetBaudRates = { 45.45, 50, 75, 50, 50, 50, 75 };

        private RTTYProcessor _processor;
        private ISharpControl _control;
        private MessageLog _messageLog;
        private MessagesPanel _messagesPanel;
        private Bitmap _messagesIcon;
        private Bitmap _messagesDarkIcon;
        private Bitmap _clearIcon;
        private Bitmap _clearDarkIcon;
        private bool _applyingPreset;

        public ProcessorPanel(RTTYProcessor processor, ISharpControl control, MessageLog messageLog, MessagesPanel messagesPanel)
        {
            _processor = processor;
            _control = control;
            _messageLog = messageLog;
            _messagesPanel = messagesPanel;

            InitializeComponent();

            for (var i = 0; i < PresetShifts.Length; i++)
            {
                presetComboBox.Items.Add(PresetShifts[i].ToString("0") + " Hz / " + PresetBaudRates[i].ToString("0.##") + " Bd");
            }
            presetComboBox.Items.Add("Custom");

            shiftNumericUpDown.Maximum = (decimal)RTTYProcessor.MaxShift;
            shiftNumericUpDown.Minimum = (decimal)RTTYProcessor.MinShift;
            speedNumericUpDown.Maximum = (decimal)RTTYProcessor.MaxBaudRate;
            speedNumericUpDown.Minimum = (decimal)RTTYProcessor.MinBaudRate;
            centerNumericUpDown.Maximum = (decimal)RTTYProcessor.MaxCenterOffset;
            centerNumericUpDown.Minimum = (decimal)-RTTYProcessor.MaxCenterOffset;

            _messagesIcon = IconLoader.Load("messages.png");
            _messagesDarkIcon = IconLoader.Load("messages_dark.png");
            _clearIcon = IconLoader.Load("clear.png");
            _clearDarkIcon = IconLoader.Load("clear_dark.png");
            toolTip.SetToolTip(clearButton, "Clear the messages");
            toolTip.SetToolTip(messagesCheckBox, "Show / hide the messages window");
            toolTip.SetToolTip(spectrumGraph, "Click to centre the decoder on that frequency");

            enableCheckBox.Checked = _processor.Enabled;
            shiftNumericUpDown.Value = ClampValue(shiftNumericUpDown, _processor.Shift);
            speedNumericUpDown.Value = ClampValue(speedNumericUpDown, _processor.BaudRate);
            centerNumericUpDown.Value = ClampValue(centerNumericUpDown, Math.Round(_processor.CenterOffset));
            afcCheckBox.Checked = _processor.AFC;
            reverseCheckBox.Checked = _processor.Reverse;
            usosCheckBox.Checked = _processor.UnshiftOnSpace;
            squelchCheckBox.Checked = _processor.Squelch;
            messageTextBox.SetText(_messageLog.Text);

            enableCheckBox_ValueChanged(null, null);
            shiftNumericUpDown_ValueChanged(null, null);
            speedNumericUpDown_ValueChanged(null, null);
            centerNumericUpDown_ValueChanged(null, null);
            afcCheckBox_CheckedChanged(null, null);
            reverseCheckBox_CheckedChanged(null, null);
            usosCheckBox_CheckedChanged(null, null);
            squelchCheckBox_CheckedChanged(null, null);

            _processor.SpectrumSink = spectrumGraph;
            _messageLog.TextAdded += messageLog_TextAdded;
            _messageLog.Cleared += messageLog_Cleared;
            _messagesPanel.VisibleChanged += messagesPanel_VisibleChanged;
            _control.PropertyChanged += control_PropertyChanged;
            messagesPanel_VisibleChanged(null, null);
            ApplyTheme();
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        private static decimal ClampValue(NumericUpDown numericUpDown, double value)
        {
            return Math.Min(Math.Max((decimal)value, numericUpDown.Minimum), numericUpDown.Maximum);
        }


        private void ApplyTheme()
        {
            var dark = _control.ThemeIsDark;
            messagesCheckBox.BackgroundImage = dark ? _messagesDarkIcon : _messagesIcon;
            messagesCheckBox.FlatAppearance.CheckedBackColor = dark ? ThemeService.DarkButtonColor : ThemeService.LightButtonColor;
            clearButton.BackgroundImage = dark ? _clearDarkIcon : _clearIcon;
            var markColor = dark ? Color.Orange : Color.OrangeRed;
            var spaceColor = dark ? Color.DeepSkyBlue : Color.Blue;
            spectrumGraph.SetColors(ThemeService.GetDisplayedBackColor(spectrumGraph, _control.ThemeBackColor), _control.ThemeForeColor, markColor, spaceColor);
        }

        private void SelectMatchingPreset()
        {
            var index = PresetShifts.Length;
            for (var i = 0; i < PresetShifts.Length; i++)
            {
                if (Math.Abs(PresetShifts[i] - _processor.Shift) < 0.005 && Math.Abs(PresetBaudRates[i] - _processor.BaudRate) < 0.005)
                {
                    index = i;
                    break;
                }
            }
            presetComboBox.SelectedIndexChanged -= presetComboBox_SelectedIndexChanged;
            presetComboBox.SelectedIndex = index;
            presetComboBox.SelectedIndexChanged += presetComboBox_SelectedIndexChanged;
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    ApplyTheme();
                    break;
            }
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            _processor.Enabled = enableCheckBox.Checked;
            _messageLog.Enabled = enableCheckBox.Checked;
            refreshTimer.Enabled = enableCheckBox.Checked;
            refreshTimer_Tick(null, null);
        }

        private void presetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var index = presetComboBox.SelectedIndex;
            if (index < 0 || index >= PresetShifts.Length)
            {
                return;
            }
            _applyingPreset = true;
            shiftNumericUpDown.Value = ClampValue(shiftNumericUpDown, PresetShifts[index]);
            speedNumericUpDown.Value = ClampValue(speedNumericUpDown, PresetBaudRates[index]);
            _applyingPreset = false;
        }

        private void shiftNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.Shift = (double)shiftNumericUpDown.Value;
            if (!_applyingPreset)
            {
                SelectMatchingPreset();
            }
        }

        private void speedNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.BaudRate = (double)speedNumericUpDown.Value;
            if (!_applyingPreset)
            {
                SelectMatchingPreset();
            }
        }

        private void centerNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.CenterOffset = (double)centerNumericUpDown.Value;
        }

        private void afcCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.AFC = afcCheckBox.Checked;
        }

        private void reverseCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.Reverse = reverseCheckBox.Checked;
        }

        private void usosCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.UnshiftOnSpace = usosCheckBox.Checked;
        }

        private void squelchCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.Squelch = squelchCheckBox.Checked;
        }

        private void spectrumGraph_FrequencyClicked(object sender, FrequencyClickedEventArgs e)
        {
            centerNumericUpDown.Value = ClampValue(centerNumericUpDown, Math.Round(e.Offset));
        }

        private void messagesCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _messagesPanel.Visible = messagesCheckBox.Checked;
        }

        private void messagesPanel_VisibleChanged(object sender, EventArgs e)
        {
            messagesCheckBox.CheckedChanged -= messagesCheckBox_CheckedChanged;
            messagesCheckBox.Checked = _messagesPanel.Visible;
            messagesCheckBox.CheckedChanged += messagesCheckBox_CheckedChanged;
        }

        private void messageLog_TextAdded(object sender, TextAddedEventArgs e)
        {
            messageTextBox.AppendMessage(e.Text);
        }

        private void messageLog_Cleared(object sender, EventArgs e)
        {
            messageTextBox.SetText("");
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            _messageLog.Clear();
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!_processor.Enabled)
            {
                var failure = _processor.Failure;
                statusLabel.Text = failure != null ? "Failed: " + failure : "Off";
                return;
            }

            if (Environment.TickCount64 - _processor.LastInputTime > NoInputTimeout)
            {
                statusLabel.Text = "No input";
            }
            else
            {
                var state = _processor.Squelch && !_processor.SquelchIsOpen ? "Squelch closed" : "Decoding";
                statusLabel.Text = state + ", tones " + _processor.ToneRatio.ToString("0.0") + " dB";
            }

            if (!centerNumericUpDown.Focused)
            {
                var center = ClampValue(centerNumericUpDown, Math.Round(_processor.CenterOffset));
                if (centerNumericUpDown.Value != center)
                {
                    centerNumericUpDown.ValueChanged -= centerNumericUpDown_ValueChanged;
                    centerNumericUpDown.Value = center;
                    centerNumericUpDown.ValueChanged += centerNumericUpDown_ValueChanged;
                }
            }
        }
    }
}
