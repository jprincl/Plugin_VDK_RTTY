using SDRSharp.Common;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SDRSharp.RTTY
{
    // Front panel: the decoded text in its own docked window.
    public partial class MessagesPanel : UserControl
    {
        private MessageLog _messageLog;
        private ISharpControl _control;
        private Bitmap _clearIcon;
        private Bitmap _clearDarkIcon;

        public MessagesPanel(MessageLog messageLog, ISharpControl control)
        {
            _messageLog = messageLog;
            _control = control;

            InitializeComponent();

            Text = "RTTY Messages";
            Visible = false;

            _clearIcon = IconLoader.Load("clear.png");
            _clearDarkIcon = IconLoader.Load("clear_dark.png");
            toolTip.SetToolTip(clearButton, "Clear the messages");

            messageTextBox.SetText(_messageLog.Text);
            _messageLog.TextAdded += messageLog_TextAdded;
            _messageLog.Cleared += messageLog_Cleared;
            _control.PropertyChanged += control_PropertyChanged;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            clearButton.BackgroundImage = _control.ThemeIsDark ? _clearDarkIcon : _clearIcon;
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
    }
}
