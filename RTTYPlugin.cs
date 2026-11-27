using SDRSharp.Common;
using SDRSharp.Radio;
using System.ComponentModel;
using System.Windows.Forms;

namespace SDRSharp.RTTY
{
    public class RTTYPlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private ISharpControl _control;
        private RTTYProcessor _processor;
        private MessageLog _messageLog;
        private MessagesPanel _messagesPanel;
        private ProcessorPanel _configGui;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "RTTY Decoder";

        public string Category => SharpConstants.CategoryNameFFT;

        public string MenuItemName => "RTTY Decoder";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            _processor = new RTTYProcessor();
            _processor.Shift = Utils.GetDoubleSetting("plugin.rtty.shift", 170);
            _processor.BaudRate = Utils.GetDoubleSetting("plugin.rtty.baudRate", 45.45);
            _processor.CenterOffset = Utils.GetDoubleSetting("plugin.rtty.centerOffset", 1000);
            _processor.AFC = Utils.GetBooleanSetting("plugin.rtty.afc", true);
            _processor.Reverse = Utils.GetBooleanSetting("plugin.rtty.reverse");
            _processor.UnshiftOnSpace = Utils.GetBooleanSetting("plugin.rtty.unshiftOnSpace");
            _processor.Squelch = Utils.GetBooleanSetting("plugin.rtty.squelch");
            _processor.DetectorType = _control.DetectorType;
            _processor.FilterBandwidth = _control.FilterBandwidth;

            _control.RegisterStreamHook(_processor, ProcessorType.DecimatedAndFilteredIQ);
            _control.PropertyChanged += control_PropertyChanged;

            _messageLog = new MessageLog(_processor);
            _messagesPanel = new MessagesPanel(_messageLog, _control);
            _control.RegisterFrontControl(_messagesPanel, PluginPosition.Bottom);

            _processor.Enabled = Utils.GetBooleanSetting("plugin.rtty.enabled");
            _messageLog.Enabled = _processor.Enabled;
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.rtty.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.rtty.shift", _processor.Shift);
            Utils.SaveSetting("plugin.rtty.baudRate", _processor.BaudRate);
            Utils.SaveSetting("plugin.rtty.centerOffset", _processor.CenterOffset);
            Utils.SaveSetting("plugin.rtty.afc", _processor.AFC);
            Utils.SaveSetting("plugin.rtty.reverse", _processor.Reverse);
            Utils.SaveSetting("plugin.rtty.unshiftOnSpace", _processor.UnshiftOnSpace);
            Utils.SaveSetting("plugin.rtty.squelch", _processor.Squelch);

            _processor.Enabled = false;
            _messageLog.Enabled = false;
            if (_configGui != null)
            {
                _configGui.StopRefresh();
            }

            _messageLog.Dispose();
            _processor.Dispose();
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor, _control, _messageLog, _messagesPanel);
            }
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "DetectorType":
                    _processor.DetectorType = _control.DetectorType;
                    _processor.FilterBandwidth = _control.FilterBandwidth;
                    break;

                case "FilterBandwidth":
                    _processor.FilterBandwidth = _control.FilterBandwidth;
                    break;
            }
        }
    }
}
