using System;
using System.Text;
using System.Windows.Forms;

namespace SDRSharp.RTTY
{
    public class TextAddedEventArgs : EventArgs
    {
        public TextAddedEventArgs(string text)
        {
            Text = text;
        }

        public string Text { get; }
    }

    // The decoded text, read from the processor every RefreshInterval on the UI thread, kept up to MaxLength
    // characters and passed to every view. Line ends become CR LF; a received CR alone is dropped (teletype CR CR LF).
    public class MessageLog : IDisposable
    {
        public const int MaxLength = 65536; // characters

        private const int RefreshInterval = 500; // ms

        private readonly RTTYProcessor _processor;
        private readonly byte[] _readBuffer = new byte[4096];
        private readonly StringBuilder _text = new StringBuilder();
        private readonly StringBuilder _added = new StringBuilder();
        private Timer _timer;

        public event EventHandler<TextAddedEventArgs> TextAdded;

        public event EventHandler Cleared;

        public MessageLog(RTTYProcessor processor)
        {
            _processor = processor;
            _timer = new Timer();
            _timer.Interval = RefreshInterval;
            _timer.Tick += timer_Tick;
        }

        public bool Enabled
        {
            get { return _timer.Enabled; }
            set
            {
                _timer.Enabled = value;
            }
        }

        public string Text => _text.ToString();

        // Empties the log and every view.
        public void Clear()
        {
            _text.Clear();

            var handler = Cleared;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if (!_processor.Enabled)
            {
                return;
            }

            _added.Clear();
            while (true)
            {
                var count = _processor.ReadText(_readBuffer);
                if (count <= 0)
                {
                    break;
                }
                for (var i = 0; i < count; i++)
                {
                    var c = (char)_readBuffer[i];
                    if (c == '\n')
                    {
                        _added.Append("\r\n");
                    }
                    else if (c != '\r')
                    {
                        _added.Append(c);
                    }
                }
            }
            if (_added.Length == 0)
            {
                return;
            }

            var added = _added.ToString();
            _text.Append(added);
            if (_text.Length > MaxLength)
            {
                _text.Remove(0, _text.Length - MaxLength / 2);
            }

            var handler = TextAdded;
            if (handler != null)
            {
                handler(this, new TextAddedEventArgs(added));
            }
        }

        public void Dispose()
        {
            if (_timer != null)
            {
                _timer.Enabled = false;
                _timer.Dispose();
                _timer = null;
            }
        }
    }
}
