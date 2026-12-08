//=================================================================
// FCDppform.cs
//=================================================================
// FCDpp is derived from the FUNcube Dongle Pro Plus plugin of SDR#
// under the MIT license.
//
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and extension to PowerSDR by Flexradio Systems
// and PowerSDR/IF by Scott McClements, WU2X, Chad Gatesman, W1CEG'
// Copyright (C) 2011-2018 Pete Connors, G4PLZ
//
//=================================================================

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace NaP3
{
        #region Public Enums

    public enum RFFilter
    {
        TRFE_0_4,
        TRFE_4_8,
        TRFE_8_16,
        TRFE_16_32,
        TRFE_32_75,
        TRFE_75_125,
        TRFE_125_250,
        TRFE_145,
        TRFE_410_875,
        TRFE_435,
        TRFE_875_2000
    }

    #endregion

    /// <summary>
	/// Summary description for FCDppForm.
	/// </summary>
	public class FCDppForm : System.Windows.Forms.Form
	{

        #region Variable Declaration

        private Setup setup;
        private Console console;

        private const byte FCD_HID_CMD_QUERY            = 1; // Returns string with "FCDAPP version"

        private const byte FCD_HID_CMD_SETfrequency     = 100; // Send with 3 byte unsigned little endian frequency in kHz.
        private const byte FCD_HID_CMD_SETfrequency_HZ  = 101; // Send with 4 byte unsigned little endian frequency in Hz, returns with actual frequency set in Hz
        private const byte FCD_HID_CMD_GETfrequency_HZ  = 102; // Returns 4 byte unsigned little endian frequency in Hz.

        private const byte FCD_HID_CMD_SET_LNA_GAIN     = 110; // Send one byte, 1 on, 0 off
        private const byte FCD_HID_CMD_SET_RF_FILTER    = 113; // Send one byte enum, see TUNERRFFILTERENUM
        private const byte FCD_HID_CMD_SET_MIXER_GAIN   = 114; // Send one byte, 1 on, 0 off
        private const byte FCD_HID_CMD_SET_IF_GAIN      = 117; // Send one byte value, valid value 0 to 59 (dB)
        private const byte FCD_HID_CMD_SET_IF_FILTER    = 122; // Send one byte enum, see TUNERIFFILTERENUM
        private const byte FCD_HID_CMD_SET_BIAS_TEE     = 126; // Send one byte, 1 on, 0 off

        private const byte FCD_HID_CMD_GET_LNA_GAIN     = 150; // Returns one byte, 1 on, 0 off
        private const byte FCD_HID_CMD_GET_RF_FILTER    = 153; // Returns one byte enum, see TUNERRFFILTERENUM
        private const byte FCD_HID_CMD_GET_MIXER_GAIN   = 154; // Returns one byte, 1 on, 0 off
        private const byte FCD_HID_CMD_GET_IF_GAIN      = 157; // Returns one byte value, valid value 0 to 59 (dB)
        private const byte FCD_HID_CMD_GET_IF_FILTER    = 162; // Returns one byte enum, see TUNERIFFILTERENUM
        private const byte FCD_HID_CMD_GET_BIAS_TEE     = 166; // Returns one byte, 1 on, 0 off

        private const byte FCD_RESET                    = 255; // Reset to bootloader

        private const int FCDppMaxIFGain                = 59; // not that we will ever use any
        private const string FCDPlusVidPid              = "Vid_04d8&Pid_fb31"; // the FCDpp usb id

        private bool updating;

        private System.Windows.Forms.ToolTip toolTip1;
        private NumericUpDownTS udFrequencyCorrection;
        private NumericUpDownTS udFrequency;
        private ComboBoxTS comboRFfilter;
        private NumericUpDownTS udIFGain;
        private CheckBoxTS chkLNAEnable;
        private CheckBoxTS chkMixerGainEnable;
        private Label lblRFFilter;
        private Label lblIFGain;
        private Label lblFrequencyCorrection;
        private Label lblFrequency;
        private Timer refreshTimer;
        private ButtonTS btnDefault;
		private System.ComponentModel.IContainer components;

		#endregion

		#region Constructor and Destructor

        public FCDppForm(Setup s, Console c)
        {
			InitializeComponent();
			setup = s;
            console = c;
            if(!(SetBiasTeeState(false)))
                return;
            Common.RestoreForm(this, "FCDppForm", false);
            Frequency = (long)udFrequency.Value;
            FrequencyCorrection = (double)udFrequencyCorrection.Value;
            LNAEnabled = chkLNAEnable.Checked;
            MixerGainEnabled = chkMixerGainEnable.Checked;
            IFGain = (int)udIFGain.Value;
        }

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#endregion

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FCDppForm));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.udIFGain = new System.Windows.Forms.NumericUpDownTS();
            this.chkMixerGainEnable = new System.Windows.Forms.CheckBoxTS();
            this.chkLNAEnable = new System.Windows.Forms.CheckBoxTS();
            this.udFrequency = new System.Windows.Forms.NumericUpDownTS();
            this.udFrequencyCorrection = new System.Windows.Forms.NumericUpDownTS();
            this.comboRFfilter = new System.Windows.Forms.ComboBoxTS();
            this.lblRFFilter = new System.Windows.Forms.Label();
            this.lblIFGain = new System.Windows.Forms.Label();
            this.lblFrequencyCorrection = new System.Windows.Forms.Label();
            this.lblFrequency = new System.Windows.Forms.Label();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.btnDefault = new System.Windows.Forms.ButtonTS();
            ((System.ComponentModel.ISupportInitialize)(this.udIFGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFrequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFrequencyCorrection)).BeginInit();
            this.SuspendLayout();
            // 
            // udIFGain
            // 
            this.udIFGain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udIFGain.Location = new System.Drawing.Point(170, 127);
            this.udIFGain.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.udIFGain.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFGain.Name = "udIFGain";
            this.udIFGain.Size = new System.Drawing.Size(68, 20);
            this.udIFGain.TabIndex = 126;
            this.udIFGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFGain, "Just raises the noise floor.");
            this.udIFGain.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFGain.ValueChanged += new System.EventHandler(this.udIFGain_ValueChanged);
            // 
            // chkMixerGainEnable
            // 
            this.chkMixerGainEnable.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkMixerGainEnable.Checked = true;
            this.chkMixerGainEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMixerGainEnable.Image = null;
            this.chkMixerGainEnable.Location = new System.Drawing.Point(170, 72);
            this.chkMixerGainEnable.Name = "chkMixerGainEnable";
            this.chkMixerGainEnable.Size = new System.Drawing.Size(70, 32);
            this.chkMixerGainEnable.TabIndex = 125;
            this.chkMixerGainEnable.Text = "Mixer Gain";
            this.toolTip1.SetToolTip(this.chkMixerGainEnable, "Adds mixer gain, reduces noise floor\r\nbut also reduces dynamic range.");
            this.chkMixerGainEnable.UseVisualStyleBackColor = true;
            this.chkMixerGainEnable.CheckedChanged += new System.EventHandler(this.chkMixerGainEnable_CheckedChanged);
            // 
            // chkLNAEnable
            // 
            this.chkLNAEnable.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkLNAEnable.Checked = true;
            this.chkLNAEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLNAEnable.Image = null;
            this.chkLNAEnable.Location = new System.Drawing.Point(170, 16);
            this.chkLNAEnable.Name = "chkLNAEnable";
            this.chkLNAEnable.Size = new System.Drawing.Size(70, 32);
            this.chkLNAEnable.TabIndex = 124;
            this.chkLNAEnable.Text = "LNA Enable";
            this.toolTip1.SetToolTip(this.chkLNAEnable, "Adds front end gain and reduces noise floor.");
            this.chkLNAEnable.UseVisualStyleBackColor = true;
            this.chkLNAEnable.CheckedChanged += new System.EventHandler(this.chkLNAEnable_CheckedChanged);
            // 
            // udFrequency
            // 
            this.udFrequency.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFrequency.Location = new System.Drawing.Point(23, 28);
            this.udFrequency.Maximum = new decimal(new int[] {
            2050000000,
            0,
            0,
            0});
            this.udFrequency.Minimum = new decimal(new int[] {
            15000,
            0,
            0,
            0});
            this.udFrequency.Name = "udFrequency";
            this.udFrequency.Size = new System.Drawing.Size(120, 20);
            this.udFrequency.TabIndex = 127;
            this.udFrequency.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udFrequency, "Set to your rig IF minus the Global IF offset (e.g. 6kHz)\r\nto keep the \'dc hump\' " +
        "out of the way.");
            this.udFrequency.Value = new decimal(new int[] {
            8215000,
            0,
            0,
            0});
            this.udFrequency.ValueChanged += new System.EventHandler(this.udFrequency_ValueChanged);
            // 
            // udFrequencyCorrection
            // 
            this.udFrequencyCorrection.DecimalPlaces = 1;
            this.udFrequencyCorrection.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.udFrequencyCorrection.Location = new System.Drawing.Point(23, 84);
            this.udFrequencyCorrection.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udFrequencyCorrection.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.udFrequencyCorrection.Name = "udFrequencyCorrection";
            this.udFrequencyCorrection.Size = new System.Drawing.Size(120, 20);
            this.udFrequencyCorrection.TabIndex = 16;
            this.udFrequencyCorrection.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udFrequencyCorrection, "Set this once your rig has been calibrated");
            this.udFrequencyCorrection.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFrequencyCorrection.ValueChanged += new System.EventHandler(this.udFrequencyCorrection_ValueChanged);
            // 
            // comboRFfilter
            // 
            this.comboRFfilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRFfilter.Enabled = false;
            this.comboRFfilter.FormattingEnabled = true;
            this.comboRFfilter.Items.AddRange(new object[] {
            "150kHz-4MHz",
            "4MHz-8MHz",
            "8MHz-16MHz",
            "16MHz-32MHz",
            "32MHz-75MHz",
            "75MHz-125MHz",
            "125MHz-250MHz",
            "144MHz-146MHz",
            "420MHz-875MHz",
            "430MHz-440MHz",
            "875MHz-1900MHz"});
            this.comboRFfilter.Location = new System.Drawing.Point(23, 126);
            this.comboRFfilter.Name = "comboRFfilter";
            this.comboRFfilter.Size = new System.Drawing.Size(120, 21);
            this.comboRFfilter.TabIndex = 4;
            this.toolTip1.SetToolTip(this.comboRFfilter, "Lets you know the right RF filter for\r\nthe frequency has been selected.");
            // 
            // lblRFFilter
            // 
            this.lblRFFilter.AutoSize = true;
            this.lblRFFilter.Location = new System.Drawing.Point(53, 110);
            this.lblRFFilter.Name = "lblRFFilter";
            this.lblRFFilter.Size = new System.Drawing.Size(46, 13);
            this.lblRFFilter.TabIndex = 129;
            this.lblRFFilter.Text = "RF Filter";
            // 
            // lblIFGain
            // 
            this.lblIFGain.AutoSize = true;
            this.lblIFGain.Location = new System.Drawing.Point(184, 111);
            this.lblIFGain.Name = "lblIFGain";
            this.lblIFGain.Size = new System.Drawing.Size(41, 13);
            this.lblIFGain.TabIndex = 131;
            this.lblIFGain.Text = "IF Gain";
            // 
            // lblFrequencyCorrection
            // 
            this.lblFrequencyCorrection.AutoSize = true;
            this.lblFrequencyCorrection.BackColor = System.Drawing.Color.White;
            this.lblFrequencyCorrection.Location = new System.Drawing.Point(20, 65);
            this.lblFrequencyCorrection.Name = "lblFrequencyCorrection";
            this.lblFrequencyCorrection.Size = new System.Drawing.Size(136, 13);
            this.lblFrequencyCorrection.TabIndex = 132;
            this.lblFrequencyCorrection.Text = "Frequency correction (ppm)";
            // 
            // lblFrequency
            // 
            this.lblFrequency.AutoSize = true;
            this.lblFrequency.BackColor = System.Drawing.Color.White;
            this.lblFrequency.Location = new System.Drawing.Point(44, 9);
            this.lblFrequency.Name = "lblFrequency";
            this.lblFrequency.Size = new System.Drawing.Size(91, 13);
            this.lblFrequency.TabIndex = 132;
            this.lblFrequency.Text = "IF Frequency (Hz)";
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 1000;
            this.refreshTimer.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnDefault
            // 
            this.btnDefault.Image = null;
            this.btnDefault.Location = new System.Drawing.Point(23, 175);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(60, 23);
            this.btnDefault.TabIndex = 133;
            this.btnDefault.Text = "Reset";
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // FCDppForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(265, 210);
            this.Controls.Add(this.udIFGain);
            this.Controls.Add(this.chkMixerGainEnable);
            this.Controls.Add(this.chkLNAEnable);
            this.Controls.Add(this.udFrequency);
            this.Controls.Add(this.udFrequencyCorrection);
            this.Controls.Add(this.lblFrequency);
            this.Controls.Add(this.lblFrequencyCorrection);
            this.Controls.Add(this.lblRFFilter);
            this.Controls.Add(this.lblIFGain);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.comboRFfilter);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FCDppForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FUNCube Dongle Pro+";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.FCDppForm_Closing);
            ((System.ComponentModel.ISupportInitialize)(this.udIFGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFrequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFrequencyCorrection)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

        #region Properties

        private long frequency = 8215000;
        public long Frequency
        {
            get
            {
                return (long)(GetFrequency() / (1 + freqCorrection * 0.000001));
            }
            set
            {
                SetFrequency((uint)(value * (1 + freqCorrection * 0.000001)));
                frequency = value;

                if ((int)RFFilter < comboRFfilter.Items.Count)
                {
                    comboRFfilter.SelectedIndex = (int)RFFilter;
                }
            }
        }

        private double freqCorrection = 0.0;
        public double FrequencyCorrection
        {
            get
            {
                return freqCorrection;
            }
            set
            {
                freqCorrection = value;
                Frequency = frequency;
            }
        }

        public RFFilter RFFilter
        {
            get { return GetRFFilter(); }
        }

        public bool LNAEnabled
        {
            get { return GetLNAState(); }
            set { SetLNAState(value); }
        }

        public bool MixerGainEnabled
        {
            get { return GetMixerGainState(); }
            set { SetMixerGainState(value); }
        }

        public int IFGain
        {
            get { return (int)GetIFGain(); }
            set { SetIFGain((byte)value); }
        }

        #endregion

		#region Event Handlers

		private void FCDppForm_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			this.Hide();
			e.Cancel = true;
			Common.SaveForm(this, "FCDppForm");
            setup.StopInputStuff();
		}

        private void DefaultButton_Click(object sender, EventArgs e)
        {
            SetDefaultValues();
        }

        private void udFrequency_ValueChanged(object sender, EventArgs e)
        {
            if (!updating)
            {
                updating = true;
                Frequency = (long)udFrequency.Value;
                updating = false;
            }
        }

        private void udFrequencyCorrection_ValueChanged(object sender, EventArgs e)
        {
            if (!updating)
            {
                updating = true;
                FrequencyCorrection = (double)udFrequencyCorrection.Value;
                updating = false;
            }
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            SetDefaultValues();
        }

        private void udIFGain_ValueChanged(object sender, EventArgs e)
        {
            if (!updating)
            {
                updating = true;
                IFGain = (int)udIFGain.Value;
                updating = false;
            }
        }

        private void chkMixerGainEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (!updating)
            {
                updating = true;
                MixerGainEnabled = chkMixerGainEnable.Checked;
                updating = false;
            }
        }

        private void chkLNAEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (!updating)
            {
                updating = true;
                LNAEnabled = chkLNAEnable.Checked;
                updating = false;
            }
        }

		#endregion		

        private void ReadDeviceValues()
        {
            updating = true;
            udFrequency.Value = (decimal)Frequency;
            udFrequencyCorrection.Value = (decimal)FrequencyCorrection;
            chkMixerGainEnable.Checked = MixerGainEnabled;
            chkLNAEnable.Checked = LNAEnabled;
            udIFGain.Value = IFGain;

            var rfFilter = (int)RFFilter;
            if (rfFilter < comboRFfilter.Items.Count)
            {
                comboRFfilter.SelectedIndex = rfFilter;
            }
            updating = false;
        }

        private void SetDefaultValues()
        {
            SetBiasTeeState(false); // not needed - and noisy
            chkLNAEnable.Checked = true;
            chkMixerGainEnable.Checked = true;
            udFrequency.Value = 8215000;
            udIFGain.Value = 0;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ReadDeviceValues();
        }

        private void FCDControllerDialog_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                refreshTimer.Enabled = true;
            }
            else
            {
                refreshTimer.Enabled = false;
            }
        }

        #region Private methods

        private static bool WriteCommand(byte command, byte value)
        {
            using (var usb = UsbDevice.Open(FCDPlusVidPid))
            {
                if (usb == null)
                    return false;
                var au8BufOut = new byte[65]; // endpoint size + 1
                var au8BufIn = new byte[65]; // endpoint size + 1

                au8BufOut[0] = 0; // First byte is report ID. Ignored by HID Class firmware as only config'd for one report
                au8BufOut[1] = command;
                au8BufOut[2] = value;

                usb.Write(au8BufOut, 0, au8BufOut.Length);
                usb.Read(au8BufIn, 0, au8BufIn.Length);

                return au8BufIn[2] == 1;
            }
        }

        private static byte ReadFlag(byte command)
        {
            using (var usb = UsbDevice.Open(FCDPlusVidPid))
            {
                var au8BufOut = new byte[65]; // endpoint size + 1
                var au8BufIn = new byte[65]; // endpoint size + 1

                au8BufOut[0] = 0;
                au8BufOut[1] = command;

                usb.Write(au8BufOut, 0, au8BufOut.Length);
                usb.Read(au8BufIn, 0, au8BufIn.Length);

                if (au8BufIn[2] != 1)
                {
                    return 0;
                }

                return au8BufIn[3];
            }
        }

        public static long GetFrequency()
        {
            using (var usb = UsbDevice.Open(FCDPlusVidPid))
            {
                var au8BufOut = new byte[65]; // endpoint size + 1
                var au8BufIn = new byte[65]; // endpoint size + 1

                au8BufOut[0] = 0;
                au8BufOut[1] = FCD_HID_CMD_GETfrequency_HZ;

                usb.Write(au8BufOut, 0, au8BufOut.Length);
                usb.Read(au8BufIn, 0, au8BufIn.Length);

                if (au8BufIn[2] != 1)
                {
                    return 0;
                }

                var result = (uint)(au8BufIn[3] |
                    au8BufIn[4] << 8 |
                    au8BufIn[5] << 16 |
                    au8BufIn[6] << 24);

                return result;
            }
        }

        public static bool SetFrequency(uint frequency)
        {
            using (var usb = UsbDevice.Open(FCDPlusVidPid))
            {
                var au8BufOut = new byte[65]; // endpoint size + 1
                var au8BufIn = new byte[65]; // endpoint size + 1

                au8BufOut[0] = 0; // First byte is report ID. Ignored by HID Class firmware as only config'd for one report
                au8BufOut[1] = FCD_HID_CMD_SETfrequency_HZ;
                au8BufOut[2] = (byte)(frequency & 0x000000ff);
                au8BufOut[3] = (byte)((frequency & 0x0000ff00) >> 8);
                au8BufOut[4] = (byte)((frequency & 0x00ff0000) >> 16);
                au8BufOut[5] = (byte)((frequency & 0xff000000) >> 24);
                usb.Write(au8BufOut, 0, au8BufOut.Length);
                usb.Read(au8BufIn, 0, au8BufIn.Length);
                return au8BufIn[2] == 1;
            }
        }

        private static int GetIFGain()
        {
            return ReadFlag(FCD_HID_CMD_GET_IF_GAIN);
        }

        private static void SetIFGain(byte ifGain)
        {
            if (ifGain > FCDppMaxIFGain)
                ifGain = FCDppMaxIFGain;
            WriteCommand(FCD_HID_CMD_SET_IF_GAIN, (byte)ifGain);
        }

        private static bool GetLNAState()
        {
            return ReadFlag(FCD_HID_CMD_GET_LNA_GAIN) == 1 ? true : false;
        }

        private static void SetLNAState(bool enable)
        {
            byte state = (byte)(enable == true ? 1 : 0);
            WriteCommand(FCD_HID_CMD_SET_LNA_GAIN, state);
        }

        private static bool GetMixerGainState()
        {
            return ReadFlag(FCD_HID_CMD_GET_MIXER_GAIN) == 1 ? true : false;
        }

        private static void SetMixerGainState(bool enable)
        {
            byte state = (byte)(enable == true ? 1 : 0);
            WriteCommand(FCD_HID_CMD_SET_MIXER_GAIN, state);
        }

        private static RFFilter GetRFFilter()
        {
            return (RFFilter)ReadFlag(FCD_HID_CMD_GET_RF_FILTER);
        }

        #endregion

        #region Public methods

        public static bool SetBiasTeeState(bool enable)
        {
            byte state = (byte)(enable == true ? 1 : 0);
            if (!WriteCommand(FCD_HID_CMD_SET_BIAS_TEE, state))
                return false;
            else
                return true;
        }

        #endregion Public methods
    }
}