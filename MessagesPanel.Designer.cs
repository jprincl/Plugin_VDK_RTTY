namespace SDRSharp.RTTY
{
    partial class MessagesPanel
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
            messageTextBox = new SDRSharp.RTTY.MessageTextBox();
            clearButton = new System.Windows.Forms.Button();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            toolTip = new System.Windows.Forms.ToolTip(components);
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // messageTextBox
            //
            messageTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            messageTextBox.Font = new System.Drawing.Font("Consolas", 11F);
            messageTextBox.Location = new System.Drawing.Point(3, 3);
            messageTextBox.Margin = new System.Windows.Forms.Padding(3);
            messageTextBox.Name = "messageTextBox";
            messageTextBox.Size = new System.Drawing.Size(394, 98);
            messageTextBox.TabIndex = 0;
            //
            // clearButton
            //
            clearButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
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
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.ColumnCount = 1;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(messageTextBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(clearButton, 0, 1);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 2;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(400, 150);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // MessagesPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "MessagesPanel";
            Size = new System.Drawing.Size(400, 150);
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SDRSharp.RTTY.MessageTextBox messageTextBox;
        private System.Windows.Forms.Button clearButton;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
