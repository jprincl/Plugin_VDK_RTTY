using SDRSharp.Common;
using SDRSharp.PanView;
using SDRSharp.Radio;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace SDRSharp.RTTY
{
    public class FrequencyClickedEventArgs : EventArgs
    {
        public FrequencyClickedEventArgs(double offset)
        {
            Offset = offset;
        }

        // Hz from the VFO frequency.
        public double Offset { get; }
    }

    // Spectrum curve of the decoder input with the mark and space frequencies, drawn off the UI thread
    // (docs\05-ui.md 5.8). A left click reports the frequency under the pointer.
    public unsafe class SpectrumGraph : Control, ISpectrumSink
    {
        private const int FramePeriod = 40; // ms: at most 25 frames per second
        private const int TextPadding = 3; // px around the text bands
        private const float GridStep = 10.0f; // dB
        private const float MinRange = 30.0f; // dB
        private const float Headroom = 5.0f; // dB above the peak and below the floor
        private const int MinLabelSpacing = 60; // px between frequency labels
        private static readonly double[] FrequencySteps = { 50, 100, 200, 250, 500, 1000, 2000, 2500, 5000 }; // Hz

        private readonly object _framelock = new object();
        private readonly object _bufferlock = new object();
        private readonly float[] _power = new float[SpectrumLine.Length];
        private System.Timers.Timer _timer;
        private NativeBitmap _frame;
        private NativeBitmap _background;
        private float[] _pixels = new float[0];
        private PointF[] _points = new PointF[0];
        private Font _font;
        private Color _backColor;
        private Color _foreColor;
        private Color _markColor;
        private Color _spaceColor;
        private double _sampleRate;
        private double _spanLow;
        private double _spanHigh;
        private double _markOffset;
        private double _spaceOffset;
        private bool _hasData;
        private double _drawnSpanLow;
        private double _drawnSpanHigh;
        private float _drawnTop;
        private float _drawnBottom;
        private Rectangle _plot;
        private volatile bool _performIsNeeded;
        private volatile bool _backgroundIsNeeded = true;

        public event EventHandler<FrequencyClickedEventArgs> FrequencyClicked;

        public SpectrumGraph()
        {
            SetStyle(ControlStyles.Opaque, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, false);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, false);
            SetStyle(ControlStyles.ResizeRedraw, false);
            UpdateStyles();
            Cursor = Cursors.Cross;
            _timer = new System.Timers.Timer();
            _timer.Interval = FramePeriod;
            _timer.Elapsed += timer_Elapsed;
        }

        // Worker thread: copy and flag, nothing drawn here.
        public void AddLine(SpectrumLine line)
        {
            lock (_bufferlock)
            {
                Array.Copy(line.Power, _power, SpectrumLine.Length);
                _sampleRate = line.SampleRate;
                _spanLow = line.SpanLow;
                _spanHigh = line.SpanHigh;
                _markOffset = line.MarkOffset;
                _spaceOffset = line.SpaceOffset;
                _hasData = true;
            }
            _performIsNeeded = true;
        }

        // UI thread, at creation and on "ThemeIsDark".
        public void SetColors(Color backColor, Color foreColor, Color markColor, Color spaceColor)
        {
            lock (_framelock)
            {
                _backColor = backColor;
                _foreColor = foreColor;
                _markColor = markColor;
                _spaceColor = spaceColor;
            }
            _backgroundIsNeeded = true;
            _performIsNeeded = true;
        }

        private void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!_performIsNeeded)
            {
                return;
            }
            if (!Monitor.TryEnter(_framelock))
            {
                return;
            }
            try
            {
                if (_frame == null)
                {
                    return;
                }
                _performIsNeeded = false;
                DrawFrame();
                _frame.Graphics.Flush();
                _frame.Render(0, 0);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RTTY spectrum frame skipped: " + ex.Message);
            }
            finally
            {
                Monitor.Exit(_framelock);
            }
        }

        // Under _framelock. Reads the data without _bufferlock: a torn frame is fixed by the next one.
        private void DrawFrame()
        {
            var plotWidth = _plot.Width;
            if (!_hasData || plotWidth < 2 || _plot.Height < 2 || _spanHigh <= _spanLow || _sampleRate <= 0.0)
            {
                if (_backgroundIsNeeded)
                {
                    _backgroundIsNeeded = false;
                    DrawBackground(0.0, 0.0, 0.0f, 0.0f);
                }
                _frame.CopyFrom(_background, 0, 0);
                return;
            }

            var spanLow = _spanLow;
            var spanHigh = _spanHigh;
            var span = spanHigh - spanLow;
            var zoom = (float)(_sampleRate / span);
            var offset = (float)((spanLow + spanHigh) * 0.5 / _sampleRate);
            fixed (float* powerPtr = _power)
            {
                fixed (float* pixelsPtr = _pixels)
                {
                    Fourier.SmoothMaxCopy(powerPtr, pixelsPtr, SpectrumLine.Length, plotWidth, zoom, offset);
                }
            }

            var peak = float.MinValue;
            var floor = float.MaxValue;
            for (var i = 0; i < plotWidth; i++)
            {
                var value = _pixels[i];
                if (value < SharpConstants.SpectrumNoValue + 100)
                {
                    continue;
                }
                if (value > peak)
                {
                    peak = value;
                }
                if (value < floor)
                {
                    floor = value;
                }
            }
            if (peak < floor)
            {
                peak = 0.0f;
                floor = -MinRange;
            }
            var top = (float)Math.Ceiling((peak + Headroom) / GridStep) * GridStep;
            var bottom = (float)Math.Floor((floor - Headroom) / GridStep) * GridStep;
            if (top - bottom < MinRange)
            {
                bottom = top - MinRange;
            }

            if (_backgroundIsNeeded || spanLow != _drawnSpanLow || spanHigh != _drawnSpanHigh || top != _drawnTop || bottom != _drawnBottom)
            {
                _backgroundIsNeeded = false;
                DrawBackground(spanLow, spanHigh, top, bottom);
            }
            _frame.CopyFrom(_background, 0, 0);

            var graphics = _frame.Graphics;
            var scale = _plot.Height / (top - bottom);
            for (var i = 0; i < plotWidth; i++)
            {
                var value = _pixels[i];
                if (value < bottom)
                {
                    value = bottom;
                }
                _points[i] = new PointF(_plot.Left + i, _plot.Bottom - (value - bottom) * scale);
            }
            using (var pen = new Pen(_foreColor))
            {
                graphics.DrawLines(pen, _points);
            }

            DrawMarker(graphics, _spaceOffset, _spaceColor, "S", spanLow, span);
            DrawMarker(graphics, _markOffset, _markColor, "M", spanLow, span);
        }

        private void DrawMarker(Graphics graphics, double frequency, Color color, string label, double spanLow, double span)
        {
            var x = (float)(_plot.Left + (frequency - spanLow) / span * _plot.Width);
            if (x < _plot.Left || x > _plot.Right)
            {
                return;
            }
            using (var pen = new Pen(color))
            {
                graphics.DrawLine(pen, x, _plot.Top, x, _plot.Bottom);
            }
            using (var brush = new SolidBrush(color))
            {
                var size = graphics.MeasureString(label, _font);
                graphics.DrawString(label, _font, brush, x - size.Width * 0.5f, _plot.Top - size.Height - 1);
            }
        }

        // Under _framelock: the panel colour, the dB grid with its labels in the left band, the frequency labels in
        // the bottom band, the marker letters' band at the top.
        private void DrawBackground(double spanLow, double spanHigh, float top, float bottom)
        {
            _drawnSpanLow = spanLow;
            _drawnSpanHigh = spanHigh;
            _drawnTop = top;
            _drawnBottom = bottom;

            var graphics = _background.Graphics;
            using (var backBrush = new SolidBrush(_backColor))
            {
                graphics.FillRectangle(backBrush, 0, 0, _background.Width, _background.Height);
            }
            if (spanHigh <= spanLow || top <= bottom || _plot.Width < 2 || _plot.Height < 2)
            {
                return;
            }

            using (var textBrush = new SolidBrush(_foreColor))
            {
                using (var gridPen = new Pen(Color.FromArgb(50, _foreColor)))
                {
                    var scale = _plot.Height / (top - bottom);
                    var labelTop = float.MaxValue;
                    for (var level = bottom; level <= top; level += GridStep)
                    {
                        var y = _plot.Bottom - (level - bottom) * scale;
                        graphics.DrawLine(gridPen, _plot.Left, y, _plot.Right, y);
                        var text = level.ToString("0") + " dB";
                        var size = graphics.MeasureString(text, _font);
                        var textY = Math.Min(y - size.Height * 0.5f, _plot.Bottom - size.Height);
                        if (textY + size.Height <= labelTop)
                        {
                            graphics.DrawString(text, _font, textBrush, _plot.Left - size.Width - TextPadding, textY);
                            labelTop = textY;
                        }
                    }

                    var span = spanHigh - spanLow;
                    var step = FrequencySteps[FrequencySteps.Length - 1];
                    for (var i = 0; i < FrequencySteps.Length; i++)
                    {
                        if (FrequencySteps[i] / span * _plot.Width >= MinLabelSpacing)
                        {
                            step = FrequencySteps[i];
                            break;
                        }
                    }
                    var first = Math.Ceiling(spanLow / step) * step;
                    for (var frequency = first; frequency <= spanHigh; frequency += step)
                    {
                        var x = (float)(_plot.Left + (frequency - spanLow) / span * _plot.Width);
                        graphics.DrawLine(gridPen, x, _plot.Top, x, _plot.Bottom);
                        var text = frequency.ToString("0");
                        var size = graphics.MeasureString(text, _font);
                        var textX = Math.Min(Math.Max(x - size.Width * 0.5f, _plot.Left), _background.Width - size.Width);
                        graphics.DrawString(text, _font, textBrush, textX, _plot.Bottom + TextPadding);
                    }
                }

                var hzSize = graphics.MeasureString("Hz", _font);
                graphics.DrawString("Hz", _font, textBrush, _plot.Left - hzSize.Width - TextPadding, _plot.Bottom + TextPadding);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            var plot = _plot;
            var spanLow = _drawnSpanLow;
            var spanHigh = _drawnSpanHigh;
            if (plot.Width < 2 || spanHigh <= spanLow || e.X < plot.Left || e.X > plot.Right)
            {
                return;
            }
            var offset = spanLow + (double)(e.X - plot.Left) / plot.Width * (spanHigh - spanLow);
            var handler = FrequencyClicked;
            if (handler != null)
            {
                handler(this, new FrequencyClickedEventArgs(offset));
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CreateBitmaps();
            _timer.Enabled = true;
        }

        protected override void OnResize(EventArgs e)
        {
            CreateBitmaps();
            base.OnResize(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            CreateBitmaps();
            base.OnFontChanged(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            lock (_framelock)
            {
                DisposeBitmaps();
            }
            base.OnHandleDestroyed(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            _performIsNeeded = true;
        }

        private void CreateBitmaps()
        {
            lock (_framelock)
            {
                DisposeBitmaps();
                _font = Font;
                if (IsHandleCreated && ClientSize.Width > 0 && ClientSize.Height > 0)
                {
                    _frame = new NativeBitmap(this);
                    _background = new NativeBitmap(this);

                    var textSize = TextRenderer.MeasureText("-000 dB", _font);
                    var left = textSize.Width + 2 * TextPadding;
                    var top = textSize.Height + TextPadding;
                    var bottom = textSize.Height + 2 * TextPadding;
                    var right = textSize.Width / 2;
                    var width = Math.Max(ClientSize.Width - left - right, 0);
                    var height = Math.Max(ClientSize.Height - top - bottom, 0);
                    _plot = new Rectangle(left, top, width, height);
                    _pixels = new float[width];
                    _points = new PointF[width];

                    _backgroundIsNeeded = true;
                    _performIsNeeded = true;
                }
            }
        }

        // Under _framelock.
        private void DisposeBitmaps()
        {
            if (_frame != null)
            {
                _frame.Dispose();
                _frame = null;
            }
            if (_background != null)
            {
                _background.Dispose();
                _background = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _timer != null)
            {
                _timer.Elapsed -= timer_Elapsed;
                _timer.Dispose();
                _timer = null;
            }
            lock (_framelock)
            {
                DisposeBitmaps();
            }
            base.Dispose(disposing);
        }
    }
}
