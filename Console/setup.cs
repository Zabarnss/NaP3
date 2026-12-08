//=================================================================
// setup.cs
//=================================================================
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and extension to PowerSDR by Flexradio Systems
// and PowerSDR/IF by Scott McClements, WU2X, Chad Gatesman, W1CEG'
// Copyright (C) 2011-2018 Pete Connors, G4PLZ.
//
// This program is free software; you can redistribute it and/or
// modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; either version 2
// of the License, or (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, write to the Free Software
// Foundation, Inc., 59 Temple Place - Suite 330, Boston, MA  02111-1307, USA.
//
//=================================================================

using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;
using SDRSerialSupportII;
using System.IO;
using System.IO.Ports;

namespace NaP3
{
	public class Setup : System.Windows.Forms.Form
	{
		#region Variable Declaration
		
		private Console console;
        private RigHW rigHW;
        private FCDppForm fcdpp;

        private int maxLogLines = 5000;

        private ArrayList KeyList;
        private bool initializing;
		private System.Windows.Forms.TabPage tpDisplay;
        private System.Windows.Forms.NumericUpDownTS udDisplayGridStep;
        private System.Windows.Forms.LabelTS lblDisplayGridStep;
        private System.Windows.Forms.TabPage tpOptions;
		private System.Windows.Forms.GroupBoxTS grpDisplaySpectrumGrid;
		private System.Windows.Forms.ButtonTS btnOK;
		private System.Windows.Forms.ButtonTS btnCancel;
        private System.Windows.Forms.ButtonTS btnApply;
		public System.Windows.Forms.TabControl tcSetup;
		private System.Windows.Forms.TabPage tpKeyboard;
		private System.Windows.Forms.LabelTS lblKBTuneDown;
		private System.Windows.Forms.LabelTS lblKBTuneUp;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown1;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown3;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown2;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp1;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp2;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp3;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp4;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown4;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp5;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown5;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown6;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp7;
		private System.Windows.Forms.ComboBoxTS comboKBTuneDown7;
		private System.Windows.Forms.ComboBoxTS comboKBTuneUp6;
		private System.Windows.Forms.GroupBoxTS grpKBTune;
		private System.Windows.Forms.LabelTS lblKBTuneDigit;
		private System.Windows.Forms.LabelTS lblKBTune7;
		private System.Windows.Forms.LabelTS lblKBTune6;
		private System.Windows.Forms.LabelTS lblKBTune5;
		private System.Windows.Forms.LabelTS lblKBTune4;
		private System.Windows.Forms.LabelTS lblKBTune3;
		private System.Windows.Forms.LabelTS lblKBTune2;
		private System.Windows.Forms.LabelTS lblKBTune1;
		private System.Windows.Forms.GroupBoxTS grpKBBand;
		private System.Windows.Forms.LabelTS lblKBBandUp;
		private System.Windows.Forms.LabelTS lblKBBandDown;
		private System.Windows.Forms.GroupBoxTS grpKBFilter;
		private System.Windows.Forms.LabelTS lblKBFilterUp;
		private System.Windows.Forms.LabelTS lblKBFilterDown;
		private System.Windows.Forms.GroupBoxTS grpKBMode;
		private System.Windows.Forms.LabelTS lblKBModeUp;
		private System.Windows.Forms.LabelTS lblKBModeDown;
		private System.Windows.Forms.ComboBoxTS comboKBBandUp;
		private System.Windows.Forms.ComboBoxTS comboKBBandDown;
		private System.Windows.Forms.ComboBoxTS comboKBFilterUp;
		private System.Windows.Forms.ComboBoxTS comboKBFilterDown;
		private System.Windows.Forms.ComboBoxTS comboKBModeUp;
		private System.Windows.Forms.ComboBoxTS comboKBModeDown;
		private System.Windows.Forms.LabelTS lblDisplayFPS;
        private System.Windows.Forms.NumericUpDownTS udDisplayFPS;
		private System.Windows.Forms.GroupBoxTS grpDisplayRefreshRates;
		private System.Windows.Forms.LabelTS lblDisplayMeterDelay;
		private System.Windows.Forms.NumericUpDownTS udDisplayMeterDelay;
		private System.Windows.Forms.TabPage tpColours;
		private System.Windows.Forms.LabelTS lblDisplayFilterColor;
		private System.Windows.Forms.LabelTS lblDisplayLineWidth;
		private System.Windows.Forms.NumericUpDownTS udDisplayLineWidth;
		private System.Windows.Forms.LabelTS lblDisplayDataLineColor;
		private System.Windows.Forms.LabelTS lblDisplayTextColor;
		private System.Windows.Forms.LabelTS lblDisplayZeroLineColor;
		private System.Windows.Forms.LabelTS lblDisplayGridColor;
        private System.Windows.Forms.LabelTS lblDisplayBackgroundColor;
        private System.Windows.Forms.LabelTS lblAppearanceGenBtnSel;
		private System.Windows.Forms.LabelTS lblDisplayPeakText;
        private System.Windows.Forms.NumericUpDownTS udDisplayPeakText;
        private System.Windows.Forms.GroupBoxTS grpDisplayWaterfall;
        private System.Windows.Forms.LabelTS lblPeakText;
		private System.Windows.Forms.ButtonTS btnImportDB;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolTip toolTip1;
		private ColorButton clrbtnBtnSel;
		private ColorButton clrbtnVFODark;
        private ColorButton clrbtnVFOLight;
		private ColorButton clrbtnPeakText;
		private ColorButton clrbtnBackground;
		private ColorButton clrbtnGrid;
		private ColorButton clrbtnZeroLine;
		private ColorButton clrbtnFilter;
		private ColorButton clrbtnText;
        private ColorButton clrbtnDataLine;
        public System.Windows.Forms.NumericUpDownTS udDisplayAVGTime;
		private System.Windows.Forms.GroupBoxTS grpDisplayMultimeter;
		private System.Windows.Forms.LabelTS lblDisplayMultiPeakHoldTime;
        private System.Windows.Forms.NumericUpDownTS udDisplayMultiPeakHoldTime;
		private System.Windows.Forms.ComboBoxTS comboDisplayLabelAlign;
        private System.Windows.Forms.LabelTS lblDisplayAlign;
        private System.Windows.Forms.Timer timer_sweep;
		private System.Windows.Forms.GroupBoxTS grpDisplayScopeMode;
		private System.Windows.Forms.NumericUpDownTS udDisplayScopeTime;
		private System.Windows.Forms.LabelTS lblDisplayScopeTime;
		private System.Windows.Forms.NumericUpDownTS udDisplayMeterAvg;
        private System.Windows.Forms.LabelTS lblDisplayMeterAvg;
		private System.Windows.Forms.ComboBoxTS comboDisplayDriver;
        private System.Windows.Forms.GroupBoxTS grpDisplayDriverEngine;
		private System.Windows.Forms.TabControl tcColours;
		private System.Windows.Forms.TabPage tpColoursGeneral;
        private System.Windows.Forms.TabPage tpColoursDisplay;
		private System.Windows.Forms.GroupBoxTS grpAppearanceVFO;
		private System.Windows.Forms.LabelTS lblVFOPowerOn;
        private System.Windows.Forms.LabelTS lblVFOPowerOff;
		private System.Windows.Forms.CheckBoxTS chkVFOSmallLSD;
        private NaP3.ColorButton clrbtnVFOSmallColor;
		private NaP3.ColorButton clrbtnVFOBackground;
		private System.Windows.Forms.LabelTS lblVFOBackground;
		private System.Windows.Forms.GroupBoxTS grpDisplayPeakCursor;
		private NaP3.ColorButton clrbtnPeakBackground;
        private System.Windows.Forms.LabelTS lblPeakBackground;
		private NaP3.ColorButton clrbtnTXFilter;
		private System.Windows.Forms.GroupBoxTS grpAppPanadapter;
		private NaP3.ColorButton clrbtnBandEdge;
        private System.Windows.Forms.LabelTS lblBandEdge;
		private System.Windows.Forms.LabelTS lblVFOSmallColor;
        private System.Windows.Forms.LabelTS lblTXFilterColor;
		private NaP3.ColorButton clrbtnSubRXFilter;
		private System.Windows.Forms.LabelTS lblSubRXFilterColor;
		private NaP3.ColorButton clrbtnSubRXZero;
        private System.Windows.Forms.LabelTS lblSubRXZeroLine;
		private System.Windows.Forms.NumericUpDownTS udDisplayWaterfallAvgTime;
		private System.Windows.Forms.LabelTS lblDisplayWaterfallAverageTime;
		private System.Windows.Forms.NumericUpDownTS udDisplayWaterfallUpdatePeriod;
        private System.Windows.Forms.LabelTS lblDisplayWaterfallUpdatePeriod;
		private System.Windows.Forms.NumericUpDownTS udMeterDigitalDelay;
        private System.Windows.Forms.LabelTS lblMultimeterDigitalDelay;
        private System.Windows.Forms.MainMenu mainMenu1;
        private System.Windows.Forms.ButtonTS btnResetDB;
        private System.Windows.Forms.CheckBoxTS chkDisplayMeterShowDecimal;
        private CheckBoxTS chkDisplayPanFill;
        private GroupBoxTS grpAppSkins;
        private ComboBoxTS comboAppSkin;
        private ButtonTS btnSkinExport;
        private TrackBarTS tbRX1FilterAlpha;
        private TrackBarTS tbMultiRXFilterAlpha;
        private ButtonTS btnExportDB;
        private SaveFileDialog saveFileDialog1;
		private System.ComponentModel.IContainer components;

        public TabPage tpInput;
        public GroupBoxTS grpAudioDetails1;
        private CheckBoxTS chkAudioLatencyManual1;
        private NumericUpDownTS udAudioLatency1;
        private ComboBoxTS comboAudioSampleRate1;
        public LabelTS lblAudioOutput1;
        private ComboBoxTS comboAudioOutput1;
        public LabelTS lblAudioInput1;
        public LabelTS lblAudioDriver1;
        private ComboBoxTS comboAudioInput1;
        private ComboBoxTS comboAudioDriver1;
        private GroupBox grpBandPlan;
        private ComboBoxTS comboFRSRegion;
        private GroupBoxTS grpDSPCWPitch;
        private LabelTS lblDSPCWPitchFreq;
        public NumericUpDownTS udDSPCWPitch;
        private GroupBoxTS grpOptMisc;
        private CheckBoxTS chkSnapClickTune;
        private CheckBoxTS chkDisableToolTips;
        private CheckBoxTS chkOptAlwaysOnTop;
        private GroupBoxTS grpOptQuickQSY;
        private CheckBoxTS chkOptEnableKBShortcuts;
        private CheckBoxTS chkOptQuickQSY;
        private GroupBoxTS grpGenTuningOptions;
        private LabelTS lblOptClickTuneDIGL;
        private NumericUpDownTS udOptClickTuneOffsetDIGL;
        private LabelTS lblOptClickTuneDIGU;
        private NumericUpDownTS udOptClickTuneOffsetDIGU;
        private CheckBoxTS chkShowFreqOffset;
        private TabPage tpRig;
        private GroupBox grpIFOffsets;
        private NumericUpDownTS udIFFSKU;
        private Label lblIFFSKU;
        private NumericUpDownTS udIFCWU;
        private Label lblIFCWU;
        private NumericUpDownTS udIFFSKL;
        private NumericUpDownTS udIFCWL;
        private NumericUpDownTS udIFFM;
        private NumericUpDownTS udIFAM;
        private NumericUpDownTS udIFUSB;
        private NumericUpDownTS udIFLSB;
        private Label lblIFFSKL;
        private Label lblIFFM;
        private Label lblIFAM;
        private Label lblIFCWL;
        private Label lblIFUSB;
        private Label lblIFLSB;
        private GroupBox grpGlobalOffset;
        private Label lblGlobalOffset;
        public NumericUpDownTS udIFGlobalOffset;
        private GroupBox grpFreqLimits;
        private Label lblFreqMin;
        private NumericUpDownTS udMinFrequency;
        private Label lblFreqMax;
        private NumericUpDownTS udMaxFrequency;
        private GroupBoxTS grpTonePairs;
        private ComboBoxTS comboTonePairs;
        private TabPage tpDSP;
        private GroupBoxTS grpDSPAGC;
        public TrackBarTS tbDSPAGCHangThreshold;
        private LabelTS lblDSPAGCHangThreshold;
        private LabelTS lblDSPAGCHangTime;
        private NumericUpDownTS udDSPAGCHangTime;
        private NumericUpDownTS udDSPAGCMaxGaindB;
        private NumericUpDownTS udDSPAGCSlope;
        private NumericUpDownTS udDSPAGCDecay;
        private LabelTS lblDSPAGCSlope;
        private NumericUpDownTS udDSPAGCAttack;
        private LabelTS lblDSPAGCDecay;
        private LabelTS lblDSPAGCAttack;
        private LabelTS lblDSPAGCMaxGain;
        private NumericUpDownTS udDSPAGCFixedGaindB;
        private LabelTS lblDSPAGCFixed;
        private GroupBoxTS grpDSPNB;
        private NumericUpDownTS udDSPNB;
        private LabelTS lblDSPNBThreshold;
        private GroupBoxTS grpDSPLMSNR;
        private LabelTS lblLMSNRLeak;
        private NumericUpDownTS udLMSNRLeak;
        private LabelTS lblLMSNRgain;
        private NumericUpDownTS udLMSNRgain;
        private NumericUpDownTS udLMSNRdelay;
        private LabelTS lblLMSNRdelay;
        private NumericUpDownTS udLMSNRtaps;
        private LabelTS lblLMSNRtaps;
        private GroupBoxTS grpDSPLMSANF;
        private LabelTS lblLMSANFLeak;
        private NumericUpDownTS udLMSANFLeak;
        private LabelTS lblLMSANFgain;
        private NumericUpDownTS udLMSANFgain;
        private LabelTS lblLMSANFdelay;
        private NumericUpDownTS udLMSANFdelay;
        private LabelTS lblLMSANFTaps;
        private NumericUpDownTS udLMSANFtaps;
        private GroupBoxTS grpWBIR;
        public CheckBoxTS chkAutoCWVFOOffset;
        private NumericUpDownTS udIFPKTU;
        private Label lblIFPKTU;
        private NumericUpDownTS udIFPKTL;
        private Label lblIFPKTL;
        private GroupBoxTS grpPanadapterGrid;
        private CheckBoxTS chkVACCombine;
        private CheckBoxTS chkWaterfall;
        private GroupBoxTS grpAppWaterfall;
        private ColorButton clrbtnWaterfallMid;
        private ColorButton clrbtnWaterfallHigh;
        private LabelTS lblDisplayWaterfallMidColor;
        private LabelTS lblDisplayWaterfallHighColor;
        private ColorButton clrbtnWaterfallLow;
        private LabelTS lblDisplayWaterfallLowColor;
        private ComboBoxTS comboColorPalette;
        private CheckBoxTS chkShowCTHLine;
        private GroupBoxTS grpRigSerialBox;
        private ComboBoxTS comboRigPort;
        private ComboBoxTS comboRigBaud;
        private LabelTS lblCATBaud;
        private LabelTS lblCATPort;
        private GroupBox grpRigTypeBox;
        private ComboBoxTS comboRigType;
        private GroupBox grpOptionalPollingCommandsBox;
        public CheckBoxTS chkRigPollFilterShift;
        public CheckBoxTS chkRigPollFilterWidth;
        private CheckBoxTS chkRigPollIFFreq;
        private CheckBoxTS chkRigPollVFOB;
        private GroupBox grpRigTimingBox;
        private LabelTS lblTunibCATinterval;
        private NumericUpDownTS udRigTuningCATInterval;
        private LabelTS labelRigTuningPollingInterval;
        private NumericUpDownTS udRigTuningPollingInterval;
        private LabelTS labelRigPollingLockoutTime;
        private NumericUpDownTS udRigPollingLockoutTime;
        private LabelTS labelRigPollingInterval;
        private NumericUpDownTS udRigPollingInterval;
        private GroupBoxTS grpDigiMeter;
        private ColorButton clrbtnMeterDigBackground;
        private LabelTS lblMeterDigitalBackground;
        private ColorButton clrbtnMeterDigText;
        private LabelTS lblMeterDigitalText;
        private GroupBoxTS grpMeterEdge;
        private ColorButton clrbtnEdgeIndicator;
        private LabelTS lblEdgeIndicator;
        private ColorButton clrbtnMeterEdgeBackground;
        private LabelTS lblMeterEdgeBackground;
        private ColorButton clrbtnMeterEdgeHigh;
        private LabelTS lblMeterEdgeHigh;
        private LabelTS lblMeterEdgeLow;
        private ColorButton clrbtnMeterEdgeLow;
        private GroupBoxTS grpAppearanceMeter;
        private ColorButton clrbtnMeterBackground;
        private LabelTS lblMeterBackground;
        private ColorButton clrbtnMeterRight;
        private LabelTS lblAppearanceMeterRight;
        private LabelTS lblAppearanceMeterLeft;
        private ColorButton clrbtnMeterLeft;
        private NumericUpDownTS udDisplayGridMin;
        private NumericUpDownTS udDisplayGridMax;
        private LabelTS lblDisplayGridMin;
        private LabelTS lblDisplayGridMax;
        private LabelTS lblSpectrumAvergaing;
        private LabelTS lblDisplayWaterfallLowLevel;
        private NumericUpDownTS udDisplayWaterfallLowLevel;
        private LabelTS lblDisplayWaterfallHighLevel;
        private NumericUpDownTS udDisplayWaterfallHighLevel;
        private GroupBoxTS grpNRANFPosistion;
        private RadioButtonTS radANFPostAGC;
        private RadioButtonTS radANFPreAGC;
        private GroupBoxTS grpAMSAM;
        private CheckBoxTS chkLevelFades;
        private GroupBoxTS grpAMSBSEL;
        private RadioButtonTS radUSB;
        private RadioButtonTS radLSB;
        private RadioButtonTS radLSBUSB;
        private CheckBoxTS chkClickTuneFilter;
        private ButtonTS btnConfigureDevice;
        private TabPage tpLogging;
        private GroupBox grpLoggingGeneral;
        private CheckBoxTS chkIncludeCATLogging;
        private CheckBoxTS checkBoxGeneral;
        private TextBox tbGeneral;
        private GroupBox grpLoggingCATin;
        private CheckBoxTS checkBoxIncomingCAT;
        private TextBox tbIncomingCAT;
        private GroupBox grpLoggingCATout;
        private CheckBoxTS checkBoxOutgoingCAT;
        private TextBox tbOutgoingCAT;
        private CheckBoxTS chkWheelTuneVFOB;
        private CheckBoxTS chkAudioSwap;
        private CheckBoxTS chkDCBlock;
        private NumericUpDownTS udDSPNB2;
        private LabelTS lblDSPNB2Threshold;
        private TabPage tpVAC;
        private GroupBoxTS grpDirectIQOutput;
        private CheckBoxTS chkAudioCorrectIQ;
        private CheckBoxTS chkAudioIQtoVAC;
        private GroupBoxTS grpAudioVACAutoEnable;
        private CheckBoxTS chkAudioVACAutoEnable;
        private GroupBoxTS grpAudio2Stereo;
        private CheckBoxTS chkAudio2Stereo;
        private GroupBoxTS grpAudioBuffer2;
        private ComboBoxTS comboAudioBuffer2;
        private GroupBoxTS grpAudioDetails2;
        private NumericUpDownTS udAudioVACGainRX;
        private ComboBoxTS comboAudioSampleRate2;
        private CheckBoxTS chkAudioLatencyManual2;
        private NumericUpDownTS udAudioLatency2;
        public CheckBoxTS chkAudioEnableVAC;
        private ComboBoxTS comboAudioOutput2;
        public LabelTS lblVACgain;
        public LabelTS lblAudioOutput2;
        public LabelTS lblAudioInput2;
        public LabelTS lblAudioDriver2;
        private ComboBoxTS comboAudioInput2;
        private ComboBoxTS comboAudioDriver2;
        private GroupBoxTS grpAudioSampleRate2;
        private GroupBoxTS grpConfigureDevice;
        private ComboBoxTS comboInputDevice;
        private NumericUpDownTS udSampleOffset;
        private LabelTS lblSampleOffset;
        private LabelTS lblWBIRphase;
        private LabelTS lblWBIRgain;
        private NumericUpDownTS udPhase;
        private NumericUpDownTS udGain;
        private RadioButtonTS radWBIRmanual;
        private CheckBoxTS chkCombinedDisplays;
        private CheckBoxTS chkStackFilters;
        private CheckBoxTS chkStackModes;
        private LabelTS lblSampleRate;
        private TrackBarTS tbHGridColorAlpha;
        private TrackBarTS tbGridFineAlpha;
        private TrackBarTS tbGridCourseAlpha;
        private TrackBarTS tbBackgroundAlpha;
        private ColorButton clrbtnHGridColor;
        private LabelTS lblHGrid;
        private ColorButton clrbtnGridFine;
        private LabelTS lblGridFine;
        private TrackBarTS tbTextAlpha;
        private TrackBarTS tbZeroLineAlpha;
        private TrackBarTS tbTXFilterAlpha;
        private GroupBoxTS grpDSPWindow;
        private ComboBoxTS comboDSPWindow;
        private RadioButtonTS radWBIRauto;
        private TrackBarTS tbPanFillAlpha;
        private LabelTS lblPanFillColour;
        private ColorButton clrbtnPanFill;
        private CheckBoxTS chkGridControl;
        private ButtonTS btnWBIRSeed;
        private ButtonTS btnSetLevel;
        private TrackBarTS tbSpotLabelAlpha;
        private LabelTS lblSpotLabelColour;
        private ColorButton clrbtnSpotLabel;
        private GroupBoxTS grpButtonColour; 

		#endregion

		#region Constructor and Destructor

        public Setup(Console c, RigHW hw)
		{
            this.console = c;
            this.rigHW = hw;
            fcdpp = new FCDppForm(this, c);

            InitializeComponent();

            openFileDialog1.InitialDirectory = console.AppDataPath;
			initializing = true;

            InitWindowTypes();
            GetHosts();     // this enumerates the main NaP3 sound card
            KeyList = new ArrayList();
			SetupKeyMap();
            RefreshSkinList();
            this.RefreshCOMPortLists();

            // Set Default Values before reading in from database...
            this.comboRigType.Text = "Elecraft K3";
            if (comboRigPort.Items.Contains("COM99"))
                this.comboRigPort.SelectedIndex = comboRigPort.Items.IndexOf("COM99");
            else if (comboRigPort.Items.Count > 0)
                this.comboRigPort.SelectedIndex = 0;
            this.comboRigBaud.Text = "38400";
            comboFRSRegion.Text = "Europe";

			//comboAudioSampleRate1.SelectedIndex = 0;
            if (!comboAudioSampleRate1.Items.Contains(96000))
                comboAudioSampleRate1.Items.Add(96000);
            if (!comboAudioSampleRate1.Items.Contains(192000))
                comboAudioSampleRate1.Items.Add(192000);

            if (comboAudioSampleRate1.SelectedIndex < 0)
                comboAudioSampleRate1.Text = "192000";

			comboAudioSampleRate2.Text = "48000";
			comboAudioBuffer2.Text = "512";

			comboDisplayLabelAlign.Text = "Auto";
            comboColorPalette.Text = "LinRad";
            comboDisplayDriver.Text = "GDI+";
            comboDSPWindow.SelectedIndex = (int)Window.BLKHARRIS;
            comboTonePairs.Text = "2125/2295";
            radWBIRmanual.Checked = true;

			GetOptions(); // retrieve settings

            if (comboInputDevice.SelectedIndex < 0 &&
                comboInputDevice.Items.Count > 0)
                comboInputDevice.SelectedIndex = 0;

            if(comboAudioDriver1.SelectedIndex < 0 &&
				comboAudioDriver1.Items.Count > 0)
				comboAudioDriver1.SelectedIndex = 0;

			if(comboAudioDriver2.SelectedIndex < 0 &&
				comboAudioDriver2.Items.Count > 0)
				comboAudioDriver2.SelectedIndex = 0;

            if (comboFRSRegion.SelectedIndex < 0 &&
                comboFRSRegion.Items.Count > 0)
                comboFRSRegion.SelectedIndex = 0;

            if (comboInputDevice.Text == "FUNcube Dongle Pro+")
            {
                if (!FCDppForm.SetBiasTeeState(false))
                {
                    MessageBox.Show(" No FUNcube Dongle Pro Plus found.\n " +
                                                "Shut down NaP3, connect one, start NaP3 again,\nset the Device and the Input to the FUNCube.",
                                            "Whoops!",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                }
                else
                {
                    if (fcdpp == null || fcdpp.IsDisposed)
                        fcdpp = new FCDppForm(this, console);
                }
            }
#if (DEBUG)
            this.tcSetup.Controls.Add(this.tpLogging);
#endif
            
			initializing = false;

			//ForceAllEvents();
			EventArgs e = EventArgs.Empty;
            chkStackFilters_CheckedChanged(this, e);
            chkStackModes_CheckedChanged(this, e);
			udDisplayScopeTime_ValueChanged(this, e);
            chkAudioLatencyManual1_CheckedChanged(this, e);
            //chkAudioSwap_CheckedChanged(this, e);
            chkDCBlock_CheckedChanged(this, e);
			udDisplayScopeTime_ValueChanged(this, e);
            comboTonePairs_SelectedIndexChanged(this, e);
			udLMSANF_ValueChanged(this, e);
			udLMSNR_ValueChanged(this, e);
            //udGain_ValueChanged(this, e);
            //udPhase_ValueChanged(this, e);
			udDSPCWPitch_ValueChanged(this, e);
            udIFGlobalOffset_ValueChanged(this, e);
			tbDSPAGCHangThreshold_Scroll(this, e);
            tbRX1FilterAlpha_Scroll(this, e);
            tbTXFilterAlpha_Scroll(this, e);
            tbMultiRXFilterAlpha_Scroll(this, e);
            tbPanFillAlpha_Scroll(this, e);
            tbSpotLabelAlpha_Scroll(this, e);
            tbBackgroundAlpha_Scroll(this, e);
            tbGridCourseAlpha_Scroll(this, e);
            tbGridFineAlpha_Scroll(this, e);
            tbHGridColorAlpha_Scroll(this, e);
            tbZeroLineAlpha_Scroll(this, e);
            tbTextAlpha_Scroll(this, e);

			for(int j=0; j<2; j++)
				console.radio.GetDSPRX(0, j).Update = true;
			openFileDialog1.Filter = "NaP3 Database Files (*.xml) | *.xml";

		}

		protected override void Dispose( bool disposing )
		{
            if (disposing)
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

		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setup));
            this.tcSetup = new System.Windows.Forms.TabControl();
            this.tpInput = new System.Windows.Forms.TabPage();
            this.grpConfigureDevice = new System.Windows.Forms.GroupBoxTS();
            this.chkAudioSwap = new System.Windows.Forms.CheckBoxTS();
            this.comboAudioSampleRate1 = new System.Windows.Forms.ComboBoxTS();
            this.lblSampleRate = new System.Windows.Forms.LabelTS();
            this.comboInputDevice = new System.Windows.Forms.ComboBoxTS();
            this.btnSetLevel = new System.Windows.Forms.ButtonTS();
            this.btnConfigureDevice = new System.Windows.Forms.ButtonTS();
            this.grpAudioDetails1 = new System.Windows.Forms.GroupBoxTS();
            this.chkDCBlock = new System.Windows.Forms.CheckBoxTS();
            this.lblSampleOffset = new System.Windows.Forms.LabelTS();
            this.chkAudioLatencyManual1 = new System.Windows.Forms.CheckBoxTS();
            this.udSampleOffset = new System.Windows.Forms.NumericUpDownTS();
            this.udAudioLatency1 = new System.Windows.Forms.NumericUpDownTS();
            this.lblAudioOutput1 = new System.Windows.Forms.LabelTS();
            this.lblAudioInput1 = new System.Windows.Forms.LabelTS();
            this.lblAudioDriver1 = new System.Windows.Forms.LabelTS();
            this.comboAudioInput1 = new System.Windows.Forms.ComboBoxTS();
            this.comboAudioDriver1 = new System.Windows.Forms.ComboBoxTS();
            this.comboAudioOutput1 = new System.Windows.Forms.ComboBoxTS();
            this.tpRig = new System.Windows.Forms.TabPage();
            this.grpRigTimingBox = new System.Windows.Forms.GroupBox();
            this.lblTunibCATinterval = new System.Windows.Forms.LabelTS();
            this.udRigTuningCATInterval = new System.Windows.Forms.NumericUpDownTS();
            this.labelRigTuningPollingInterval = new System.Windows.Forms.LabelTS();
            this.udRigTuningPollingInterval = new System.Windows.Forms.NumericUpDownTS();
            this.labelRigPollingLockoutTime = new System.Windows.Forms.LabelTS();
            this.udRigPollingLockoutTime = new System.Windows.Forms.NumericUpDownTS();
            this.labelRigPollingInterval = new System.Windows.Forms.LabelTS();
            this.udRigPollingInterval = new System.Windows.Forms.NumericUpDownTS();
            this.grpOptionalPollingCommandsBox = new System.Windows.Forms.GroupBox();
            this.chkRigPollFilterShift = new System.Windows.Forms.CheckBoxTS();
            this.chkRigPollFilterWidth = new System.Windows.Forms.CheckBoxTS();
            this.chkRigPollIFFreq = new System.Windows.Forms.CheckBoxTS();
            this.chkRigPollVFOB = new System.Windows.Forms.CheckBoxTS();
            this.grpRigTypeBox = new System.Windows.Forms.GroupBox();
            this.comboRigType = new System.Windows.Forms.ComboBoxTS();
            this.grpFreqLimits = new System.Windows.Forms.GroupBox();
            this.lblFreqMin = new System.Windows.Forms.Label();
            this.udMinFrequency = new System.Windows.Forms.NumericUpDownTS();
            this.lblFreqMax = new System.Windows.Forms.Label();
            this.udMaxFrequency = new System.Windows.Forms.NumericUpDownTS();
            this.grpGlobalOffset = new System.Windows.Forms.GroupBox();
            this.lblGlobalOffset = new System.Windows.Forms.Label();
            this.udIFGlobalOffset = new System.Windows.Forms.NumericUpDownTS();
            this.grpIFOffsets = new System.Windows.Forms.GroupBox();
            this.udIFPKTU = new System.Windows.Forms.NumericUpDownTS();
            this.udIFFSKU = new System.Windows.Forms.NumericUpDownTS();
            this.lblIFPKTU = new System.Windows.Forms.Label();
            this.lblIFFSKU = new System.Windows.Forms.Label();
            this.udIFCWU = new System.Windows.Forms.NumericUpDownTS();
            this.lblIFCWU = new System.Windows.Forms.Label();
            this.udIFPKTL = new System.Windows.Forms.NumericUpDownTS();
            this.udIFFSKL = new System.Windows.Forms.NumericUpDownTS();
            this.udIFCWL = new System.Windows.Forms.NumericUpDownTS();
            this.udIFFM = new System.Windows.Forms.NumericUpDownTS();
            this.udIFAM = new System.Windows.Forms.NumericUpDownTS();
            this.udIFUSB = new System.Windows.Forms.NumericUpDownTS();
            this.lblIFPKTL = new System.Windows.Forms.Label();
            this.udIFLSB = new System.Windows.Forms.NumericUpDownTS();
            this.lblIFFSKL = new System.Windows.Forms.Label();
            this.lblIFFM = new System.Windows.Forms.Label();
            this.lblIFAM = new System.Windows.Forms.Label();
            this.lblIFCWL = new System.Windows.Forms.Label();
            this.lblIFUSB = new System.Windows.Forms.Label();
            this.lblIFLSB = new System.Windows.Forms.Label();
            this.grpRigSerialBox = new System.Windows.Forms.GroupBoxTS();
            this.comboRigPort = new System.Windows.Forms.ComboBoxTS();
            this.comboRigBaud = new System.Windows.Forms.ComboBoxTS();
            this.lblCATBaud = new System.Windows.Forms.LabelTS();
            this.lblCATPort = new System.Windows.Forms.LabelTS();
            this.tpDisplay = new System.Windows.Forms.TabPage();
            this.grpBandPlan = new System.Windows.Forms.GroupBox();
            this.comboFRSRegion = new System.Windows.Forms.ComboBoxTS();
            this.grpDisplayMultimeter = new System.Windows.Forms.GroupBoxTS();
            this.chkDisplayMeterShowDecimal = new System.Windows.Forms.CheckBoxTS();
            this.udMeterDigitalDelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblMultimeterDigitalDelay = new System.Windows.Forms.LabelTS();
            this.udDisplayMeterAvg = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMeterAvg = new System.Windows.Forms.LabelTS();
            this.udDisplayMultiPeakHoldTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMultiPeakHoldTime = new System.Windows.Forms.LabelTS();
            this.udDisplayMeterDelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayMeterDelay = new System.Windows.Forms.LabelTS();
            this.grpDisplayDriverEngine = new System.Windows.Forms.GroupBoxTS();
            this.comboDisplayDriver = new System.Windows.Forms.ComboBoxTS();
            this.grpDisplayScopeMode = new System.Windows.Forms.GroupBoxTS();
            this.udDisplayScopeTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayScopeTime = new System.Windows.Forms.LabelTS();
            this.grpDisplayWaterfall = new System.Windows.Forms.GroupBoxTS();
            this.lblDisplayWaterfallLowLevel = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallLowLevel = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallHighLevel = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallHighLevel = new System.Windows.Forms.NumericUpDownTS();
            this.udDisplayWaterfallUpdatePeriod = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallUpdatePeriod = new System.Windows.Forms.LabelTS();
            this.udDisplayWaterfallAvgTime = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayWaterfallAverageTime = new System.Windows.Forms.LabelTS();
            this.grpDisplayRefreshRates = new System.Windows.Forms.GroupBoxTS();
            this.chkDisplayPanFill = new System.Windows.Forms.CheckBoxTS();
            this.udDisplayPeakText = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayPeakText = new System.Windows.Forms.LabelTS();
            this.udDisplayFPS = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayFPS = new System.Windows.Forms.LabelTS();
            this.grpDisplaySpectrumGrid = new System.Windows.Forms.GroupBoxTS();
            this.udDisplayGridMin = new System.Windows.Forms.NumericUpDownTS();
            this.udDisplayAVGTime = new System.Windows.Forms.NumericUpDownTS();
            this.udDisplayGridMax = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayGridMin = new System.Windows.Forms.LabelTS();
            this.lblDisplayGridMax = new System.Windows.Forms.LabelTS();
            this.chkGridControl = new System.Windows.Forms.CheckBoxTS();
            this.chkShowFreqOffset = new System.Windows.Forms.CheckBoxTS();
            this.comboDisplayLabelAlign = new System.Windows.Forms.ComboBoxTS();
            this.lblSpectrumAvergaing = new System.Windows.Forms.LabelTS();
            this.lblDisplayAlign = new System.Windows.Forms.LabelTS();
            this.udDisplayGridStep = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayGridStep = new System.Windows.Forms.LabelTS();
            this.tpOptions = new System.Windows.Forms.TabPage();
            this.grpTonePairs = new System.Windows.Forms.GroupBoxTS();
            this.comboTonePairs = new System.Windows.Forms.ComboBoxTS();
            this.grpDSPCWPitch = new System.Windows.Forms.GroupBoxTS();
            this.chkAutoCWVFOOffset = new System.Windows.Forms.CheckBoxTS();
            this.lblDSPCWPitchFreq = new System.Windows.Forms.LabelTS();
            this.udDSPCWPitch = new System.Windows.Forms.NumericUpDownTS();
            this.grpOptMisc = new System.Windows.Forms.GroupBoxTS();
            this.chkWheelTuneVFOB = new System.Windows.Forms.CheckBoxTS();
            this.chkClickTuneFilter = new System.Windows.Forms.CheckBoxTS();
            this.chkCombinedDisplays = new System.Windows.Forms.CheckBoxTS();
            this.chkStackFilters = new System.Windows.Forms.CheckBoxTS();
            this.chkStackModes = new System.Windows.Forms.CheckBoxTS();
            this.chkShowCTHLine = new System.Windows.Forms.CheckBoxTS();
            this.chkWaterfall = new System.Windows.Forms.CheckBoxTS();
            this.chkSnapClickTune = new System.Windows.Forms.CheckBoxTS();
            this.chkDisableToolTips = new System.Windows.Forms.CheckBoxTS();
            this.chkOptAlwaysOnTop = new System.Windows.Forms.CheckBoxTS();
            this.grpOptQuickQSY = new System.Windows.Forms.GroupBoxTS();
            this.chkOptEnableKBShortcuts = new System.Windows.Forms.CheckBoxTS();
            this.chkOptQuickQSY = new System.Windows.Forms.CheckBoxTS();
            this.grpGenTuningOptions = new System.Windows.Forms.GroupBoxTS();
            this.lblOptClickTuneDIGL = new System.Windows.Forms.LabelTS();
            this.udOptClickTuneOffsetDIGL = new System.Windows.Forms.NumericUpDownTS();
            this.lblOptClickTuneDIGU = new System.Windows.Forms.LabelTS();
            this.udOptClickTuneOffsetDIGU = new System.Windows.Forms.NumericUpDownTS();
            this.tpDSP = new System.Windows.Forms.TabPage();
            this.grpDSPWindow = new System.Windows.Forms.GroupBoxTS();
            this.comboDSPWindow = new System.Windows.Forms.ComboBoxTS();
            this.grpNRANFPosistion = new System.Windows.Forms.GroupBoxTS();
            this.radANFPostAGC = new System.Windows.Forms.RadioButtonTS();
            this.radANFPreAGC = new System.Windows.Forms.RadioButtonTS();
            this.grpAMSAM = new System.Windows.Forms.GroupBoxTS();
            this.chkLevelFades = new System.Windows.Forms.CheckBoxTS();
            this.grpAMSBSEL = new System.Windows.Forms.GroupBoxTS();
            this.radUSB = new System.Windows.Forms.RadioButtonTS();
            this.radLSB = new System.Windows.Forms.RadioButtonTS();
            this.radLSBUSB = new System.Windows.Forms.RadioButtonTS();
            this.grpDSPAGC = new System.Windows.Forms.GroupBoxTS();
            this.tbDSPAGCHangThreshold = new System.Windows.Forms.TrackBarTS();
            this.lblDSPAGCHangThreshold = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCHangTime = new System.Windows.Forms.LabelTS();
            this.udDSPAGCHangTime = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCMaxGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCSlope = new System.Windows.Forms.NumericUpDownTS();
            this.udDSPAGCDecay = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCSlope = new System.Windows.Forms.LabelTS();
            this.udDSPAGCAttack = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCDecay = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCAttack = new System.Windows.Forms.LabelTS();
            this.lblDSPAGCMaxGain = new System.Windows.Forms.LabelTS();
            this.udDSPAGCFixedGaindB = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPAGCFixed = new System.Windows.Forms.LabelTS();
            this.grpDSPNB = new System.Windows.Forms.GroupBoxTS();
            this.udDSPNB2 = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPNB2Threshold = new System.Windows.Forms.LabelTS();
            this.udDSPNB = new System.Windows.Forms.NumericUpDownTS();
            this.lblDSPNBThreshold = new System.Windows.Forms.LabelTS();
            this.grpDSPLMSNR = new System.Windows.Forms.GroupBoxTS();
            this.lblLMSNRLeak = new System.Windows.Forms.LabelTS();
            this.udLMSNRLeak = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRgain = new System.Windows.Forms.LabelTS();
            this.udLMSNRgain = new System.Windows.Forms.NumericUpDownTS();
            this.udLMSNRdelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRdelay = new System.Windows.Forms.LabelTS();
            this.udLMSNRtaps = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSNRtaps = new System.Windows.Forms.LabelTS();
            this.grpDSPLMSANF = new System.Windows.Forms.GroupBoxTS();
            this.lblLMSANFLeak = new System.Windows.Forms.LabelTS();
            this.udLMSANFLeak = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFgain = new System.Windows.Forms.LabelTS();
            this.udLMSANFgain = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFdelay = new System.Windows.Forms.LabelTS();
            this.udLMSANFdelay = new System.Windows.Forms.NumericUpDownTS();
            this.lblLMSANFTaps = new System.Windows.Forms.LabelTS();
            this.udLMSANFtaps = new System.Windows.Forms.NumericUpDownTS();
            this.grpWBIR = new System.Windows.Forms.GroupBoxTS();
            this.btnWBIRSeed = new System.Windows.Forms.ButtonTS();
            this.radWBIRmanual = new System.Windows.Forms.RadioButtonTS();
            this.radWBIRauto = new System.Windows.Forms.RadioButtonTS();
            this.lblWBIRphase = new System.Windows.Forms.LabelTS();
            this.lblWBIRgain = new System.Windows.Forms.LabelTS();
            this.udPhase = new System.Windows.Forms.NumericUpDownTS();
            this.udGain = new System.Windows.Forms.NumericUpDownTS();
            this.tpColours = new System.Windows.Forms.TabPage();
            this.tcColours = new System.Windows.Forms.TabControl();
            this.tpColoursDisplay = new System.Windows.Forms.TabPage();
            this.grpAppWaterfall = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnWaterfallMid = new NaP3.ColorButton();
            this.clrbtnWaterfallHigh = new NaP3.ColorButton();
            this.lblDisplayWaterfallMidColor = new System.Windows.Forms.LabelTS();
            this.lblDisplayWaterfallHighColor = new System.Windows.Forms.LabelTS();
            this.clrbtnWaterfallLow = new NaP3.ColorButton();
            this.lblDisplayWaterfallLowColor = new System.Windows.Forms.LabelTS();
            this.comboColorPalette = new System.Windows.Forms.ComboBoxTS();
            this.grpPanadapterGrid = new System.Windows.Forms.GroupBoxTS();
            this.tbTextAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbZeroLineAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnHGridColor = new NaP3.ColorButton();
            this.lblHGrid = new System.Windows.Forms.LabelTS();
            this.clrbtnGridFine = new NaP3.ColorButton();
            this.lblGridFine = new System.Windows.Forms.LabelTS();
            this.tbHGridColorAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbGridFineAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbGridCourseAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbBackgroundAlpha = new System.Windows.Forms.TrackBarTS();
            this.udDisplayLineWidth = new System.Windows.Forms.NumericUpDownTS();
            this.lblDisplayLineWidth = new System.Windows.Forms.LabelTS();
            this.clrbtnBackground = new NaP3.ColorButton();
            this.lblDisplayDataLineColor = new System.Windows.Forms.LabelTS();
            this.clrbtnGrid = new NaP3.ColorButton();
            this.lblDisplayTextColor = new System.Windows.Forms.LabelTS();
            this.clrbtnZeroLine = new NaP3.ColorButton();
            this.lblDisplayZeroLineColor = new System.Windows.Forms.LabelTS();
            this.clrbtnText = new NaP3.ColorButton();
            this.lblDisplayGridColor = new System.Windows.Forms.LabelTS();
            this.clrbtnDataLine = new NaP3.ColorButton();
            this.lblDisplayBackgroundColor = new System.Windows.Forms.LabelTS();
            this.grpAppPanadapter = new System.Windows.Forms.GroupBoxTS();
            this.tbTXFilterAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbMultiRXFilterAlpha = new System.Windows.Forms.TrackBarTS();
            this.clrbtnSubRXZero = new NaP3.ColorButton();
            this.tbSpotLabelAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbPanFillAlpha = new System.Windows.Forms.TrackBarTS();
            this.tbRX1FilterAlpha = new System.Windows.Forms.TrackBarTS();
            this.lblSubRXZeroLine = new System.Windows.Forms.LabelTS();
            this.clrbtnSubRXFilter = new NaP3.ColorButton();
            this.lblSubRXFilterColor = new System.Windows.Forms.LabelTS();
            this.clrbtnBandEdge = new NaP3.ColorButton();
            this.lblBandEdge = new System.Windows.Forms.LabelTS();
            this.clrbtnTXFilter = new NaP3.ColorButton();
            this.lblTXFilterColor = new System.Windows.Forms.LabelTS();
            this.lblSpotLabelColour = new System.Windows.Forms.LabelTS();
            this.lblPanFillColour = new System.Windows.Forms.LabelTS();
            this.clrbtnSpotLabel = new NaP3.ColorButton();
            this.lblDisplayFilterColor = new System.Windows.Forms.LabelTS();
            this.clrbtnPanFill = new NaP3.ColorButton();
            this.clrbtnFilter = new NaP3.ColorButton();
            this.grpDisplayPeakCursor = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnPeakBackground = new NaP3.ColorButton();
            this.lblPeakBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnPeakText = new NaP3.ColorButton();
            this.lblPeakText = new System.Windows.Forms.LabelTS();
            this.tpColoursGeneral = new System.Windows.Forms.TabPage();
            this.grpDigiMeter = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnMeterDigBackground = new NaP3.ColorButton();
            this.lblMeterDigitalBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterDigText = new NaP3.ColorButton();
            this.lblMeterDigitalText = new System.Windows.Forms.LabelTS();
            this.grpMeterEdge = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnEdgeIndicator = new NaP3.ColorButton();
            this.lblEdgeIndicator = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeBackground = new NaP3.ColorButton();
            this.lblMeterEdgeBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeHigh = new NaP3.ColorButton();
            this.lblMeterEdgeHigh = new System.Windows.Forms.LabelTS();
            this.lblMeterEdgeLow = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterEdgeLow = new NaP3.ColorButton();
            this.grpAppearanceMeter = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnMeterBackground = new NaP3.ColorButton();
            this.lblMeterBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterRight = new NaP3.ColorButton();
            this.lblAppearanceMeterRight = new System.Windows.Forms.LabelTS();
            this.lblAppearanceMeterLeft = new System.Windows.Forms.LabelTS();
            this.clrbtnMeterLeft = new NaP3.ColorButton();
            this.grpButtonColour = new System.Windows.Forms.GroupBoxTS();
            this.lblAppearanceGenBtnSel = new System.Windows.Forms.LabelTS();
            this.clrbtnBtnSel = new NaP3.ColorButton();
            this.btnSkinExport = new System.Windows.Forms.ButtonTS();
            this.grpAppSkins = new System.Windows.Forms.GroupBoxTS();
            this.comboAppSkin = new System.Windows.Forms.ComboBoxTS();
            this.grpAppearanceVFO = new System.Windows.Forms.GroupBoxTS();
            this.clrbtnVFOBackground = new NaP3.ColorButton();
            this.lblVFOBackground = new System.Windows.Forms.LabelTS();
            this.clrbtnVFOSmallColor = new NaP3.ColorButton();
            this.lblVFOSmallColor = new System.Windows.Forms.LabelTS();
            this.chkVFOSmallLSD = new System.Windows.Forms.CheckBoxTS();
            this.clrbtnVFOLight = new NaP3.ColorButton();
            this.clrbtnVFODark = new NaP3.ColorButton();
            this.lblVFOPowerOn = new System.Windows.Forms.LabelTS();
            this.lblVFOPowerOff = new System.Windows.Forms.LabelTS();
            this.tpKeyboard = new System.Windows.Forms.TabPage();
            this.grpKBMode = new System.Windows.Forms.GroupBoxTS();
            this.lblKBModeUp = new System.Windows.Forms.LabelTS();
            this.lblKBModeDown = new System.Windows.Forms.LabelTS();
            this.comboKBModeUp = new System.Windows.Forms.ComboBoxTS();
            this.comboKBModeDown = new System.Windows.Forms.ComboBoxTS();
            this.grpKBBand = new System.Windows.Forms.GroupBoxTS();
            this.lblKBBandUp = new System.Windows.Forms.LabelTS();
            this.lblKBBandDown = new System.Windows.Forms.LabelTS();
            this.comboKBBandUp = new System.Windows.Forms.ComboBoxTS();
            this.comboKBBandDown = new System.Windows.Forms.ComboBoxTS();
            this.grpKBTune = new System.Windows.Forms.GroupBoxTS();
            this.lblKBTuneDigit = new System.Windows.Forms.LabelTS();
            this.lblKBTune7 = new System.Windows.Forms.LabelTS();
            this.lblKBTune6 = new System.Windows.Forms.LabelTS();
            this.lblKBTune5 = new System.Windows.Forms.LabelTS();
            this.lblKBTune4 = new System.Windows.Forms.LabelTS();
            this.lblKBTune3 = new System.Windows.Forms.LabelTS();
            this.lblKBTune2 = new System.Windows.Forms.LabelTS();
            this.comboKBTuneUp7 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown7 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneUp6 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown6 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneUp5 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown5 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneUp4 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown4 = new System.Windows.Forms.ComboBoxTS();
            this.lblKBTune1 = new System.Windows.Forms.LabelTS();
            this.lblKBTuneUp = new System.Windows.Forms.LabelTS();
            this.lblKBTuneDown = new System.Windows.Forms.LabelTS();
            this.comboKBTuneUp3 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown3 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneUp1 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneUp2 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown1 = new System.Windows.Forms.ComboBoxTS();
            this.comboKBTuneDown2 = new System.Windows.Forms.ComboBoxTS();
            this.grpKBFilter = new System.Windows.Forms.GroupBoxTS();
            this.lblKBFilterUp = new System.Windows.Forms.LabelTS();
            this.lblKBFilterDown = new System.Windows.Forms.LabelTS();
            this.comboKBFilterUp = new System.Windows.Forms.ComboBoxTS();
            this.comboKBFilterDown = new System.Windows.Forms.ComboBoxTS();
            this.tpVAC = new System.Windows.Forms.TabPage();
            this.grpAudioSampleRate2 = new System.Windows.Forms.GroupBoxTS();
            this.comboAudioSampleRate2 = new System.Windows.Forms.ComboBoxTS();
            this.grpDirectIQOutput = new System.Windows.Forms.GroupBoxTS();
            this.chkAudioCorrectIQ = new System.Windows.Forms.CheckBoxTS();
            this.chkAudioIQtoVAC = new System.Windows.Forms.CheckBoxTS();
            this.grpAudioVACAutoEnable = new System.Windows.Forms.GroupBoxTS();
            this.chkAudioVACAutoEnable = new System.Windows.Forms.CheckBoxTS();
            this.grpAudio2Stereo = new System.Windows.Forms.GroupBoxTS();
            this.chkAudio2Stereo = new System.Windows.Forms.CheckBoxTS();
            this.grpAudioBuffer2 = new System.Windows.Forms.GroupBoxTS();
            this.comboAudioBuffer2 = new System.Windows.Forms.ComboBoxTS();
            this.grpAudioDetails2 = new System.Windows.Forms.GroupBoxTS();
            this.udAudioVACGainRX = new System.Windows.Forms.NumericUpDownTS();
            this.chkAudioLatencyManual2 = new System.Windows.Forms.CheckBoxTS();
            this.udAudioLatency2 = new System.Windows.Forms.NumericUpDownTS();
            this.comboAudioOutput2 = new System.Windows.Forms.ComboBoxTS();
            this.lblVACgain = new System.Windows.Forms.LabelTS();
            this.lblAudioOutput2 = new System.Windows.Forms.LabelTS();
            this.lblAudioInput2 = new System.Windows.Forms.LabelTS();
            this.lblAudioDriver2 = new System.Windows.Forms.LabelTS();
            this.comboAudioInput2 = new System.Windows.Forms.ComboBoxTS();
            this.comboAudioDriver2 = new System.Windows.Forms.ComboBoxTS();
            this.chkAudioEnableVAC = new System.Windows.Forms.CheckBoxTS();
            this.tpLogging = new System.Windows.Forms.TabPage();
            this.grpLoggingGeneral = new System.Windows.Forms.GroupBox();
            this.chkIncludeCATLogging = new System.Windows.Forms.CheckBoxTS();
            this.checkBoxGeneral = new System.Windows.Forms.CheckBoxTS();
            this.tbGeneral = new System.Windows.Forms.TextBox();
            this.grpLoggingCATin = new System.Windows.Forms.GroupBox();
            this.checkBoxIncomingCAT = new System.Windows.Forms.CheckBoxTS();
            this.tbIncomingCAT = new System.Windows.Forms.TextBox();
            this.grpLoggingCATout = new System.Windows.Forms.GroupBox();
            this.checkBoxOutgoingCAT = new System.Windows.Forms.CheckBoxTS();
            this.tbOutgoingCAT = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnExportDB = new System.Windows.Forms.ButtonTS();
            this.btnImportDB = new System.Windows.Forms.ButtonTS();
            this.btnResetDB = new System.Windows.Forms.ButtonTS();
            this.btnApply = new System.Windows.Forms.ButtonTS();
            this.btnCancel = new System.Windows.Forms.ButtonTS();
            this.btnOK = new System.Windows.Forms.ButtonTS();
            this.chkVACCombine = new System.Windows.Forms.CheckBoxTS();
            this.timer_sweep = new System.Windows.Forms.Timer(this.components);
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.tcSetup.SuspendLayout();
            this.tpInput.SuspendLayout();
            this.grpConfigureDevice.SuspendLayout();
            this.grpAudioDetails1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udSampleOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udAudioLatency1)).BeginInit();
            this.tpRig.SuspendLayout();
            this.grpRigTimingBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udRigTuningCATInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigTuningPollingInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigPollingLockoutTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigPollingInterval)).BeginInit();
            this.grpOptionalPollingCommandsBox.SuspendLayout();
            this.grpRigTypeBox.SuspendLayout();
            this.grpFreqLimits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udMinFrequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udMaxFrequency)).BeginInit();
            this.grpGlobalOffset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udIFGlobalOffset)).BeginInit();
            this.grpIFOffsets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udIFPKTU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFSKU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFCWU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFPKTL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFSKL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFCWL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFAM)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFUSB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFLSB)).BeginInit();
            this.grpRigSerialBox.SuspendLayout();
            this.tpDisplay.SuspendLayout();
            this.grpBandPlan.SuspendLayout();
            this.grpDisplayMultimeter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udMeterDigitalDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterAvg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiPeakHoldTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterDelay)).BeginInit();
            this.grpDisplayDriverEngine.SuspendLayout();
            this.grpDisplayScopeMode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayScopeTime)).BeginInit();
            this.grpDisplayWaterfall.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallLowLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallHighLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallUpdatePeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallAvgTime)).BeginInit();
            this.grpDisplayRefreshRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayPeakText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayFPS)).BeginInit();
            this.grpDisplaySpectrumGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayAVGTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridStep)).BeginInit();
            this.tpOptions.SuspendLayout();
            this.grpTonePairs.SuspendLayout();
            this.grpDSPCWPitch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPCWPitch)).BeginInit();
            this.grpOptMisc.SuspendLayout();
            this.grpOptQuickQSY.SuspendLayout();
            this.grpGenTuningOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udOptClickTuneOffsetDIGL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptClickTuneOffsetDIGU)).BeginInit();
            this.tpDSP.SuspendLayout();
            this.grpDSPWindow.SuspendLayout();
            this.grpNRANFPosistion.SuspendLayout();
            this.grpAMSAM.SuspendLayout();
            this.grpAMSBSEL.SuspendLayout();
            this.grpDSPAGC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAGCHangThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCHangTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCMaxGaindB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCDecay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCAttack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCFixedGaindB)).BeginInit();
            this.grpDSPNB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB)).BeginInit();
            this.grpDSPLMSNR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRLeak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRdelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRtaps)).BeginInit();
            this.grpDSPLMSANF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFLeak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFgain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFdelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFtaps)).BeginInit();
            this.grpWBIR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udPhase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udGain)).BeginInit();
            this.tpColours.SuspendLayout();
            this.tcColours.SuspendLayout();
            this.tpColoursDisplay.SuspendLayout();
            this.grpAppWaterfall.SuspendLayout();
            this.grpPanadapterGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbTextAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbZeroLineAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbHGridColorAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridFineAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridCourseAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBackgroundAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayLineWidth)).BeginInit();
            this.grpAppPanadapter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbTXFilterAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbMultiRXFilterAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpotLabelAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbPanFillAlpha)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1FilterAlpha)).BeginInit();
            this.grpDisplayPeakCursor.SuspendLayout();
            this.tpColoursGeneral.SuspendLayout();
            this.grpDigiMeter.SuspendLayout();
            this.grpMeterEdge.SuspendLayout();
            this.grpAppearanceMeter.SuspendLayout();
            this.grpButtonColour.SuspendLayout();
            this.grpAppSkins.SuspendLayout();
            this.grpAppearanceVFO.SuspendLayout();
            this.tpKeyboard.SuspendLayout();
            this.grpKBMode.SuspendLayout();
            this.grpKBBand.SuspendLayout();
            this.grpKBTune.SuspendLayout();
            this.grpKBFilter.SuspendLayout();
            this.tpVAC.SuspendLayout();
            this.grpAudioSampleRate2.SuspendLayout();
            this.grpDirectIQOutput.SuspendLayout();
            this.grpAudioVACAutoEnable.SuspendLayout();
            this.grpAudio2Stereo.SuspendLayout();
            this.grpAudioBuffer2.SuspendLayout();
            this.grpAudioDetails2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udAudioVACGainRX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udAudioLatency2)).BeginInit();
            this.tpLogging.SuspendLayout();
            this.grpLoggingGeneral.SuspendLayout();
            this.grpLoggingCATin.SuspendLayout();
            this.grpLoggingCATout.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcSetup
            // 
            this.tcSetup.Controls.Add(this.tpInput);
            this.tcSetup.Controls.Add(this.tpRig);
            this.tcSetup.Controls.Add(this.tpDisplay);
            this.tcSetup.Controls.Add(this.tpOptions);
            this.tcSetup.Controls.Add(this.tpDSP);
            this.tcSetup.Controls.Add(this.tpColours);
            this.tcSetup.Controls.Add(this.tpKeyboard);
            this.tcSetup.Controls.Add(this.tpVAC);
            this.tcSetup.Location = new System.Drawing.Point(8, 10);
            this.tcSetup.Name = "tcSetup";
            this.tcSetup.SelectedIndex = 0;
            this.tcSetup.Size = new System.Drawing.Size(592, 312);
            this.tcSetup.TabIndex = 16;
            // 
            // tpInput
            // 
            this.tpInput.Controls.Add(this.grpConfigureDevice);
            this.tpInput.Controls.Add(this.grpAudioDetails1);
            this.tpInput.Location = new System.Drawing.Point(4, 22);
            this.tpInput.Name = "tpInput";
            this.tpInput.Size = new System.Drawing.Size(584, 286);
            this.tpInput.TabIndex = 0;
            this.tpInput.Text = "  Input ";
            // 
            // grpConfigureDevice
            // 
            this.grpConfigureDevice.Controls.Add(this.chkAudioSwap);
            this.grpConfigureDevice.Controls.Add(this.comboAudioSampleRate1);
            this.grpConfigureDevice.Controls.Add(this.lblSampleRate);
            this.grpConfigureDevice.Controls.Add(this.comboInputDevice);
            this.grpConfigureDevice.Controls.Add(this.btnSetLevel);
            this.grpConfigureDevice.Controls.Add(this.btnConfigureDevice);
            this.grpConfigureDevice.Location = new System.Drawing.Point(6, 13);
            this.grpConfigureDevice.Name = "grpConfigureDevice";
            this.grpConfigureDevice.Size = new System.Drawing.Size(329, 261);
            this.grpConfigureDevice.TabIndex = 37;
            this.grpConfigureDevice.TabStop = false;
            this.grpConfigureDevice.Text = "Device";
            // 
            // chkAudioSwap
            // 
            this.chkAudioSwap.AutoSize = true;
            this.chkAudioSwap.Image = null;
            this.chkAudioSwap.Location = new System.Drawing.Point(135, 133);
            this.chkAudioSwap.Name = "chkAudioSwap";
            this.chkAudioSwap.Size = new System.Drawing.Size(67, 17);
            this.chkAudioSwap.TabIndex = 28;
            this.chkAudioSwap.Text = "Swap IQ";
            this.toolTip1.SetToolTip(this.chkAudioSwap, "Swaps the inputs");
            this.chkAudioSwap.UseVisualStyleBackColor = true;
            this.chkAudioSwap.CheckedChanged += new System.EventHandler(this.chkAudioSwap_CheckedChanged);
            // 
            // comboAudioSampleRate1
            // 
            this.comboAudioSampleRate1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioSampleRate1.DropDownWidth = 60;
            this.comboAudioSampleRate1.Items.AddRange(new object[] {
            "48000"});
            this.comboAudioSampleRate1.Location = new System.Drawing.Point(135, 86);
            this.comboAudioSampleRate1.Name = "comboAudioSampleRate1";
            this.comboAudioSampleRate1.Size = new System.Drawing.Size(60, 21);
            this.comboAudioSampleRate1.TabIndex = 4;
            this.toolTip1.SetToolTip(this.comboAudioSampleRate1, "Sample Rate -- Higher sampling rates yield a wider panadapter and less latency at" +
        " a cost of CPU% and filter sharpness");
            this.comboAudioSampleRate1.SelectedIndexChanged += new System.EventHandler(this.comboAudioSampleRate1_SelectedIndexChanged);
            // 
            // lblSampleRate
            // 
            this.lblSampleRate.AutoSize = true;
            this.lblSampleRate.Image = null;
            this.lblSampleRate.Location = new System.Drawing.Point(128, 70);
            this.lblSampleRate.Name = "lblSampleRate";
            this.lblSampleRate.Size = new System.Drawing.Size(74, 13);
            this.lblSampleRate.TabIndex = 26;
            this.lblSampleRate.Text = "Sample Rate :";
            this.lblSampleRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboInputDevice
            // 
            this.comboInputDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboInputDevice.DropDownWidth = 140;
            this.comboInputDevice.ItemHeight = 13;
            this.comboInputDevice.Items.AddRange(new object[] {
            "Sound Card",
            "FUNcube Dongle Pro+"});
            this.comboInputDevice.Location = new System.Drawing.Point(94, 29);
            this.comboInputDevice.Name = "comboInputDevice";
            this.comboInputDevice.Size = new System.Drawing.Size(140, 21);
            this.comboInputDevice.TabIndex = 0;
            this.comboInputDevice.SelectedIndexChanged += new System.EventHandler(this.comboInputDevice_SelectedIndexChanged);
            // 
            // btnSetLevel
            // 
            this.btnSetLevel.Image = null;
            this.btnSetLevel.Location = new System.Drawing.Point(131, 170);
            this.btnSetLevel.Name = "btnSetLevel";
            this.btnSetLevel.Size = new System.Drawing.Size(75, 23);
            this.btnSetLevel.TabIndex = 27;
            this.btnSetLevel.Text = "Set Levels";
            this.toolTip1.SetToolTip(this.btnSetLevel, "With ClickTune off, enables spectrum level set with mousewheel when cursor hovere" +
        "d over spectrum.\r\n");
            this.btnSetLevel.UseVisualStyleBackColor = true;
            this.btnSetLevel.Click += new System.EventHandler(this.btnSetLevel_Click);
            // 
            // btnConfigureDevice
            // 
            this.btnConfigureDevice.Image = null;
            this.btnConfigureDevice.Location = new System.Drawing.Point(131, 213);
            this.btnConfigureDevice.Name = "btnConfigureDevice";
            this.btnConfigureDevice.Size = new System.Drawing.Size(75, 23);
            this.btnConfigureDevice.TabIndex = 27;
            this.btnConfigureDevice.Text = "Configure";
            this.toolTip1.SetToolTip(this.btnConfigureDevice, "Configures FUNcube Dongle Pro+ if connected");
            this.btnConfigureDevice.UseVisualStyleBackColor = true;
            this.btnConfigureDevice.Visible = false;
            this.btnConfigureDevice.Click += new System.EventHandler(this.btnConfigureDevice_Click);
            // 
            // grpAudioDetails1
            // 
            this.grpAudioDetails1.Controls.Add(this.chkDCBlock);
            this.grpAudioDetails1.Controls.Add(this.lblSampleOffset);
            this.grpAudioDetails1.Controls.Add(this.chkAudioLatencyManual1);
            this.grpAudioDetails1.Controls.Add(this.udSampleOffset);
            this.grpAudioDetails1.Controls.Add(this.udAudioLatency1);
            this.grpAudioDetails1.Controls.Add(this.lblAudioOutput1);
            this.grpAudioDetails1.Controls.Add(this.lblAudioInput1);
            this.grpAudioDetails1.Controls.Add(this.lblAudioDriver1);
            this.grpAudioDetails1.Controls.Add(this.comboAudioInput1);
            this.grpAudioDetails1.Controls.Add(this.comboAudioDriver1);
            this.grpAudioDetails1.Controls.Add(this.comboAudioOutput1);
            this.grpAudioDetails1.Location = new System.Drawing.Point(341, 13);
            this.grpAudioDetails1.Name = "grpAudioDetails1";
            this.grpAudioDetails1.Size = new System.Drawing.Size(235, 261);
            this.grpAudioDetails1.TabIndex = 35;
            this.grpAudioDetails1.TabStop = false;
            this.grpAudioDetails1.Text = "Sound Card";
            // 
            // chkDCBlock
            // 
            this.chkDCBlock.AutoSize = true;
            this.chkDCBlock.Image = null;
            this.chkDCBlock.Location = new System.Drawing.Point(27, 219);
            this.chkDCBlock.Name = "chkDCBlock";
            this.chkDCBlock.Size = new System.Drawing.Size(71, 17);
            this.chkDCBlock.TabIndex = 135;
            this.chkDCBlock.Text = "DC Block";
            this.toolTip1.SetToolTip(this.chkDCBlock, "This helps to reduce the centre hump with some cards.");
            this.chkDCBlock.UseVisualStyleBackColor = true;
            this.chkDCBlock.CheckedChanged += new System.EventHandler(this.chkDCBlock_CheckedChanged);
            // 
            // lblSampleOffset
            // 
            this.lblSampleOffset.AutoSize = true;
            this.lblSampleOffset.Image = null;
            this.lblSampleOffset.Location = new System.Drawing.Point(122, 213);
            this.lblSampleOffset.Name = "lblSampleOffset";
            this.lblSampleOffset.Size = new System.Drawing.Size(42, 26);
            this.lblSampleOffset.TabIndex = 26;
            this.lblSampleOffset.Text = "Sample\r\noffset :";
            this.lblSampleOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chkAudioLatencyManual1
            // 
            this.chkAudioLatencyManual1.BackColor = System.Drawing.Color.Transparent;
            this.chkAudioLatencyManual1.Image = null;
            this.chkAudioLatencyManual1.Location = new System.Drawing.Point(27, 177);
            this.chkAudioLatencyManual1.Name = "chkAudioLatencyManual1";
            this.chkAudioLatencyManual1.Size = new System.Drawing.Size(143, 16);
            this.chkAudioLatencyManual1.TabIndex = 5;
            this.chkAudioLatencyManual1.Text = "Add latency          mSec:";
            this.chkAudioLatencyManual1.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.chkAudioLatencyManual1.UseVisualStyleBackColor = false;
            this.chkAudioLatencyManual1.CheckedChanged += new System.EventHandler(this.chkAudioLatencyManual1_CheckedChanged);
            // 
            // udSampleOffset
            // 
            this.udSampleOffset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.udSampleOffset.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udSampleOffset.Location = new System.Drawing.Point(172, 217);
            this.udSampleOffset.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udSampleOffset.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.udSampleOffset.Name = "udSampleOffset";
            this.udSampleOffset.Size = new System.Drawing.Size(48, 20);
            this.udSampleOffset.TabIndex = 25;
            this.udSampleOffset.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.toolTip1.SetToolTip(this.udSampleOffset, "Offset between sound samples, only needed for a few cheap cards.");
            this.udSampleOffset.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udSampleOffset.ValueChanged += new System.EventHandler(this.udSampleOffset_ValueChanged);
            this.udSampleOffset.LostFocus += new System.EventHandler(this.udSampleOffset_LostFocus);
            // 
            // udAudioLatency1
            // 
            this.udAudioLatency1.Enabled = false;
            this.udAudioLatency1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udAudioLatency1.Location = new System.Drawing.Point(172, 175);
            this.udAudioLatency1.Maximum = new decimal(new int[] {
            240,
            0,
            0,
            0});
            this.udAudioLatency1.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udAudioLatency1.Name = "udAudioLatency1";
            this.udAudioLatency1.Size = new System.Drawing.Size(48, 20);
            this.udAudioLatency1.TabIndex = 0;
            this.udAudioLatency1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udAudioLatency1, "Adds latency/stability to the audio subsystem.  Not needed when using ASIO driver" +
        ".  Mainly for compatibility.  The Manual setting should only be used for unsuppo" +
        "rted cards.");
            this.udAudioLatency1.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.udAudioLatency1.ValueChanged += new System.EventHandler(this.udAudioLatency1_ValueChanged);
            this.udAudioLatency1.LostFocus += new System.EventHandler(this.udAudioLatency1_LostFocus);
            // 
            // lblAudioOutput1
            // 
            this.lblAudioOutput1.Image = null;
            this.lblAudioOutput1.Location = new System.Drawing.Point(6, 120);
            this.lblAudioOutput1.Name = "lblAudioOutput1";
            this.lblAudioOutput1.Size = new System.Drawing.Size(48, 16);
            this.lblAudioOutput1.TabIndex = 6;
            this.lblAudioOutput1.Text = "Output :";
            this.lblAudioOutput1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAudioInput1
            // 
            this.lblAudioInput1.Image = null;
            this.lblAudioInput1.Location = new System.Drawing.Point(6, 75);
            this.lblAudioInput1.Name = "lblAudioInput1";
            this.lblAudioInput1.Size = new System.Drawing.Size(48, 16);
            this.lblAudioInput1.TabIndex = 4;
            this.lblAudioInput1.Text = "Input :";
            this.lblAudioInput1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAudioDriver1
            // 
            this.lblAudioDriver1.Image = null;
            this.lblAudioDriver1.Location = new System.Drawing.Point(7, 30);
            this.lblAudioDriver1.Name = "lblAudioDriver1";
            this.lblAudioDriver1.Size = new System.Drawing.Size(48, 16);
            this.lblAudioDriver1.TabIndex = 3;
            this.lblAudioDriver1.Text = "Driver :";
            this.lblAudioDriver1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboAudioInput1
            // 
            this.comboAudioInput1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioInput1.DropDownWidth = 160;
            this.comboAudioInput1.ItemHeight = 13;
            this.comboAudioInput1.Location = new System.Drawing.Point(61, 74);
            this.comboAudioInput1.Name = "comboAudioInput1";
            this.comboAudioInput1.Size = new System.Drawing.Size(160, 21);
            this.comboAudioInput1.TabIndex = 1;
            this.toolTip1.SetToolTip(this.comboAudioInput1, "Input Audio Device");
            this.comboAudioInput1.SelectedIndexChanged += new System.EventHandler(this.comboAudioInput1_SelectedIndexChanged);
            // 
            // comboAudioDriver1
            // 
            this.comboAudioDriver1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioDriver1.DropDownWidth = 160;
            this.comboAudioDriver1.ItemHeight = 13;
            this.comboAudioDriver1.Location = new System.Drawing.Point(61, 29);
            this.comboAudioDriver1.Name = "comboAudioDriver1";
            this.comboAudioDriver1.Size = new System.Drawing.Size(160, 21);
            this.comboAudioDriver1.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboAudioDriver1, "Sound Card Driver Selection");
            this.comboAudioDriver1.SelectedIndexChanged += new System.EventHandler(this.comboAudioDriver1_SelectedIndexChanged);
            // 
            // comboAudioOutput1
            // 
            this.comboAudioOutput1.DisplayMember = "sdfg";
            this.comboAudioOutput1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioOutput1.DropDownWidth = 160;
            this.comboAudioOutput1.ItemHeight = 13;
            this.comboAudioOutput1.Location = new System.Drawing.Point(60, 119);
            this.comboAudioOutput1.Name = "comboAudioOutput1";
            this.comboAudioOutput1.Size = new System.Drawing.Size(160, 21);
            this.comboAudioOutput1.TabIndex = 5;
            this.toolTip1.SetToolTip(this.comboAudioOutput1, "Output Audio Device");
            this.comboAudioOutput1.SelectedIndexChanged += new System.EventHandler(this.comboAudioOutput1_SelectedIndexChanged);
            // 
            // tpRig
            // 
            this.tpRig.BackColor = System.Drawing.SystemColors.Control;
            this.tpRig.Controls.Add(this.grpRigTimingBox);
            this.tpRig.Controls.Add(this.grpOptionalPollingCommandsBox);
            this.tpRig.Controls.Add(this.grpRigTypeBox);
            this.tpRig.Controls.Add(this.grpFreqLimits);
            this.tpRig.Controls.Add(this.grpGlobalOffset);
            this.tpRig.Controls.Add(this.grpIFOffsets);
            this.tpRig.Controls.Add(this.grpRigSerialBox);
            this.tpRig.Location = new System.Drawing.Point(4, 22);
            this.tpRig.Name = "tpRig";
            this.tpRig.Padding = new System.Windows.Forms.Padding(3);
            this.tpRig.Size = new System.Drawing.Size(584, 286);
            this.tpRig.TabIndex = 7;
            this.tpRig.Text = "    Rig    ";
            // 
            // grpRigTimingBox
            // 
            this.grpRigTimingBox.Controls.Add(this.lblTunibCATinterval);
            this.grpRigTimingBox.Controls.Add(this.udRigTuningCATInterval);
            this.grpRigTimingBox.Controls.Add(this.labelRigTuningPollingInterval);
            this.grpRigTimingBox.Controls.Add(this.udRigTuningPollingInterval);
            this.grpRigTimingBox.Controls.Add(this.labelRigPollingLockoutTime);
            this.grpRigTimingBox.Controls.Add(this.udRigPollingLockoutTime);
            this.grpRigTimingBox.Controls.Add(this.labelRigPollingInterval);
            this.grpRigTimingBox.Controls.Add(this.udRigPollingInterval);
            this.grpRigTimingBox.Location = new System.Drawing.Point(374, 143);
            this.grpRigTimingBox.Name = "grpRigTimingBox";
            this.grpRigTimingBox.Size = new System.Drawing.Size(192, 137);
            this.grpRigTimingBox.TabIndex = 99;
            this.grpRigTimingBox.TabStop = false;
            this.grpRigTimingBox.Text = "Rig Timing (ms)";
            this.toolTip1.SetToolTip(this.grpRigTimingBox, "Configurable Timeouts and Intervals used for polling information from the Rig");
            // 
            // lblTunibCATinterval
            // 
            this.lblTunibCATinterval.Image = null;
            this.lblTunibCATinterval.Location = new System.Drawing.Point(6, 71);
            this.lblTunibCATinterval.Name = "lblTunibCATinterval";
            this.lblTunibCATinterval.Size = new System.Drawing.Size(120, 20);
            this.lblTunibCATinterval.TabIndex = 20;
            this.lblTunibCATinterval.Text = "Tuning CAT Interval:";
            this.lblTunibCATinterval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udRigTuningCATInterval
            // 
            this.udRigTuningCATInterval.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigTuningCATInterval.Location = new System.Drawing.Point(132, 71);
            this.udRigTuningCATInterval.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udRigTuningCATInterval.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigTuningCATInterval.Name = "udRigTuningCATInterval";
            this.udRigTuningCATInterval.Size = new System.Drawing.Size(51, 20);
            this.udRigTuningCATInterval.TabIndex = 8;
            this.udRigTuningCATInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udRigTuningCATInterval, "Interval at which frequency information is sent to the Rig while tuning in PowerS" +
        "DR");
            this.udRigTuningCATInterval.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udRigTuningCATInterval.ValueChanged += new System.EventHandler(this.udRigTuningCATInterval_ValueChanged);
            // 
            // labelRigTuningPollingInterval
            // 
            this.labelRigTuningPollingInterval.Image = null;
            this.labelRigTuningPollingInterval.Location = new System.Drawing.Point(6, 45);
            this.labelRigTuningPollingInterval.Name = "labelRigTuningPollingInterval";
            this.labelRigTuningPollingInterval.Size = new System.Drawing.Size(120, 20);
            this.labelRigTuningPollingInterval.TabIndex = 18;
            this.labelRigTuningPollingInterval.Text = "Tuning Polling Interval:";
            this.labelRigTuningPollingInterval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udRigTuningPollingInterval
            // 
            this.udRigTuningPollingInterval.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigTuningPollingInterval.Location = new System.Drawing.Point(132, 45);
            this.udRigTuningPollingInterval.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udRigTuningPollingInterval.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigTuningPollingInterval.Name = "udRigTuningPollingInterval";
            this.udRigTuningPollingInterval.Size = new System.Drawing.Size(51, 20);
            this.udRigTuningPollingInterval.TabIndex = 7;
            this.udRigTuningPollingInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udRigTuningPollingInterval, "Interval at which frequency information is polled from the Rig while tuning on th" +
        "e Rig\'s VFO knob");
            this.udRigTuningPollingInterval.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udRigTuningPollingInterval.ValueChanged += new System.EventHandler(this.udRigTuningPollingInterval_ValueChanged);
            // 
            // labelRigPollingLockoutTime
            // 
            this.labelRigPollingLockoutTime.Image = null;
            this.labelRigPollingLockoutTime.Location = new System.Drawing.Point(6, 97);
            this.labelRigPollingLockoutTime.Name = "labelRigPollingLockoutTime";
            this.labelRigPollingLockoutTime.Size = new System.Drawing.Size(120, 20);
            this.labelRigPollingLockoutTime.TabIndex = 16;
            this.labelRigPollingLockoutTime.Text = "Polling Lockout Time:";
            this.labelRigPollingLockoutTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udRigPollingLockoutTime
            // 
            this.udRigPollingLockoutTime.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigPollingLockoutTime.Location = new System.Drawing.Point(132, 97);
            this.udRigPollingLockoutTime.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udRigPollingLockoutTime.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udRigPollingLockoutTime.Name = "udRigPollingLockoutTime";
            this.udRigPollingLockoutTime.Size = new System.Drawing.Size(51, 20);
            this.udRigPollingLockoutTime.TabIndex = 9;
            this.udRigPollingLockoutTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udRigPollingLockoutTime, "Amount of time to lockout Rig Polling while Rig commands are executed as a result" +
        " of UI changes");
            this.udRigPollingLockoutTime.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udRigPollingLockoutTime.ValueChanged += new System.EventHandler(this.udRigPollingLockoutTime_ValueChanged);
            // 
            // labelRigPollingInterval
            // 
            this.labelRigPollingInterval.Image = null;
            this.labelRigPollingInterval.Location = new System.Drawing.Point(6, 19);
            this.labelRigPollingInterval.Name = "labelRigPollingInterval";
            this.labelRigPollingInterval.Size = new System.Drawing.Size(120, 20);
            this.labelRigPollingInterval.TabIndex = 14;
            this.labelRigPollingInterval.Text = "Polling Interval:";
            this.labelRigPollingInterval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udRigPollingInterval
            // 
            this.udRigPollingInterval.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udRigPollingInterval.Location = new System.Drawing.Point(132, 19);
            this.udRigPollingInterval.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udRigPollingInterval.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udRigPollingInterval.Name = "udRigPollingInterval";
            this.udRigPollingInterval.Size = new System.Drawing.Size(51, 20);
            this.udRigPollingInterval.TabIndex = 6;
            this.udRigPollingInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udRigPollingInterval, "Interval at which information is polled from the Rig");
            this.udRigPollingInterval.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.udRigPollingInterval.ValueChanged += new System.EventHandler(this.udRigPollingInterval_ValueChanged);
            // 
            // grpOptionalPollingCommandsBox
            // 
            this.grpOptionalPollingCommandsBox.Controls.Add(this.chkRigPollFilterShift);
            this.grpOptionalPollingCommandsBox.Controls.Add(this.chkRigPollFilterWidth);
            this.grpOptionalPollingCommandsBox.Controls.Add(this.chkRigPollIFFreq);
            this.grpOptionalPollingCommandsBox.Controls.Add(this.chkRigPollVFOB);
            this.grpOptionalPollingCommandsBox.Location = new System.Drawing.Point(15, 154);
            this.grpOptionalPollingCommandsBox.Name = "grpOptionalPollingCommandsBox";
            this.grpOptionalPollingCommandsBox.Size = new System.Drawing.Size(107, 126);
            this.grpOptionalPollingCommandsBox.TabIndex = 98;
            this.grpOptionalPollingCommandsBox.TabStop = false;
            this.grpOptionalPollingCommandsBox.Text = "CAT Polling";
            this.toolTip1.SetToolTip(this.grpOptionalPollingCommandsBox, "Commands polled on the Rig\r\n");
            // 
            // chkRigPollFilterShift
            // 
            this.chkRigPollFilterShift.AutoSize = true;
            this.chkRigPollFilterShift.Enabled = false;
            this.chkRigPollFilterShift.Image = null;
            this.chkRigPollFilterShift.Location = new System.Drawing.Point(9, 88);
            this.chkRigPollFilterShift.Name = "chkRigPollFilterShift";
            this.chkRigPollFilterShift.Size = new System.Drawing.Size(72, 17);
            this.chkRigPollFilterShift.TabIndex = 12;
            this.chkRigPollFilterShift.Text = "Filter Shift";
            this.toolTip1.SetToolTip(this.chkRigPollFilterShift, "Only on rigs with IS in CAT commands, eg K3, Yaesus\r\n");
            this.chkRigPollFilterShift.UseVisualStyleBackColor = true;
            this.chkRigPollFilterShift.CheckedChanged += new System.EventHandler(this.chkRigPollFilterShift_CheckedChanged);
            // 
            // chkRigPollFilterWidth
            // 
            this.chkRigPollFilterWidth.AutoSize = true;
            this.chkRigPollFilterWidth.Enabled = false;
            this.chkRigPollFilterWidth.Image = null;
            this.chkRigPollFilterWidth.Location = new System.Drawing.Point(9, 65);
            this.chkRigPollFilterWidth.Name = "chkRigPollFilterWidth";
            this.chkRigPollFilterWidth.Size = new System.Drawing.Size(79, 17);
            this.chkRigPollFilterWidth.TabIndex = 11;
            this.chkRigPollFilterWidth.Text = "Filter Width";
            this.toolTip1.SetToolTip(this.chkRigPollFilterWidth, "Poll for RX Filter Width");
            this.chkRigPollFilterWidth.UseVisualStyleBackColor = true;
            this.chkRigPollFilterWidth.CheckedChanged += new System.EventHandler(this.chkRigPollFilterWidth_CheckedChanged);
            // 
            // chkRigPollIFFreq
            // 
            this.chkRigPollIFFreq.AutoSize = true;
            this.chkRigPollIFFreq.Enabled = false;
            this.chkRigPollIFFreq.Image = null;
            this.chkRigPollIFFreq.Location = new System.Drawing.Point(9, 42);
            this.chkRigPollIFFreq.Name = "chkRigPollIFFreq";
            this.chkRigPollIFFreq.Size = new System.Drawing.Size(88, 17);
            this.chkRigPollIFFreq.TabIndex = 10;
            this.chkRigPollIFFreq.Text = "IF Frequency";
            this.toolTip1.SetToolTip(this.chkRigPollIFFreq, "Poll for IF Frequency");
            this.chkRigPollIFFreq.UseVisualStyleBackColor = true;
            this.chkRigPollIFFreq.CheckedChanged += new System.EventHandler(this.chkRigPollIFFreq_CheckedChanged);
            // 
            // chkRigPollVFOB
            // 
            this.chkRigPollVFOB.AutoSize = true;
            this.chkRigPollVFOB.Image = null;
            this.chkRigPollVFOB.Location = new System.Drawing.Point(9, 19);
            this.chkRigPollVFOB.Name = "chkRigPollVFOB";
            this.chkRigPollVFOB.Size = new System.Drawing.Size(57, 17);
            this.chkRigPollVFOB.TabIndex = 9;
            this.chkRigPollVFOB.Text = "VFO-B";
            this.toolTip1.SetToolTip(this.chkRigPollVFOB, "Poll for VFO-B");
            this.chkRigPollVFOB.UseVisualStyleBackColor = true;
            this.chkRigPollVFOB.CheckedChanged += new System.EventHandler(this.chkRigPollVFOB_CheckedChanged);
            // 
            // grpRigTypeBox
            // 
            this.grpRigTypeBox.Controls.Add(this.comboRigType);
            this.grpRigTypeBox.Location = new System.Drawing.Point(15, 6);
            this.grpRigTypeBox.Name = "grpRigTypeBox";
            this.grpRigTypeBox.Size = new System.Drawing.Size(141, 55);
            this.grpRigTypeBox.TabIndex = 96;
            this.grpRigTypeBox.TabStop = false;
            this.grpRigTypeBox.Text = "Rig Type";
            // 
            // comboRigType
            // 
            this.comboRigType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRigType.FormattingEnabled = true;
            this.comboRigType.Items.AddRange(new object[] {
            "Elecraft K2",
            "Elecraft K3",
            "Elecraft KX3",
            "Yaesu FT-950",
            "Yaesu FT-2000",
            "Yaesu FT-5000",
            "TenTec Orion",
            "Kenwood TS-940S",
            "Kenwood TS-950",
            "Ham Radio Deluxe"});
            this.comboRigType.Location = new System.Drawing.Point(9, 20);
            this.comboRigType.Name = "comboRigType";
            this.comboRigType.Size = new System.Drawing.Size(123, 21);
            this.comboRigType.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboRigType, "Defines what kind of rig will control NaP3");
            this.comboRigType.SelectedIndexChanged += new System.EventHandler(this.comboRigType_SelectedIndexChanged);
            // 
            // grpFreqLimits
            // 
            this.grpFreqLimits.Controls.Add(this.lblFreqMin);
            this.grpFreqLimits.Controls.Add(this.udMinFrequency);
            this.grpFreqLimits.Controls.Add(this.lblFreqMax);
            this.grpFreqLimits.Controls.Add(this.udMaxFrequency);
            this.grpFreqLimits.Location = new System.Drawing.Point(374, 62);
            this.grpFreqLimits.Name = "grpFreqLimits";
            this.grpFreqLimits.Size = new System.Drawing.Size(192, 75);
            this.grpFreqLimits.TabIndex = 12;
            this.grpFreqLimits.TabStop = false;
            this.grpFreqLimits.Text = "Frequency Limits (Mhz)";
            // 
            // lblFreqMin
            // 
            this.lblFreqMin.Location = new System.Drawing.Point(31, 19);
            this.lblFreqMin.Name = "lblFreqMin";
            this.lblFreqMin.Size = new System.Drawing.Size(61, 20);
            this.lblFreqMin.TabIndex = 6;
            this.lblFreqMin.Text = "Minimum:";
            this.lblFreqMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udMinFrequency
            // 
            this.udMinFrequency.DecimalPlaces = 6;
            this.udMinFrequency.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udMinFrequency.Location = new System.Drawing.Point(95, 19);
            this.udMinFrequency.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.udMinFrequency.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udMinFrequency.Name = "udMinFrequency";
            this.udMinFrequency.Size = new System.Drawing.Size(78, 20);
            this.udMinFrequency.TabIndex = 13;
            this.udMinFrequency.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udMinFrequency, "Minimum Frequency of External Rig");
            this.udMinFrequency.Value = new decimal(new int[] {
            3,
            0,
            0,
            131072});
            this.udMinFrequency.ValueChanged += new System.EventHandler(this.udMinFrequency_ValueChanged);
            // 
            // lblFreqMax
            // 
            this.lblFreqMax.Location = new System.Drawing.Point(31, 45);
            this.lblFreqMax.Name = "lblFreqMax";
            this.lblFreqMax.Size = new System.Drawing.Size(61, 20);
            this.lblFreqMax.TabIndex = 4;
            this.lblFreqMax.Text = "Maximum:";
            this.lblFreqMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udMaxFrequency
            // 
            this.udMaxFrequency.DecimalPlaces = 6;
            this.udMaxFrequency.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udMaxFrequency.Location = new System.Drawing.Point(95, 45);
            this.udMaxFrequency.Maximum = new decimal(new int[] {
            10500,
            0,
            0,
            0});
            this.udMaxFrequency.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udMaxFrequency.Name = "udMaxFrequency";
            this.udMaxFrequency.Size = new System.Drawing.Size(78, 20);
            this.udMaxFrequency.TabIndex = 14;
            this.udMaxFrequency.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udMaxFrequency, "Maximum Frequency of External Rig");
            this.udMaxFrequency.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.udMaxFrequency.ValueChanged += new System.EventHandler(this.udMaxFrequency_ValueChanged);
            // 
            // grpGlobalOffset
            // 
            this.grpGlobalOffset.Controls.Add(this.lblGlobalOffset);
            this.grpGlobalOffset.Controls.Add(this.udIFGlobalOffset);
            this.grpGlobalOffset.Location = new System.Drawing.Point(374, 6);
            this.grpGlobalOffset.Name = "grpGlobalOffset";
            this.grpGlobalOffset.Size = new System.Drawing.Size(192, 50);
            this.grpGlobalOffset.TabIndex = 10;
            this.grpGlobalOffset.TabStop = false;
            this.grpGlobalOffset.Text = "Frequency Offset  (Hz)";
            // 
            // lblGlobalOffset
            // 
            this.lblGlobalOffset.Location = new System.Drawing.Point(11, 19);
            this.lblGlobalOffset.Name = "lblGlobalOffset";
            this.lblGlobalOffset.Size = new System.Drawing.Size(77, 20);
            this.lblGlobalOffset.TabIndex = 8;
            this.lblGlobalOffset.Text = "Global Offset:";
            this.lblGlobalOffset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udIFGlobalOffset
            // 
            this.udIFGlobalOffset.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udIFGlobalOffset.Location = new System.Drawing.Point(94, 19);
            this.udIFGlobalOffset.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFGlobalOffset.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFGlobalOffset.Name = "udIFGlobalOffset";
            this.udIFGlobalOffset.Size = new System.Drawing.Size(79, 20);
            this.udIFGlobalOffset.TabIndex = 9;
            this.udIFGlobalOffset.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFGlobalOffset, "Approx -6000Hz for LP-Pan. Set this before IF Offsets.");
            this.udIFGlobalOffset.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFGlobalOffset.ValueChanged += new System.EventHandler(this.udIFGlobalOffset_ValueChanged);
            this.udIFGlobalOffset.LostFocus += new System.EventHandler(this.udIFGlobalOffset_LostFocus);
            // 
            // grpIFOffsets
            // 
            this.grpIFOffsets.Controls.Add(this.udIFPKTU);
            this.grpIFOffsets.Controls.Add(this.udIFFSKU);
            this.grpIFOffsets.Controls.Add(this.lblIFPKTU);
            this.grpIFOffsets.Controls.Add(this.lblIFFSKU);
            this.grpIFOffsets.Controls.Add(this.udIFCWU);
            this.grpIFOffsets.Controls.Add(this.lblIFCWU);
            this.grpIFOffsets.Controls.Add(this.udIFPKTL);
            this.grpIFOffsets.Controls.Add(this.udIFFSKL);
            this.grpIFOffsets.Controls.Add(this.udIFCWL);
            this.grpIFOffsets.Controls.Add(this.udIFFM);
            this.grpIFOffsets.Controls.Add(this.udIFAM);
            this.grpIFOffsets.Controls.Add(this.udIFUSB);
            this.grpIFOffsets.Controls.Add(this.lblIFPKTL);
            this.grpIFOffsets.Controls.Add(this.udIFLSB);
            this.grpIFOffsets.Controls.Add(this.lblIFFSKL);
            this.grpIFOffsets.Controls.Add(this.lblIFFM);
            this.grpIFOffsets.Controls.Add(this.lblIFAM);
            this.grpIFOffsets.Controls.Add(this.lblIFCWL);
            this.grpIFOffsets.Controls.Add(this.lblIFUSB);
            this.grpIFOffsets.Controls.Add(this.lblIFLSB);
            this.grpIFOffsets.Location = new System.Drawing.Point(190, 9);
            this.grpIFOffsets.Name = "grpIFOffsets";
            this.grpIFOffsets.Size = new System.Drawing.Size(150, 274);
            this.grpIFOffsets.TabIndex = 9;
            this.grpIFOffsets.TabStop = false;
            this.grpIFOffsets.Text = "IF Frequency Offsets (Hz)";
            // 
            // udIFPKTU
            // 
            this.udIFPKTU.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFPKTU.Location = new System.Drawing.Point(50, 239);
            this.udIFPKTU.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFPKTU.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFPKTU.Name = "udIFPKTU";
            this.udIFPKTU.Size = new System.Drawing.Size(79, 20);
            this.udIFPKTU.TabIndex = 8;
            this.udIFPKTU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFPKTU, "PKTU offset for Yaesu");
            this.udIFPKTU.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFPKTU.ValueChanged += new System.EventHandler(this.udIFPKTU_ValueChanged);
            // 
            // udIFFSKU
            // 
            this.udIFFSKU.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFFSKU.Location = new System.Drawing.Point(51, 191);
            this.udIFFSKU.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFFSKU.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFFSKU.Name = "udIFFSKU";
            this.udIFFSKU.Size = new System.Drawing.Size(79, 20);
            this.udIFFSKU.TabIndex = 8;
            this.udIFFSKU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFFSKU, "FSKU = RTTY-U offsets for Yaesu, Kenwood.");
            this.udIFFSKU.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFFSKU.ValueChanged += new System.EventHandler(this.udIFFSKU_ValueChanged);
            // 
            // lblIFPKTU
            // 
            this.lblIFPKTU.Location = new System.Drawing.Point(7, 239);
            this.lblIFPKTU.Name = "lblIFPKTU";
            this.lblIFPKTU.Size = new System.Drawing.Size(40, 20);
            this.lblIFPKTU.TabIndex = 11;
            this.lblIFPKTU.Text = "PKTU:";
            this.lblIFPKTU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFFSKU
            // 
            this.lblIFFSKU.Location = new System.Drawing.Point(7, 191);
            this.lblIFFSKU.Name = "lblIFFSKU";
            this.lblIFFSKU.Size = new System.Drawing.Size(40, 20);
            this.lblIFFSKU.TabIndex = 11;
            this.lblIFFSKU.Text = "FSKU:";
            this.lblIFFSKU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udIFCWU
            // 
            this.udIFCWU.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFCWU.Location = new System.Drawing.Point(51, 95);
            this.udIFCWU.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFCWU.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFCWU.Name = "udIFCWU";
            this.udIFCWU.Size = new System.Drawing.Size(79, 20);
            this.udIFCWU.TabIndex = 4;
            this.udIFCWU.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFCWU.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFCWU.ValueChanged += new System.EventHandler(this.udIFCWU_ValueChanged);
            // 
            // lblIFCWU
            // 
            this.lblIFCWU.Location = new System.Drawing.Point(7, 95);
            this.lblIFCWU.Name = "lblIFCWU";
            this.lblIFCWU.Size = new System.Drawing.Size(40, 20);
            this.lblIFCWU.TabIndex = 9;
            this.lblIFCWU.Text = "CWU:";
            this.lblIFCWU.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udIFPKTL
            // 
            this.udIFPKTL.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFPKTL.Location = new System.Drawing.Point(50, 215);
            this.udIFPKTL.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFPKTL.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFPKTL.Name = "udIFPKTL";
            this.udIFPKTL.Size = new System.Drawing.Size(79, 20);
            this.udIFPKTL.TabIndex = 7;
            this.udIFPKTL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFPKTL, "PKTL offset for Yaesu");
            this.udIFPKTL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFPKTL.ValueChanged += new System.EventHandler(this.udIFPKTL_ValueChanged);
            // 
            // udIFFSKL
            // 
            this.udIFFSKL.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFFSKL.Location = new System.Drawing.Point(51, 167);
            this.udIFFSKL.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFFSKL.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFFSKL.Name = "udIFFSKL";
            this.udIFFSKL.Size = new System.Drawing.Size(79, 20);
            this.udIFFSKL.TabIndex = 7;
            this.udIFFSKL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udIFFSKL, "FSKL = RTTY-L offsets for Yaesu, Kenwood.");
            this.udIFFSKL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFFSKL.ValueChanged += new System.EventHandler(this.udIFFSKL_ValueChanged);
            // 
            // udIFCWL
            // 
            this.udIFCWL.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFCWL.Location = new System.Drawing.Point(51, 71);
            this.udIFCWL.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFCWL.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFCWL.Name = "udIFCWL";
            this.udIFCWL.Size = new System.Drawing.Size(79, 20);
            this.udIFCWL.TabIndex = 3;
            this.udIFCWL.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFCWL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFCWL.ValueChanged += new System.EventHandler(this.udIFCWL_ValueChanged);
            // 
            // udIFFM
            // 
            this.udIFFM.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFFM.Location = new System.Drawing.Point(51, 143);
            this.udIFFM.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFFM.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFFM.Name = "udIFFM";
            this.udIFFM.Size = new System.Drawing.Size(79, 20);
            this.udIFFM.TabIndex = 6;
            this.udIFFM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFFM.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFFM.ValueChanged += new System.EventHandler(this.udIFFM_ValueChanged);
            // 
            // udIFAM
            // 
            this.udIFAM.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFAM.Location = new System.Drawing.Point(51, 119);
            this.udIFAM.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFAM.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFAM.Name = "udIFAM";
            this.udIFAM.Size = new System.Drawing.Size(79, 20);
            this.udIFAM.TabIndex = 5;
            this.udIFAM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFAM.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFAM.ValueChanged += new System.EventHandler(this.udIFAM_ValueChanged);
            // 
            // udIFUSB
            // 
            this.udIFUSB.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFUSB.Location = new System.Drawing.Point(51, 47);
            this.udIFUSB.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFUSB.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFUSB.Name = "udIFUSB";
            this.udIFUSB.Size = new System.Drawing.Size(79, 20);
            this.udIFUSB.TabIndex = 2;
            this.udIFUSB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFUSB.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFUSB.ValueChanged += new System.EventHandler(this.udIFUSB_ValueChanged);
            // 
            // lblIFPKTL
            // 
            this.lblIFPKTL.Location = new System.Drawing.Point(7, 215);
            this.lblIFPKTL.Name = "lblIFPKTL";
            this.lblIFPKTL.Size = new System.Drawing.Size(40, 20);
            this.lblIFPKTL.TabIndex = 5;
            this.lblIFPKTL.Text = "PKTL:";
            this.lblIFPKTL.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // udIFLSB
            // 
            this.udIFLSB.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udIFLSB.Location = new System.Drawing.Point(50, 23);
            this.udIFLSB.Maximum = new decimal(new int[] {
            96000,
            0,
            0,
            0});
            this.udIFLSB.Minimum = new decimal(new int[] {
            96000,
            0,
            0,
            -2147483648});
            this.udIFLSB.Name = "udIFLSB";
            this.udIFLSB.Size = new System.Drawing.Size(79, 20);
            this.udIFLSB.TabIndex = 1;
            this.udIFLSB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udIFLSB.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udIFLSB.ValueChanged += new System.EventHandler(this.udIFLSB_ValueChanged);
            // 
            // lblIFFSKL
            // 
            this.lblIFFSKL.Location = new System.Drawing.Point(7, 167);
            this.lblIFFSKL.Name = "lblIFFSKL";
            this.lblIFFSKL.Size = new System.Drawing.Size(40, 20);
            this.lblIFFSKL.TabIndex = 5;
            this.lblIFFSKL.Text = "FSKL:";
            this.lblIFFSKL.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFFM
            // 
            this.lblIFFM.Location = new System.Drawing.Point(7, 143);
            this.lblIFFM.Name = "lblIFFM";
            this.lblIFFM.Size = new System.Drawing.Size(40, 20);
            this.lblIFFM.TabIndex = 4;
            this.lblIFFM.Text = "FM:";
            this.lblIFFM.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFAM
            // 
            this.lblIFAM.Location = new System.Drawing.Point(7, 119);
            this.lblIFAM.Name = "lblIFAM";
            this.lblIFAM.Size = new System.Drawing.Size(40, 20);
            this.lblIFAM.TabIndex = 3;
            this.lblIFAM.Text = "AM:";
            this.lblIFAM.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFCWL
            // 
            this.lblIFCWL.Location = new System.Drawing.Point(7, 71);
            this.lblIFCWL.Name = "lblIFCWL";
            this.lblIFCWL.Size = new System.Drawing.Size(40, 20);
            this.lblIFCWL.TabIndex = 2;
            this.lblIFCWL.Text = "CWL:";
            this.lblIFCWL.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFUSB
            // 
            this.lblIFUSB.Location = new System.Drawing.Point(7, 47);
            this.lblIFUSB.Name = "lblIFUSB";
            this.lblIFUSB.Size = new System.Drawing.Size(40, 20);
            this.lblIFUSB.TabIndex = 1;
            this.lblIFUSB.Text = "USB:";
            this.lblIFUSB.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIFLSB
            // 
            this.lblIFLSB.Location = new System.Drawing.Point(7, 23);
            this.lblIFLSB.Name = "lblIFLSB";
            this.lblIFLSB.Size = new System.Drawing.Size(40, 20);
            this.lblIFLSB.TabIndex = 0;
            this.lblIFLSB.Text = "LSB:";
            this.lblIFLSB.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpRigSerialBox
            // 
            this.grpRigSerialBox.Controls.Add(this.comboRigPort);
            this.grpRigSerialBox.Controls.Add(this.comboRigBaud);
            this.grpRigSerialBox.Controls.Add(this.lblCATBaud);
            this.grpRigSerialBox.Controls.Add(this.lblCATPort);
            this.grpRigSerialBox.Location = new System.Drawing.Point(15, 67);
            this.grpRigSerialBox.Name = "grpRigSerialBox";
            this.grpRigSerialBox.Size = new System.Drawing.Size(141, 82);
            this.grpRigSerialBox.TabIndex = 97;
            this.grpRigSerialBox.TabStop = false;
            this.grpRigSerialBox.Text = "Rig Serial Connection";
            // 
            // comboRigPort
            // 
            this.comboRigPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRigPort.DropDownWidth = 56;
            this.comboRigPort.Location = new System.Drawing.Point(60, 19);
            this.comboRigPort.Name = "comboRigPort";
            this.comboRigPort.Size = new System.Drawing.Size(72, 21);
            this.comboRigPort.TabIndex = 1;
            this.toolTip1.SetToolTip(this.comboRigPort, "Sets the COM port to be used for communicating with the Rig.");
            this.comboRigPort.SelectedIndexChanged += new System.EventHandler(this.comboRigPort_SelectedIndexChanged);
            // 
            // comboRigBaud
            // 
            this.comboRigBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRigBaud.DropDownWidth = 56;
            this.comboRigBaud.Items.AddRange(new object[] {
            "OFF",
            "300",
            "1200",
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600"});
            this.comboRigBaud.Location = new System.Drawing.Point(60, 46);
            this.comboRigBaud.Name = "comboRigBaud";
            this.comboRigBaud.Size = new System.Drawing.Size(72, 21);
            this.comboRigBaud.TabIndex = 2;
            this.toolTip1.SetToolTip(this.comboRigBaud, "RS232 speed, use OFF to disables CAT");
            this.comboRigBaud.SelectedIndexChanged += new System.EventHandler(this.comboRigBaud_SelectedIndexChanged);
            // 
            // lblCATBaud
            // 
            this.lblCATBaud.Image = null;
            this.lblCATBaud.Location = new System.Drawing.Point(14, 46);
            this.lblCATBaud.Name = "lblCATBaud";
            this.lblCATBaud.Size = new System.Drawing.Size(40, 23);
            this.lblCATBaud.TabIndex = 5;
            this.lblCATBaud.Text = "Baud:";
            this.lblCATBaud.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCATPort
            // 
            this.lblCATPort.Image = null;
            this.lblCATPort.Location = new System.Drawing.Point(14, 19);
            this.lblCATPort.Name = "lblCATPort";
            this.lblCATPort.Size = new System.Drawing.Size(40, 23);
            this.lblCATPort.TabIndex = 3;
            this.lblCATPort.Text = "Port:";
            this.lblCATPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tpDisplay
            // 
            this.tpDisplay.Controls.Add(this.grpBandPlan);
            this.tpDisplay.Controls.Add(this.grpDisplayMultimeter);
            this.tpDisplay.Controls.Add(this.grpDisplayDriverEngine);
            this.tpDisplay.Controls.Add(this.grpDisplayScopeMode);
            this.tpDisplay.Controls.Add(this.grpDisplayWaterfall);
            this.tpDisplay.Controls.Add(this.grpDisplayRefreshRates);
            this.tpDisplay.Controls.Add(this.grpDisplaySpectrumGrid);
            this.tpDisplay.Location = new System.Drawing.Point(4, 22);
            this.tpDisplay.Name = "tpDisplay";
            this.tpDisplay.Size = new System.Drawing.Size(584, 286);
            this.tpDisplay.TabIndex = 2;
            this.tpDisplay.Text = "  Display  ";
            // 
            // grpBandPlan
            // 
            this.grpBandPlan.Controls.Add(this.comboFRSRegion);
            this.grpBandPlan.Location = new System.Drawing.Point(446, 8);
            this.grpBandPlan.Name = "grpBandPlan";
            this.grpBandPlan.Size = new System.Drawing.Size(128, 56);
            this.grpBandPlan.TabIndex = 102;
            this.grpBandPlan.TabStop = false;
            this.grpBandPlan.Text = "Band Plan";
            // 
            // comboFRSRegion
            // 
            this.comboFRSRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFRSRegion.FormattingEnabled = true;
            this.comboFRSRegion.Items.AddRange(new object[] {
            "Region 1",
            "Region 2",
            "Region 3",
            "Broadcast"});
            this.comboFRSRegion.Location = new System.Drawing.Point(17, 19);
            this.comboFRSRegion.Name = "comboFRSRegion";
            this.comboFRSRegion.Size = new System.Drawing.Size(93, 21);
            this.comboFRSRegion.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboFRSRegion, "Selects band edge frequencies on display.");
            this.comboFRSRegion.SelectedIndexChanged += new System.EventHandler(this.comboFRSRegion_SelectedIndexChanged);
            // 
            // grpDisplayMultimeter
            // 
            this.grpDisplayMultimeter.Controls.Add(this.chkDisplayMeterShowDecimal);
            this.grpDisplayMultimeter.Controls.Add(this.udMeterDigitalDelay);
            this.grpDisplayMultimeter.Controls.Add(this.lblMultimeterDigitalDelay);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMeterAvg);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMeterAvg);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMultiPeakHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMultiPeakHoldTime);
            this.grpDisplayMultimeter.Controls.Add(this.udDisplayMeterDelay);
            this.grpDisplayMultimeter.Controls.Add(this.lblDisplayMeterDelay);
            this.grpDisplayMultimeter.Location = new System.Drawing.Point(264, 157);
            this.grpDisplayMultimeter.Name = "grpDisplayMultimeter";
            this.grpDisplayMultimeter.Size = new System.Drawing.Size(315, 121);
            this.grpDisplayMultimeter.TabIndex = 41;
            this.grpDisplayMultimeter.TabStop = false;
            this.grpDisplayMultimeter.Text = "Multimeter";
            // 
            // chkDisplayMeterShowDecimal
            // 
            this.chkDisplayMeterShowDecimal.Image = null;
            this.chkDisplayMeterShowDecimal.Location = new System.Drawing.Point(213, 17);
            this.chkDisplayMeterShowDecimal.Name = "chkDisplayMeterShowDecimal";
            this.chkDisplayMeterShowDecimal.Size = new System.Drawing.Size(96, 16);
            this.chkDisplayMeterShowDecimal.TabIndex = 40;
            this.chkDisplayMeterShowDecimal.Text = "dBm Decimal";
            this.toolTip1.SetToolTip(this.chkDisplayMeterShowDecimal, "Check to show decimal point in dBm mode");
            this.chkDisplayMeterShowDecimal.CheckedChanged += new System.EventHandler(this.chkDisplayMeterShowDecimal_CheckedChanged);
            // 
            // udMeterDigitalDelay
            // 
            this.udMeterDigitalDelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Location = new System.Drawing.Point(134, 88);
            this.udMeterDigitalDelay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udMeterDigitalDelay.Name = "udMeterDigitalDelay";
            this.udMeterDigitalDelay.Size = new System.Drawing.Size(56, 20);
            this.udMeterDigitalDelay.TabIndex = 36;
            this.udMeterDigitalDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udMeterDigitalDelay, "Digital (text) Multimeter Refresh Rate.");
            this.udMeterDigitalDelay.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udMeterDigitalDelay.ValueChanged += new System.EventHandler(this.udMeterDigitalDelay_ValueChanged);
            // 
            // lblMultimeterDigitalDelay
            // 
            this.lblMultimeterDigitalDelay.Image = null;
            this.lblMultimeterDigitalDelay.Location = new System.Drawing.Point(11, 92);
            this.lblMultimeterDigitalDelay.Name = "lblMultimeterDigitalDelay";
            this.lblMultimeterDigitalDelay.Size = new System.Drawing.Size(120, 16);
            this.lblMultimeterDigitalDelay.TabIndex = 35;
            this.lblMultimeterDigitalDelay.Text = "Digital Refresh (ms):";
            // 
            // udDisplayMeterAvg
            // 
            this.udDisplayMeterAvg.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Location = new System.Drawing.Point(134, 40);
            this.udDisplayMeterAvg.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterAvg.Name = "udDisplayMeterAvg";
            this.udDisplayMeterAvg.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMeterAvg.TabIndex = 8;
            this.udDisplayMeterAvg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayMeterAvg, "Controls the length of time to average for the meter.");
            this.udDisplayMeterAvg.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udDisplayMeterAvg.ValueChanged += new System.EventHandler(this.udDisplayMeterAvg_ValueChanged);
            this.udDisplayMeterAvg.LostFocus += new System.EventHandler(this.udDisplayMeterAvg_LostFocus);
            // 
            // lblDisplayMeterAvg
            // 
            this.lblDisplayMeterAvg.Image = null;
            this.lblDisplayMeterAvg.Location = new System.Drawing.Point(11, 44);
            this.lblDisplayMeterAvg.Name = "lblDisplayMeterAvg";
            this.lblDisplayMeterAvg.Size = new System.Drawing.Size(112, 16);
            this.lblDisplayMeterAvg.TabIndex = 7;
            this.lblDisplayMeterAvg.Text = "Average Time (ms):";
            this.toolTip1.SetToolTip(this.lblDisplayMeterAvg, "The time to average the value when Sig Avg is selected on the RX Meter.");
            // 
            // udDisplayMultiPeakHoldTime
            // 
            this.udDisplayMultiPeakHoldTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Location = new System.Drawing.Point(134, 14);
            this.udDisplayMultiPeakHoldTime.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.Name = "udDisplayMultiPeakHoldTime";
            this.udDisplayMultiPeakHoldTime.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMultiPeakHoldTime.TabIndex = 1;
            this.udDisplayMultiPeakHoldTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayMultiPeakHoldTime, "Controls how long the analog peak red line will be held on the multimeter.");
            this.udDisplayMultiPeakHoldTime.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udDisplayMultiPeakHoldTime.ValueChanged += new System.EventHandler(this.udDisplayMultiPeakHoldTime_ValueChanged);
            this.udDisplayMultiPeakHoldTime.LostFocus += new System.EventHandler(this.udDisplayMultiPeakHoldTime_LostFocus);
            // 
            // lblDisplayMultiPeakHoldTime
            // 
            this.lblDisplayMultiPeakHoldTime.Image = null;
            this.lblDisplayMultiPeakHoldTime.Location = new System.Drawing.Point(11, 18);
            this.lblDisplayMultiPeakHoldTime.Name = "lblDisplayMultiPeakHoldTime";
            this.lblDisplayMultiPeakHoldTime.Size = new System.Drawing.Size(120, 16);
            this.lblDisplayMultiPeakHoldTime.TabIndex = 0;
            this.lblDisplayMultiPeakHoldTime.Text = "Analog Peak Hold (ms):";
            // 
            // udDisplayMeterDelay
            // 
            this.udDisplayMeterDelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Location = new System.Drawing.Point(134, 64);
            this.udDisplayMeterDelay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udDisplayMeterDelay.Name = "udDisplayMeterDelay";
            this.udDisplayMeterDelay.Size = new System.Drawing.Size(56, 20);
            this.udDisplayMeterDelay.TabIndex = 34;
            this.udDisplayMeterDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayMeterDelay, "Analog Multimeter Refresh Rate.");
            this.udDisplayMeterDelay.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDisplayMeterDelay.ValueChanged += new System.EventHandler(this.udDisplayMeterDelay_ValueChanged);
            this.udDisplayMeterDelay.LostFocus += new System.EventHandler(this.udDisplayMeterDelay_LostFocus);
            // 
            // lblDisplayMeterDelay
            // 
            this.lblDisplayMeterDelay.Image = null;
            this.lblDisplayMeterDelay.Location = new System.Drawing.Point(11, 68);
            this.lblDisplayMeterDelay.Name = "lblDisplayMeterDelay";
            this.lblDisplayMeterDelay.Size = new System.Drawing.Size(120, 16);
            this.lblDisplayMeterDelay.TabIndex = 33;
            this.lblDisplayMeterDelay.Text = "Analog Refresh (ms):";
            // 
            // grpDisplayDriverEngine
            // 
            this.grpDisplayDriverEngine.Controls.Add(this.comboDisplayDriver);
            this.grpDisplayDriverEngine.Location = new System.Drawing.Point(450, 200);
            this.grpDisplayDriverEngine.Name = "grpDisplayDriverEngine";
            this.grpDisplayDriverEngine.Size = new System.Drawing.Size(96, 56);
            this.grpDisplayDriverEngine.TabIndex = 46;
            this.grpDisplayDriverEngine.TabStop = false;
            this.grpDisplayDriverEngine.Text = "Driver Engine";
            this.grpDisplayDriverEngine.Visible = false;
            // 
            // comboDisplayDriver
            // 
            this.comboDisplayDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDisplayDriver.DropDownWidth = 48;
            this.comboDisplayDriver.Items.AddRange(new object[] {
            "GDI+"});
            this.comboDisplayDriver.Location = new System.Drawing.Point(8, 24);
            this.comboDisplayDriver.Name = "comboDisplayDriver";
            this.comboDisplayDriver.Size = new System.Drawing.Size(80, 21);
            this.comboDisplayDriver.TabIndex = 45;
            this.toolTip1.SetToolTip(this.comboDisplayDriver, "Sets the driver to be used for the display.");
            this.comboDisplayDriver.SelectedIndexChanged += new System.EventHandler(this.comboDisplayDriver_SelectedIndexChanged);
            // 
            // grpDisplayScopeMode
            // 
            this.grpDisplayScopeMode.Controls.Add(this.udDisplayScopeTime);
            this.grpDisplayScopeMode.Controls.Add(this.lblDisplayScopeTime);
            this.grpDisplayScopeMode.Location = new System.Drawing.Point(446, 80);
            this.grpDisplayScopeMode.Name = "grpDisplayScopeMode";
            this.grpDisplayScopeMode.Size = new System.Drawing.Size(133, 56);
            this.grpDisplayScopeMode.TabIndex = 43;
            this.grpDisplayScopeMode.TabStop = false;
            this.grpDisplayScopeMode.Text = "Scope Mode";
            // 
            // udDisplayScopeTime
            // 
            this.udDisplayScopeTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayScopeTime.Location = new System.Drawing.Point(64, 24);
            this.udDisplayScopeTime.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.udDisplayScopeTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayScopeTime.Name = "udDisplayScopeTime";
            this.udDisplayScopeTime.Size = new System.Drawing.Size(64, 20);
            this.udDisplayScopeTime.TabIndex = 0;
            this.udDisplayScopeTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayScopeTime, "Amount of time to display across the width of the scope display window.");
            this.udDisplayScopeTime.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDisplayScopeTime.ValueChanged += new System.EventHandler(this.udDisplayScopeTime_ValueChanged);
            this.udDisplayScopeTime.LostFocus += new System.EventHandler(this.udDisplayScopeTime_LostFocus);
            // 
            // lblDisplayScopeTime
            // 
            this.lblDisplayScopeTime.Image = null;
            this.lblDisplayScopeTime.Location = new System.Drawing.Point(8, 24);
            this.lblDisplayScopeTime.Name = "lblDisplayScopeTime";
            this.lblDisplayScopeTime.Size = new System.Drawing.Size(64, 23);
            this.lblDisplayScopeTime.TabIndex = 1;
            this.lblDisplayScopeTime.Text = "Time (us):";
            // 
            // grpDisplayWaterfall
            // 
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallLowLevel);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallLowLevel);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallHighLevel);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallHighLevel);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallUpdatePeriod);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallUpdatePeriod);
            this.grpDisplayWaterfall.Controls.Add(this.udDisplayWaterfallAvgTime);
            this.grpDisplayWaterfall.Controls.Add(this.lblDisplayWaterfallAverageTime);
            this.grpDisplayWaterfall.Location = new System.Drawing.Point(8, 157);
            this.grpDisplayWaterfall.Name = "grpDisplayWaterfall";
            this.grpDisplayWaterfall.Size = new System.Drawing.Size(250, 121);
            this.grpDisplayWaterfall.TabIndex = 40;
            this.grpDisplayWaterfall.TabStop = false;
            this.grpDisplayWaterfall.Text = "Waterfall";
            // 
            // lblDisplayWaterfallLowLevel
            // 
            this.lblDisplayWaterfallLowLevel.Image = null;
            this.lblDisplayWaterfallLowLevel.Location = new System.Drawing.Point(8, 32);
            this.lblDisplayWaterfallLowLevel.Name = "lblDisplayWaterfallLowLevel";
            this.lblDisplayWaterfallLowLevel.Size = new System.Drawing.Size(64, 23);
            this.lblDisplayWaterfallLowLevel.TabIndex = 76;
            this.lblDisplayWaterfallLowLevel.Text = "Low Level";
            // 
            // udDisplayWaterfallLowLevel
            // 
            this.udDisplayWaterfallLowLevel.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayWaterfallLowLevel.Location = new System.Drawing.Point(72, 32);
            this.udDisplayWaterfallLowLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayWaterfallLowLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallLowLevel.Name = "udDisplayWaterfallLowLevel";
            this.udDisplayWaterfallLowLevel.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallLowLevel.TabIndex = 75;
            this.udDisplayWaterfallLowLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayWaterfallLowLevel, "Waterfall Low Signal - Show Low Color below this value (gradient in between).");
            this.udDisplayWaterfallLowLevel.Value = new decimal(new int[] {
            120,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallLowLevel.ValueChanged += new System.EventHandler(this.udDisplayWaterfallLowLevel_ValueChanged);
            this.udDisplayWaterfallLowLevel.LostFocus += new System.EventHandler(this.udDisplayWaterfallLowLevel_LostFocus);
            // 
            // lblDisplayWaterfallHighLevel
            // 
            this.lblDisplayWaterfallHighLevel.Image = null;
            this.lblDisplayWaterfallHighLevel.Location = new System.Drawing.Point(4, 79);
            this.lblDisplayWaterfallHighLevel.Name = "lblDisplayWaterfallHighLevel";
            this.lblDisplayWaterfallHighLevel.Size = new System.Drawing.Size(64, 23);
            this.lblDisplayWaterfallHighLevel.TabIndex = 74;
            this.lblDisplayWaterfallHighLevel.Text = "High Level";
            // 
            // udDisplayWaterfallHighLevel
            // 
            this.udDisplayWaterfallHighLevel.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayWaterfallHighLevel.Location = new System.Drawing.Point(68, 79);
            this.udDisplayWaterfallHighLevel.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayWaterfallHighLevel.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallHighLevel.Name = "udDisplayWaterfallHighLevel";
            this.udDisplayWaterfallHighLevel.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallHighLevel.TabIndex = 73;
            this.udDisplayWaterfallHighLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayWaterfallHighLevel, "Waterfall High Signal - Show High Color above this value (gradient in between).");
            this.udDisplayWaterfallHighLevel.Value = new decimal(new int[] {
            60,
            0,
            0,
            -2147483648});
            this.udDisplayWaterfallHighLevel.ValueChanged += new System.EventHandler(this.udDisplayWaterfallHighLevel_ValueChanged);
            this.udDisplayWaterfallHighLevel.LostFocus += new System.EventHandler(this.udDisplayWaterfallHighLevel_LostFocus);
            // 
            // udDisplayWaterfallUpdatePeriod
            // 
            this.udDisplayWaterfallUpdatePeriod.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(192, 79);
            this.udDisplayWaterfallUpdatePeriod.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.Name = "udDisplayWaterfallUpdatePeriod";
            this.udDisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallUpdatePeriod.TabIndex = 71;
            this.udDisplayWaterfallUpdatePeriod.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayWaterfallUpdatePeriod, "How often to update (scroll another pixel line) on the waterfall display.  Note t" +
        "hat this is tamed by the FPS setting.");
            this.udDisplayWaterfallUpdatePeriod.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDisplayWaterfallUpdatePeriod.ValueChanged += new System.EventHandler(this.udDisplayWaterfallUpdatePeriod_ValueChanged);
            // 
            // lblDisplayWaterfallUpdatePeriod
            // 
            this.lblDisplayWaterfallUpdatePeriod.Image = null;
            this.lblDisplayWaterfallUpdatePeriod.Location = new System.Drawing.Point(127, 73);
            this.lblDisplayWaterfallUpdatePeriod.Name = "lblDisplayWaterfallUpdatePeriod";
            this.lblDisplayWaterfallUpdatePeriod.Size = new System.Drawing.Size(72, 32);
            this.lblDisplayWaterfallUpdatePeriod.TabIndex = 72;
            this.lblDisplayWaterfallUpdatePeriod.Text = "Update Period (ms) :";
            this.toolTip1.SetToolTip(this.lblDisplayWaterfallUpdatePeriod, "How often to update (scroll another pixel line) on the waterfall display.  Note t" +
        "hat this is tamed by the FPS setting.");
            // 
            // udDisplayWaterfallAvgTime
            // 
            this.udDisplayWaterfallAvgTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Location = new System.Drawing.Point(192, 31);
            this.udDisplayWaterfallAvgTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.Name = "udDisplayWaterfallAvgTime";
            this.udDisplayWaterfallAvgTime.Size = new System.Drawing.Size(48, 20);
            this.udDisplayWaterfallAvgTime.TabIndex = 69;
            this.udDisplayWaterfallAvgTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayWaterfallAvgTime, "The time to average signals for each line (1 pixel high) on the waterfall.");
            this.udDisplayWaterfallAvgTime.Value = new decimal(new int[] {
            750,
            0,
            0,
            0});
            this.udDisplayWaterfallAvgTime.ValueChanged += new System.EventHandler(this.udDisplayWaterfallAvgTime_ValueChanged);
            // 
            // lblDisplayWaterfallAverageTime
            // 
            this.lblDisplayWaterfallAverageTime.Image = null;
            this.lblDisplayWaterfallAverageTime.Location = new System.Drawing.Point(128, 25);
            this.lblDisplayWaterfallAverageTime.Name = "lblDisplayWaterfallAverageTime";
            this.lblDisplayWaterfallAverageTime.Size = new System.Drawing.Size(72, 32);
            this.lblDisplayWaterfallAverageTime.TabIndex = 70;
            this.lblDisplayWaterfallAverageTime.Text = "Averaging Time (ms) :";
            this.toolTip1.SetToolTip(this.lblDisplayWaterfallAverageTime, "The time to average signals for each line (1 pixel high) on the waterfall.");
            // 
            // grpDisplayRefreshRates
            // 
            this.grpDisplayRefreshRates.Controls.Add(this.chkDisplayPanFill);
            this.grpDisplayRefreshRates.Controls.Add(this.udDisplayPeakText);
            this.grpDisplayRefreshRates.Controls.Add(this.lblDisplayPeakText);
            this.grpDisplayRefreshRates.Controls.Add(this.udDisplayFPS);
            this.grpDisplayRefreshRates.Controls.Add(this.lblDisplayFPS);
            this.grpDisplayRefreshRates.Location = new System.Drawing.Point(264, 8);
            this.grpDisplayRefreshRates.Name = "grpDisplayRefreshRates";
            this.grpDisplayRefreshRates.Size = new System.Drawing.Size(176, 128);
            this.grpDisplayRefreshRates.TabIndex = 39;
            this.grpDisplayRefreshRates.TabStop = false;
            this.grpDisplayRefreshRates.Text = "Refresh Rates";
            // 
            // chkDisplayPanFill
            // 
            this.chkDisplayPanFill.Checked = true;
            this.chkDisplayPanFill.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDisplayPanFill.Image = null;
            this.chkDisplayPanFill.Location = new System.Drawing.Point(19, 47);
            this.chkDisplayPanFill.Name = "chkDisplayPanFill";
            this.chkDisplayPanFill.Size = new System.Drawing.Size(101, 16);
            this.chkDisplayPanFill.TabIndex = 40;
            this.chkDisplayPanFill.Text = "Fill Panadapter";
            this.toolTip1.SetToolTip(this.chkDisplayPanFill, "Check to fill the panadapter display line below the data.");
            this.chkDisplayPanFill.CheckedChanged += new System.EventHandler(this.chkDisplayPanFill_CheckedChanged);
            // 
            // udDisplayPeakText
            // 
            this.udDisplayPeakText.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayPeakText.Location = new System.Drawing.Point(120, 72);
            this.udDisplayPeakText.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayPeakText.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udDisplayPeakText.Name = "udDisplayPeakText";
            this.udDisplayPeakText.Size = new System.Drawing.Size(48, 20);
            this.udDisplayPeakText.TabIndex = 36;
            this.udDisplayPeakText.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayPeakText, "Peak Text Refresh Rate.");
            this.udDisplayPeakText.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.udDisplayPeakText.ValueChanged += new System.EventHandler(this.udDisplayPeakText_ValueChanged);
            this.udDisplayPeakText.LostFocus += new System.EventHandler(this.udDisplayPeakText_LostFocus);
            // 
            // lblDisplayPeakText
            // 
            this.lblDisplayPeakText.Image = null;
            this.lblDisplayPeakText.Location = new System.Drawing.Point(16, 72);
            this.lblDisplayPeakText.Name = "lblDisplayPeakText";
            this.lblDisplayPeakText.Size = new System.Drawing.Size(100, 23);
            this.lblDisplayPeakText.TabIndex = 35;
            this.lblDisplayPeakText.Text = "Peak Text (ms)";
            // 
            // udDisplayFPS
            // 
            this.udDisplayFPS.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayFPS.Location = new System.Drawing.Point(120, 24);
            this.udDisplayFPS.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udDisplayFPS.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayFPS.Name = "udDisplayFPS";
            this.udDisplayFPS.Size = new System.Drawing.Size(48, 20);
            this.udDisplayFPS.TabIndex = 32;
            this.udDisplayFPS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayFPS, "Frames Per Second (approximate)");
            this.udDisplayFPS.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.udDisplayFPS.ValueChanged += new System.EventHandler(this.udDisplayFPS_ValueChanged);
            this.udDisplayFPS.LostFocus += new System.EventHandler(this.udDisplayFPS_LostFocus);
            // 
            // lblDisplayFPS
            // 
            this.lblDisplayFPS.Image = null;
            this.lblDisplayFPS.Location = new System.Drawing.Point(16, 24);
            this.lblDisplayFPS.Name = "lblDisplayFPS";
            this.lblDisplayFPS.Size = new System.Drawing.Size(104, 16);
            this.lblDisplayFPS.TabIndex = 31;
            this.lblDisplayFPS.Text = "Main Display FPS:";
            // 
            // grpDisplaySpectrumGrid
            // 
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridMin);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayAVGTime);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridMax);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridMin);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridMax);
            this.grpDisplaySpectrumGrid.Controls.Add(this.chkGridControl);
            this.grpDisplaySpectrumGrid.Controls.Add(this.chkShowFreqOffset);
            this.grpDisplaySpectrumGrid.Controls.Add(this.comboDisplayLabelAlign);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblSpectrumAvergaing);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayAlign);
            this.grpDisplaySpectrumGrid.Controls.Add(this.udDisplayGridStep);
            this.grpDisplaySpectrumGrid.Controls.Add(this.lblDisplayGridStep);
            this.grpDisplaySpectrumGrid.Location = new System.Drawing.Point(8, 8);
            this.grpDisplaySpectrumGrid.Name = "grpDisplaySpectrumGrid";
            this.grpDisplaySpectrumGrid.Size = new System.Drawing.Size(250, 143);
            this.grpDisplaySpectrumGrid.TabIndex = 29;
            this.grpDisplaySpectrumGrid.TabStop = false;
            this.grpDisplaySpectrumGrid.Text = "Spectrum";
            // 
            // udDisplayGridMin
            // 
            this.udDisplayGridMin.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayGridMin.Location = new System.Drawing.Point(60, 41);
            this.udDisplayGridMin.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayGridMin.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayGridMin.Name = "udDisplayGridMin";
            this.udDisplayGridMin.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridMin.TabIndex = 81;
            this.udDisplayGridMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayGridMin, "Signal Level at bottom of display in dB.");
            this.udDisplayGridMin.Value = new decimal(new int[] {
            125,
            0,
            0,
            -2147483648});
            this.udDisplayGridMin.ValueChanged += new System.EventHandler(this.udDisplayGridMin_ValueChanged);
            this.udDisplayGridMin.LostFocus += new System.EventHandler(this.udDisplayGridMin_LostFocus);
            // 
            // udDisplayAVGTime
            // 
            this.udDisplayAVGTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayAVGTime.Location = new System.Drawing.Point(192, 17);
            this.udDisplayAVGTime.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udDisplayAVGTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayAVGTime.Name = "udDisplayAVGTime";
            this.udDisplayAVGTime.Size = new System.Drawing.Size(48, 20);
            this.udDisplayAVGTime.TabIndex = 2;
            this.udDisplayAVGTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayAVGTime, "When averaging, use this number of buffers to calculate the average.");
            this.udDisplayAVGTime.Value = new decimal(new int[] {
            350,
            0,
            0,
            0});
            this.udDisplayAVGTime.ValueChanged += new System.EventHandler(this.udDisplayAVGTime_ValueChanged);
            this.udDisplayAVGTime.LostFocus += new System.EventHandler(this.udDisplayAVGTime_LostFocus);
            // 
            // udDisplayGridMax
            // 
            this.udDisplayGridMax.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayGridMax.Location = new System.Drawing.Point(60, 17);
            this.udDisplayGridMax.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDisplayGridMax.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            -2147483648});
            this.udDisplayGridMax.Name = "udDisplayGridMax";
            this.udDisplayGridMax.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridMax.TabIndex = 80;
            this.udDisplayGridMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayGridMax, "Signal level at top of display in dB.");
            this.udDisplayGridMax.Value = new decimal(new int[] {
            35,
            0,
            0,
            -2147483648});
            this.udDisplayGridMax.ValueChanged += new System.EventHandler(this.udDisplayGridMax_ValueChanged);
            this.udDisplayGridMax.LostFocus += new System.EventHandler(this.udDisplayGridMax_LostFocus);
            // 
            // lblDisplayGridMin
            // 
            this.lblDisplayGridMin.Image = null;
            this.lblDisplayGridMin.Location = new System.Drawing.Point(20, 41);
            this.lblDisplayGridMin.Name = "lblDisplayGridMin";
            this.lblDisplayGridMin.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridMin.TabIndex = 83;
            this.lblDisplayGridMin.Text = "Min:";
            // 
            // lblDisplayGridMax
            // 
            this.lblDisplayGridMax.Image = null;
            this.lblDisplayGridMax.Location = new System.Drawing.Point(20, 17);
            this.lblDisplayGridMax.Name = "lblDisplayGridMax";
            this.lblDisplayGridMax.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridMax.TabIndex = 82;
            this.lblDisplayGridMax.Text = "Max:";
            // 
            // chkGridControl
            // 
            this.chkGridControl.Checked = true;
            this.chkGridControl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGridControl.Image = null;
            this.chkGridControl.Location = new System.Drawing.Point(140, 67);
            this.chkGridControl.Name = "chkGridControl";
            this.chkGridControl.Size = new System.Drawing.Size(100, 16);
            this.chkGridControl.TabIndex = 78;
            this.chkGridControl.Text = "Show Grid";
            this.chkGridControl.CheckedChanged += new System.EventHandler(this.chkGridControl_CheckedChanged);
            // 
            // chkShowFreqOffset
            // 
            this.chkShowFreqOffset.Image = null;
            this.chkShowFreqOffset.Location = new System.Drawing.Point(140, 95);
            this.chkShowFreqOffset.Name = "chkShowFreqOffset";
            this.chkShowFreqOffset.Size = new System.Drawing.Size(100, 16);
            this.chkShowFreqOffset.TabIndex = 78;
            this.chkShowFreqOffset.Text = "Show +-offset";
            this.toolTip1.SetToolTip(this.chkShowFreqOffset, "Show the frequency offset from the VFO rather than the actual frequency in MHz on" +
        " the display.");
            this.chkShowFreqOffset.CheckedChanged += new System.EventHandler(this.chkShowFreqOffset_CheckedChanged);
            // 
            // comboDisplayLabelAlign
            // 
            this.comboDisplayLabelAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDisplayLabelAlign.DropDownWidth = 48;
            this.comboDisplayLabelAlign.Items.AddRange(new object[] {
            "Left",
            "Cntr",
            "Right",
            "Auto",
            "Off"});
            this.comboDisplayLabelAlign.Location = new System.Drawing.Point(60, 93);
            this.comboDisplayLabelAlign.Name = "comboDisplayLabelAlign";
            this.comboDisplayLabelAlign.Size = new System.Drawing.Size(56, 21);
            this.comboDisplayLabelAlign.TabIndex = 30;
            this.toolTip1.SetToolTip(this.comboDisplayLabelAlign, "Sets the alignement of the grid callouts on the display.");
            this.comboDisplayLabelAlign.SelectedIndexChanged += new System.EventHandler(this.comboDisplayLabelAlign_SelectedIndexChanged);
            // 
            // lblSpectrumAvergaing
            // 
            this.lblSpectrumAvergaing.Image = null;
            this.lblSpectrumAvergaing.Location = new System.Drawing.Point(130, 12);
            this.lblSpectrumAvergaing.Name = "lblSpectrumAvergaing";
            this.lblSpectrumAvergaing.Size = new System.Drawing.Size(69, 32);
            this.lblSpectrumAvergaing.TabIndex = 29;
            this.lblSpectrumAvergaing.Text = "Averaging\r\nTime (ms):";
            // 
            // lblDisplayAlign
            // 
            this.lblDisplayAlign.Image = null;
            this.lblDisplayAlign.Location = new System.Drawing.Point(20, 96);
            this.lblDisplayAlign.Name = "lblDisplayAlign";
            this.lblDisplayAlign.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayAlign.TabIndex = 29;
            this.lblDisplayAlign.Text = "Align:";
            // 
            // udDisplayGridStep
            // 
            this.udDisplayGridStep.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayGridStep.Location = new System.Drawing.Point(60, 67);
            this.udDisplayGridStep.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udDisplayGridStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayGridStep.Name = "udDisplayGridStep";
            this.udDisplayGridStep.Size = new System.Drawing.Size(56, 20);
            this.udDisplayGridStep.TabIndex = 25;
            this.udDisplayGridStep.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDisplayGridStep, "Horizontal Grid Step Size in dB.");
            this.udDisplayGridStep.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDisplayGridStep.ValueChanged += new System.EventHandler(this.udDisplayGridStep_ValueChanged);
            this.udDisplayGridStep.LostFocus += new System.EventHandler(this.udDisplayGridStep_LostFocus);
            // 
            // lblDisplayGridStep
            // 
            this.lblDisplayGridStep.Image = null;
            this.lblDisplayGridStep.Location = new System.Drawing.Point(20, 69);
            this.lblDisplayGridStep.Name = "lblDisplayGridStep";
            this.lblDisplayGridStep.Size = new System.Drawing.Size(32, 16);
            this.lblDisplayGridStep.TabIndex = 28;
            this.lblDisplayGridStep.Text = "Step:";
            // 
            // tpOptions
            // 
            this.tpOptions.Controls.Add(this.grpTonePairs);
            this.tpOptions.Controls.Add(this.grpDSPCWPitch);
            this.tpOptions.Controls.Add(this.grpOptMisc);
            this.tpOptions.Controls.Add(this.grpOptQuickQSY);
            this.tpOptions.Controls.Add(this.grpGenTuningOptions);
            this.tpOptions.Location = new System.Drawing.Point(4, 22);
            this.tpOptions.Name = "tpOptions";
            this.tpOptions.Size = new System.Drawing.Size(584, 286);
            this.tpOptions.TabIndex = 3;
            this.tpOptions.Text = "   Options   ";
            // 
            // grpTonePairs
            // 
            this.grpTonePairs.Controls.Add(this.comboTonePairs);
            this.grpTonePairs.Location = new System.Drawing.Point(418, 193);
            this.grpTonePairs.Name = "grpTonePairs";
            this.grpTonePairs.Size = new System.Drawing.Size(144, 80);
            this.grpTonePairs.TabIndex = 112;
            this.grpTonePairs.TabStop = false;
            this.grpTonePairs.Text = "RTTY Tone Pairs";
            // 
            // comboTonePairs
            // 
            this.comboTonePairs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTonePairs.FormattingEnabled = true;
            this.comboTonePairs.Items.AddRange(new object[] {
            "  915/1085",
            "1275/1445",
            "1445/1615",
            "2125/2295"});
            this.comboTonePairs.Location = new System.Drawing.Point(32, 30);
            this.comboTonePairs.Name = "comboTonePairs";
            this.comboTonePairs.Size = new System.Drawing.Size(80, 21);
            this.comboTonePairs.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboTonePairs, "RTTY tone pair selection");
            this.comboTonePairs.SelectedIndexChanged += new System.EventHandler(this.comboTonePairs_SelectedIndexChanged);
            // 
            // grpDSPCWPitch
            // 
            this.grpDSPCWPitch.Controls.Add(this.chkAutoCWVFOOffset);
            this.grpDSPCWPitch.Controls.Add(this.lblDSPCWPitchFreq);
            this.grpDSPCWPitch.Controls.Add(this.udDSPCWPitch);
            this.grpDSPCWPitch.Location = new System.Drawing.Point(418, 10);
            this.grpDSPCWPitch.Name = "grpDSPCWPitch";
            this.grpDSPCWPitch.Size = new System.Drawing.Size(144, 83);
            this.grpDSPCWPitch.TabIndex = 108;
            this.grpDSPCWPitch.TabStop = false;
            this.grpDSPCWPitch.Text = "CW Pitch (Hz)";
            // 
            // chkAutoCWVFOOffset
            // 
            this.chkAutoCWVFOOffset.AutoSize = true;
            this.chkAutoCWVFOOffset.Image = null;
            this.chkAutoCWVFOOffset.Location = new System.Drawing.Point(9, 54);
            this.chkAutoCWVFOOffset.Name = "chkAutoCWVFOOffset";
            this.chkAutoCWVFOOffset.Size = new System.Drawing.Size(124, 17);
            this.chkAutoCWVFOOffset.TabIndex = 11;
            this.chkAutoCWVFOOffset.Text = "Auto CW VFO Offset";
            this.toolTip1.SetToolTip(this.chkAutoCWVFOOffset, "Automatically offset the VFO frequency by the CW pitch value when toggling betwee" +
        "n  CW and SSB modes.\r\nUse this or rig auto offset but not both.\r\n");
            this.chkAutoCWVFOOffset.UseVisualStyleBackColor = true;
            // 
            // lblDSPCWPitchFreq
            // 
            this.lblDSPCWPitchFreq.Image = null;
            this.lblDSPCWPitchFreq.Location = new System.Drawing.Point(6, 25);
            this.lblDSPCWPitchFreq.Name = "lblDSPCWPitchFreq";
            this.lblDSPCWPitchFreq.Size = new System.Drawing.Size(60, 16);
            this.lblDSPCWPitchFreq.TabIndex = 8;
            this.lblDSPCWPitchFreq.Text = "Pitch (Hz) :";
            // 
            // udDSPCWPitch
            // 
            this.udDSPCWPitch.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPCWPitch.Location = new System.Drawing.Point(67, 23);
            this.udDSPCWPitch.Maximum = new decimal(new int[] {
            2250,
            0,
            0,
            0});
            this.udDSPCWPitch.Minimum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDSPCWPitch.Name = "udDSPCWPitch";
            this.udDSPCWPitch.Size = new System.Drawing.Size(56, 20);
            this.udDSPCWPitch.TabIndex = 7;
            this.udDSPCWPitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDSPCWPitch, "Selects the preferred CW tone frequency.");
            this.udDSPCWPitch.Value = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.udDSPCWPitch.ValueChanged += new System.EventHandler(this.udDSPCWPitch_ValueChanged);
            this.udDSPCWPitch.LostFocus += new System.EventHandler(this.udDSPCWPitch_LostFocus);
            // 
            // grpOptMisc
            // 
            this.grpOptMisc.Controls.Add(this.chkWheelTuneVFOB);
            this.grpOptMisc.Controls.Add(this.chkClickTuneFilter);
            this.grpOptMisc.Controls.Add(this.chkCombinedDisplays);
            this.grpOptMisc.Controls.Add(this.chkStackFilters);
            this.grpOptMisc.Controls.Add(this.chkStackModes);
            this.grpOptMisc.Controls.Add(this.chkShowCTHLine);
            this.grpOptMisc.Controls.Add(this.chkWaterfall);
            this.grpOptMisc.Controls.Add(this.chkSnapClickTune);
            this.grpOptMisc.Controls.Add(this.chkDisableToolTips);
            this.grpOptMisc.Controls.Add(this.chkOptAlwaysOnTop);
            this.grpOptMisc.Location = new System.Drawing.Point(127, 10);
            this.grpOptMisc.Name = "grpOptMisc";
            this.grpOptMisc.Size = new System.Drawing.Size(285, 263);
            this.grpOptMisc.TabIndex = 107;
            this.grpOptMisc.TabStop = false;
            this.grpOptMisc.Text = "Miscellaneous";
            // 
            // chkWheelTuneVFOB
            // 
            this.chkWheelTuneVFOB.Image = null;
            this.chkWheelTuneVFOB.Location = new System.Drawing.Point(159, 136);
            this.chkWheelTuneVFOB.Name = "chkWheelTuneVFOB";
            this.chkWheelTuneVFOB.Size = new System.Drawing.Size(122, 32);
            this.chkWheelTuneVFOB.TabIndex = 10;
            this.chkWheelTuneVFOB.Text = "Wheel Tunes VFOB (red x-hairs)";
            this.toolTip1.SetToolTip(this.chkWheelTuneVFOB, "When checked, the mouse wheel will tune VFO B when the red crosshairs are active." +
        "");
            this.chkWheelTuneVFOB.CheckedChanged += new System.EventHandler(this.chkWheelTuneVFOB_CheckedChanged);
            // 
            // chkClickTuneFilter
            // 
            this.chkClickTuneFilter.Checked = true;
            this.chkClickTuneFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkClickTuneFilter.Image = null;
            this.chkClickTuneFilter.Location = new System.Drawing.Point(16, 114);
            this.chkClickTuneFilter.Name = "chkClickTuneFilter";
            this.chkClickTuneFilter.Size = new System.Drawing.Size(112, 16);
            this.chkClickTuneFilter.TabIndex = 9;
            this.chkClickTuneFilter.Text = "Show CT Filter";
            this.toolTip1.SetToolTip(this.chkClickTuneFilter, "Overlays the Receive Filter in Click Tune mode.");
            this.chkClickTuneFilter.CheckedChanged += new System.EventHandler(this.chkClickTuneFilter_CheckedChanged);
            // 
            // chkCombinedDisplays
            // 
            this.chkCombinedDisplays.Image = null;
            this.chkCombinedDisplays.Location = new System.Drawing.Point(159, 24);
            this.chkCombinedDisplays.Name = "chkCombinedDisplays";
            this.chkCombinedDisplays.Size = new System.Drawing.Size(120, 16);
            this.chkCombinedDisplays.TabIndex = 8;
            this.chkCombinedDisplays.Text = "Link Displays";
            this.toolTip1.SetToolTip(this.chkCombinedDisplays, "Links spectrum/waterfall level change on Avg button mouse hover");
            this.chkCombinedDisplays.CheckedChanged += new System.EventHandler(this.chkCombinedDisplays_CheckedChanged);
            // 
            // chkStackFilters
            // 
            this.chkStackFilters.Image = null;
            this.chkStackFilters.Location = new System.Drawing.Point(159, 84);
            this.chkStackFilters.Name = "chkStackFilters";
            this.chkStackFilters.Size = new System.Drawing.Size(120, 16);
            this.chkStackFilters.TabIndex = 8;
            this.chkStackFilters.Text = "Bandstack Filters";
            this.toolTip1.SetToolTip(this.chkStackFilters, "Enables bandstacking of filters");
            this.chkStackFilters.CheckedChanged += new System.EventHandler(this.chkStackFilters_CheckedChanged);
            // 
            // chkStackModes
            // 
            this.chkStackModes.Image = null;
            this.chkStackModes.Location = new System.Drawing.Point(159, 54);
            this.chkStackModes.Name = "chkStackModes";
            this.chkStackModes.Size = new System.Drawing.Size(120, 16);
            this.chkStackModes.TabIndex = 8;
            this.chkStackModes.Text = "Bandstack Modes";
            this.toolTip1.SetToolTip(this.chkStackModes, "Enables bandstacking of modes.");
            this.chkStackModes.CheckedChanged += new System.EventHandler(this.chkStackModes_CheckedChanged);
            // 
            // chkShowCTHLine
            // 
            this.chkShowCTHLine.Image = null;
            this.chkShowCTHLine.Location = new System.Drawing.Point(16, 144);
            this.chkShowCTHLine.Name = "chkShowCTHLine";
            this.chkShowCTHLine.Size = new System.Drawing.Size(120, 16);
            this.chkShowCTHLine.TabIndex = 8;
            this.chkShowCTHLine.Text = "Show CT H Line";
            this.toolTip1.SetToolTip(this.chkShowCTHLine, "Displays the Horizonal Crosshair Line in Click Tune Mode.");
            this.chkShowCTHLine.CheckedChanged += new System.EventHandler(this.chkShowCTHLine_CheckedChanged);
            // 
            // chkWaterfall
            // 
            this.chkWaterfall.Image = null;
            this.chkWaterfall.Location = new System.Drawing.Point(159, 114);
            this.chkWaterfall.Name = "chkWaterfall";
            this.chkWaterfall.Size = new System.Drawing.Size(112, 16);
            this.chkWaterfall.TabIndex = 4;
            this.chkWaterfall.Text = "Waterfall markers";
            this.toolTip1.SetToolTip(this.chkWaterfall, "Shows 60second sequence boundaries on the Waterfall. Also enables a left click on" +
        " span width (orange figures) to\r\nmark the Waterfall with a horizontal white line" +
        ".");
            this.chkWaterfall.CheckedChanged += new System.EventHandler(this.chkWaterfall_CheckedChanged);
            // 
            // chkSnapClickTune
            // 
            this.chkSnapClickTune.Image = null;
            this.chkSnapClickTune.Location = new System.Drawing.Point(16, 84);
            this.chkSnapClickTune.Name = "chkSnapClickTune";
            this.chkSnapClickTune.Size = new System.Drawing.Size(112, 16);
            this.chkSnapClickTune.TabIndex = 2;
            this.chkSnapClickTune.Text = "Snap Click Tune";
            this.toolTip1.SetToolTip(this.chkSnapClickTune, "Forces the VFO to the closest tuning step when click tuning.");
            this.chkSnapClickTune.CheckedChanged += new System.EventHandler(this.chkSnapClickTune_CheckedChanged);
            // 
            // chkDisableToolTips
            // 
            this.chkDisableToolTips.Image = null;
            this.chkDisableToolTips.Location = new System.Drawing.Point(16, 54);
            this.chkDisableToolTips.Name = "chkDisableToolTips";
            this.chkDisableToolTips.Size = new System.Drawing.Size(112, 16);
            this.chkDisableToolTips.TabIndex = 1;
            this.chkDisableToolTips.Text = "Disable ToolTips";
            this.toolTip1.SetToolTip(this.chkDisableToolTips, "Check this box to hide all of the tooltips (including this one).");
            this.chkDisableToolTips.CheckedChanged += new System.EventHandler(this.chkDisableToolTips_CheckedChanged);
            // 
            // chkOptAlwaysOnTop
            // 
            this.chkOptAlwaysOnTop.Image = null;
            this.chkOptAlwaysOnTop.Location = new System.Drawing.Point(16, 24);
            this.chkOptAlwaysOnTop.Name = "chkOptAlwaysOnTop";
            this.chkOptAlwaysOnTop.Size = new System.Drawing.Size(104, 16);
            this.chkOptAlwaysOnTop.TabIndex = 0;
            this.chkOptAlwaysOnTop.Text = "Always On Top";
            this.toolTip1.SetToolTip(this.chkOptAlwaysOnTop, "Check this box to set the main console to always be on top (visible).");
            this.chkOptAlwaysOnTop.CheckedChanged += new System.EventHandler(this.chkOptAlwaysOnTop_CheckedChanged);
            // 
            // grpOptQuickQSY
            // 
            this.grpOptQuickQSY.Controls.Add(this.chkOptEnableKBShortcuts);
            this.grpOptQuickQSY.Controls.Add(this.chkOptQuickQSY);
            this.grpOptQuickQSY.Location = new System.Drawing.Point(418, 103);
            this.grpOptQuickQSY.Name = "grpOptQuickQSY";
            this.grpOptQuickQSY.Size = new System.Drawing.Size(144, 80);
            this.grpOptQuickQSY.TabIndex = 106;
            this.grpOptQuickQSY.TabStop = false;
            this.grpOptQuickQSY.Text = "Keyboard";
            // 
            // chkOptEnableKBShortcuts
            // 
            this.chkOptEnableKBShortcuts.Checked = true;
            this.chkOptEnableKBShortcuts.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOptEnableKBShortcuts.Image = null;
            this.chkOptEnableKBShortcuts.Location = new System.Drawing.Point(16, 24);
            this.chkOptEnableKBShortcuts.Name = "chkOptEnableKBShortcuts";
            this.chkOptEnableKBShortcuts.Size = new System.Drawing.Size(109, 16);
            this.chkOptEnableKBShortcuts.TabIndex = 1;
            this.chkOptEnableKBShortcuts.Text = "Enable Shortcuts";
            this.toolTip1.SetToolTip(this.chkOptEnableKBShortcuts, "Enable keyboard shortcuts.  If this box is not checked, none of the keyboard shor" +
        "tcuts other than those that are built into windows will function.");
            this.chkOptEnableKBShortcuts.CheckedChanged += new System.EventHandler(this.chkOptEnableKBShortcuts_CheckedChanged);
            // 
            // chkOptQuickQSY
            // 
            this.chkOptQuickQSY.Checked = true;
            this.chkOptQuickQSY.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOptQuickQSY.Image = null;
            this.chkOptQuickQSY.Location = new System.Drawing.Point(16, 54);
            this.chkOptQuickQSY.Name = "chkOptQuickQSY";
            this.chkOptQuickQSY.Size = new System.Drawing.Size(80, 16);
            this.chkOptQuickQSY.TabIndex = 0;
            this.chkOptQuickQSY.Text = "Quick QSY";
            this.toolTip1.SetToolTip(this.chkOptQuickQSY, "Enabled the Quick QSY feature -- directly enter the frequency in MHz while the ma" +
        "in form has the focus and hit enter.");
            this.chkOptQuickQSY.CheckedChanged += new System.EventHandler(this.chkOptQuickQSY_CheckedChanged);
            // 
            // grpGenTuningOptions
            // 
            this.grpGenTuningOptions.Controls.Add(this.lblOptClickTuneDIGL);
            this.grpGenTuningOptions.Controls.Add(this.udOptClickTuneOffsetDIGL);
            this.grpGenTuningOptions.Controls.Add(this.lblOptClickTuneDIGU);
            this.grpGenTuningOptions.Controls.Add(this.udOptClickTuneOffsetDIGU);
            this.grpGenTuningOptions.Location = new System.Drawing.Point(418, 193);
            this.grpGenTuningOptions.Name = "grpGenTuningOptions";
            this.grpGenTuningOptions.Size = new System.Drawing.Size(144, 80);
            this.grpGenTuningOptions.TabIndex = 105;
            this.grpGenTuningOptions.TabStop = false;
            this.grpGenTuningOptions.Text = "Click Tune Offsets (Hz)";
            this.grpGenTuningOptions.Visible = false;
            // 
            // lblOptClickTuneDIGL
            // 
            this.lblOptClickTuneDIGL.Image = null;
            this.lblOptClickTuneDIGL.Location = new System.Drawing.Point(16, 48);
            this.lblOptClickTuneDIGL.Name = "lblOptClickTuneDIGL";
            this.lblOptClickTuneDIGL.Size = new System.Drawing.Size(40, 23);
            this.lblOptClickTuneDIGL.TabIndex = 12;
            this.lblOptClickTuneDIGL.Text = "DIGL:";
            // 
            // udOptClickTuneOffsetDIGL
            // 
            this.udOptClickTuneOffsetDIGL.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGL.Location = new System.Drawing.Point(56, 48);
            this.udOptClickTuneOffsetDIGL.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGL.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGL.Name = "udOptClickTuneOffsetDIGL";
            this.udOptClickTuneOffsetDIGL.Size = new System.Drawing.Size(56, 20);
            this.udOptClickTuneOffsetDIGL.TabIndex = 11;
            this.udOptClickTuneOffsetDIGL.Value = new decimal(new int[] {
            2210,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGL.ValueChanged += new System.EventHandler(this.udOptClickTuneOffsetDIGL_ValueChanged);
            this.udOptClickTuneOffsetDIGL.LostFocus += new System.EventHandler(this.udOptClickTuneOffsetDIGL_LostFocus);
            // 
            // lblOptClickTuneDIGU
            // 
            this.lblOptClickTuneDIGU.Image = null;
            this.lblOptClickTuneDIGU.Location = new System.Drawing.Point(16, 24);
            this.lblOptClickTuneDIGU.Name = "lblOptClickTuneDIGU";
            this.lblOptClickTuneDIGU.Size = new System.Drawing.Size(40, 23);
            this.lblOptClickTuneDIGU.TabIndex = 10;
            this.lblOptClickTuneDIGU.Text = "DIGU:";
            // 
            // udOptClickTuneOffsetDIGU
            // 
            this.udOptClickTuneOffsetDIGU.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGU.Location = new System.Drawing.Point(56, 24);
            this.udOptClickTuneOffsetDIGU.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGU.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGU.Name = "udOptClickTuneOffsetDIGU";
            this.udOptClickTuneOffsetDIGU.Size = new System.Drawing.Size(56, 20);
            this.udOptClickTuneOffsetDIGU.TabIndex = 0;
            this.udOptClickTuneOffsetDIGU.Value = new decimal(new int[] {
            1010,
            0,
            0,
            0});
            this.udOptClickTuneOffsetDIGU.ValueChanged += new System.EventHandler(this.udOptClickTuneOffsetDIGU_ValueChanged);
            this.udOptClickTuneOffsetDIGU.LostFocus += new System.EventHandler(this.udOptClickTuneOffsetDIGU_LostFocus);
            // 
            // tpDSP
            // 
            this.tpDSP.Controls.Add(this.grpDSPWindow);
            this.tpDSP.Controls.Add(this.grpNRANFPosistion);
            this.tpDSP.Controls.Add(this.grpAMSAM);
            this.tpDSP.Controls.Add(this.grpDSPAGC);
            this.tpDSP.Controls.Add(this.grpDSPNB);
            this.tpDSP.Controls.Add(this.grpDSPLMSNR);
            this.tpDSP.Controls.Add(this.grpDSPLMSANF);
            this.tpDSP.Controls.Add(this.grpWBIR);
            this.tpDSP.Location = new System.Drawing.Point(4, 22);
            this.tpDSP.Name = "tpDSP";
            this.tpDSP.Size = new System.Drawing.Size(584, 286);
            this.tpDSP.TabIndex = 1;
            this.tpDSP.Text = "     DSP     ";
            // 
            // grpDSPWindow
            // 
            this.grpDSPWindow.Controls.Add(this.comboDSPWindow);
            this.grpDSPWindow.Location = new System.Drawing.Point(399, 233);
            this.grpDSPWindow.Name = "grpDSPWindow";
            this.grpDSPWindow.Size = new System.Drawing.Size(168, 49);
            this.grpDSPWindow.TabIndex = 51;
            this.grpDSPWindow.TabStop = false;
            this.grpDSPWindow.Text = "Window";
            // 
            // comboDSPWindow
            // 
            this.comboDSPWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPWindow.DropDownWidth = 88;
            this.comboDSPWindow.Location = new System.Drawing.Point(40, 18);
            this.comboDSPWindow.Name = "comboDSPWindow";
            this.comboDSPWindow.Size = new System.Drawing.Size(88, 21);
            this.comboDSPWindow.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboDSPWindow, "Selects the DSP windowing function that will be applied to the power spectrum in " +
        "the main display when in Spectrum, Panadapter, and Waterfall modes.   ");
            this.comboDSPWindow.SelectedIndexChanged += new System.EventHandler(this.comboDSPWindow_SelectedIndexChanged);
            // 
            // grpNRANFPosistion
            // 
            this.grpNRANFPosistion.Controls.Add(this.radANFPostAGC);
            this.grpNRANFPosistion.Controls.Add(this.radANFPreAGC);
            this.grpNRANFPosistion.Location = new System.Drawing.Point(10, 151);
            this.grpNRANFPosistion.Name = "grpNRANFPosistion";
            this.grpNRANFPosistion.Size = new System.Drawing.Size(240, 39);
            this.grpNRANFPosistion.TabIndex = 50;
            this.grpNRANFPosistion.TabStop = false;
            this.grpNRANFPosistion.Text = "NR/ANF Action";
            // 
            // radANFPostAGC
            // 
            this.radANFPostAGC.AutoSize = true;
            this.radANFPostAGC.Image = null;
            this.radANFPostAGC.Location = new System.Drawing.Point(125, 16);
            this.radANFPostAGC.Name = "radANFPostAGC";
            this.radANFPostAGC.Size = new System.Drawing.Size(71, 17);
            this.radANFPostAGC.TabIndex = 11;
            this.radANFPostAGC.Text = "Post-AGC";
            this.radANFPostAGC.UseVisualStyleBackColor = true;
            // 
            // radANFPreAGC
            // 
            this.radANFPreAGC.AutoSize = true;
            this.radANFPreAGC.Checked = true;
            this.radANFPreAGC.Image = null;
            this.radANFPreAGC.Location = new System.Drawing.Point(6, 16);
            this.radANFPreAGC.Name = "radANFPreAGC";
            this.radANFPreAGC.Size = new System.Drawing.Size(66, 17);
            this.radANFPreAGC.TabIndex = 10;
            this.radANFPreAGC.TabStop = true;
            this.radANFPreAGC.Text = "Pre-AGC";
            this.toolTip1.SetToolTip(this.radANFPreAGC, "Makes NR and ANF active ahead of the AGC loop");
            this.radANFPreAGC.UseVisualStyleBackColor = true;
            this.radANFPreAGC.CheckedChanged += new System.EventHandler(this.radANFPreAGC_CheckedChanged);
            // 
            // grpAMSAM
            // 
            this.grpAMSAM.Controls.Add(this.chkLevelFades);
            this.grpAMSAM.Controls.Add(this.grpAMSBSEL);
            this.grpAMSAM.Location = new System.Drawing.Point(10, 190);
            this.grpAMSAM.Name = "grpAMSAM";
            this.grpAMSAM.Size = new System.Drawing.Size(241, 92);
            this.grpAMSAM.TabIndex = 49;
            this.grpAMSAM.TabStop = false;
            this.grpAMSAM.Text = "AM / Sync AM Demodulation";
            this.toolTip1.SetToolTip(this.grpAMSAM, "Controls the SDR only");
            // 
            // chkLevelFades
            // 
            this.chkLevelFades.AutoSize = true;
            this.chkLevelFades.Image = null;
            this.chkLevelFades.Location = new System.Drawing.Point(76, 21);
            this.chkLevelFades.Name = "chkLevelFades";
            this.chkLevelFades.Size = new System.Drawing.Size(88, 17);
            this.chkLevelFades.TabIndex = 1;
            this.chkLevelFades.Text = "Fade Leveler";
            this.toolTip1.SetToolTip(this.chkLevelFades, "I can\'t tell the difference");
            this.chkLevelFades.UseVisualStyleBackColor = true;
            this.chkLevelFades.CheckedChanged += new System.EventHandler(this.chkLevelFades_CheckedChanged);
            // 
            // grpAMSBSEL
            // 
            this.grpAMSBSEL.Controls.Add(this.radUSB);
            this.grpAMSBSEL.Controls.Add(this.radLSB);
            this.grpAMSBSEL.Controls.Add(this.radLSBUSB);
            this.grpAMSBSEL.Location = new System.Drawing.Point(6, 46);
            this.grpAMSBSEL.Name = "grpAMSBSEL";
            this.grpAMSBSEL.Size = new System.Drawing.Size(228, 40);
            this.grpAMSBSEL.TabIndex = 0;
            this.grpAMSBSEL.TabStop = false;
            this.grpAMSBSEL.Text = "Sideband Select (Sync AM ONLY)";
            // 
            // radUSB
            // 
            this.radUSB.AutoSize = true;
            this.radUSB.Image = null;
            this.radUSB.Location = new System.Drawing.Point(174, 17);
            this.radUSB.Name = "radUSB";
            this.radUSB.Size = new System.Drawing.Size(47, 17);
            this.radUSB.TabIndex = 2;
            this.radUSB.Text = "USB";
            this.radUSB.UseVisualStyleBackColor = true;
            this.radUSB.CheckedChanged += new System.EventHandler(this.radUSB_CheckedChanged);
            // 
            // radLSB
            // 
            this.radLSB.AutoSize = true;
            this.radLSB.Image = null;
            this.radLSB.Location = new System.Drawing.Point(95, 17);
            this.radLSB.Name = "radLSB";
            this.radLSB.Size = new System.Drawing.Size(45, 17);
            this.radLSB.TabIndex = 1;
            this.radLSB.Text = "LSB";
            this.radLSB.UseVisualStyleBackColor = true;
            this.radLSB.CheckedChanged += new System.EventHandler(this.radLSB_CheckedChanged);
            // 
            // radLSBUSB
            // 
            this.radLSBUSB.AutoSize = true;
            this.radLSBUSB.Checked = true;
            this.radLSBUSB.Image = null;
            this.radLSBUSB.Location = new System.Drawing.Point(10, 17);
            this.radLSBUSB.Name = "radLSBUSB";
            this.radLSBUSB.Size = new System.Drawing.Size(73, 17);
            this.radLSBUSB.TabIndex = 0;
            this.radLSBUSB.TabStop = true;
            this.radLSBUSB.Text = "LSB+USB";
            this.radLSBUSB.UseVisualStyleBackColor = true;
            this.radLSBUSB.CheckedChanged += new System.EventHandler(this.radLSBUSB_CheckedChanged);
            // 
            // grpDSPAGC
            // 
            this.grpDSPAGC.Controls.Add(this.tbDSPAGCHangThreshold);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCHangThreshold);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCHangTime);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCHangTime);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCMaxGaindB);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCSlope);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCDecay);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCSlope);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCAttack);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCDecay);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCAttack);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCMaxGain);
            this.grpDSPAGC.Controls.Add(this.udDSPAGCFixedGaindB);
            this.grpDSPAGC.Controls.Add(this.lblDSPAGCFixed);
            this.grpDSPAGC.Location = new System.Drawing.Point(399, 4);
            this.grpDSPAGC.Name = "grpDSPAGC";
            this.grpDSPAGC.Size = new System.Drawing.Size(168, 224);
            this.grpDSPAGC.TabIndex = 46;
            this.grpDSPAGC.TabStop = false;
            this.grpDSPAGC.Text = "AGC";
            // 
            // tbDSPAGCHangThreshold
            // 
            this.tbDSPAGCHangThreshold.AutoSize = false;
            this.tbDSPAGCHangThreshold.BackColor = System.Drawing.Color.Black;
            this.tbDSPAGCHangThreshold.LargeChange = 1;
            this.tbDSPAGCHangThreshold.Location = new System.Drawing.Point(8, 165);
            this.tbDSPAGCHangThreshold.Maximum = 100;
            this.tbDSPAGCHangThreshold.Name = "tbDSPAGCHangThreshold";
            this.tbDSPAGCHangThreshold.Size = new System.Drawing.Size(144, 16);
            this.tbDSPAGCHangThreshold.TabIndex = 47;
            this.tbDSPAGCHangThreshold.TickFrequency = 10;
            this.tbDSPAGCHangThreshold.Scroll += new System.EventHandler(this.tbDSPAGCHangThreshold_Scroll);
            // 
            // lblDSPAGCHangThreshold
            // 
            this.lblDSPAGCHangThreshold.Image = null;
            this.lblDSPAGCHangThreshold.Location = new System.Drawing.Point(8, 144);
            this.lblDSPAGCHangThreshold.Name = "lblDSPAGCHangThreshold";
            this.lblDSPAGCHangThreshold.Size = new System.Drawing.Size(88, 16);
            this.lblDSPAGCHangThreshold.TabIndex = 46;
            this.lblDSPAGCHangThreshold.Text = "Hang Threshold:";
            // 
            // lblDSPAGCHangTime
            // 
            this.lblDSPAGCHangTime.Image = null;
            this.lblDSPAGCHangTime.Location = new System.Drawing.Point(8, 120);
            this.lblDSPAGCHangTime.Name = "lblDSPAGCHangTime";
            this.lblDSPAGCHangTime.Size = new System.Drawing.Size(72, 16);
            this.lblDSPAGCHangTime.TabIndex = 45;
            this.lblDSPAGCHangTime.Text = "Hang (ms):";
            // 
            // udDSPAGCHangTime
            // 
            this.udDSPAGCHangTime.Enabled = false;
            this.udDSPAGCHangTime.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Location = new System.Drawing.Point(104, 120);
            this.udDSPAGCHangTime.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCHangTime.Name = "udDSPAGCHangTime";
            this.udDSPAGCHangTime.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCHangTime.TabIndex = 44;
            this.udDSPAGCHangTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCHangTime.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.udDSPAGCHangTime.ValueChanged += new System.EventHandler(this.udDSPAGCHangTime_ValueChanged);
            this.udDSPAGCHangTime.LostFocus += new System.EventHandler(this.udDSPAGCHangTime_LostFocus);
            // 
            // udDSPAGCMaxGaindB
            // 
            this.udDSPAGCMaxGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCMaxGaindB.Location = new System.Drawing.Point(104, 48);
            this.udDSPAGCMaxGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCMaxGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCMaxGaindB.Name = "udDSPAGCMaxGaindB";
            this.udDSPAGCMaxGaindB.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCMaxGaindB.TabIndex = 6;
            this.udDSPAGCMaxGaindB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDSPAGCMaxGaindB, "This provides for a “threshold” AGC.  Irrespective of how weak a signal is, no ga" +
        "in over this Max Gain is applied.");
            this.udDSPAGCMaxGaindB.Value = new decimal(new int[] {
            80,
            0,
            0,
            0});
            this.udDSPAGCMaxGaindB.ValueChanged += new System.EventHandler(this.udDSPAGCMaxGaindB_ValueChanged);
            this.udDSPAGCMaxGaindB.LostFocus += new System.EventHandler(this.udDSPAGCMaxGaindB_LostFocus);
            // 
            // udDSPAGCSlope
            // 
            this.udDSPAGCSlope.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCSlope.Location = new System.Drawing.Point(104, 24);
            this.udDSPAGCSlope.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCSlope.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPAGCSlope.Name = "udDSPAGCSlope";
            this.udDSPAGCSlope.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCSlope.TabIndex = 13;
            this.udDSPAGCSlope.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCSlope.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udDSPAGCSlope.ValueChanged += new System.EventHandler(this.udDSPAGCSlope_ValueChanged);
            this.udDSPAGCSlope.LostFocus += new System.EventHandler(this.udDSPAGCSlope_LostFocus);
            // 
            // udDSPAGCDecay
            // 
            this.udDSPAGCDecay.Enabled = false;
            this.udDSPAGCDecay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCDecay.Location = new System.Drawing.Point(104, 96);
            this.udDSPAGCDecay.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.udDSPAGCDecay.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCDecay.Name = "udDSPAGCDecay";
            this.udDSPAGCDecay.Size = new System.Drawing.Size(48, 20);
            this.udDSPAGCDecay.TabIndex = 12;
            this.udDSPAGCDecay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCDecay.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.udDSPAGCDecay.ValueChanged += new System.EventHandler(this.udDSPAGCDecay_ValueChanged);
            this.udDSPAGCDecay.LostFocus += new System.EventHandler(this.udDSPAGCDecay_LostFocus);
            // 
            // lblDSPAGCSlope
            // 
            this.lblDSPAGCSlope.Image = null;
            this.lblDSPAGCSlope.Location = new System.Drawing.Point(8, 24);
            this.lblDSPAGCSlope.Name = "lblDSPAGCSlope";
            this.lblDSPAGCSlope.Size = new System.Drawing.Size(80, 16);
            this.lblDSPAGCSlope.TabIndex = 11;
            this.lblDSPAGCSlope.Text = "Slope (dB):";
            // 
            // udDSPAGCAttack
            // 
            this.udDSPAGCAttack.Enabled = false;
            this.udDSPAGCAttack.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCAttack.Location = new System.Drawing.Point(104, 72);
            this.udDSPAGCAttack.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udDSPAGCAttack.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCAttack.Name = "udDSPAGCAttack";
            this.udDSPAGCAttack.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCAttack.TabIndex = 10;
            this.udDSPAGCAttack.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDSPAGCAttack.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.udDSPAGCAttack.ValueChanged += new System.EventHandler(this.udDSPAGCAttack_ValueChanged);
            this.udDSPAGCAttack.LostFocus += new System.EventHandler(this.udDSPAGCAttack_LostFocus);
            // 
            // lblDSPAGCDecay
            // 
            this.lblDSPAGCDecay.Image = null;
            this.lblDSPAGCDecay.Location = new System.Drawing.Point(8, 96);
            this.lblDSPAGCDecay.Name = "lblDSPAGCDecay";
            this.lblDSPAGCDecay.Size = new System.Drawing.Size(72, 16);
            this.lblDSPAGCDecay.TabIndex = 9;
            this.lblDSPAGCDecay.Text = "Decay (ms):";
            // 
            // lblDSPAGCAttack
            // 
            this.lblDSPAGCAttack.Image = null;
            this.lblDSPAGCAttack.Location = new System.Drawing.Point(8, 72);
            this.lblDSPAGCAttack.Name = "lblDSPAGCAttack";
            this.lblDSPAGCAttack.Size = new System.Drawing.Size(64, 16);
            this.lblDSPAGCAttack.TabIndex = 8;
            this.lblDSPAGCAttack.Text = "Attack (ms):";
            // 
            // lblDSPAGCMaxGain
            // 
            this.lblDSPAGCMaxGain.Image = null;
            this.lblDSPAGCMaxGain.Location = new System.Drawing.Point(8, 48);
            this.lblDSPAGCMaxGain.Name = "lblDSPAGCMaxGain";
            this.lblDSPAGCMaxGain.Size = new System.Drawing.Size(88, 24);
            this.lblDSPAGCMaxGain.TabIndex = 7;
            this.lblDSPAGCMaxGain.Text = "Max Gain (dB):";
            // 
            // udDSPAGCFixedGaindB
            // 
            this.udDSPAGCFixedGaindB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPAGCFixedGaindB.Location = new System.Drawing.Point(104, 192);
            this.udDSPAGCFixedGaindB.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udDSPAGCFixedGaindB.Minimum = new decimal(new int[] {
            20,
            0,
            0,
            -2147483648});
            this.udDSPAGCFixedGaindB.Name = "udDSPAGCFixedGaindB";
            this.udDSPAGCFixedGaindB.Size = new System.Drawing.Size(40, 20);
            this.udDSPAGCFixedGaindB.TabIndex = 4;
            this.udDSPAGCFixedGaindB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDSPAGCFixedGaindB, "When you choose Fixed AGC on the front panel, this number is used to multiply the" +
        " signal.");
            this.udDSPAGCFixedGaindB.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.udDSPAGCFixedGaindB.ValueChanged += new System.EventHandler(this.udDSPAGCFixedGaindB_ValueChanged);
            this.udDSPAGCFixedGaindB.LostFocus += new System.EventHandler(this.udDSPAGCFixedGaindB_LostFocus);
            // 
            // lblDSPAGCFixed
            // 
            this.lblDSPAGCFixed.Image = null;
            this.lblDSPAGCFixed.Location = new System.Drawing.Point(8, 194);
            this.lblDSPAGCFixed.Name = "lblDSPAGCFixed";
            this.lblDSPAGCFixed.Size = new System.Drawing.Size(88, 16);
            this.lblDSPAGCFixed.TabIndex = 5;
            this.lblDSPAGCFixed.Text = "Fixed Gain (dB):";
            // 
            // grpDSPNB
            // 
            this.grpDSPNB.Controls.Add(this.udDSPNB2);
            this.grpDSPNB.Controls.Add(this.lblDSPNB2Threshold);
            this.grpDSPNB.Controls.Add(this.udDSPNB);
            this.grpDSPNB.Controls.Add(this.lblDSPNBThreshold);
            this.grpDSPNB.Location = new System.Drawing.Point(263, 204);
            this.grpDSPNB.Name = "grpDSPNB";
            this.grpDSPNB.Size = new System.Drawing.Size(130, 78);
            this.grpDSPNB.TabIndex = 43;
            this.grpDSPNB.TabStop = false;
            this.grpDSPNB.Text = "Noise Blankers";
            // 
            // udDSPNB2
            // 
            this.udDSPNB2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB2.Location = new System.Drawing.Point(84, 48);
            this.udDSPNB2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udDSPNB2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB2.Name = "udDSPNB2";
            this.udDSPNB2.Size = new System.Drawing.Size(40, 20);
            this.udDSPNB2.TabIndex = 11;
            this.udDSPNB2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDSPNB2, "Controls the detection threshold for a pulse.  ");
            this.udDSPNB2.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // lblDSPNB2Threshold
            // 
            this.lblDSPNB2Threshold.Image = null;
            this.lblDSPNB2Threshold.Location = new System.Drawing.Point(4, 50);
            this.lblDSPNB2Threshold.Name = "lblDSPNB2Threshold";
            this.lblDSPNB2Threshold.Size = new System.Drawing.Size(92, 16);
            this.lblDSPNB2Threshold.TabIndex = 12;
            this.lblDSPNB2Threshold.Text = "NB2 Threshold:";
            // 
            // udDSPNB
            // 
            this.udDSPNB.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB.Location = new System.Drawing.Point(84, 22);
            this.udDSPNB.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.udDSPNB.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDSPNB.Name = "udDSPNB";
            this.udDSPNB.Size = new System.Drawing.Size(40, 20);
            this.udDSPNB.TabIndex = 0;
            this.udDSPNB.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udDSPNB, "Controls the detection threshold for impulse noise.  ");
            this.udDSPNB.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udDSPNB.ValueChanged += new System.EventHandler(this.udDSPNB_ValueChanged);
            this.udDSPNB.LostFocus += new System.EventHandler(this.udDSPNB_LostFocus);
            // 
            // lblDSPNBThreshold
            // 
            this.lblDSPNBThreshold.Image = null;
            this.lblDSPNBThreshold.Location = new System.Drawing.Point(4, 24);
            this.lblDSPNBThreshold.Name = "lblDSPNBThreshold";
            this.lblDSPNBThreshold.Size = new System.Drawing.Size(78, 16);
            this.lblDSPNBThreshold.TabIndex = 9;
            this.lblDSPNBThreshold.Text = "NB Threshold:";
            // 
            // grpDSPLMSNR
            // 
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRLeak);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRLeak);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRgain);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRgain);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRdelay);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRdelay);
            this.grpDSPLMSNR.Controls.Add(this.udLMSNRtaps);
            this.grpDSPLMSNR.Controls.Add(this.lblLMSNRtaps);
            this.grpDSPLMSNR.Location = new System.Drawing.Point(12, 4);
            this.grpDSPLMSNR.Name = "grpDSPLMSNR";
            this.grpDSPLMSNR.Size = new System.Drawing.Size(116, 129);
            this.grpDSPLMSNR.TabIndex = 41;
            this.grpDSPLMSNR.TabStop = false;
            this.grpDSPLMSNR.Text = "NR";
            // 
            // lblLMSNRLeak
            // 
            this.lblLMSNRLeak.Image = null;
            this.lblLMSNRLeak.Location = new System.Drawing.Point(10, 98);
            this.lblLMSNRLeak.Name = "lblLMSNRLeak";
            this.lblLMSNRLeak.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRLeak.TabIndex = 11;
            this.lblLMSNRLeak.Text = "Leak:";
            this.lblLMSNRLeak.Visible = false;
            // 
            // udLMSNRLeak
            // 
            this.udLMSNRLeak.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udLMSNRLeak.Location = new System.Drawing.Point(56, 96);
            this.udLMSNRLeak.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSNRLeak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRLeak.Name = "udLMSNRLeak";
            this.udLMSNRLeak.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRLeak.TabIndex = 10;
            this.udLMSNRLeak.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSNRLeak, "Determines the adaptation rate of the filter.");
            this.udLMSNRLeak.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udLMSNRLeak.Visible = false;
            this.udLMSNRLeak.ValueChanged += new System.EventHandler(this.udLMSNRLeak_ValueChanged);
            // 
            // lblLMSNRgain
            // 
            this.lblLMSNRgain.Image = null;
            this.lblLMSNRgain.Location = new System.Drawing.Point(10, 74);
            this.lblLMSNRgain.Name = "lblLMSNRgain";
            this.lblLMSNRgain.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRgain.TabIndex = 9;
            this.lblLMSNRgain.Text = "Gain:";
            // 
            // udLMSNRgain
            // 
            this.udLMSNRgain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRgain.Location = new System.Drawing.Point(56, 72);
            this.udLMSNRgain.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udLMSNRgain.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRgain.Name = "udLMSNRgain";
            this.udLMSNRgain.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRgain.TabIndex = 7;
            this.udLMSNRgain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSNRgain, "Determines the adaptation rate of the filter.");
            this.udLMSNRgain.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.udLMSNRgain.ValueChanged += new System.EventHandler(this.udLMSNR_ValueChanged);
            this.udLMSNRgain.LostFocus += new System.EventHandler(this.udLMSNRgain_LostFocus);
            // 
            // udLMSNRdelay
            // 
            this.udLMSNRdelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRdelay.Location = new System.Drawing.Point(56, 48);
            this.udLMSNRdelay.Maximum = new decimal(new int[] {
            127,
            0,
            0,
            0});
            this.udLMSNRdelay.Minimum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.udLMSNRdelay.Name = "udLMSNRdelay";
            this.udLMSNRdelay.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRdelay.TabIndex = 6;
            this.udLMSNRdelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSNRdelay, "Determines how far back you look in the signal before you begin to compute a cohe" +
        "rent signal enhancement filter.  ");
            this.udLMSNRdelay.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.udLMSNRdelay.ValueChanged += new System.EventHandler(this.udLMSNR_ValueChanged);
            this.udLMSNRdelay.LostFocus += new System.EventHandler(this.udLMSNRdelay_LostFocus);
            // 
            // lblLMSNRdelay
            // 
            this.lblLMSNRdelay.Image = null;
            this.lblLMSNRdelay.Location = new System.Drawing.Point(10, 52);
            this.lblLMSNRdelay.Name = "lblLMSNRdelay";
            this.lblLMSNRdelay.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRdelay.TabIndex = 5;
            this.lblLMSNRdelay.Text = "Delay:";
            // 
            // udLMSNRtaps
            // 
            this.udLMSNRtaps.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSNRtaps.Location = new System.Drawing.Point(56, 24);
            this.udLMSNRtaps.Maximum = new decimal(new int[] {
            127,
            0,
            0,
            0});
            this.udLMSNRtaps.Minimum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.udLMSNRtaps.Name = "udLMSNRtaps";
            this.udLMSNRtaps.Size = new System.Drawing.Size(48, 20);
            this.udLMSNRtaps.TabIndex = 5;
            this.udLMSNRtaps.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSNRtaps, "Determines the length of the NR computed filter.  ");
            this.udLMSNRtaps.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udLMSNRtaps.ValueChanged += new System.EventHandler(this.udLMSNR_ValueChanged);
            this.udLMSNRtaps.LostFocus += new System.EventHandler(this.udLMSNRtaps_LostFocus);
            // 
            // lblLMSNRtaps
            // 
            this.lblLMSNRtaps.Image = null;
            this.lblLMSNRtaps.Location = new System.Drawing.Point(8, 26);
            this.lblLMSNRtaps.Name = "lblLMSNRtaps";
            this.lblLMSNRtaps.Size = new System.Drawing.Size(40, 16);
            this.lblLMSNRtaps.TabIndex = 3;
            this.lblLMSNRtaps.Text = "Taps:";
            // 
            // grpDSPLMSANF
            // 
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFLeak);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFLeak);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFgain);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFgain);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFdelay);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFdelay);
            this.grpDSPLMSANF.Controls.Add(this.lblLMSANFTaps);
            this.grpDSPLMSANF.Controls.Add(this.udLMSANFtaps);
            this.grpDSPLMSANF.Location = new System.Drawing.Point(134, 4);
            this.grpDSPLMSANF.Name = "grpDSPLMSANF";
            this.grpDSPLMSANF.Size = new System.Drawing.Size(116, 129);
            this.grpDSPLMSANF.TabIndex = 40;
            this.grpDSPLMSANF.TabStop = false;
            this.grpDSPLMSANF.Text = "ANF";
            // 
            // lblLMSANFLeak
            // 
            this.lblLMSANFLeak.Image = null;
            this.lblLMSANFLeak.Location = new System.Drawing.Point(10, 98);
            this.lblLMSANFLeak.Name = "lblLMSANFLeak";
            this.lblLMSANFLeak.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFLeak.TabIndex = 9;
            this.lblLMSANFLeak.Text = "Leak:";
            this.lblLMSANFLeak.Visible = false;
            // 
            // udLMSANFLeak
            // 
            this.udLMSANFLeak.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udLMSANFLeak.Location = new System.Drawing.Point(56, 96);
            this.udLMSANFLeak.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLMSANFLeak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFLeak.Name = "udLMSANFLeak";
            this.udLMSANFLeak.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFLeak.TabIndex = 8;
            this.udLMSANFLeak.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSANFLeak, "Determines the adaptation rate of the filter.");
            this.udLMSANFLeak.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udLMSANFLeak.Visible = false;
            this.udLMSANFLeak.ValueChanged += new System.EventHandler(this.udLMSANFLeak_ValueChanged);
            // 
            // lblLMSANFgain
            // 
            this.lblLMSANFgain.Image = null;
            this.lblLMSANFgain.Location = new System.Drawing.Point(10, 74);
            this.lblLMSANFgain.Name = "lblLMSANFgain";
            this.lblLMSANFgain.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFgain.TabIndex = 6;
            this.lblLMSANFgain.Text = "Gain:";
            // 
            // udLMSANFgain
            // 
            this.udLMSANFgain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFgain.Location = new System.Drawing.Point(56, 72);
            this.udLMSANFgain.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udLMSANFgain.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFgain.Name = "udLMSANFgain";
            this.udLMSANFgain.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFgain.TabIndex = 3;
            this.udLMSANFgain.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSANFgain, "Determines the adaptation rate of the filter.");
            this.udLMSANFgain.Value = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.udLMSANFgain.ValueChanged += new System.EventHandler(this.udLMSANF_ValueChanged);
            this.udLMSANFgain.LostFocus += new System.EventHandler(this.udLMSANFgain_LostFocus);
            // 
            // lblLMSANFdelay
            // 
            this.lblLMSANFdelay.Image = null;
            this.lblLMSANFdelay.Location = new System.Drawing.Point(10, 50);
            this.lblLMSANFdelay.Name = "lblLMSANFdelay";
            this.lblLMSANFdelay.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFdelay.TabIndex = 4;
            this.lblLMSANFdelay.Text = "Delay:";
            // 
            // udLMSANFdelay
            // 
            this.udLMSANFdelay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFdelay.Location = new System.Drawing.Point(56, 48);
            this.udLMSANFdelay.Maximum = new decimal(new int[] {
            127,
            0,
            0,
            0});
            this.udLMSANFdelay.Minimum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.udLMSANFdelay.Name = "udLMSANFdelay";
            this.udLMSANFdelay.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFdelay.TabIndex = 2;
            this.udLMSANFdelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSANFdelay, "Determines how far back you look in the signal before you begin to compute a canc" +
        "ellation filter");
            this.udLMSANFdelay.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.udLMSANFdelay.ValueChanged += new System.EventHandler(this.udLMSANF_ValueChanged);
            this.udLMSANFdelay.LostFocus += new System.EventHandler(this.udLMSANFdelay_LostFocus);
            // 
            // lblLMSANFTaps
            // 
            this.lblLMSANFTaps.Image = null;
            this.lblLMSANFTaps.Location = new System.Drawing.Point(8, 26);
            this.lblLMSANFTaps.Name = "lblLMSANFTaps";
            this.lblLMSANFTaps.Size = new System.Drawing.Size(40, 16);
            this.lblLMSANFTaps.TabIndex = 2;
            this.lblLMSANFTaps.Text = "Taps:";
            // 
            // udLMSANFtaps
            // 
            this.udLMSANFtaps.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLMSANFtaps.Location = new System.Drawing.Point(56, 24);
            this.udLMSANFtaps.Maximum = new decimal(new int[] {
            127,
            0,
            0,
            0});
            this.udLMSANFtaps.Minimum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.udLMSANFtaps.Name = "udLMSANFtaps";
            this.udLMSANFtaps.Size = new System.Drawing.Size(48, 20);
            this.udLMSANFtaps.TabIndex = 1;
            this.udLMSANFtaps.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.udLMSANFtaps, "Determines the length of the computed notch filter.");
            this.udLMSANFtaps.Value = new decimal(new int[] {
            65,
            0,
            0,
            0});
            this.udLMSANFtaps.ValueChanged += new System.EventHandler(this.udLMSANF_ValueChanged);
            this.udLMSANFtaps.LostFocus += new System.EventHandler(this.udLMSANFtaps_LostFocus);
            // 
            // grpWBIR
            // 
            this.grpWBIR.Controls.Add(this.btnWBIRSeed);
            this.grpWBIR.Controls.Add(this.radWBIRmanual);
            this.grpWBIR.Controls.Add(this.radWBIRauto);
            this.grpWBIR.Controls.Add(this.lblWBIRphase);
            this.grpWBIR.Controls.Add(this.lblWBIRgain);
            this.grpWBIR.Controls.Add(this.udPhase);
            this.grpWBIR.Controls.Add(this.udGain);
            this.grpWBIR.Location = new System.Drawing.Point(263, 4);
            this.grpWBIR.Name = "grpWBIR";
            this.grpWBIR.Size = new System.Drawing.Size(130, 186);
            this.grpWBIR.TabIndex = 42;
            this.grpWBIR.TabStop = false;
            this.grpWBIR.Text = "WBIR";
            // 
            // btnWBIRSeed
            // 
            this.btnWBIRSeed.Image = null;
            this.btnWBIRSeed.Location = new System.Drawing.Point(30, 24);
            this.btnWBIRSeed.Name = "btnWBIRSeed";
            this.btnWBIRSeed.Size = new System.Drawing.Size(70, 23);
            this.btnWBIRSeed.TabIndex = 28;
            this.btnWBIRSeed.Text = "Seed";
            this.btnWBIRSeed.UseVisualStyleBackColor = true;
            this.btnWBIRSeed.Click += new System.EventHandler(this.btnWBIRSeed_Click);
            // 
            // radWBIRmanual
            // 
            this.radWBIRmanual.Appearance = System.Windows.Forms.Appearance.Button;
            this.radWBIRmanual.Image = null;
            this.radWBIRmanual.Location = new System.Drawing.Point(30, 89);
            this.radWBIRmanual.Name = "radWBIRmanual";
            this.radWBIRmanual.Size = new System.Drawing.Size(70, 23);
            this.radWBIRmanual.TabIndex = 27;
            this.radWBIRmanual.Text = "Manual";
            this.radWBIRmanual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radWBIRmanual.UseVisualStyleBackColor = true;
            this.radWBIRmanual.CheckedChanged += new System.EventHandler(this.radWBIRmanual_CheckedChanged);
            // 
            // radWBIRauto
            // 
            this.radWBIRauto.Appearance = System.Windows.Forms.Appearance.Button;
            this.radWBIRauto.Image = null;
            this.radWBIRauto.Location = new System.Drawing.Point(30, 56);
            this.radWBIRauto.Name = "radWBIRauto";
            this.radWBIRauto.Size = new System.Drawing.Size(70, 23);
            this.radWBIRauto.TabIndex = 27;
            this.radWBIRauto.Text = "Auto";
            this.radWBIRauto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radWBIRauto.UseVisualStyleBackColor = true;
            this.radWBIRauto.CheckedChanged += new System.EventHandler(this.radWBIRauto_CheckedChanged);
            // 
            // lblWBIRphase
            // 
            this.lblWBIRphase.Image = null;
            this.lblWBIRphase.Location = new System.Drawing.Point(70, 121);
            this.lblWBIRphase.Name = "lblWBIRphase";
            this.lblWBIRphase.Size = new System.Drawing.Size(44, 16);
            this.lblWBIRphase.TabIndex = 25;
            this.lblWBIRphase.Text = "Phase :";
            this.lblWBIRphase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWBIRgain
            // 
            this.lblWBIRgain.Image = null;
            this.lblWBIRgain.Location = new System.Drawing.Point(12, 121);
            this.lblWBIRgain.Name = "lblWBIRgain";
            this.lblWBIRgain.Size = new System.Drawing.Size(44, 16);
            this.lblWBIRgain.TabIndex = 24;
            this.lblWBIRgain.Text = "Gain :";
            this.lblWBIRgain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // udPhase
            // 
            this.udPhase.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udPhase.Location = new System.Drawing.Point(73, 140);
            this.udPhase.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.udPhase.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.udPhase.Name = "udPhase";
            this.udPhase.Size = new System.Drawing.Size(48, 20);
            this.udPhase.TabIndex = 22;
            this.udPhase.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udPhase.ValueChanged += new System.EventHandler(this.udPhase_ValueChanged);
            this.udPhase.LostFocus += new System.EventHandler(this.udPhase_LostFocus);
            // 
            // udGain
            // 
            this.udGain.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udGain.Location = new System.Drawing.Point(11, 140);
            this.udGain.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.udGain.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.udGain.Name = "udGain";
            this.udGain.Size = new System.Drawing.Size(48, 20);
            this.udGain.TabIndex = 23;
            this.udGain.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udGain.ValueChanged += new System.EventHandler(this.udGain_ValueChanged);
            this.udGain.LostFocus += new System.EventHandler(this.udGain_LostFocus);
            // 
            // tpColours
            // 
            this.tpColours.Controls.Add(this.tcColours);
            this.tpColours.Location = new System.Drawing.Point(4, 22);
            this.tpColours.Name = "tpColours";
            this.tpColours.Size = new System.Drawing.Size(584, 286);
            this.tpColours.TabIndex = 6;
            this.tpColours.Text = "   Colours   ";
            // 
            // tcColours
            // 
            this.tcColours.Controls.Add(this.tpColoursDisplay);
            this.tcColours.Controls.Add(this.tpColoursGeneral);
            this.tcColours.Location = new System.Drawing.Point(0, 0);
            this.tcColours.Name = "tcColours";
            this.tcColours.SelectedIndex = 0;
            this.tcColours.Size = new System.Drawing.Size(584, 290);
            this.tcColours.TabIndex = 40;
            // 
            // tpColoursDisplay
            // 
            this.tpColoursDisplay.BackColor = System.Drawing.SystemColors.Control;
            this.tpColoursDisplay.Controls.Add(this.grpAppWaterfall);
            this.tpColoursDisplay.Controls.Add(this.grpPanadapterGrid);
            this.tpColoursDisplay.Controls.Add(this.grpAppPanadapter);
            this.tpColoursDisplay.Controls.Add(this.grpDisplayPeakCursor);
            this.tpColoursDisplay.Location = new System.Drawing.Point(4, 22);
            this.tpColoursDisplay.Name = "tpColoursDisplay";
            this.tpColoursDisplay.Size = new System.Drawing.Size(576, 264);
            this.tpColoursDisplay.TabIndex = 1;
            this.tpColoursDisplay.Text = "Display";
            // 
            // grpAppWaterfall
            // 
            this.grpAppWaterfall.Controls.Add(this.clrbtnWaterfallMid);
            this.grpAppWaterfall.Controls.Add(this.clrbtnWaterfallHigh);
            this.grpAppWaterfall.Controls.Add(this.lblDisplayWaterfallMidColor);
            this.grpAppWaterfall.Controls.Add(this.lblDisplayWaterfallHighColor);
            this.grpAppWaterfall.Controls.Add(this.clrbtnWaterfallLow);
            this.grpAppWaterfall.Controls.Add(this.lblDisplayWaterfallLowColor);
            this.grpAppWaterfall.Controls.Add(this.comboColorPalette);
            this.grpAppWaterfall.Location = new System.Drawing.Point(430, 10);
            this.grpAppWaterfall.Name = "grpAppWaterfall";
            this.grpAppWaterfall.Size = new System.Drawing.Size(136, 138);
            this.grpAppWaterfall.TabIndex = 79;
            this.grpAppWaterfall.TabStop = false;
            this.grpAppWaterfall.Text = "Waterfall Palette";
            // 
            // clrbtnWaterfallMid
            // 
            this.clrbtnWaterfallMid.Automatic = "Automatic";
            this.clrbtnWaterfallMid.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallMid.Image = null;
            this.clrbtnWaterfallMid.Location = new System.Drawing.Point(80, 81);
            this.clrbtnWaterfallMid.MoreColors = "More Colors...";
            this.clrbtnWaterfallMid.Name = "clrbtnWaterfallMid";
            this.clrbtnWaterfallMid.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallMid.TabIndex = 92;
            this.toolTip1.SetToolTip(this.clrbtnWaterfallMid, "The mid colour when the signal level is exactly between the low and high levels. " +
        " Inbetween a gradient is used.");
            this.clrbtnWaterfallMid.Changed += new System.EventHandler(this.clrbtnWaterfallMid_Changed);
            // 
            // clrbtnWaterfallHigh
            // 
            this.clrbtnWaterfallHigh.Automatic = "Automatic";
            this.clrbtnWaterfallHigh.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallHigh.Image = null;
            this.clrbtnWaterfallHigh.Location = new System.Drawing.Point(80, 109);
            this.clrbtnWaterfallHigh.MoreColors = "More Colors...";
            this.clrbtnWaterfallHigh.Name = "clrbtnWaterfallHigh";
            this.clrbtnWaterfallHigh.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallHigh.TabIndex = 91;
            this.toolTip1.SetToolTip(this.clrbtnWaterfallHigh, "The colour when the signal level is at or above the high level.");
            this.clrbtnWaterfallHigh.Changed += new System.EventHandler(this.clrbtnWaterfallHigh_Changed);
            // 
            // lblDisplayWaterfallMidColor
            // 
            this.lblDisplayWaterfallMidColor.Image = null;
            this.lblDisplayWaterfallMidColor.Location = new System.Drawing.Point(10, 86);
            this.lblDisplayWaterfallMidColor.Name = "lblDisplayWaterfallMidColor";
            this.lblDisplayWaterfallMidColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallMidColor.TabIndex = 90;
            this.lblDisplayWaterfallMidColor.Text = "Mid Color:";
            // 
            // lblDisplayWaterfallHighColor
            // 
            this.lblDisplayWaterfallHighColor.Image = null;
            this.lblDisplayWaterfallHighColor.Location = new System.Drawing.Point(10, 114);
            this.lblDisplayWaterfallHighColor.Name = "lblDisplayWaterfallHighColor";
            this.lblDisplayWaterfallHighColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallHighColor.TabIndex = 89;
            this.lblDisplayWaterfallHighColor.Text = "High Color:";
            // 
            // clrbtnWaterfallLow
            // 
            this.clrbtnWaterfallLow.Automatic = "Automatic";
            this.clrbtnWaterfallLow.Color = System.Drawing.Color.Transparent;
            this.clrbtnWaterfallLow.Image = null;
            this.clrbtnWaterfallLow.Location = new System.Drawing.Point(80, 54);
            this.clrbtnWaterfallLow.MoreColors = "More Colors...";
            this.clrbtnWaterfallLow.Name = "clrbtnWaterfallLow";
            this.clrbtnWaterfallLow.Size = new System.Drawing.Size(40, 23);
            this.clrbtnWaterfallLow.TabIndex = 88;
            this.toolTip1.SetToolTip(this.clrbtnWaterfallLow, "The colour when the signal level is at or below the low level.");
            this.clrbtnWaterfallLow.Changed += new System.EventHandler(this.clrbtnWaterfallLow_Changed);
            // 
            // lblDisplayWaterfallLowColor
            // 
            this.lblDisplayWaterfallLowColor.Image = null;
            this.lblDisplayWaterfallLowColor.Location = new System.Drawing.Point(10, 59);
            this.lblDisplayWaterfallLowColor.Name = "lblDisplayWaterfallLowColor";
            this.lblDisplayWaterfallLowColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayWaterfallLowColor.TabIndex = 87;
            this.lblDisplayWaterfallLowColor.Text = "Low Color:";
            // 
            // comboColorPalette
            // 
            this.comboColorPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboColorPalette.DropDownWidth = 48;
            this.comboColorPalette.Items.AddRange(new object[] {
            "Original",
            "Enhanced",
            "Spectran",
            "BlackWhite",
            "LinLog",
            "LinRad",
            "LinAuto"});
            this.comboColorPalette.Location = new System.Drawing.Point(30, 19);
            this.comboColorPalette.Name = "comboColorPalette";
            this.comboColorPalette.Size = new System.Drawing.Size(80, 21);
            this.comboColorPalette.TabIndex = 86;
            this.toolTip1.SetToolTip(this.comboColorPalette, "Sets the color scheme");
            this.comboColorPalette.SelectedIndexChanged += new System.EventHandler(this.comboColorPalette_SelectedIndexChanged);
            // 
            // grpPanadapterGrid
            // 
            this.grpPanadapterGrid.Controls.Add(this.tbTextAlpha);
            this.grpPanadapterGrid.Controls.Add(this.tbZeroLineAlpha);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnHGridColor);
            this.grpPanadapterGrid.Controls.Add(this.lblHGrid);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnGridFine);
            this.grpPanadapterGrid.Controls.Add(this.lblGridFine);
            this.grpPanadapterGrid.Controls.Add(this.tbHGridColorAlpha);
            this.grpPanadapterGrid.Controls.Add(this.tbGridFineAlpha);
            this.grpPanadapterGrid.Controls.Add(this.tbGridCourseAlpha);
            this.grpPanadapterGrid.Controls.Add(this.tbBackgroundAlpha);
            this.grpPanadapterGrid.Controls.Add(this.udDisplayLineWidth);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayLineWidth);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnBackground);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayDataLineColor);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnGrid);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayTextColor);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnZeroLine);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayZeroLineColor);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnText);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayGridColor);
            this.grpPanadapterGrid.Controls.Add(this.clrbtnDataLine);
            this.grpPanadapterGrid.Controls.Add(this.lblDisplayBackgroundColor);
            this.grpPanadapterGrid.Location = new System.Drawing.Point(224, 10);
            this.grpPanadapterGrid.Name = "grpPanadapterGrid";
            this.grpPanadapterGrid.Size = new System.Drawing.Size(200, 251);
            this.grpPanadapterGrid.TabIndex = 78;
            this.grpPanadapterGrid.TabStop = false;
            this.grpPanadapterGrid.Text = "Grid                                     Alpha";
            // 
            // tbTextAlpha
            // 
            this.tbTextAlpha.AutoSize = false;
            this.tbTextAlpha.BackColor = System.Drawing.Color.Black;
            this.tbTextAlpha.Location = new System.Drawing.Point(131, 168);
            this.tbTextAlpha.Maximum = 255;
            this.tbTextAlpha.Name = "tbTextAlpha";
            this.tbTextAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbTextAlpha.TabIndex = 98;
            this.tbTextAlpha.TickFrequency = 64;
            this.tbTextAlpha.Value = 255;
            this.tbTextAlpha.Scroll += new System.EventHandler(this.tbTextAlpha_Scroll);
            // 
            // tbZeroLineAlpha
            // 
            this.tbZeroLineAlpha.AutoSize = false;
            this.tbZeroLineAlpha.BackColor = System.Drawing.Color.Black;
            this.tbZeroLineAlpha.Location = new System.Drawing.Point(131, 138);
            this.tbZeroLineAlpha.Maximum = 255;
            this.tbZeroLineAlpha.Name = "tbZeroLineAlpha";
            this.tbZeroLineAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbZeroLineAlpha.TabIndex = 97;
            this.tbZeroLineAlpha.TickFrequency = 64;
            this.tbZeroLineAlpha.Value = 255;
            this.tbZeroLineAlpha.Scroll += new System.EventHandler(this.tbZeroLineAlpha_Scroll);
            // 
            // clrbtnHGridColor
            // 
            this.clrbtnHGridColor.Automatic = "Automatic";
            this.clrbtnHGridColor.Color = System.Drawing.Color.White;
            this.clrbtnHGridColor.Image = null;
            this.clrbtnHGridColor.Location = new System.Drawing.Point(82, 105);
            this.clrbtnHGridColor.MoreColors = "More Colors...";
            this.clrbtnHGridColor.Name = "clrbtnHGridColor";
            this.clrbtnHGridColor.Size = new System.Drawing.Size(40, 23);
            this.clrbtnHGridColor.TabIndex = 96;
            this.clrbtnHGridColor.Changed += new System.EventHandler(this.clrbtnHGridColor_Changed);
            // 
            // lblHGrid
            // 
            this.lblHGrid.Image = null;
            this.lblHGrid.Location = new System.Drawing.Point(8, 108);
            this.lblHGrid.Name = "lblHGrid";
            this.lblHGrid.Size = new System.Drawing.Size(60, 16);
            this.lblHGrid.TabIndex = 95;
            this.lblHGrid.Text = "H-Grid:";
            this.lblHGrid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnGridFine
            // 
            this.clrbtnGridFine.Automatic = "Automatic";
            this.clrbtnGridFine.Color = System.Drawing.Color.White;
            this.clrbtnGridFine.Image = null;
            this.clrbtnGridFine.Location = new System.Drawing.Point(82, 75);
            this.clrbtnGridFine.MoreColors = "More Colors...";
            this.clrbtnGridFine.Name = "clrbtnGridFine";
            this.clrbtnGridFine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnGridFine.TabIndex = 94;
            this.clrbtnGridFine.Changed += new System.EventHandler(this.clrbtnGridFine_Changed);
            // 
            // lblGridFine
            // 
            this.lblGridFine.Image = null;
            this.lblGridFine.Location = new System.Drawing.Point(8, 78);
            this.lblGridFine.Name = "lblGridFine";
            this.lblGridFine.Size = new System.Drawing.Size(72, 16);
            this.lblGridFine.TabIndex = 93;
            this.lblGridFine.Text = "V-Grid Fine:";
            this.lblGridFine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbHGridColorAlpha
            // 
            this.tbHGridColorAlpha.AutoSize = false;
            this.tbHGridColorAlpha.BackColor = System.Drawing.Color.Black;
            this.tbHGridColorAlpha.Location = new System.Drawing.Point(131, 108);
            this.tbHGridColorAlpha.Maximum = 255;
            this.tbHGridColorAlpha.Name = "tbHGridColorAlpha";
            this.tbHGridColorAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbHGridColorAlpha.TabIndex = 92;
            this.tbHGridColorAlpha.TickFrequency = 64;
            this.tbHGridColorAlpha.Value = 48;
            this.tbHGridColorAlpha.Scroll += new System.EventHandler(this.tbHGridColorAlpha_Scroll);
            // 
            // tbGridFineAlpha
            // 
            this.tbGridFineAlpha.AutoSize = false;
            this.tbGridFineAlpha.BackColor = System.Drawing.Color.Black;
            this.tbGridFineAlpha.Location = new System.Drawing.Point(131, 78);
            this.tbGridFineAlpha.Maximum = 255;
            this.tbGridFineAlpha.Name = "tbGridFineAlpha";
            this.tbGridFineAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbGridFineAlpha.TabIndex = 91;
            this.tbGridFineAlpha.TickFrequency = 64;
            this.tbGridFineAlpha.Value = 48;
            this.tbGridFineAlpha.Scroll += new System.EventHandler(this.tbGridFineAlpha_Scroll);
            // 
            // tbGridCourseAlpha
            // 
            this.tbGridCourseAlpha.AutoSize = false;
            this.tbGridCourseAlpha.BackColor = System.Drawing.Color.Black;
            this.tbGridCourseAlpha.Location = new System.Drawing.Point(131, 48);
            this.tbGridCourseAlpha.Maximum = 255;
            this.tbGridCourseAlpha.Name = "tbGridCourseAlpha";
            this.tbGridCourseAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbGridCourseAlpha.TabIndex = 90;
            this.tbGridCourseAlpha.TickFrequency = 64;
            this.tbGridCourseAlpha.Value = 96;
            this.tbGridCourseAlpha.Scroll += new System.EventHandler(this.tbGridCourseAlpha_Scroll);
            // 
            // tbBackgroundAlpha
            // 
            this.tbBackgroundAlpha.AutoSize = false;
            this.tbBackgroundAlpha.BackColor = System.Drawing.Color.Black;
            this.tbBackgroundAlpha.Location = new System.Drawing.Point(131, 18);
            this.tbBackgroundAlpha.Maximum = 255;
            this.tbBackgroundAlpha.Name = "tbBackgroundAlpha";
            this.tbBackgroundAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbBackgroundAlpha.TabIndex = 89;
            this.tbBackgroundAlpha.TickFrequency = 64;
            this.tbBackgroundAlpha.Value = 16;
            this.tbBackgroundAlpha.Visible = false;
            this.tbBackgroundAlpha.Scroll += new System.EventHandler(this.tbBackgroundAlpha_Scroll);
            // 
            // udDisplayLineWidth
            // 
            this.udDisplayLineWidth.DecimalPlaces = 1;
            this.udDisplayLineWidth.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.udDisplayLineWidth.Location = new System.Drawing.Point(82, 225);
            this.udDisplayLineWidth.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.udDisplayLineWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayLineWidth.Name = "udDisplayLineWidth";
            this.udDisplayLineWidth.Size = new System.Drawing.Size(40, 20);
            this.udDisplayLineWidth.TabIndex = 42;
            this.udDisplayLineWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.udDisplayLineWidth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udDisplayLineWidth.ValueChanged += new System.EventHandler(this.udDisplayLineWidth_ValueChanged);
            this.udDisplayLineWidth.LostFocus += new System.EventHandler(this.udDisplayLineWidth_LostFocus);
            // 
            // lblDisplayLineWidth
            // 
            this.lblDisplayLineWidth.Image = null;
            this.lblDisplayLineWidth.Location = new System.Drawing.Point(8, 227);
            this.lblDisplayLineWidth.Name = "lblDisplayLineWidth";
            this.lblDisplayLineWidth.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayLineWidth.TabIndex = 43;
            this.lblDisplayLineWidth.Text = "Line Width:";
            // 
            // clrbtnBackground
            // 
            this.clrbtnBackground.Automatic = "Automatic";
            this.clrbtnBackground.Color = System.Drawing.Color.Black;
            this.clrbtnBackground.Image = null;
            this.clrbtnBackground.Location = new System.Drawing.Point(82, 15);
            this.clrbtnBackground.MoreColors = "More Colors...";
            this.clrbtnBackground.Name = "clrbtnBackground";
            this.clrbtnBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBackground.TabIndex = 68;
            this.clrbtnBackground.Visible = false;
            this.clrbtnBackground.Changed += new System.EventHandler(this.clrbtnBackground_Changed);
            // 
            // lblDisplayDataLineColor
            // 
            this.lblDisplayDataLineColor.Image = null;
            this.lblDisplayDataLineColor.Location = new System.Drawing.Point(8, 200);
            this.lblDisplayDataLineColor.Name = "lblDisplayDataLineColor";
            this.lblDisplayDataLineColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayDataLineColor.TabIndex = 41;
            this.lblDisplayDataLineColor.Text = "Data Line:";
            // 
            // clrbtnGrid
            // 
            this.clrbtnGrid.Automatic = "Automatic";
            this.clrbtnGrid.Color = System.Drawing.Color.DarkGray;
            this.clrbtnGrid.Image = null;
            this.clrbtnGrid.Location = new System.Drawing.Point(82, 45);
            this.clrbtnGrid.MoreColors = "More Colors...";
            this.clrbtnGrid.Name = "clrbtnGrid";
            this.clrbtnGrid.Size = new System.Drawing.Size(40, 23);
            this.clrbtnGrid.TabIndex = 69;
            this.clrbtnGrid.Changed += new System.EventHandler(this.clrbtnGrid_Changed);
            // 
            // lblDisplayTextColor
            // 
            this.lblDisplayTextColor.Image = null;
            this.lblDisplayTextColor.Location = new System.Drawing.Point(8, 170);
            this.lblDisplayTextColor.Name = "lblDisplayTextColor";
            this.lblDisplayTextColor.Size = new System.Drawing.Size(64, 16);
            this.lblDisplayTextColor.TabIndex = 39;
            this.lblDisplayTextColor.Text = "Text:";
            // 
            // clrbtnZeroLine
            // 
            this.clrbtnZeroLine.Automatic = "Automatic";
            this.clrbtnZeroLine.Color = System.Drawing.Color.Red;
            this.clrbtnZeroLine.Image = null;
            this.clrbtnZeroLine.Location = new System.Drawing.Point(82, 135);
            this.clrbtnZeroLine.MoreColors = "More Colors...";
            this.clrbtnZeroLine.Name = "clrbtnZeroLine";
            this.clrbtnZeroLine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnZeroLine.TabIndex = 70;
            this.clrbtnZeroLine.Changed += new System.EventHandler(this.clrbtnZeroLine_Changed);
            // 
            // lblDisplayZeroLineColor
            // 
            this.lblDisplayZeroLineColor.Image = null;
            this.lblDisplayZeroLineColor.Location = new System.Drawing.Point(6, 140);
            this.lblDisplayZeroLineColor.Name = "lblDisplayZeroLineColor";
            this.lblDisplayZeroLineColor.Size = new System.Drawing.Size(72, 16);
            this.lblDisplayZeroLineColor.TabIndex = 36;
            this.lblDisplayZeroLineColor.Text = "Zero Line:";
            // 
            // clrbtnText
            // 
            this.clrbtnText.Automatic = "Automatic";
            this.clrbtnText.Color = System.Drawing.Color.Yellow;
            this.clrbtnText.Image = null;
            this.clrbtnText.Location = new System.Drawing.Point(82, 165);
            this.clrbtnText.MoreColors = "More Colors...";
            this.clrbtnText.Name = "clrbtnText";
            this.clrbtnText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnText.TabIndex = 72;
            this.clrbtnText.Changed += new System.EventHandler(this.clrbtnText_Changed);
            // 
            // lblDisplayGridColor
            // 
            this.lblDisplayGridColor.Image = null;
            this.lblDisplayGridColor.Location = new System.Drawing.Point(8, 50);
            this.lblDisplayGridColor.Name = "lblDisplayGridColor";
            this.lblDisplayGridColor.Size = new System.Drawing.Size(72, 16);
            this.lblDisplayGridColor.TabIndex = 35;
            this.lblDisplayGridColor.Text = "V-Grid:";
            // 
            // clrbtnDataLine
            // 
            this.clrbtnDataLine.Automatic = "Automatic";
            this.clrbtnDataLine.Color = System.Drawing.Color.White;
            this.clrbtnDataLine.Image = null;
            this.clrbtnDataLine.Location = new System.Drawing.Point(82, 195);
            this.clrbtnDataLine.MoreColors = "More Colors...";
            this.clrbtnDataLine.Name = "clrbtnDataLine";
            this.clrbtnDataLine.Size = new System.Drawing.Size(40, 23);
            this.clrbtnDataLine.TabIndex = 73;
            this.clrbtnDataLine.Changed += new System.EventHandler(this.clrbtnDataLine_Changed);
            // 
            // lblDisplayBackgroundColor
            // 
            this.lblDisplayBackgroundColor.Image = null;
            this.lblDisplayBackgroundColor.Location = new System.Drawing.Point(8, 19);
            this.lblDisplayBackgroundColor.Name = "lblDisplayBackgroundColor";
            this.lblDisplayBackgroundColor.Size = new System.Drawing.Size(72, 16);
            this.lblDisplayBackgroundColor.TabIndex = 34;
            this.lblDisplayBackgroundColor.Text = "Background:";
            this.lblDisplayBackgroundColor.Visible = false;
            // 
            // grpAppPanadapter
            // 
            this.grpAppPanadapter.Controls.Add(this.tbTXFilterAlpha);
            this.grpAppPanadapter.Controls.Add(this.tbMultiRXFilterAlpha);
            this.grpAppPanadapter.Controls.Add(this.clrbtnSubRXZero);
            this.grpAppPanadapter.Controls.Add(this.tbSpotLabelAlpha);
            this.grpAppPanadapter.Controls.Add(this.tbPanFillAlpha);
            this.grpAppPanadapter.Controls.Add(this.tbRX1FilterAlpha);
            this.grpAppPanadapter.Controls.Add(this.lblSubRXZeroLine);
            this.grpAppPanadapter.Controls.Add(this.clrbtnSubRXFilter);
            this.grpAppPanadapter.Controls.Add(this.lblSubRXFilterColor);
            this.grpAppPanadapter.Controls.Add(this.clrbtnBandEdge);
            this.grpAppPanadapter.Controls.Add(this.lblBandEdge);
            this.grpAppPanadapter.Controls.Add(this.clrbtnTXFilter);
            this.grpAppPanadapter.Controls.Add(this.lblTXFilterColor);
            this.grpAppPanadapter.Controls.Add(this.lblSpotLabelColour);
            this.grpAppPanadapter.Controls.Add(this.lblPanFillColour);
            this.grpAppPanadapter.Controls.Add(this.clrbtnSpotLabel);
            this.grpAppPanadapter.Controls.Add(this.lblDisplayFilterColor);
            this.grpAppPanadapter.Controls.Add(this.clrbtnPanFill);
            this.grpAppPanadapter.Controls.Add(this.clrbtnFilter);
            this.grpAppPanadapter.Location = new System.Drawing.Point(18, 10);
            this.grpAppPanadapter.Name = "grpAppPanadapter";
            this.grpAppPanadapter.Size = new System.Drawing.Size(200, 251);
            this.grpAppPanadapter.TabIndex = 77;
            this.grpAppPanadapter.TabStop = false;
            this.grpAppPanadapter.Text = "Panadapter                           Alpha";
            // 
            // tbTXFilterAlpha
            // 
            this.tbTXFilterAlpha.AutoSize = false;
            this.tbTXFilterAlpha.BackColor = System.Drawing.Color.Black;
            this.tbTXFilterAlpha.Location = new System.Drawing.Point(130, 54);
            this.tbTXFilterAlpha.Maximum = 255;
            this.tbTXFilterAlpha.Name = "tbTXFilterAlpha";
            this.tbTXFilterAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbTXFilterAlpha.TabIndex = 83;
            this.tbTXFilterAlpha.TickFrequency = 64;
            this.tbTXFilterAlpha.Value = 255;
            this.tbTXFilterAlpha.Scroll += new System.EventHandler(this.tbTXFilterAlpha_Scroll);
            // 
            // tbMultiRXFilterAlpha
            // 
            this.tbMultiRXFilterAlpha.AutoSize = false;
            this.tbMultiRXFilterAlpha.BackColor = System.Drawing.Color.Black;
            this.tbMultiRXFilterAlpha.Location = new System.Drawing.Point(130, 110);
            this.tbMultiRXFilterAlpha.Maximum = 255;
            this.tbMultiRXFilterAlpha.Name = "tbMultiRXFilterAlpha";
            this.tbMultiRXFilterAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbMultiRXFilterAlpha.TabIndex = 82;
            this.tbMultiRXFilterAlpha.TickFrequency = 64;
            this.tbMultiRXFilterAlpha.Value = 96;
            this.tbMultiRXFilterAlpha.Scroll += new System.EventHandler(this.tbMultiRXFilterAlpha_Scroll);
            // 
            // clrbtnSubRXZero
            // 
            this.clrbtnSubRXZero.Automatic = "Automatic";
            this.clrbtnSubRXZero.Color = System.Drawing.Color.LightSkyBlue;
            this.clrbtnSubRXZero.Image = null;
            this.clrbtnSubRXZero.Location = new System.Drawing.Point(80, 140);
            this.clrbtnSubRXZero.MoreColors = "More Colors...";
            this.clrbtnSubRXZero.Name = "clrbtnSubRXZero";
            this.clrbtnSubRXZero.Size = new System.Drawing.Size(40, 23);
            this.clrbtnSubRXZero.TabIndex = 81;
            this.clrbtnSubRXZero.Changed += new System.EventHandler(this.clrbtnSubRXZero_Changed);
            // 
            // tbSpotLabelAlpha
            // 
            this.tbSpotLabelAlpha.AutoSize = false;
            this.tbSpotLabelAlpha.BackColor = System.Drawing.Color.Black;
            this.tbSpotLabelAlpha.Location = new System.Drawing.Point(132, 205);
            this.tbSpotLabelAlpha.Maximum = 255;
            this.tbSpotLabelAlpha.Name = "tbSpotLabelAlpha";
            this.tbSpotLabelAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbSpotLabelAlpha.TabIndex = 78;
            this.tbSpotLabelAlpha.TickFrequency = 64;
            this.tbSpotLabelAlpha.Value = 255;
            this.tbSpotLabelAlpha.Scroll += new System.EventHandler(this.tbSpotLabelAlpha_Scroll);
            // 
            // tbPanFillAlpha
            // 
            this.tbPanFillAlpha.AutoSize = false;
            this.tbPanFillAlpha.BackColor = System.Drawing.Color.Black;
            this.tbPanFillAlpha.Location = new System.Drawing.Point(132, 175);
            this.tbPanFillAlpha.Maximum = 255;
            this.tbPanFillAlpha.Name = "tbPanFillAlpha";
            this.tbPanFillAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbPanFillAlpha.TabIndex = 78;
            this.tbPanFillAlpha.TickFrequency = 64;
            this.tbPanFillAlpha.Value = 255;
            this.tbPanFillAlpha.Scroll += new System.EventHandler(this.tbPanFillAlpha_Scroll);
            // 
            // tbRX1FilterAlpha
            // 
            this.tbRX1FilterAlpha.AutoSize = false;
            this.tbRX1FilterAlpha.BackColor = System.Drawing.Color.Black;
            this.tbRX1FilterAlpha.Location = new System.Drawing.Point(130, 20);
            this.tbRX1FilterAlpha.Maximum = 255;
            this.tbRX1FilterAlpha.Name = "tbRX1FilterAlpha";
            this.tbRX1FilterAlpha.Size = new System.Drawing.Size(66, 18);
            this.tbRX1FilterAlpha.TabIndex = 78;
            this.tbRX1FilterAlpha.TickFrequency = 64;
            this.tbRX1FilterAlpha.Value = 96;
            this.tbRX1FilterAlpha.Scroll += new System.EventHandler(this.tbRX1FilterAlpha_Scroll);
            // 
            // lblSubRXZeroLine
            // 
            this.lblSubRXZeroLine.Image = null;
            this.lblSubRXZeroLine.Location = new System.Drawing.Point(8, 140);
            this.lblSubRXZeroLine.Name = "lblSubRXZeroLine";
            this.lblSubRXZeroLine.Size = new System.Drawing.Size(64, 30);
            this.lblSubRXZeroLine.TabIndex = 80;
            this.lblSubRXZeroLine.Text = "Sub RX Zero Line:";
            // 
            // clrbtnSubRXFilter
            // 
            this.clrbtnSubRXFilter.Automatic = "Automatic";
            this.clrbtnSubRXFilter.Color = System.Drawing.Color.Blue;
            this.clrbtnSubRXFilter.Image = null;
            this.clrbtnSubRXFilter.Location = new System.Drawing.Point(80, 110);
            this.clrbtnSubRXFilter.MoreColors = "More Colors...";
            this.clrbtnSubRXFilter.Name = "clrbtnSubRXFilter";
            this.clrbtnSubRXFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnSubRXFilter.TabIndex = 79;
            this.clrbtnSubRXFilter.Changed += new System.EventHandler(this.clrbtnSubRXFilter_Changed);
            // 
            // lblSubRXFilterColor
            // 
            this.lblSubRXFilterColor.Image = null;
            this.lblSubRXFilterColor.Location = new System.Drawing.Point(8, 110);
            this.lblSubRXFilterColor.Name = "lblSubRXFilterColor";
            this.lblSubRXFilterColor.Size = new System.Drawing.Size(64, 32);
            this.lblSubRXFilterColor.TabIndex = 78;
            this.lblSubRXFilterColor.Text = "Sub RX Filter Color:";
            // 
            // clrbtnBandEdge
            // 
            this.clrbtnBandEdge.Automatic = "Automatic";
            this.clrbtnBandEdge.Color = System.Drawing.Color.Red;
            this.clrbtnBandEdge.Image = null;
            this.clrbtnBandEdge.Location = new System.Drawing.Point(80, 81);
            this.clrbtnBandEdge.MoreColors = "More Colors...";
            this.clrbtnBandEdge.Name = "clrbtnBandEdge";
            this.clrbtnBandEdge.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBandEdge.TabIndex = 71;
            this.clrbtnBandEdge.Changed += new System.EventHandler(this.clrbtnBandEdge_Changed);
            // 
            // lblBandEdge
            // 
            this.lblBandEdge.Image = null;
            this.lblBandEdge.Location = new System.Drawing.Point(8, 81);
            this.lblBandEdge.Name = "lblBandEdge";
            this.lblBandEdge.Size = new System.Drawing.Size(64, 24);
            this.lblBandEdge.TabIndex = 65;
            this.lblBandEdge.Text = "Band Edge:";
            this.lblBandEdge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // clrbtnTXFilter
            // 
            this.clrbtnTXFilter.Automatic = "Automatic";
            this.clrbtnTXFilter.Color = System.Drawing.Color.Yellow;
            this.clrbtnTXFilter.Image = null;
            this.clrbtnTXFilter.Location = new System.Drawing.Point(80, 50);
            this.clrbtnTXFilter.MoreColors = "More Colors...";
            this.clrbtnTXFilter.Name = "clrbtnTXFilter";
            this.clrbtnTXFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnTXFilter.TabIndex = 76;
            this.clrbtnTXFilter.Changed += new System.EventHandler(this.clrbtnTXFilter_Changed);
            // 
            // lblTXFilterColor
            // 
            this.lblTXFilterColor.Image = null;
            this.lblTXFilterColor.Location = new System.Drawing.Point(8, 48);
            this.lblTXFilterColor.Name = "lblTXFilterColor";
            this.lblTXFilterColor.Size = new System.Drawing.Size(64, 32);
            this.lblTXFilterColor.TabIndex = 75;
            this.lblTXFilterColor.Text = "TX Filter Color:";
            // 
            // lblSpotLabelColour
            // 
            this.lblSpotLabelColour.Image = null;
            this.lblSpotLabelColour.Location = new System.Drawing.Point(10, 201);
            this.lblSpotLabelColour.Name = "lblSpotLabelColour";
            this.lblSpotLabelColour.Size = new System.Drawing.Size(64, 32);
            this.lblSpotLabelColour.TabIndex = 45;
            this.lblSpotLabelColour.Text = "Spot Label Color:";
            // 
            // lblPanFillColour
            // 
            this.lblPanFillColour.Image = null;
            this.lblPanFillColour.Location = new System.Drawing.Point(10, 171);
            this.lblPanFillColour.Name = "lblPanFillColour";
            this.lblPanFillColour.Size = new System.Drawing.Size(64, 32);
            this.lblPanFillColour.TabIndex = 45;
            this.lblPanFillColour.Text = "Panadapter Fill Color:";
            // 
            // clrbtnSpotLabel
            // 
            this.clrbtnSpotLabel.Automatic = "Automatic";
            this.clrbtnSpotLabel.Color = System.Drawing.Color.YellowGreen;
            this.clrbtnSpotLabel.Image = null;
            this.clrbtnSpotLabel.Location = new System.Drawing.Point(80, 200);
            this.clrbtnSpotLabel.MoreColors = "More Colors...";
            this.clrbtnSpotLabel.Name = "clrbtnSpotLabel";
            this.clrbtnSpotLabel.Size = new System.Drawing.Size(40, 23);
            this.clrbtnSpotLabel.TabIndex = 71;
            this.clrbtnSpotLabel.Changed += new System.EventHandler(this.clrbtnSpotLabel_Changed);
            // 
            // lblDisplayFilterColor
            // 
            this.lblDisplayFilterColor.Image = null;
            this.lblDisplayFilterColor.Location = new System.Drawing.Point(8, 16);
            this.lblDisplayFilterColor.Name = "lblDisplayFilterColor";
            this.lblDisplayFilterColor.Size = new System.Drawing.Size(64, 32);
            this.lblDisplayFilterColor.TabIndex = 45;
            this.lblDisplayFilterColor.Text = "Main RX Filter Color:";
            // 
            // clrbtnPanFill
            // 
            this.clrbtnPanFill.Automatic = "Automatic";
            this.clrbtnPanFill.Color = System.Drawing.Color.Gray;
            this.clrbtnPanFill.Image = null;
            this.clrbtnPanFill.Location = new System.Drawing.Point(80, 170);
            this.clrbtnPanFill.MoreColors = "More Colors...";
            this.clrbtnPanFill.Name = "clrbtnPanFill";
            this.clrbtnPanFill.Size = new System.Drawing.Size(40, 23);
            this.clrbtnPanFill.TabIndex = 71;
            this.clrbtnPanFill.Changed += new System.EventHandler(this.clrbtnPanFill_Changed);
            // 
            // clrbtnFilter
            // 
            this.clrbtnFilter.Automatic = "Automatic";
            this.clrbtnFilter.Color = System.Drawing.Color.White;
            this.clrbtnFilter.Image = null;
            this.clrbtnFilter.Location = new System.Drawing.Point(78, 15);
            this.clrbtnFilter.MoreColors = "More Colors...";
            this.clrbtnFilter.Name = "clrbtnFilter";
            this.clrbtnFilter.Size = new System.Drawing.Size(40, 23);
            this.clrbtnFilter.TabIndex = 71;
            this.clrbtnFilter.Changed += new System.EventHandler(this.clrbtnFilter_Changed);
            // 
            // grpDisplayPeakCursor
            // 
            this.grpDisplayPeakCursor.Controls.Add(this.clrbtnPeakBackground);
            this.grpDisplayPeakCursor.Controls.Add(this.lblPeakBackground);
            this.grpDisplayPeakCursor.Controls.Add(this.clrbtnPeakText);
            this.grpDisplayPeakCursor.Controls.Add(this.lblPeakText);
            this.grpDisplayPeakCursor.Location = new System.Drawing.Point(430, 154);
            this.grpDisplayPeakCursor.Name = "grpDisplayPeakCursor";
            this.grpDisplayPeakCursor.Size = new System.Drawing.Size(136, 107);
            this.grpDisplayPeakCursor.TabIndex = 74;
            this.grpDisplayPeakCursor.TabStop = false;
            this.grpDisplayPeakCursor.Text = "Cursor/Peak Readout";
            // 
            // clrbtnPeakBackground
            // 
            this.clrbtnPeakBackground.Automatic = "Automatic";
            this.clrbtnPeakBackground.Color = System.Drawing.Color.Black;
            this.clrbtnPeakBackground.Image = null;
            this.clrbtnPeakBackground.Location = new System.Drawing.Point(80, 56);
            this.clrbtnPeakBackground.MoreColors = "More Colors...";
            this.clrbtnPeakBackground.Name = "clrbtnPeakBackground";
            this.clrbtnPeakBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnPeakBackground.TabIndex = 73;
            this.clrbtnPeakBackground.Changed += new System.EventHandler(this.clrbtnPeakBackground_Changed);
            // 
            // lblPeakBackground
            // 
            this.lblPeakBackground.Image = null;
            this.lblPeakBackground.Location = new System.Drawing.Point(8, 56);
            this.lblPeakBackground.Name = "lblPeakBackground";
            this.lblPeakBackground.Size = new System.Drawing.Size(72, 24);
            this.lblPeakBackground.TabIndex = 72;
            this.lblPeakBackground.Text = "Background:";
            // 
            // clrbtnPeakText
            // 
            this.clrbtnPeakText.Automatic = "Automatic";
            this.clrbtnPeakText.Color = System.Drawing.Color.DodgerBlue;
            this.clrbtnPeakText.Image = null;
            this.clrbtnPeakText.Location = new System.Drawing.Point(80, 24);
            this.clrbtnPeakText.MoreColors = "More Colors...";
            this.clrbtnPeakText.Name = "clrbtnPeakText";
            this.clrbtnPeakText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnPeakText.TabIndex = 71;
            this.clrbtnPeakText.Changed += new System.EventHandler(this.clrbtnPeakText_Changed);
            // 
            // lblPeakText
            // 
            this.lblPeakText.Image = null;
            this.lblPeakText.Location = new System.Drawing.Point(8, 24);
            this.lblPeakText.Name = "lblPeakText";
            this.lblPeakText.Size = new System.Drawing.Size(64, 24);
            this.lblPeakText.TabIndex = 65;
            this.lblPeakText.Text = "Peak Text:";
            // 
            // tpColoursGeneral
            // 
            this.tpColoursGeneral.BackColor = System.Drawing.SystemColors.Control;
            this.tpColoursGeneral.Controls.Add(this.grpDigiMeter);
            this.tpColoursGeneral.Controls.Add(this.grpMeterEdge);
            this.tpColoursGeneral.Controls.Add(this.grpAppearanceMeter);
            this.tpColoursGeneral.Controls.Add(this.grpButtonColour);
            this.tpColoursGeneral.Controls.Add(this.btnSkinExport);
            this.tpColoursGeneral.Controls.Add(this.grpAppSkins);
            this.tpColoursGeneral.Controls.Add(this.grpAppearanceVFO);
            this.tpColoursGeneral.Location = new System.Drawing.Point(4, 22);
            this.tpColoursGeneral.Name = "tpColoursGeneral";
            this.tpColoursGeneral.Size = new System.Drawing.Size(576, 264);
            this.tpColoursGeneral.TabIndex = 0;
            this.tpColoursGeneral.Text = "General";
            // 
            // grpDigiMeter
            // 
            this.grpDigiMeter.Controls.Add(this.clrbtnMeterDigBackground);
            this.grpDigiMeter.Controls.Add(this.lblMeterDigitalBackground);
            this.grpDigiMeter.Controls.Add(this.clrbtnMeterDigText);
            this.grpDigiMeter.Controls.Add(this.lblMeterDigitalText);
            this.grpDigiMeter.Location = new System.Drawing.Point(294, 134);
            this.grpDigiMeter.Name = "grpDigiMeter";
            this.grpDigiMeter.Size = new System.Drawing.Size(136, 100);
            this.grpDigiMeter.TabIndex = 90;
            this.grpDigiMeter.TabStop = false;
            this.grpDigiMeter.Text = "Digital Meter";
            // 
            // clrbtnMeterDigBackground
            // 
            this.clrbtnMeterDigBackground.Automatic = "Automatic";
            this.clrbtnMeterDigBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterDigBackground.Image = null;
            this.clrbtnMeterDigBackground.Location = new System.Drawing.Point(80, 51);
            this.clrbtnMeterDigBackground.MoreColors = "More Colors...";
            this.clrbtnMeterDigBackground.Name = "clrbtnMeterDigBackground";
            this.clrbtnMeterDigBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterDigBackground.TabIndex = 84;
            this.clrbtnMeterDigBackground.Changed += new System.EventHandler(this.clrbtnMeterDigBackground_Changed);
            // 
            // lblMeterDigitalBackground
            // 
            this.lblMeterDigitalBackground.Image = null;
            this.lblMeterDigitalBackground.Location = new System.Drawing.Point(6, 50);
            this.lblMeterDigitalBackground.Name = "lblMeterDigitalBackground";
            this.lblMeterDigitalBackground.Size = new System.Drawing.Size(72, 24);
            this.lblMeterDigitalBackground.TabIndex = 83;
            this.lblMeterDigitalBackground.Text = "Background:";
            this.lblMeterDigitalBackground.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterDigText
            // 
            this.clrbtnMeterDigText.Automatic = "Automatic";
            this.clrbtnMeterDigText.Color = System.Drawing.Color.Yellow;
            this.clrbtnMeterDigText.Image = null;
            this.clrbtnMeterDigText.Location = new System.Drawing.Point(80, 19);
            this.clrbtnMeterDigText.MoreColors = "More Colors...";
            this.clrbtnMeterDigText.Name = "clrbtnMeterDigText";
            this.clrbtnMeterDigText.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterDigText.TabIndex = 82;
            this.clrbtnMeterDigText.Changed += new System.EventHandler(this.clrbtnMeterDigText_Changed);
            // 
            // lblMeterDigitalText
            // 
            this.lblMeterDigitalText.Image = null;
            this.lblMeterDigitalText.Location = new System.Drawing.Point(33, 19);
            this.lblMeterDigitalText.Name = "lblMeterDigitalText";
            this.lblMeterDigitalText.Size = new System.Drawing.Size(47, 24);
            this.lblMeterDigitalText.TabIndex = 81;
            this.lblMeterDigitalText.Text = "Text:";
            this.lblMeterDigitalText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpMeterEdge
            // 
            this.grpMeterEdge.Controls.Add(this.clrbtnEdgeIndicator);
            this.grpMeterEdge.Controls.Add(this.lblEdgeIndicator);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeBackground);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeBackground);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeHigh);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeHigh);
            this.grpMeterEdge.Controls.Add(this.lblMeterEdgeLow);
            this.grpMeterEdge.Controls.Add(this.clrbtnMeterEdgeLow);
            this.grpMeterEdge.Location = new System.Drawing.Point(436, 8);
            this.grpMeterEdge.Name = "grpMeterEdge";
            this.grpMeterEdge.Size = new System.Drawing.Size(136, 160);
            this.grpMeterEdge.TabIndex = 89;
            this.grpMeterEdge.TabStop = false;
            this.grpMeterEdge.Text = "Edge S Meter";
            // 
            // clrbtnEdgeIndicator
            // 
            this.clrbtnEdgeIndicator.Automatic = "Automatic";
            this.clrbtnEdgeIndicator.Color = System.Drawing.Color.Yellow;
            this.clrbtnEdgeIndicator.ForeColor = System.Drawing.Color.Black;
            this.clrbtnEdgeIndicator.Image = null;
            this.clrbtnEdgeIndicator.Location = new System.Drawing.Point(80, 120);
            this.clrbtnEdgeIndicator.MoreColors = "More Colors...";
            this.clrbtnEdgeIndicator.Name = "clrbtnEdgeIndicator";
            this.clrbtnEdgeIndicator.Size = new System.Drawing.Size(40, 23);
            this.clrbtnEdgeIndicator.TabIndex = 79;
            this.clrbtnEdgeIndicator.Changed += new System.EventHandler(this.clrbtnEdgeIndicator_Changed);
            // 
            // lblEdgeIndicator
            // 
            this.lblEdgeIndicator.Image = null;
            this.lblEdgeIndicator.Location = new System.Drawing.Point(18, 119);
            this.lblEdgeIndicator.Name = "lblEdgeIndicator";
            this.lblEdgeIndicator.Size = new System.Drawing.Size(56, 24);
            this.lblEdgeIndicator.TabIndex = 78;
            this.lblEdgeIndicator.Text = "Indicator:";
            this.lblEdgeIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterEdgeBackground
            // 
            this.clrbtnMeterEdgeBackground.Automatic = "Automatic";
            this.clrbtnMeterEdgeBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterEdgeBackground.ForeColor = System.Drawing.Color.Black;
            this.clrbtnMeterEdgeBackground.Image = null;
            this.clrbtnMeterEdgeBackground.Location = new System.Drawing.Point(80, 88);
            this.clrbtnMeterEdgeBackground.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeBackground.Name = "clrbtnMeterEdgeBackground";
            this.clrbtnMeterEdgeBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeBackground.TabIndex = 77;
            this.clrbtnMeterEdgeBackground.Changed += new System.EventHandler(this.clrbtnMeterEdgeBackground_Changed);
            // 
            // lblMeterEdgeBackground
            // 
            this.lblMeterEdgeBackground.Image = null;
            this.lblMeterEdgeBackground.Location = new System.Drawing.Point(8, 88);
            this.lblMeterEdgeBackground.Name = "lblMeterEdgeBackground";
            this.lblMeterEdgeBackground.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeBackground.TabIndex = 76;
            this.lblMeterEdgeBackground.Text = "Background:";
            this.lblMeterEdgeBackground.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterEdgeHigh
            // 
            this.clrbtnMeterEdgeHigh.Automatic = "Automatic";
            this.clrbtnMeterEdgeHigh.Color = System.Drawing.Color.Red;
            this.clrbtnMeterEdgeHigh.Image = null;
            this.clrbtnMeterEdgeHigh.Location = new System.Drawing.Point(80, 56);
            this.clrbtnMeterEdgeHigh.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeHigh.Name = "clrbtnMeterEdgeHigh";
            this.clrbtnMeterEdgeHigh.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeHigh.TabIndex = 75;
            this.clrbtnMeterEdgeHigh.Changed += new System.EventHandler(this.clrbtnMeterEdgeHigh_Changed);
            // 
            // lblMeterEdgeHigh
            // 
            this.lblMeterEdgeHigh.Image = null;
            this.lblMeterEdgeHigh.Location = new System.Drawing.Point(8, 56);
            this.lblMeterEdgeHigh.Name = "lblMeterEdgeHigh";
            this.lblMeterEdgeHigh.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeHigh.TabIndex = 53;
            this.lblMeterEdgeHigh.Text = "High Color:";
            this.lblMeterEdgeHigh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMeterEdgeLow
            // 
            this.lblMeterEdgeLow.Image = null;
            this.lblMeterEdgeLow.Location = new System.Drawing.Point(8, 24);
            this.lblMeterEdgeLow.Name = "lblMeterEdgeLow";
            this.lblMeterEdgeLow.Size = new System.Drawing.Size(72, 24);
            this.lblMeterEdgeLow.TabIndex = 51;
            this.lblMeterEdgeLow.Text = "Low Color:";
            this.lblMeterEdgeLow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterEdgeLow
            // 
            this.clrbtnMeterEdgeLow.Automatic = "Automatic";
            this.clrbtnMeterEdgeLow.Color = System.Drawing.Color.White;
            this.clrbtnMeterEdgeLow.Image = null;
            this.clrbtnMeterEdgeLow.Location = new System.Drawing.Point(80, 24);
            this.clrbtnMeterEdgeLow.MoreColors = "More Colors...";
            this.clrbtnMeterEdgeLow.Name = "clrbtnMeterEdgeLow";
            this.clrbtnMeterEdgeLow.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterEdgeLow.TabIndex = 74;
            this.clrbtnMeterEdgeLow.Changed += new System.EventHandler(this.clrbtnMeterEdgeLow_Changed);
            // 
            // grpAppearanceMeter
            // 
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterBackground);
            this.grpAppearanceMeter.Controls.Add(this.lblMeterBackground);
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterRight);
            this.grpAppearanceMeter.Controls.Add(this.lblAppearanceMeterRight);
            this.grpAppearanceMeter.Controls.Add(this.lblAppearanceMeterLeft);
            this.grpAppearanceMeter.Controls.Add(this.clrbtnMeterLeft);
            this.grpAppearanceMeter.Location = new System.Drawing.Point(294, 8);
            this.grpAppearanceMeter.Name = "grpAppearanceMeter";
            this.grpAppearanceMeter.Size = new System.Drawing.Size(136, 120);
            this.grpAppearanceMeter.TabIndex = 88;
            this.grpAppearanceMeter.TabStop = false;
            this.grpAppearanceMeter.Text = "LED S Meter";
            // 
            // clrbtnMeterBackground
            // 
            this.clrbtnMeterBackground.Automatic = "Automatic";
            this.clrbtnMeterBackground.Color = System.Drawing.Color.Black;
            this.clrbtnMeterBackground.Image = null;
            this.clrbtnMeterBackground.Location = new System.Drawing.Point(80, 88);
            this.clrbtnMeterBackground.MoreColors = "More Colors...";
            this.clrbtnMeterBackground.Name = "clrbtnMeterBackground";
            this.clrbtnMeterBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterBackground.TabIndex = 77;
            this.clrbtnMeterBackground.Changed += new System.EventHandler(this.clrbtnMeterBackground_Changed);
            // 
            // lblMeterBackground
            // 
            this.lblMeterBackground.Image = null;
            this.lblMeterBackground.Location = new System.Drawing.Point(8, 88);
            this.lblMeterBackground.Name = "lblMeterBackground";
            this.lblMeterBackground.Size = new System.Drawing.Size(72, 24);
            this.lblMeterBackground.TabIndex = 76;
            this.lblMeterBackground.Text = "Background:";
            this.lblMeterBackground.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterRight
            // 
            this.clrbtnMeterRight.Automatic = "Automatic";
            this.clrbtnMeterRight.Color = System.Drawing.Color.Lime;
            this.clrbtnMeterRight.Image = null;
            this.clrbtnMeterRight.Location = new System.Drawing.Point(80, 56);
            this.clrbtnMeterRight.MoreColors = "More Colors...";
            this.clrbtnMeterRight.Name = "clrbtnMeterRight";
            this.clrbtnMeterRight.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterRight.TabIndex = 75;
            this.clrbtnMeterRight.Changed += new System.EventHandler(this.clrbtnMeterRight_Changed);
            // 
            // lblAppearanceMeterRight
            // 
            this.lblAppearanceMeterRight.Image = null;
            this.lblAppearanceMeterRight.Location = new System.Drawing.Point(8, 56);
            this.lblAppearanceMeterRight.Name = "lblAppearanceMeterRight";
            this.lblAppearanceMeterRight.Size = new System.Drawing.Size(72, 24);
            this.lblAppearanceMeterRight.TabIndex = 53;
            this.lblAppearanceMeterRight.Text = "Right Color:";
            this.lblAppearanceMeterRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppearanceMeterLeft
            // 
            this.lblAppearanceMeterLeft.Image = null;
            this.lblAppearanceMeterLeft.Location = new System.Drawing.Point(8, 24);
            this.lblAppearanceMeterLeft.Name = "lblAppearanceMeterLeft";
            this.lblAppearanceMeterLeft.Size = new System.Drawing.Size(72, 24);
            this.lblAppearanceMeterLeft.TabIndex = 51;
            this.lblAppearanceMeterLeft.Text = "Left Color:";
            this.lblAppearanceMeterLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnMeterLeft
            // 
            this.clrbtnMeterLeft.Automatic = "Automatic";
            this.clrbtnMeterLeft.Color = System.Drawing.Color.Green;
            this.clrbtnMeterLeft.Image = null;
            this.clrbtnMeterLeft.Location = new System.Drawing.Point(80, 24);
            this.clrbtnMeterLeft.MoreColors = "More Colors...";
            this.clrbtnMeterLeft.Name = "clrbtnMeterLeft";
            this.clrbtnMeterLeft.Size = new System.Drawing.Size(40, 23);
            this.clrbtnMeterLeft.TabIndex = 74;
            this.clrbtnMeterLeft.Changed += new System.EventHandler(this.clrbtnMeterLeft_Changed);
            // 
            // grpButtonColour
            // 
            this.grpButtonColour.Controls.Add(this.lblAppearanceGenBtnSel);
            this.grpButtonColour.Controls.Add(this.clrbtnBtnSel);
            this.grpButtonColour.Location = new System.Drawing.Point(16, 122);
            this.grpButtonColour.Name = "grpButtonColour";
            this.grpButtonColour.Size = new System.Drawing.Size(122, 70);
            this.grpButtonColour.TabIndex = 87;
            this.grpButtonColour.TabStop = false;
            this.grpButtonColour.Text = "Button Selected";
            // 
            // lblAppearanceGenBtnSel
            // 
            this.lblAppearanceGenBtnSel.Image = null;
            this.lblAppearanceGenBtnSel.Location = new System.Drawing.Point(6, 24);
            this.lblAppearanceGenBtnSel.Name = "lblAppearanceGenBtnSel";
            this.lblAppearanceGenBtnSel.Size = new System.Drawing.Size(50, 24);
            this.lblAppearanceGenBtnSel.TabIndex = 55;
            this.lblAppearanceGenBtnSel.Text = "Colour :";
            this.lblAppearanceGenBtnSel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clrbtnBtnSel
            // 
            this.clrbtnBtnSel.Automatic = "Automatic";
            this.clrbtnBtnSel.Color = System.Drawing.Color.Yellow;
            this.clrbtnBtnSel.Image = null;
            this.clrbtnBtnSel.Location = new System.Drawing.Point(62, 24);
            this.clrbtnBtnSel.MoreColors = "More Colors...";
            this.clrbtnBtnSel.Name = "clrbtnBtnSel";
            this.clrbtnBtnSel.Size = new System.Drawing.Size(40, 23);
            this.clrbtnBtnSel.TabIndex = 66;
            this.clrbtnBtnSel.Changed += new System.EventHandler(this.clrbtnBtnSel_Changed);
            // 
            // btnSkinExport
            // 
            this.btnSkinExport.Image = null;
            this.btnSkinExport.Location = new System.Drawing.Point(47, 65);
            this.btnSkinExport.Name = "btnSkinExport";
            this.btnSkinExport.Size = new System.Drawing.Size(51, 23);
            this.btnSkinExport.TabIndex = 86;
            this.btnSkinExport.Text = "Export";
            this.btnSkinExport.UseVisualStyleBackColor = true;
            this.btnSkinExport.Visible = false;
            this.btnSkinExport.Click += new System.EventHandler(this.btnSkinExport_Click);
            // 
            // grpAppSkins
            // 
            this.grpAppSkins.Controls.Add(this.comboAppSkin);
            this.grpAppSkins.Location = new System.Drawing.Point(8, 8);
            this.grpAppSkins.Name = "grpAppSkins";
            this.grpAppSkins.Size = new System.Drawing.Size(128, 48);
            this.grpAppSkins.TabIndex = 85;
            this.grpAppSkins.TabStop = false;
            this.grpAppSkins.Text = "Skins";
            // 
            // comboAppSkin
            // 
            this.comboAppSkin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAppSkin.FormattingEnabled = true;
            this.comboAppSkin.Location = new System.Drawing.Point(6, 19);
            this.comboAppSkin.Name = "comboAppSkin";
            this.comboAppSkin.Size = new System.Drawing.Size(116, 21);
            this.comboAppSkin.TabIndex = 0;
            this.comboAppSkin.SelectedIndexChanged += new System.EventHandler(this.comboAppSkin_SelectedIndexChanged);
            // 
            // grpAppearanceVFO
            // 
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOBackground);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOBackground);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOSmallColor);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOSmallColor);
            this.grpAppearanceVFO.Controls.Add(this.chkVFOSmallLSD);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFOLight);
            this.grpAppearanceVFO.Controls.Add(this.clrbtnVFODark);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOPowerOn);
            this.grpAppearanceVFO.Controls.Add(this.lblVFOPowerOff);
            this.grpAppearanceVFO.Location = new System.Drawing.Point(144, 8);
            this.grpAppearanceVFO.Name = "grpAppearanceVFO";
            this.grpAppearanceVFO.Size = new System.Drawing.Size(144, 184);
            this.grpAppearanceVFO.TabIndex = 39;
            this.grpAppearanceVFO.TabStop = false;
            this.grpAppearanceVFO.Text = "VFO";
            // 
            // clrbtnVFOBackground
            // 
            this.clrbtnVFOBackground.Automatic = "Automatic";
            this.clrbtnVFOBackground.Color = System.Drawing.Color.Black;
            this.clrbtnVFOBackground.Image = null;
            this.clrbtnVFOBackground.Location = new System.Drawing.Point(88, 88);
            this.clrbtnVFOBackground.MoreColors = "More Colors...";
            this.clrbtnVFOBackground.Name = "clrbtnVFOBackground";
            this.clrbtnVFOBackground.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOBackground.TabIndex = 73;
            this.clrbtnVFOBackground.Changed += new System.EventHandler(this.clrbtnVFOBackground_Changed);
            // 
            // lblVFOBackground
            // 
            this.lblVFOBackground.Image = null;
            this.lblVFOBackground.Location = new System.Drawing.Point(16, 88);
            this.lblVFOBackground.Name = "lblVFOBackground";
            this.lblVFOBackground.Size = new System.Drawing.Size(72, 24);
            this.lblVFOBackground.TabIndex = 72;
            this.lblVFOBackground.Text = "Background:";
            // 
            // clrbtnVFOSmallColor
            // 
            this.clrbtnVFOSmallColor.Automatic = "Automatic";
            this.clrbtnVFOSmallColor.Color = System.Drawing.Color.OrangeRed;
            this.clrbtnVFOSmallColor.Image = null;
            this.clrbtnVFOSmallColor.Location = new System.Drawing.Point(88, 152);
            this.clrbtnVFOSmallColor.MoreColors = "More Colors...";
            this.clrbtnVFOSmallColor.Name = "clrbtnVFOSmallColor";
            this.clrbtnVFOSmallColor.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOSmallColor.TabIndex = 71;
            this.clrbtnVFOSmallColor.Changed += new System.EventHandler(this.clrbtnVFOSmallColor_Changed);
            // 
            // lblVFOSmallColor
            // 
            this.lblVFOSmallColor.Image = null;
            this.lblVFOSmallColor.Location = new System.Drawing.Point(16, 152);
            this.lblVFOSmallColor.Name = "lblVFOSmallColor";
            this.lblVFOSmallColor.Size = new System.Drawing.Size(72, 24);
            this.lblVFOSmallColor.TabIndex = 70;
            this.lblVFOSmallColor.Text = "Small Color:";
            // 
            // chkVFOSmallLSD
            // 
            this.chkVFOSmallLSD.Checked = true;
            this.chkVFOSmallLSD.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVFOSmallLSD.Image = null;
            this.chkVFOSmallLSD.Location = new System.Drawing.Point(16, 120);
            this.chkVFOSmallLSD.Name = "chkVFOSmallLSD";
            this.chkVFOSmallLSD.Size = new System.Drawing.Size(104, 24);
            this.chkVFOSmallLSD.TabIndex = 69;
            this.chkVFOSmallLSD.Text = "Small 3 Digits";
            this.chkVFOSmallLSD.CheckedChanged += new System.EventHandler(this.chkVFOSmallLSD_CheckedChanged);
            // 
            // clrbtnVFOLight
            // 
            this.clrbtnVFOLight.Automatic = "Automatic";
            this.clrbtnVFOLight.Color = System.Drawing.Color.Yellow;
            this.clrbtnVFOLight.Image = null;
            this.clrbtnVFOLight.Location = new System.Drawing.Point(88, 56);
            this.clrbtnVFOLight.MoreColors = "More Colors...";
            this.clrbtnVFOLight.Name = "clrbtnVFOLight";
            this.clrbtnVFOLight.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFOLight.TabIndex = 68;
            this.clrbtnVFOLight.Changed += new System.EventHandler(this.clrbtnVFOLight_Changed);
            // 
            // clrbtnVFODark
            // 
            this.clrbtnVFODark.Automatic = "Automatic";
            this.clrbtnVFODark.Color = System.Drawing.Color.Olive;
            this.clrbtnVFODark.Image = null;
            this.clrbtnVFODark.Location = new System.Drawing.Point(88, 24);
            this.clrbtnVFODark.MoreColors = "More Colors...";
            this.clrbtnVFODark.Name = "clrbtnVFODark";
            this.clrbtnVFODark.Size = new System.Drawing.Size(40, 23);
            this.clrbtnVFODark.TabIndex = 67;
            this.clrbtnVFODark.Changed += new System.EventHandler(this.clrbtnVFODark_Changed);
            // 
            // lblVFOPowerOn
            // 
            this.lblVFOPowerOn.Image = null;
            this.lblVFOPowerOn.Location = new System.Drawing.Point(16, 56);
            this.lblVFOPowerOn.Name = "lblVFOPowerOn";
            this.lblVFOPowerOn.Size = new System.Drawing.Size(64, 24);
            this.lblVFOPowerOn.TabIndex = 59;
            this.lblVFOPowerOn.Text = "Active:";
            // 
            // lblVFOPowerOff
            // 
            this.lblVFOPowerOff.Image = null;
            this.lblVFOPowerOff.Location = new System.Drawing.Point(16, 24);
            this.lblVFOPowerOff.Name = "lblVFOPowerOff";
            this.lblVFOPowerOff.Size = new System.Drawing.Size(64, 24);
            this.lblVFOPowerOff.TabIndex = 57;
            this.lblVFOPowerOff.Text = "Inactive:";
            // 
            // tpKeyboard
            // 
            this.tpKeyboard.Controls.Add(this.grpKBMode);
            this.tpKeyboard.Controls.Add(this.grpKBBand);
            this.tpKeyboard.Controls.Add(this.grpKBTune);
            this.tpKeyboard.Controls.Add(this.grpKBFilter);
            this.tpKeyboard.Location = new System.Drawing.Point(4, 22);
            this.tpKeyboard.Name = "tpKeyboard";
            this.tpKeyboard.Size = new System.Drawing.Size(584, 286);
            this.tpKeyboard.TabIndex = 4;
            this.tpKeyboard.Text = "  Keyboard  ";
            // 
            // grpKBMode
            // 
            this.grpKBMode.Controls.Add(this.lblKBModeUp);
            this.grpKBMode.Controls.Add(this.lblKBModeDown);
            this.grpKBMode.Controls.Add(this.comboKBModeUp);
            this.grpKBMode.Controls.Add(this.comboKBModeDown);
            this.grpKBMode.Location = new System.Drawing.Point(364, 112);
            this.grpKBMode.Name = "grpKBMode";
            this.grpKBMode.Size = new System.Drawing.Size(112, 72);
            this.grpKBMode.TabIndex = 14;
            this.grpKBMode.TabStop = false;
            this.grpKBMode.Text = "Mode";
            // 
            // lblKBModeUp
            // 
            this.lblKBModeUp.Image = null;
            this.lblKBModeUp.Location = new System.Drawing.Point(8, 16);
            this.lblKBModeUp.Name = "lblKBModeUp";
            this.lblKBModeUp.Size = new System.Drawing.Size(40, 16);
            this.lblKBModeUp.TabIndex = 10;
            this.lblKBModeUp.Text = "Up:";
            this.lblKBModeUp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBModeDown
            // 
            this.lblKBModeDown.Image = null;
            this.lblKBModeDown.Location = new System.Drawing.Point(8, 40);
            this.lblKBModeDown.Name = "lblKBModeDown";
            this.lblKBModeDown.Size = new System.Drawing.Size(40, 16);
            this.lblKBModeDown.TabIndex = 9;
            this.lblKBModeDown.Text = "Down:";
            this.lblKBModeDown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboKBModeUp
            // 
            this.comboKBModeUp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBModeUp.DropDownWidth = 56;
            this.comboKBModeUp.Location = new System.Drawing.Point(48, 16);
            this.comboKBModeUp.Name = "comboKBModeUp";
            this.comboKBModeUp.Size = new System.Drawing.Size(56, 21);
            this.comboKBModeUp.TabIndex = 6;
            this.toolTip1.SetToolTip(this.comboKBModeUp, "Select the Next mode.");
            this.comboKBModeUp.SelectedIndexChanged += new System.EventHandler(this.comboKBModeUp_SelectedIndexChanged);
            // 
            // comboKBModeDown
            // 
            this.comboKBModeDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBModeDown.DropDownWidth = 56;
            this.comboKBModeDown.Location = new System.Drawing.Point(48, 40);
            this.comboKBModeDown.Name = "comboKBModeDown";
            this.comboKBModeDown.Size = new System.Drawing.Size(56, 21);
            this.comboKBModeDown.TabIndex = 5;
            this.toolTip1.SetToolTip(this.comboKBModeDown, "Select the Previous mode.");
            this.comboKBModeDown.SelectedIndexChanged += new System.EventHandler(this.comboKBModeDown_SelectedIndexChanged);
            // 
            // grpKBBand
            // 
            this.grpKBBand.Controls.Add(this.lblKBBandUp);
            this.grpKBBand.Controls.Add(this.lblKBBandDown);
            this.grpKBBand.Controls.Add(this.comboKBBandUp);
            this.grpKBBand.Controls.Add(this.comboKBBandDown);
            this.grpKBBand.Location = new System.Drawing.Point(108, 112);
            this.grpKBBand.Name = "grpKBBand";
            this.grpKBBand.Size = new System.Drawing.Size(112, 72);
            this.grpKBBand.TabIndex = 12;
            this.grpKBBand.TabStop = false;
            this.grpKBBand.Text = "Band";
            // 
            // lblKBBandUp
            // 
            this.lblKBBandUp.Image = null;
            this.lblKBBandUp.Location = new System.Drawing.Point(8, 16);
            this.lblKBBandUp.Name = "lblKBBandUp";
            this.lblKBBandUp.Size = new System.Drawing.Size(40, 16);
            this.lblKBBandUp.TabIndex = 10;
            this.lblKBBandUp.Text = "Up:";
            this.lblKBBandUp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBBandDown
            // 
            this.lblKBBandDown.Image = null;
            this.lblKBBandDown.Location = new System.Drawing.Point(8, 40);
            this.lblKBBandDown.Name = "lblKBBandDown";
            this.lblKBBandDown.Size = new System.Drawing.Size(40, 16);
            this.lblKBBandDown.TabIndex = 9;
            this.lblKBBandDown.Text = "Down:";
            this.lblKBBandDown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboKBBandUp
            // 
            this.comboKBBandUp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBBandUp.DropDownWidth = 56;
            this.comboKBBandUp.Location = new System.Drawing.Point(48, 16);
            this.comboKBBandUp.Name = "comboKBBandUp";
            this.comboKBBandUp.Size = new System.Drawing.Size(56, 21);
            this.comboKBBandUp.TabIndex = 6;
            this.toolTip1.SetToolTip(this.comboKBBandUp, "Jump to the next band stack memory.");
            this.comboKBBandUp.SelectedIndexChanged += new System.EventHandler(this.comboKBBandUp_SelectedIndexChanged);
            // 
            // comboKBBandDown
            // 
            this.comboKBBandDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBBandDown.DropDownWidth = 56;
            this.comboKBBandDown.Location = new System.Drawing.Point(48, 40);
            this.comboKBBandDown.Name = "comboKBBandDown";
            this.comboKBBandDown.Size = new System.Drawing.Size(56, 21);
            this.comboKBBandDown.TabIndex = 5;
            this.toolTip1.SetToolTip(this.comboKBBandDown, "Jump to the previous band stack memory.");
            this.comboKBBandDown.SelectedIndexChanged += new System.EventHandler(this.comboKBBandDown_SelectedIndexChanged);
            // 
            // grpKBTune
            // 
            this.grpKBTune.Controls.Add(this.lblKBTuneDigit);
            this.grpKBTune.Controls.Add(this.lblKBTune7);
            this.grpKBTune.Controls.Add(this.lblKBTune6);
            this.grpKBTune.Controls.Add(this.lblKBTune5);
            this.grpKBTune.Controls.Add(this.lblKBTune4);
            this.grpKBTune.Controls.Add(this.lblKBTune3);
            this.grpKBTune.Controls.Add(this.lblKBTune2);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp7);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown7);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp6);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown6);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp5);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown5);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp4);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown4);
            this.grpKBTune.Controls.Add(this.lblKBTune1);
            this.grpKBTune.Controls.Add(this.lblKBTuneUp);
            this.grpKBTune.Controls.Add(this.lblKBTuneDown);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp3);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown3);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp1);
            this.grpKBTune.Controls.Add(this.comboKBTuneUp2);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown1);
            this.grpKBTune.Controls.Add(this.comboKBTuneDown2);
            this.grpKBTune.Location = new System.Drawing.Point(64, 8);
            this.grpKBTune.Name = "grpKBTune";
            this.grpKBTune.Size = new System.Drawing.Size(456, 96);
            this.grpKBTune.TabIndex = 11;
            this.grpKBTune.TabStop = false;
            this.grpKBTune.Text = "Tune";
            // 
            // lblKBTuneDigit
            // 
            this.lblKBTuneDigit.Image = null;
            this.lblKBTuneDigit.Location = new System.Drawing.Point(16, 16);
            this.lblKBTuneDigit.Name = "lblKBTuneDigit";
            this.lblKBTuneDigit.Size = new System.Drawing.Size(32, 16);
            this.lblKBTuneDigit.TabIndex = 26;
            this.lblKBTuneDigit.Text = "Digit";
            // 
            // lblKBTune7
            // 
            this.lblKBTune7.Image = null;
            this.lblKBTune7.Location = new System.Drawing.Point(392, 16);
            this.lblKBTune7.Name = "lblKBTune7";
            this.lblKBTune7.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune7.TabIndex = 25;
            this.lblKBTune7.Text = "0.00000x";
            this.lblKBTune7.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTune6
            // 
            this.lblKBTune6.Image = null;
            this.lblKBTune6.Location = new System.Drawing.Point(336, 16);
            this.lblKBTune6.Name = "lblKBTune6";
            this.lblKBTune6.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune6.TabIndex = 24;
            this.lblKBTune6.Text = "0.0000x0";
            this.lblKBTune6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTune5
            // 
            this.lblKBTune5.Image = null;
            this.lblKBTune5.Location = new System.Drawing.Point(280, 16);
            this.lblKBTune5.Name = "lblKBTune5";
            this.lblKBTune5.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune5.TabIndex = 23;
            this.lblKBTune5.Text = "0.000x00";
            this.lblKBTune5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTune4
            // 
            this.lblKBTune4.Image = null;
            this.lblKBTune4.Location = new System.Drawing.Point(224, 16);
            this.lblKBTune4.Name = "lblKBTune4";
            this.lblKBTune4.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune4.TabIndex = 22;
            this.lblKBTune4.Text = "0.00x000";
            this.lblKBTune4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTune3
            // 
            this.lblKBTune3.Image = null;
            this.lblKBTune3.Location = new System.Drawing.Point(168, 16);
            this.lblKBTune3.Name = "lblKBTune3";
            this.lblKBTune3.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune3.TabIndex = 21;
            this.lblKBTune3.Text = "0.0x0000";
            this.lblKBTune3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTune2
            // 
            this.lblKBTune2.Image = null;
            this.lblKBTune2.Location = new System.Drawing.Point(112, 16);
            this.lblKBTune2.Name = "lblKBTune2";
            this.lblKBTune2.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune2.TabIndex = 20;
            this.lblKBTune2.Text = "0.x00000";
            this.lblKBTune2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboKBTuneUp7
            // 
            this.comboKBTuneUp7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp7.DropDownWidth = 56;
            this.comboKBTuneUp7.Location = new System.Drawing.Point(392, 40);
            this.comboKBTuneUp7.Name = "comboKBTuneUp7";
            this.comboKBTuneUp7.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp7.TabIndex = 19;
            this.toolTip1.SetToolTip(this.comboKBTuneUp7, "Tune Up 1Hz");
            this.comboKBTuneUp7.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp7_SelectedIndexChanged);
            // 
            // comboKBTuneDown7
            // 
            this.comboKBTuneDown7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown7.DropDownWidth = 56;
            this.comboKBTuneDown7.Location = new System.Drawing.Point(392, 64);
            this.comboKBTuneDown7.Name = "comboKBTuneDown7";
            this.comboKBTuneDown7.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown7.TabIndex = 18;
            this.toolTip1.SetToolTip(this.comboKBTuneDown7, "Tune Down 1Hz");
            this.comboKBTuneDown7.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown7_SelectedIndexChanged);
            // 
            // comboKBTuneUp6
            // 
            this.comboKBTuneUp6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp6.DropDownWidth = 56;
            this.comboKBTuneUp6.Location = new System.Drawing.Point(336, 40);
            this.comboKBTuneUp6.Name = "comboKBTuneUp6";
            this.comboKBTuneUp6.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp6.TabIndex = 17;
            this.toolTip1.SetToolTip(this.comboKBTuneUp6, "Tune Up 10Hz");
            this.comboKBTuneUp6.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp6_SelectedIndexChanged);
            // 
            // comboKBTuneDown6
            // 
            this.comboKBTuneDown6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown6.DropDownWidth = 56;
            this.comboKBTuneDown6.Location = new System.Drawing.Point(336, 64);
            this.comboKBTuneDown6.Name = "comboKBTuneDown6";
            this.comboKBTuneDown6.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown6.TabIndex = 16;
            this.toolTip1.SetToolTip(this.comboKBTuneDown6, "Tune Down 10Hz");
            this.comboKBTuneDown6.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown6_SelectedIndexChanged);
            // 
            // comboKBTuneUp5
            // 
            this.comboKBTuneUp5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp5.DropDownWidth = 56;
            this.comboKBTuneUp5.Location = new System.Drawing.Point(280, 40);
            this.comboKBTuneUp5.Name = "comboKBTuneUp5";
            this.comboKBTuneUp5.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp5.TabIndex = 15;
            this.toolTip1.SetToolTip(this.comboKBTuneUp5, "Tune Up 100Hz");
            this.comboKBTuneUp5.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp5_SelectedIndexChanged);
            // 
            // comboKBTuneDown5
            // 
            this.comboKBTuneDown5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown5.DropDownWidth = 56;
            this.comboKBTuneDown5.Location = new System.Drawing.Point(280, 64);
            this.comboKBTuneDown5.Name = "comboKBTuneDown5";
            this.comboKBTuneDown5.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown5.TabIndex = 14;
            this.toolTip1.SetToolTip(this.comboKBTuneDown5, "Tune Down 100Hz");
            this.comboKBTuneDown5.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown5_SelectedIndexChanged);
            // 
            // comboKBTuneUp4
            // 
            this.comboKBTuneUp4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp4.DropDownWidth = 56;
            this.comboKBTuneUp4.Location = new System.Drawing.Point(224, 40);
            this.comboKBTuneUp4.Name = "comboKBTuneUp4";
            this.comboKBTuneUp4.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp4.TabIndex = 13;
            this.toolTip1.SetToolTip(this.comboKBTuneUp4, "Tune Up 1kHz");
            this.comboKBTuneUp4.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp4_SelectedIndexChanged);
            // 
            // comboKBTuneDown4
            // 
            this.comboKBTuneDown4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown4.DropDownWidth = 56;
            this.comboKBTuneDown4.Location = new System.Drawing.Point(224, 64);
            this.comboKBTuneDown4.Name = "comboKBTuneDown4";
            this.comboKBTuneDown4.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown4.TabIndex = 12;
            this.toolTip1.SetToolTip(this.comboKBTuneDown4, "Tune Down 1kHz");
            this.comboKBTuneDown4.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown4_SelectedIndexChanged);
            // 
            // lblKBTune1
            // 
            this.lblKBTune1.Image = null;
            this.lblKBTune1.Location = new System.Drawing.Point(48, 16);
            this.lblKBTune1.Name = "lblKBTune1";
            this.lblKBTune1.Size = new System.Drawing.Size(56, 16);
            this.lblKBTune1.TabIndex = 11;
            this.lblKBTune1.Text = "x.000000";
            this.lblKBTune1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTuneUp
            // 
            this.lblKBTuneUp.Image = null;
            this.lblKBTuneUp.Location = new System.Drawing.Point(8, 40);
            this.lblKBTuneUp.Name = "lblKBTuneUp";
            this.lblKBTuneUp.Size = new System.Drawing.Size(40, 16);
            this.lblKBTuneUp.TabIndex = 8;
            this.lblKBTuneUp.Text = "Up:";
            this.lblKBTuneUp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBTuneDown
            // 
            this.lblKBTuneDown.Image = null;
            this.lblKBTuneDown.Location = new System.Drawing.Point(8, 64);
            this.lblKBTuneDown.Name = "lblKBTuneDown";
            this.lblKBTuneDown.Size = new System.Drawing.Size(40, 16);
            this.lblKBTuneDown.TabIndex = 7;
            this.lblKBTuneDown.Text = "Down:";
            this.lblKBTuneDown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboKBTuneUp3
            // 
            this.comboKBTuneUp3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp3.DropDownWidth = 56;
            this.comboKBTuneUp3.Location = new System.Drawing.Point(168, 40);
            this.comboKBTuneUp3.Name = "comboKBTuneUp3";
            this.comboKBTuneUp3.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp3.TabIndex = 6;
            this.toolTip1.SetToolTip(this.comboKBTuneUp3, "Tune Up 10kHz");
            this.comboKBTuneUp3.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp3_SelectedIndexChanged);
            // 
            // comboKBTuneDown3
            // 
            this.comboKBTuneDown3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown3.DropDownWidth = 56;
            this.comboKBTuneDown3.Location = new System.Drawing.Point(168, 64);
            this.comboKBTuneDown3.Name = "comboKBTuneDown3";
            this.comboKBTuneDown3.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown3.TabIndex = 1;
            this.toolTip1.SetToolTip(this.comboKBTuneDown3, "Tune Down 10kHz");
            this.comboKBTuneDown3.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown3_SelectedIndexChanged);
            // 
            // comboKBTuneUp1
            // 
            this.comboKBTuneUp1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp1.DropDownWidth = 56;
            this.comboKBTuneUp1.Location = new System.Drawing.Point(48, 40);
            this.comboKBTuneUp1.Name = "comboKBTuneUp1";
            this.comboKBTuneUp1.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp1.TabIndex = 4;
            this.toolTip1.SetToolTip(this.comboKBTuneUp1, "Tune Up 1MHz");
            this.comboKBTuneUp1.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp1_SelectedIndexChanged);
            // 
            // comboKBTuneUp2
            // 
            this.comboKBTuneUp2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneUp2.DropDownWidth = 56;
            this.comboKBTuneUp2.Location = new System.Drawing.Point(112, 40);
            this.comboKBTuneUp2.Name = "comboKBTuneUp2";
            this.comboKBTuneUp2.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneUp2.TabIndex = 5;
            this.toolTip1.SetToolTip(this.comboKBTuneUp2, "Tune Up 100kHz");
            this.comboKBTuneUp2.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneUp2_SelectedIndexChanged);
            // 
            // comboKBTuneDown1
            // 
            this.comboKBTuneDown1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown1.DropDownWidth = 56;
            this.comboKBTuneDown1.Location = new System.Drawing.Point(48, 64);
            this.comboKBTuneDown1.Name = "comboKBTuneDown1";
            this.comboKBTuneDown1.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown1.TabIndex = 0;
            this.toolTip1.SetToolTip(this.comboKBTuneDown1, "Tune Down 1MHz");
            this.comboKBTuneDown1.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown1_SelectedIndexChanged);
            // 
            // comboKBTuneDown2
            // 
            this.comboKBTuneDown2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBTuneDown2.DropDownWidth = 56;
            this.comboKBTuneDown2.Location = new System.Drawing.Point(112, 64);
            this.comboKBTuneDown2.Name = "comboKBTuneDown2";
            this.comboKBTuneDown2.Size = new System.Drawing.Size(56, 21);
            this.comboKBTuneDown2.TabIndex = 2;
            this.toolTip1.SetToolTip(this.comboKBTuneDown2, "Tune Down 100kHz");
            this.comboKBTuneDown2.SelectedIndexChanged += new System.EventHandler(this.comboKBTuneDown2_SelectedIndexChanged);
            // 
            // grpKBFilter
            // 
            this.grpKBFilter.Controls.Add(this.lblKBFilterUp);
            this.grpKBFilter.Controls.Add(this.lblKBFilterDown);
            this.grpKBFilter.Controls.Add(this.comboKBFilterUp);
            this.grpKBFilter.Controls.Add(this.comboKBFilterDown);
            this.grpKBFilter.Location = new System.Drawing.Point(236, 112);
            this.grpKBFilter.Name = "grpKBFilter";
            this.grpKBFilter.Size = new System.Drawing.Size(112, 72);
            this.grpKBFilter.TabIndex = 13;
            this.grpKBFilter.TabStop = false;
            this.grpKBFilter.Text = "Filter";
            // 
            // lblKBFilterUp
            // 
            this.lblKBFilterUp.Image = null;
            this.lblKBFilterUp.Location = new System.Drawing.Point(8, 16);
            this.lblKBFilterUp.Name = "lblKBFilterUp";
            this.lblKBFilterUp.Size = new System.Drawing.Size(40, 16);
            this.lblKBFilterUp.TabIndex = 10;
            this.lblKBFilterUp.Text = "Up:";
            this.lblKBFilterUp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblKBFilterDown
            // 
            this.lblKBFilterDown.Image = null;
            this.lblKBFilterDown.Location = new System.Drawing.Point(8, 40);
            this.lblKBFilterDown.Name = "lblKBFilterDown";
            this.lblKBFilterDown.Size = new System.Drawing.Size(40, 16);
            this.lblKBFilterDown.TabIndex = 9;
            this.lblKBFilterDown.Text = "Down:";
            this.lblKBFilterDown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // comboKBFilterUp
            // 
            this.comboKBFilterUp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBFilterUp.DropDownWidth = 56;
            this.comboKBFilterUp.Location = new System.Drawing.Point(48, 16);
            this.comboKBFilterUp.Name = "comboKBFilterUp";
            this.comboKBFilterUp.Size = new System.Drawing.Size(56, 21);
            this.comboKBFilterUp.TabIndex = 6;
            this.toolTip1.SetToolTip(this.comboKBFilterUp, "Select the Next filter.");
            this.comboKBFilterUp.SelectedIndexChanged += new System.EventHandler(this.comboKBFilterUp_SelectedIndexChanged);
            // 
            // comboKBFilterDown
            // 
            this.comboKBFilterDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKBFilterDown.DropDownWidth = 56;
            this.comboKBFilterDown.Location = new System.Drawing.Point(48, 40);
            this.comboKBFilterDown.Name = "comboKBFilterDown";
            this.comboKBFilterDown.Size = new System.Drawing.Size(56, 21);
            this.comboKBFilterDown.TabIndex = 5;
            this.toolTip1.SetToolTip(this.comboKBFilterDown, "Select the Previous filter.");
            this.comboKBFilterDown.SelectedIndexChanged += new System.EventHandler(this.comboKBFilterDown_SelectedIndexChanged);
            // 
            // tpVAC
            // 
            this.tpVAC.BackColor = System.Drawing.SystemColors.Control;
            this.tpVAC.Controls.Add(this.grpAudioSampleRate2);
            this.tpVAC.Controls.Add(this.grpDirectIQOutput);
            this.tpVAC.Controls.Add(this.grpAudioVACAutoEnable);
            this.tpVAC.Controls.Add(this.grpAudio2Stereo);
            this.tpVAC.Controls.Add(this.grpAudioBuffer2);
            this.tpVAC.Controls.Add(this.grpAudioDetails2);
            this.tpVAC.Controls.Add(this.chkAudioEnableVAC);
            this.tpVAC.Location = new System.Drawing.Point(4, 22);
            this.tpVAC.Name = "tpVAC";
            this.tpVAC.Padding = new System.Windows.Forms.Padding(3);
            this.tpVAC.Size = new System.Drawing.Size(584, 286);
            this.tpVAC.TabIndex = 8;
            this.tpVAC.Text = "   VAC  ";
            // 
            // grpAudioSampleRate2
            // 
            this.grpAudioSampleRate2.Controls.Add(this.comboAudioSampleRate2);
            this.grpAudioSampleRate2.Location = new System.Drawing.Point(297, 146);
            this.grpAudioSampleRate2.Name = "grpAudioSampleRate2";
            this.grpAudioSampleRate2.Size = new System.Drawing.Size(96, 56);
            this.grpAudioSampleRate2.TabIndex = 89;
            this.grpAudioSampleRate2.TabStop = false;
            this.grpAudioSampleRate2.Text = "Sample Rate";
            // 
            // comboAudioSampleRate2
            // 
            this.comboAudioSampleRate2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioSampleRate2.DropDownWidth = 64;
            this.comboAudioSampleRate2.Items.AddRange(new object[] {
            "6000",
            "8000",
            "11025",
            "12000",
            "24000",
            "22050",
            "44100",
            "48000"});
            this.comboAudioSampleRate2.Location = new System.Drawing.Point(16, 24);
            this.comboAudioSampleRate2.Name = "comboAudioSampleRate2";
            this.comboAudioSampleRate2.Size = new System.Drawing.Size(60, 21);
            this.comboAudioSampleRate2.TabIndex = 60;
            this.toolTip1.SetToolTip(this.comboAudioSampleRate2, "Samples per second.  Set to match the third party software program.");
            this.comboAudioSampleRate2.SelectedIndexChanged += new System.EventHandler(this.comboAudioSampleRate2_SelectedIndexChanged);
            // 
            // grpDirectIQOutput
            // 
            this.grpDirectIQOutput.Controls.Add(this.chkAudioCorrectIQ);
            this.grpDirectIQOutput.Controls.Add(this.chkAudioIQtoVAC);
            this.grpDirectIQOutput.Location = new System.Drawing.Point(444, 11);
            this.grpDirectIQOutput.Name = "grpDirectIQOutput";
            this.grpDirectIQOutput.Size = new System.Drawing.Size(112, 77);
            this.grpDirectIQOutput.TabIndex = 88;
            this.grpDirectIQOutput.TabStop = false;
            this.grpDirectIQOutput.Text = "Direct I/Q";
            // 
            // chkAudioCorrectIQ
            // 
            this.chkAudioCorrectIQ.Checked = true;
            this.chkAudioCorrectIQ.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAudioCorrectIQ.Enabled = false;
            this.chkAudioCorrectIQ.Image = null;
            this.chkAudioCorrectIQ.Location = new System.Drawing.Point(16, 46);
            this.chkAudioCorrectIQ.Name = "chkAudioCorrectIQ";
            this.chkAudioCorrectIQ.Size = new System.Drawing.Size(88, 16);
            this.chkAudioCorrectIQ.TabIndex = 1;
            this.chkAudioCorrectIQ.Text = "Calibrate I/Q";
            this.chkAudioCorrectIQ.CheckedChanged += new System.EventHandler(this.chkAudioCorrectIQ_CheckedChanged);
            // 
            // chkAudioIQtoVAC
            // 
            this.chkAudioIQtoVAC.Image = null;
            this.chkAudioIQtoVAC.Location = new System.Drawing.Point(16, 24);
            this.chkAudioIQtoVAC.Name = "chkAudioIQtoVAC";
            this.chkAudioIQtoVAC.Size = new System.Drawing.Size(94, 16);
            this.chkAudioIQtoVAC.TabIndex = 0;
            this.chkAudioIQtoVAC.Text = "Output to VAC";
            this.chkAudioIQtoVAC.CheckedChanged += new System.EventHandler(this.chkAudioIQtoVAC_CheckedChanged);
            // 
            // grpAudioVACAutoEnable
            // 
            this.grpAudioVACAutoEnable.Controls.Add(this.chkAudioVACAutoEnable);
            this.grpAudioVACAutoEnable.Location = new System.Drawing.Point(297, 11);
            this.grpAudioVACAutoEnable.Name = "grpAudioVACAutoEnable";
            this.grpAudioVACAutoEnable.Size = new System.Drawing.Size(112, 56);
            this.grpAudioVACAutoEnable.TabIndex = 87;
            this.grpAudioVACAutoEnable.TabStop = false;
            this.grpAudioVACAutoEnable.Text = "Auto Enable";
            // 
            // chkAudioVACAutoEnable
            // 
            this.chkAudioVACAutoEnable.Image = null;
            this.chkAudioVACAutoEnable.Location = new System.Drawing.Point(16, 24);
            this.chkAudioVACAutoEnable.Name = "chkAudioVACAutoEnable";
            this.chkAudioVACAutoEnable.Size = new System.Drawing.Size(90, 18);
            this.chkAudioVACAutoEnable.TabIndex = 0;
            this.chkAudioVACAutoEnable.Text = "In Digi modes";
            this.toolTip1.SetToolTip(this.chkAudioVACAutoEnable, "Click this button to automatically enable VAC when in Digital modes.\r\n\r\n");
            this.chkAudioVACAutoEnable.CheckedChanged += new System.EventHandler(this.chkAudioVACAutoEnable_CheckedChanged);
            // 
            // grpAudio2Stereo
            // 
            this.grpAudio2Stereo.Controls.Add(this.chkAudio2Stereo);
            this.grpAudio2Stereo.Location = new System.Drawing.Point(297, 208);
            this.grpAudio2Stereo.Name = "grpAudio2Stereo";
            this.grpAudio2Stereo.Size = new System.Drawing.Size(96, 56);
            this.grpAudio2Stereo.TabIndex = 86;
            this.grpAudio2Stereo.TabStop = false;
            this.grpAudio2Stereo.Text = "Mono/Stereo";
            // 
            // chkAudio2Stereo
            // 
            this.chkAudio2Stereo.Image = null;
            this.chkAudio2Stereo.Location = new System.Drawing.Point(16, 24);
            this.chkAudio2Stereo.Name = "chkAudio2Stereo";
            this.chkAudio2Stereo.Size = new System.Drawing.Size(64, 16);
            this.chkAudio2Stereo.TabIndex = 0;
            this.chkAudio2Stereo.Text = "Stereo";
            this.toolTip1.SetToolTip(this.chkAudio2Stereo, "Click this button if the third party software will open the Virtual Audio Cable i" +
        "n 2 channel (stereo) mode.");
            this.chkAudio2Stereo.CheckedChanged += new System.EventHandler(this.chkAudio2Stereo_CheckedChanged);
            // 
            // grpAudioBuffer2
            // 
            this.grpAudioBuffer2.Controls.Add(this.comboAudioBuffer2);
            this.grpAudioBuffer2.Location = new System.Drawing.Point(297, 77);
            this.grpAudioBuffer2.Name = "grpAudioBuffer2";
            this.grpAudioBuffer2.Size = new System.Drawing.Size(96, 56);
            this.grpAudioBuffer2.TabIndex = 85;
            this.grpAudioBuffer2.TabStop = false;
            this.grpAudioBuffer2.Text = "Buffer Size";
            // 
            // comboAudioBuffer2
            // 
            this.comboAudioBuffer2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioBuffer2.DropDownWidth = 56;
            this.comboAudioBuffer2.Items.AddRange(new object[] {
            "512",
            "1024",
            "2048"});
            this.comboAudioBuffer2.Location = new System.Drawing.Point(16, 24);
            this.comboAudioBuffer2.Name = "comboAudioBuffer2";
            this.comboAudioBuffer2.Size = new System.Drawing.Size(60, 21);
            this.comboAudioBuffer2.TabIndex = 58;
            this.toolTip1.SetToolTip(this.comboAudioBuffer2, "Samples per buffer.");
            // 
            // grpAudioDetails2
            // 
            this.grpAudioDetails2.Controls.Add(this.udAudioVACGainRX);
            this.grpAudioDetails2.Controls.Add(this.chkAudioLatencyManual2);
            this.grpAudioDetails2.Controls.Add(this.udAudioLatency2);
            this.grpAudioDetails2.Controls.Add(this.comboAudioOutput2);
            this.grpAudioDetails2.Controls.Add(this.lblVACgain);
            this.grpAudioDetails2.Controls.Add(this.lblAudioOutput2);
            this.grpAudioDetails2.Controls.Add(this.lblAudioInput2);
            this.grpAudioDetails2.Controls.Add(this.lblAudioDriver2);
            this.grpAudioDetails2.Controls.Add(this.comboAudioInput2);
            this.grpAudioDetails2.Controls.Add(this.comboAudioDriver2);
            this.grpAudioDetails2.Location = new System.Drawing.Point(32, 39);
            this.grpAudioDetails2.Name = "grpAudioDetails2";
            this.grpAudioDetails2.Size = new System.Drawing.Size(224, 225);
            this.grpAudioDetails2.TabIndex = 84;
            this.grpAudioDetails2.TabStop = false;
            this.grpAudioDetails2.Text = "Virtual Audio Cable Setup";
            // 
            // udAudioVACGainRX
            // 
            this.udAudioVACGainRX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udAudioVACGainRX.Location = new System.Drawing.Point(145, 187);
            this.udAudioVACGainRX.Maximum = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.udAudioVACGainRX.Minimum = new decimal(new int[] {
            40,
            0,
            0,
            -2147483648});
            this.udAudioVACGainRX.Name = "udAudioVACGainRX";
            this.udAudioVACGainRX.Size = new System.Drawing.Size(48, 20);
            this.udAudioVACGainRX.TabIndex = 36;
            this.toolTip1.SetToolTip(this.udAudioVACGainRX, "Controls the gain applied to the RX audio before it is sent to the third party ap" +
        "plication.\r\n");
            this.udAudioVACGainRX.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udAudioVACGainRX.ValueChanged += new System.EventHandler(this.udAudioVACGainRX_ValueChanged);
            // 
            // chkAudioLatencyManual2
            // 
            this.chkAudioLatencyManual2.Image = null;
            this.chkAudioLatencyManual2.Location = new System.Drawing.Point(28, 145);
            this.chkAudioLatencyManual2.Name = "chkAudioLatencyManual2";
            this.chkAudioLatencyManual2.Size = new System.Drawing.Size(116, 16);
            this.chkAudioLatencyManual2.TabIndex = 5;
            this.chkAudioLatencyManual2.Text = "Add latency mSec:";
            this.chkAudioLatencyManual2.CheckedChanged += new System.EventHandler(this.chkAudioLatencyManual2_CheckedChanged);
            // 
            // udAudioLatency2
            // 
            this.udAudioLatency2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udAudioLatency2.Location = new System.Drawing.Point(145, 143);
            this.udAudioLatency2.Maximum = new decimal(new int[] {
            240,
            0,
            0,
            0});
            this.udAudioLatency2.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udAudioLatency2.Name = "udAudioLatency2";
            this.udAudioLatency2.Size = new System.Drawing.Size(48, 20);
            this.udAudioLatency2.TabIndex = 36;
            this.udAudioLatency2.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.udAudioLatency2.ValueChanged += new System.EventHandler(this.udAudioLatency2_ValueChanged);
            // 
            // comboAudioOutput2
            // 
            this.comboAudioOutput2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioOutput2.DropDownWidth = 160;
            this.comboAudioOutput2.ItemHeight = 13;
            this.comboAudioOutput2.Location = new System.Drawing.Point(51, 95);
            this.comboAudioOutput2.Name = "comboAudioOutput2";
            this.comboAudioOutput2.Size = new System.Drawing.Size(160, 21);
            this.comboAudioOutput2.TabIndex = 36;
            this.toolTip1.SetToolTip(this.comboAudioOutput2, "Input Audio Device\r\n");
            this.comboAudioOutput2.SelectedIndexChanged += new System.EventHandler(this.comboAudioOutput2_SelectedIndexChanged);
            // 
            // lblVACgain
            // 
            this.lblVACgain.Image = null;
            this.lblVACgain.Location = new System.Drawing.Point(76, 189);
            this.lblVACgain.Name = "lblVACgain";
            this.lblVACgain.Size = new System.Drawing.Size(64, 16);
            this.lblVACgain.TabIndex = 35;
            this.lblVACgain.Text = "Gain (dB) :";
            // 
            // lblAudioOutput2
            // 
            this.lblAudioOutput2.Image = null;
            this.lblAudioOutput2.Location = new System.Drawing.Point(3, 97);
            this.lblAudioOutput2.Name = "lblAudioOutput2";
            this.lblAudioOutput2.Size = new System.Drawing.Size(48, 16);
            this.lblAudioOutput2.TabIndex = 35;
            this.lblAudioOutput2.Text = "Output :";
            this.lblAudioOutput2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAudioInput2
            // 
            this.lblAudioInput2.Image = null;
            this.lblAudioInput2.Location = new System.Drawing.Point(3, 59);
            this.lblAudioInput2.Name = "lblAudioInput2";
            this.lblAudioInput2.Size = new System.Drawing.Size(48, 16);
            this.lblAudioInput2.TabIndex = 33;
            this.lblAudioInput2.Text = "Input :";
            this.lblAudioInput2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAudioDriver2
            // 
            this.lblAudioDriver2.Image = null;
            this.lblAudioDriver2.Location = new System.Drawing.Point(3, 21);
            this.lblAudioDriver2.Name = "lblAudioDriver2";
            this.lblAudioDriver2.Size = new System.Drawing.Size(48, 16);
            this.lblAudioDriver2.TabIndex = 32;
            this.lblAudioDriver2.Text = "Driver :";
            this.lblAudioDriver2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboAudioInput2
            // 
            this.comboAudioInput2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioInput2.DropDownWidth = 160;
            this.comboAudioInput2.ItemHeight = 13;
            this.comboAudioInput2.Location = new System.Drawing.Point(51, 57);
            this.comboAudioInput2.Name = "comboAudioInput2";
            this.comboAudioInput2.Size = new System.Drawing.Size(160, 21);
            this.comboAudioInput2.TabIndex = 28;
            this.toolTip1.SetToolTip(this.comboAudioInput2, "Input Audio Device\r\n");
            this.comboAudioInput2.SelectedIndexChanged += new System.EventHandler(this.comboAudioInput2_SelectedIndexChanged);
            // 
            // comboAudioDriver2
            // 
            this.comboAudioDriver2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAudioDriver2.DropDownWidth = 160;
            this.comboAudioDriver2.ItemHeight = 13;
            this.comboAudioDriver2.Location = new System.Drawing.Point(51, 19);
            this.comboAudioDriver2.Name = "comboAudioDriver2";
            this.comboAudioDriver2.Size = new System.Drawing.Size(160, 21);
            this.comboAudioDriver2.TabIndex = 26;
            this.toolTip1.SetToolTip(this.comboAudioDriver2, "Sound Card Driver Selection\r\n");
            this.comboAudioDriver2.SelectedIndexChanged += new System.EventHandler(this.comboAudioDriver2_SelectedIndexChanged);
            // 
            // chkAudioEnableVAC
            // 
            this.chkAudioEnableVAC.Image = null;
            this.chkAudioEnableVAC.Location = new System.Drawing.Point(32, 11);
            this.chkAudioEnableVAC.Name = "chkAudioEnableVAC";
            this.chkAudioEnableVAC.Size = new System.Drawing.Size(88, 17);
            this.chkAudioEnableVAC.TabIndex = 37;
            this.chkAudioEnableVAC.Text = "Enable VAC";
            this.toolTip1.SetToolTip(this.chkAudioEnableVAC, "Enable Virtual Audio Cable Support using the settings on this form.\r\n");
            this.chkAudioEnableVAC.CheckedChanged += new System.EventHandler(this.chkAudioEnableVAC_CheckedChanged);
            // 
            // tpLogging
            // 
            this.tpLogging.Controls.Add(this.grpLoggingGeneral);
            this.tpLogging.Controls.Add(this.grpLoggingCATin);
            this.tpLogging.Controls.Add(this.grpLoggingCATout);
            this.tpLogging.Location = new System.Drawing.Point(4, 22);
            this.tpLogging.Name = "tpLogging";
            this.tpLogging.Size = new System.Drawing.Size(584, 286);
            this.tpLogging.TabIndex = 9;
            this.tpLogging.Text = "Debug Logging";
            this.tpLogging.UseVisualStyleBackColor = true;
            // 
            // grpLoggingGeneral
            // 
            this.grpLoggingGeneral.Controls.Add(this.chkIncludeCATLogging);
            this.grpLoggingGeneral.Controls.Add(this.checkBoxGeneral);
            this.grpLoggingGeneral.Controls.Add(this.tbGeneral);
            this.grpLoggingGeneral.Location = new System.Drawing.Point(3, 3);
            this.grpLoggingGeneral.Name = "grpLoggingGeneral";
            this.grpLoggingGeneral.Size = new System.Drawing.Size(264, 269);
            this.grpLoggingGeneral.TabIndex = 11;
            this.grpLoggingGeneral.TabStop = false;
            this.grpLoggingGeneral.Text = "General";
            // 
            // chkIncludeCATLogging
            // 
            this.chkIncludeCATLogging.AutoSize = true;
            this.chkIncludeCATLogging.Image = null;
            this.chkIncludeCATLogging.Location = new System.Drawing.Point(112, 19);
            this.chkIncludeCATLogging.Name = "chkIncludeCATLogging";
            this.chkIncludeCATLogging.Size = new System.Drawing.Size(126, 17);
            this.chkIncludeCATLogging.TabIndex = 2;
            this.chkIncludeCATLogging.Text = "Include CAT Logging";
            this.toolTip1.SetToolTip(this.chkIncludeCATLogging, "Poll for VFO-B");
            this.chkIncludeCATLogging.UseVisualStyleBackColor = true;
            // 
            // checkBoxGeneral
            // 
            this.checkBoxGeneral.AutoSize = true;
            this.checkBoxGeneral.Image = null;
            this.checkBoxGeneral.Location = new System.Drawing.Point(6, 19);
            this.checkBoxGeneral.Name = "checkBoxGeneral";
            this.checkBoxGeneral.Size = new System.Drawing.Size(100, 17);
            this.checkBoxGeneral.TabIndex = 1;
            this.checkBoxGeneral.Text = "Enable Logging";
            this.toolTip1.SetToolTip(this.checkBoxGeneral, "Poll for VFO-B");
            this.checkBoxGeneral.UseVisualStyleBackColor = true;
            // 
            // tbGeneral
            // 
            this.tbGeneral.BackColor = System.Drawing.SystemColors.Window;
            this.tbGeneral.Location = new System.Drawing.Point(6, 42);
            this.tbGeneral.Multiline = true;
            this.tbGeneral.Name = "tbGeneral";
            this.tbGeneral.ReadOnly = true;
            this.tbGeneral.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbGeneral.Size = new System.Drawing.Size(252, 221);
            this.tbGeneral.TabIndex = 3;
            this.tbGeneral.WordWrap = false;
            // 
            // grpLoggingCATin
            // 
            this.grpLoggingCATin.Controls.Add(this.checkBoxIncomingCAT);
            this.grpLoggingCATin.Controls.Add(this.tbIncomingCAT);
            this.grpLoggingCATin.Location = new System.Drawing.Point(430, 3);
            this.grpLoggingCATin.Name = "grpLoggingCATin";
            this.grpLoggingCATin.Size = new System.Drawing.Size(151, 269);
            this.grpLoggingCATin.TabIndex = 11;
            this.grpLoggingCATin.TabStop = false;
            this.grpLoggingCATin.Text = "Incoming CAT";
            // 
            // checkBoxIncomingCAT
            // 
            this.checkBoxIncomingCAT.AutoSize = true;
            this.checkBoxIncomingCAT.Image = null;
            this.checkBoxIncomingCAT.Location = new System.Drawing.Point(6, 19);
            this.checkBoxIncomingCAT.Name = "checkBoxIncomingCAT";
            this.checkBoxIncomingCAT.Size = new System.Drawing.Size(100, 17);
            this.checkBoxIncomingCAT.TabIndex = 6;
            this.checkBoxIncomingCAT.Text = "Enable Logging";
            this.toolTip1.SetToolTip(this.checkBoxIncomingCAT, "Poll for VFO-B");
            this.checkBoxIncomingCAT.UseVisualStyleBackColor = true;
            // 
            // tbIncomingCAT
            // 
            this.tbIncomingCAT.BackColor = System.Drawing.SystemColors.Window;
            this.tbIncomingCAT.Location = new System.Drawing.Point(6, 42);
            this.tbIncomingCAT.Multiline = true;
            this.tbIncomingCAT.Name = "tbIncomingCAT";
            this.tbIncomingCAT.ReadOnly = true;
            this.tbIncomingCAT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbIncomingCAT.Size = new System.Drawing.Size(139, 221);
            this.tbIncomingCAT.TabIndex = 7;
            this.tbIncomingCAT.WordWrap = false;
            // 
            // grpLoggingCATout
            // 
            this.grpLoggingCATout.Controls.Add(this.checkBoxOutgoingCAT);
            this.grpLoggingCATout.Controls.Add(this.tbOutgoingCAT);
            this.grpLoggingCATout.Location = new System.Drawing.Point(273, 3);
            this.grpLoggingCATout.Name = "grpLoggingCATout";
            this.grpLoggingCATout.Size = new System.Drawing.Size(151, 269);
            this.grpLoggingCATout.TabIndex = 1;
            this.grpLoggingCATout.TabStop = false;
            this.grpLoggingCATout.Text = "Outgoing CAT";
            // 
            // checkBoxOutgoingCAT
            // 
            this.checkBoxOutgoingCAT.AutoSize = true;
            this.checkBoxOutgoingCAT.Image = null;
            this.checkBoxOutgoingCAT.Location = new System.Drawing.Point(6, 19);
            this.checkBoxOutgoingCAT.Name = "checkBoxOutgoingCAT";
            this.checkBoxOutgoingCAT.Size = new System.Drawing.Size(100, 17);
            this.checkBoxOutgoingCAT.TabIndex = 4;
            this.checkBoxOutgoingCAT.Text = "Enable Logging";
            this.toolTip1.SetToolTip(this.checkBoxOutgoingCAT, "Poll for VFO-B");
            this.checkBoxOutgoingCAT.UseVisualStyleBackColor = true;
            // 
            // tbOutgoingCAT
            // 
            this.tbOutgoingCAT.BackColor = System.Drawing.SystemColors.Window;
            this.tbOutgoingCAT.Location = new System.Drawing.Point(6, 42);
            this.tbOutgoingCAT.Multiline = true;
            this.tbOutgoingCAT.Name = "tbOutgoingCAT";
            this.tbOutgoingCAT.ReadOnly = true;
            this.tbOutgoingCAT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbOutgoingCAT.Size = new System.Drawing.Size(139, 221);
            this.tbOutgoingCAT.TabIndex = 5;
            this.tbOutgoingCAT.WordWrap = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // btnExportDB
            // 
            this.btnExportDB.Image = null;
            this.btnExportDB.Location = new System.Drawing.Point(224, 328);
            this.btnExportDB.Name = "btnExportDB";
            this.btnExportDB.Size = new System.Drawing.Size(112, 23);
            this.btnExportDB.TabIndex = 22;
            this.btnExportDB.Text = "Export Database...";
            this.toolTip1.SetToolTip(this.btnExportDB, "Export the current NaP3 Database to the location of your choice.");
            this.btnExportDB.Click += new System.EventHandler(this.btnExportDB_Click);
            // 
            // btnImportDB
            // 
            this.btnImportDB.Image = null;
            this.btnImportDB.Location = new System.Drawing.Point(108, 328);
            this.btnImportDB.Name = "btnImportDB";
            this.btnImportDB.Size = new System.Drawing.Size(112, 23);
            this.btnImportDB.TabIndex = 21;
            this.btnImportDB.Text = "Import Database...";
            this.toolTip1.SetToolTip(this.btnImportDB, "Import a saved NaP3 Database file.");
            this.btnImportDB.Click += new System.EventHandler(this.btnImportDB_Click);
            // 
            // btnResetDB
            // 
            this.btnResetDB.Image = null;
            this.btnResetDB.Location = new System.Drawing.Point(8, 328);
            this.btnResetDB.Name = "btnResetDB";
            this.btnResetDB.Size = new System.Drawing.Size(96, 23);
            this.btnResetDB.TabIndex = 20;
            this.btnResetDB.Text = "Reset Database";
            this.toolTip1.SetToolTip(this.btnResetDB, "Copies the current database to the desktop and resets to the defaults (after rest" +
        "arting)");
            this.btnResetDB.Click += new System.EventHandler(this.btnResetDB_Click);
            // 
            // btnApply
            // 
            this.btnApply.Image = null;
            this.btnApply.Location = new System.Drawing.Point(524, 328);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 19;
            this.btnApply.Text = "Apply";
            this.toolTip1.SetToolTip(this.btnApply, "Save current settings to the database.");
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Image = null;
            this.btnCancel.Location = new System.Drawing.Point(443, 328);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Cancel";
            this.toolTip1.SetToolTip(this.btnCancel, "Load settings from database and close form.");
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Image = null;
            this.btnOK.Location = new System.Drawing.Point(362, 328);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 17;
            this.btnOK.Text = "OK";
            this.toolTip1.SetToolTip(this.btnOK, "Keep current settings and close form.");
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // chkVACCombine
            // 
            this.chkVACCombine.Enabled = false;
            this.chkVACCombine.Image = null;
            this.chkVACCombine.Location = new System.Drawing.Point(448, 16);
            this.chkVACCombine.Name = "chkVACCombine";
            this.chkVACCombine.Size = new System.Drawing.Size(104, 40);
            this.chkVACCombine.TabIndex = 76;
            this.chkVACCombine.Text = "Combine VAC Input Channels";
            this.toolTip1.SetToolTip(this.chkVACCombine, "When this feature is enabled, the left and right VAC channels are combined into t" +
        "he DSP transmit channel (left).");
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "NaP3 Database Files (*.xml)|*.xml|All files|*.*";
            this.saveFileDialog1.InitialDirectory = "Environment.GetFolderPath(Environment.SpecialFolder.Desktop)";
            this.saveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog1_FileOk);
            // 
            // Setup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(616, 355);
            this.Controls.Add(this.btnExportDB);
            this.Controls.Add(this.btnImportDB);
            this.Controls.Add(this.btnResetDB);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tcSetup);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(632, 394);
            this.Menu = this.mainMenu1;
            this.MinimumSize = new System.Drawing.Size(632, 394);
            this.Name = "Setup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "NaP3 Setup";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.Setup_Closing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Setup_KeyDown);
            this.tcSetup.ResumeLayout(false);
            this.tpInput.ResumeLayout(false);
            this.grpConfigureDevice.ResumeLayout(false);
            this.grpConfigureDevice.PerformLayout();
            this.grpAudioDetails1.ResumeLayout(false);
            this.grpAudioDetails1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udSampleOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udAudioLatency1)).EndInit();
            this.tpRig.ResumeLayout(false);
            this.grpRigTimingBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udRigTuningCATInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigTuningPollingInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigPollingLockoutTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRigPollingInterval)).EndInit();
            this.grpOptionalPollingCommandsBox.ResumeLayout(false);
            this.grpOptionalPollingCommandsBox.PerformLayout();
            this.grpRigTypeBox.ResumeLayout(false);
            this.grpFreqLimits.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udMinFrequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udMaxFrequency)).EndInit();
            this.grpGlobalOffset.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udIFGlobalOffset)).EndInit();
            this.grpIFOffsets.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udIFPKTU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFSKU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFCWU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFPKTL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFSKL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFCWL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFFM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFAM)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFUSB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udIFLSB)).EndInit();
            this.grpRigSerialBox.ResumeLayout(false);
            this.tpDisplay.ResumeLayout(false);
            this.grpBandPlan.ResumeLayout(false);
            this.grpDisplayMultimeter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udMeterDigitalDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterAvg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMultiPeakHoldTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayMeterDelay)).EndInit();
            this.grpDisplayDriverEngine.ResumeLayout(false);
            this.grpDisplayScopeMode.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayScopeTime)).EndInit();
            this.grpDisplayWaterfall.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallLowLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallHighLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallUpdatePeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayWaterfallAvgTime)).EndInit();
            this.grpDisplayRefreshRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayPeakText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayFPS)).EndInit();
            this.grpDisplaySpectrumGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayAVGTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayGridStep)).EndInit();
            this.tpOptions.ResumeLayout(false);
            this.grpTonePairs.ResumeLayout(false);
            this.grpDSPCWPitch.ResumeLayout(false);
            this.grpDSPCWPitch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPCWPitch)).EndInit();
            this.grpOptMisc.ResumeLayout(false);
            this.grpOptQuickQSY.ResumeLayout(false);
            this.grpGenTuningOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udOptClickTuneOffsetDIGL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udOptClickTuneOffsetDIGU)).EndInit();
            this.tpDSP.ResumeLayout(false);
            this.grpDSPWindow.ResumeLayout(false);
            this.grpNRANFPosistion.ResumeLayout(false);
            this.grpNRANFPosistion.PerformLayout();
            this.grpAMSAM.ResumeLayout(false);
            this.grpAMSAM.PerformLayout();
            this.grpAMSBSEL.ResumeLayout(false);
            this.grpAMSBSEL.PerformLayout();
            this.grpDSPAGC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbDSPAGCHangThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCHangTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCMaxGaindB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCDecay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCAttack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPAGCFixedGaindB)).EndInit();
            this.grpDSPNB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDSPNB)).EndInit();
            this.grpDSPLMSNR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRLeak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRdelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSNRtaps)).EndInit();
            this.grpDSPLMSANF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFLeak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFgain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFdelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLMSANFtaps)).EndInit();
            this.grpWBIR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udPhase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udGain)).EndInit();
            this.tpColours.ResumeLayout(false);
            this.tcColours.ResumeLayout(false);
            this.tpColoursDisplay.ResumeLayout(false);
            this.grpAppWaterfall.ResumeLayout(false);
            this.grpPanadapterGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbTextAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbZeroLineAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbHGridColorAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridFineAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbGridCourseAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbBackgroundAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udDisplayLineWidth)).EndInit();
            this.grpAppPanadapter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tbTXFilterAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbMultiRXFilterAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSpotLabelAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbPanFillAlpha)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRX1FilterAlpha)).EndInit();
            this.grpDisplayPeakCursor.ResumeLayout(false);
            this.tpColoursGeneral.ResumeLayout(false);
            this.grpDigiMeter.ResumeLayout(false);
            this.grpMeterEdge.ResumeLayout(false);
            this.grpAppearanceMeter.ResumeLayout(false);
            this.grpButtonColour.ResumeLayout(false);
            this.grpAppSkins.ResumeLayout(false);
            this.grpAppearanceVFO.ResumeLayout(false);
            this.tpKeyboard.ResumeLayout(false);
            this.grpKBMode.ResumeLayout(false);
            this.grpKBBand.ResumeLayout(false);
            this.grpKBTune.ResumeLayout(false);
            this.grpKBFilter.ResumeLayout(false);
            this.tpVAC.ResumeLayout(false);
            this.grpAudioSampleRate2.ResumeLayout(false);
            this.grpDirectIQOutput.ResumeLayout(false);
            this.grpAudioVACAutoEnable.ResumeLayout(false);
            this.grpAudio2Stereo.ResumeLayout(false);
            this.grpAudioBuffer2.ResumeLayout(false);
            this.grpAudioDetails2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.udAudioVACGainRX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udAudioLatency2)).EndInit();
            this.tpLogging.ResumeLayout(false);
            this.grpLoggingGeneral.ResumeLayout(false);
            this.grpLoggingGeneral.PerformLayout();
            this.grpLoggingCATin.ResumeLayout(false);
            this.grpLoggingCATin.PerformLayout();
            this.grpLoggingCATout.ResumeLayout(false);
            this.grpLoggingCATout.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		#region Init Routines
		// ======================================================
		// Init Routines
		// ======================================================

		private void InitOptionsTab()
		{
		}

		private void InitSetupTab()
		{
			// set driver type
			if(comboAudioDriver1.SelectedIndex < 0 &&
				comboAudioDriver1.Items.Count > 0)
			{
				foreach(PADeviceInfo p in comboAudioDriver1.Items)
				{
					if(p.Name == "MME")
					{
						comboAudioDriver1.SelectedItem = p;
						break;
					}
				}

				if(comboAudioDriver1.Text != "MME")
					comboAudioDriver1.Text = "ASIO";
			}

			// set Input device
			if(comboAudioInput1.Items.Count > 0)
				comboAudioInput1.SelectedIndex = 0;

			// set Output device
			if(comboAudioOutput1.Items.Count > 0)
				comboAudioOutput1.SelectedIndex = 0;
			
			// set sample rate
			comboAudioSampleRate1.Text = "192000";
		}

		private void InitDisplayTab()
		{
			udDisplayGridStep.Value = Display.SpectrumGridStep;
			udDisplayFPS.Value = console.DisplayFPS;
			udDisplayMeterDelay.Value = console.MeterDelay;
			udDisplayPeakText.Value = console.PeakTextDelay;
			udDisplayMultiPeakHoldTime.Value = console.MultimeterPeakHoldTime;
		}

		private void InitDSPTab()
		{

        }

		private void InitKeyboardTab()
		{
			// set tune keys
			comboKBTuneUp1.Text = KeyToString(console.KeyTuneUp1);
			comboKBTuneUp2.Text = KeyToString(console.KeyTuneUp2);
			comboKBTuneUp3.Text = KeyToString(console.KeyTuneUp3);
			comboKBTuneUp4.Text = KeyToString(console.KeyTuneUp4);
			comboKBTuneUp5.Text = KeyToString(console.KeyTuneUp5);
			comboKBTuneUp6.Text = KeyToString(console.KeyTuneUp6);
			comboKBTuneUp7.Text = KeyToString(console.KeyTuneUp7);
			comboKBTuneDown1.Text = KeyToString(console.KeyTuneDown1);
			comboKBTuneDown2.Text = KeyToString(console.KeyTuneDown2);
			comboKBTuneDown3.Text = KeyToString(console.KeyTuneDown3);
			comboKBTuneDown4.Text = KeyToString(console.KeyTuneDown4);
			comboKBTuneDown5.Text = KeyToString(console.KeyTuneDown5);
			comboKBTuneDown6.Text = KeyToString(console.KeyTuneDown6);
			comboKBTuneDown7.Text = KeyToString(console.KeyTuneDown7);

			// set band keys
			comboKBBandDown.Text = KeyToString(console.KeyBandDown);
			comboKBBandUp.Text = KeyToString(console.KeyBandUp);			

			// set filter keys
			comboKBFilterDown.Text = KeyToString(console.KeyFilterDown);
			comboKBFilterUp.Text = KeyToString(console.KeyFilterUp);			

			// set mode keys
			comboKBModeDown.Text = KeyToString(console.KeyModeDown);
			comboKBModeUp.Text = KeyToString(console.KeyModeUp);
		}

		private void InitColoursTab()
		{
			clrbtnBackground.Color = Display.DisplayBackgroundColor;
			clrbtnGrid.Color = Display.GridColor;
			clrbtnZeroLine.Color = Display.GridZeroColor;
			clrbtnText.Color = Display.GridTextColor;
			clrbtnDataLine.Color = Display.DataLineColor;
			clrbtnFilter.Color = Display.DisplayFilterColor;
			clrbtnMeterLeft.Color = console.MeterLeftColor;
			clrbtnMeterRight.Color = console.MeterRightColor;
			clrbtnBtnSel.Color = console.ButtonSelectedColor;
			clrbtnVFODark.Color = console.VFOTextDarkColor;
			clrbtnVFOLight.Color = console.VFOTextLightColor;
			clrbtnPeakText.Color = console.PeakTextColor;
            clrbtnWaterfallLow.Color = Display.WaterfallLowColor;
        }

        private void InitIFFrequenciesTab()
        {
        }

		#endregion

		#region Misc Routines
		// ======================================================
		// Misc Routines
		// ======================================================

        private void RefreshCOMPortLists()
        {
            string[] comPorts = SerialPort.GetPortNames();
            Array.Sort(comPorts);

            this.comboRigPort.Items.Clear();

            foreach (string s in comPorts)
            {
                this.comboRigPort.Items.Add(s);
            }
        }

        private void RefreshSkinList()
        {
            string skin = comboAppSkin.Text;
            comboAppSkin.Items.Clear();
            string path = Application.StartupPath + "\\Skins";

            if (!Directory.Exists(path))
            {
                MessageBox.Show("The console presentation files (skins) were not found.\n" +
                    "Appearance will suffer until this is rectified.",
                    "Skins files not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (string d in Directory.GetDirectories(path))
            {
                string s = d.Substring(d.LastIndexOf("\\") + 1);
                if(!s.StartsWith("."))
                    comboAppSkin.Items.Add(d.Substring(d.LastIndexOf("\\") + 1));
            }

            if (comboAppSkin.Items.Count == 0)
            {
                MessageBox.Show("The console presentation files (skins) were not found.\n" +
                    "Appearance will suffer until this is rectified.",
                    "Skins files not found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (skin == "")
                comboAppSkin.Text = "Default";
            else if (comboAppSkin.Items.Contains(skin))
                comboAppSkin.Text = skin;
            else comboAppSkin.Text = "Default";
        }

        private void InitWindowTypes()
        {
            for (Window w = Window.FIRST + 1; w < Window.LAST; w++)
            {
                string s = w.ToString().ToLower();
                s = s.Substring(0, 1).ToUpper() + s.Substring(1, s.Length - 1);
                comboDSPWindow.Items.Add(s);
            }
        }

		private void GetHosts()
		{
            comboAudioDriver1.Items.Clear();
            comboAudioDriver2.Items.Clear();
            int host_index = 0;
            foreach (string PAHostName in Audio.GetPAHosts())
            {
                if (Audio.GetPAInputDevices(host_index).Count > 0 ||
                    Audio.GetPAOutputDevices(host_index).Count > 0)
                {
                    comboAudioDriver1.Items.Add(new PADeviceInfo(PAHostName, host_index));
                    comboAudioDriver2.Items.Add(new PADeviceInfo(PAHostName, host_index));
                }
                host_index++; //Increment host index
            }
        }

		private void GetDevices1()
		{
			comboAudioInput1.Items.Clear();
			comboAudioOutput1.Items.Clear();
			int host = ((PADeviceInfo)comboAudioDriver1.SelectedItem).Index;
			ArrayList a = Audio.GetPAInputDevices(host);
			foreach(PADeviceInfo p in a)
				comboAudioInput1.Items.Add(p);

			a = Audio.GetPAOutputDevices(host);
			foreach(PADeviceInfo p in a)
				comboAudioOutput1.Items.Add(p);
		}

		private void GetDevices2()
		{
            comboAudioInput2.Items.Clear();
            comboAudioOutput2.Items.Clear();
            int host = ((PADeviceInfo)comboAudioDriver2.SelectedItem).Index;
            ArrayList a = Audio.GetPAInputDevices(host);
            foreach (PADeviceInfo p in a)
                comboAudioInput2.Items.Add(p);

            a = Audio.GetPAOutputDevices(host);
            foreach (PADeviceInfo p in a)
                comboAudioOutput2.Items.Add(p);
        }

		private void ControlList(Control c, ref ArrayList a)
		{
			if(c.Controls.Count > 0)
			{
				foreach(Control c2 in c.Controls)
					ControlList(c2, ref a);
			}

			if(c.GetType() == typeof(CheckBoxTS) || c.GetType() == typeof(CheckBoxTS) ||
				c.GetType() == typeof(ComboBoxTS) || c.GetType() == typeof(ComboBox) ||
				c.GetType() == typeof(NumericUpDownTS) || c.GetType() == typeof(NumericUpDown) ||
				c.GetType() == typeof(RadioButtonTS) || c.GetType() == typeof(RadioButton) ||
				c.GetType() == typeof(TextBoxTS) || c.GetType() == typeof(TextBox) ||
				c.GetType() == typeof(TrackBarTS) || c.GetType() == typeof(TrackBar) ||
				c.GetType() == typeof(ColorButton))
				a.Add(c);
		}

		private static bool saving = false;
		public void SaveOptions()
		{
			// Automatically saves all control settings to the database in the tab
			// pages on this form of the following types: CheckBoxTS, ComboBox,
			// NumericUpDown, RadioButton, TextBox, and TrackBar (slider)

			saving = true;

            if (fcdpp != null)
                fcdpp.Close();

			ArrayList a = new ArrayList();
			ArrayList temp = new ArrayList();

			ControlList(this, ref temp);

			foreach(Control c in temp)				// For each control
			{
				if(c.GetType() == typeof(CheckBoxTS))
					a.Add(c.Name+"/"+((CheckBoxTS)c).Checked.ToString());
				else if(c.GetType() == typeof(ComboBoxTS))
				{
					//if(((ComboBox)c).SelectedIndex >= 0)
					a.Add(c.Name+"/"+((ComboBoxTS)c).Text);
				}
				else if(c.GetType() == typeof(NumericUpDownTS))
					a.Add(c.Name+"/"+((NumericUpDownTS)c).Value.ToString());
				else if(c.GetType() == typeof(RadioButtonTS))
					a.Add(c.Name+"/"+((RadioButtonTS)c).Checked.ToString());
				else if(c.GetType() == typeof(TextBoxTS))
					a.Add(c.Name+"/"+((TextBoxTS)c).Text);
				else if(c.GetType() == typeof(TrackBarTS))
					a.Add(c.Name+"/"+((TrackBarTS)c).Value.ToString());
				else if(c.GetType() == typeof(ColorButton))
				{
					Color clr = ((ColorButton)c).Color;
					a.Add(c.Name+"/"+clr.R+"."+clr.G+"."+clr.B+"."+clr.A);
				}
#if(DEBUG)
				else if(c.GetType() == typeof(GroupBox) ||
					c.GetType() == typeof(CheckBoxTS) ||
					c.GetType() == typeof(ComboBox) ||
					c.GetType() == typeof(NumericUpDown) ||
					c.GetType() == typeof(RadioButton) ||
					c.GetType() == typeof(TextBox) ||
					c.GetType() == typeof(TrackBar))
					Debug.WriteLine(c.Name+" needs to be converted to a Thread Safe control.");
#endif
			}

			DB.SaveVars("Options", ref a);		// save the values to the DB
			saving = false;
		}

		public void GetOptions()
		{
			// Automatically restores all controls from the database in the
			// tab pages on this form of the following types: CheckBoxTS, ComboBox,
			// NumericUpDown, RadioButton, TextBox, and TrackBar (slider)

			// get list of live controls
			ArrayList temp = new ArrayList();		// list of all first level controls
			ControlList(this, ref temp);

			ArrayList checkbox_list = new ArrayList();
			ArrayList combobox_list = new ArrayList();
			ArrayList numericupdown_list = new ArrayList();
			ArrayList radiobutton_list = new ArrayList();
			ArrayList textbox_list = new ArrayList();
			ArrayList trackbar_list = new ArrayList();
			ArrayList colorbutton_list = new ArrayList();

			//ArrayList controls = new ArrayList();	// list of controls to restore
			foreach(Control c in temp)
			{
				if(c.GetType() == typeof(CheckBoxTS))			// the control is a CheckBoxTS
					checkbox_list.Add(c);
				else if(c.GetType() == typeof(ComboBoxTS))		// the control is a ComboBox
					combobox_list.Add(c);
				else if(c.GetType() == typeof(NumericUpDownTS))	// the control is a NumericUpDown
					numericupdown_list.Add(c);
				else if(c.GetType() == typeof(RadioButtonTS))	// the control is a RadioButton
					radiobutton_list.Add(c);
				else if(c.GetType() == typeof(TextBoxTS))		// the control is a TextBox
					textbox_list.Add(c);
				else if(c.GetType() == typeof(TrackBarTS))		// the control is a TrackBar (slider)
					trackbar_list.Add(c);
				else if(c.GetType() == typeof(ColorButton))
					colorbutton_list.Add(c);
			}
			temp.Clear();	// now that we have the controls we want, delete first list 

			ArrayList a = DB.GetVars("Options");						// Get the saved list of controls
			a.Sort();
			int num_controls = checkbox_list.Count + combobox_list.Count +
				numericupdown_list.Count + radiobutton_list.Count +
				textbox_list.Count + trackbar_list.Count +
				colorbutton_list.Count;

			if(a.Count < num_controls)		// some control values are not in the database
			{								// so set all of them to the defaults
				InitSetupTab();
				InitDisplayTab();
				InitDSPTab();
				InitOptionsTab();
				InitColoursTab();
				InitKeyboardTab();
			}

            // First go through and set RigType before all other controls...
            foreach (string s in a)				// string is in the format "name/value"
            {
                string[] vals = s.Split('/');
                if (vals.Length > 2)
                {
                    for (int i = 2; i < vals.Length; i++)
                        vals[1] += "/" + vals[i];
                }

                string name = vals[0];
                string val = vals[1];

                if (s.StartsWith("comboRigType/"))
                {
                    for (int i = 0; i < combobox_list.Count; i++)
                    {	// look through each control to find the matching name
                        ComboBoxTS c = (ComboBoxTS)combobox_list[i];
                        if (c.Name.Equals(name))		// name found
                        {
                            if (c.Items.Count > 0 && c.Items[0].GetType() == typeof(string))
                            {
                                c.Text = val;
                            }
                            else
                            {
                                foreach (object o in c.Items)
                                {
                                    if (o.ToString() == val)
                                        c.Text = val;	// restore value
                                }
                            }
                            i = combobox_list.Count + 1;
                        }
                        if (i == combobox_list.Count)
                            MessageBox.Show("Control not found: " + name);
                    }
                }
            }
			
			// restore saved values to the controls
			foreach(string s in a)				// string is in the format "name,value"
			{
				string[] vals = s.Split('/');
				if(vals.Length > 2)
				{
					for(int i=2; i<vals.Length; i++)
						vals[1] += "/"+vals[i];
				}

				string name = vals[0];
				string val = vals[1];

				if(s.StartsWith("chk"))			// control is a CheckBoxTS
				{
					for(int i=0; i<checkbox_list.Count; i++)
					{	// look through each control to find the matching name
						CheckBoxTS c = (CheckBoxTS)checkbox_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Checked = bool.Parse(val);	// restore value
							i = checkbox_list.Count+1;
						}
						if(i == checkbox_list.Count)
							MessageBox.Show("Control not found: "+name);
					}
				}
				else if(s.StartsWith("combo"))	// control is a ComboBox
				{
					for(int i=0; i<combobox_list.Count; i++)
					{	// look through each control to find the matching name
						ComboBoxTS c = (ComboBoxTS)combobox_list[i];
						if(c.Name.Equals(name))		// name found
						{
							if(c.Items.Count > 0 && c.Items[0].GetType() == typeof(string))
							{
								c.Text = val;
							}
							else
							{
								foreach(object o in c.Items)
								{
									if(o.ToString() == val)
										c.Text = val;	// restore value
								}
							}
							i = combobox_list.Count+1;
						}
						if(i == combobox_list.Count)
							MessageBox.Show("Control not found: "+name);
					}
				}
				else if(s.StartsWith("ud"))
				{
					for(int i=0; i<numericupdown_list.Count; i++)
					{	// look through each control to find the matching name
						NumericUpDownTS c = (NumericUpDownTS)numericupdown_list[i];
						if(c.Name.Equals(name))		// name found
						{
							decimal num = decimal.Parse(val);

							if(num > c.Maximum) num = c.Maximum;		// check endpoints
							else if(num < c.Minimum) num = c.Minimum;
							c.Value = num;			// restore value
							i = numericupdown_list.Count+1;
						}
						if(i == numericupdown_list.Count)
							MessageBox.Show("Control not found: "+name);	
					}
				}
				else if(s.StartsWith("rad"))
				{	// look through each control to find the matching name
					for(int i=0; i<radiobutton_list.Count; i++)
					{
						RadioButtonTS c = (RadioButtonTS)radiobutton_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Checked = bool.Parse(val);	// restore value
							i = radiobutton_list.Count+1;
						}
						if(i == radiobutton_list.Count)
							MessageBox.Show("Control not found: "+name);
					}
				}
				else if(s.StartsWith("txt"))
				{	// look through each control to find the matching name
					for(int i=0; i<textbox_list.Count; i++)
					{
						TextBoxTS c = (TextBoxTS)textbox_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Text = val;	// restore value
							i = textbox_list.Count+1;
						}
						if(i == textbox_list.Count)
							MessageBox.Show("Control not found: "+name);
					}
				}
				else if(s.StartsWith("tb"))
				{
					// look through each control to find the matching name
					for(int i=0; i<trackbar_list.Count; i++)
					{
						TrackBarTS c = (TrackBarTS)trackbar_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Value = Int32.Parse(val);
							i = trackbar_list.Count+1;
						}
						if(i == trackbar_list.Count)
							MessageBox.Show("Control not found: "+name);
					}
				}
				else if(s.StartsWith("clrbtn"))
				{
					string[] colors = val.Split('.');
					if(colors.Length == 4)
					{
						int R,G,B,A;
						R = Int32.Parse(colors[0]);
						G = Int32.Parse(colors[1]);
						B = Int32.Parse(colors[2]);
						A = Int32.Parse(colors[3]);

						for(int i=0; i<colorbutton_list.Count; i++)
						{
							ColorButton c = (ColorButton)colorbutton_list[i];
							if(c.Name.Equals(name))		// name found
							{
								c.Color = Color.FromArgb(A, R, G, B);
								i = colorbutton_list.Count+1;
							}
							if(i == colorbutton_list.Count)
								MessageBox.Show("Control not found: "+name);
						}
					}
				}
			}

			foreach(ColorButton c in colorbutton_list)
				c.Automatic = "";
		}

		private string KeyToString(Keys k)
		{
			if(!k.ToString().StartsWith("Oem"))
				return k.ToString();

			string s = "";
			switch(k)
			{
				case Keys.OemOpenBrackets:
					s = "[";
					break;
				case Keys.OemCloseBrackets:
					s = "]";
					break;
				case Keys.OemQuestion:
					s = "/";
					break;
				case Keys.OemPeriod:
					s = ".";
					break;
				case Keys.OemPipe:
					if((k & Keys.Shift) == 0)
						s = "\\";
					else s = "|";
					break;
			}
			return s;
		}

		private void SetupKeyMap()
		{
			KeyList.Add(Keys.None);
			KeyList.Add(Keys.A);
			KeyList.Add(Keys.B);
			KeyList.Add(Keys.C);
			KeyList.Add(Keys.D);
			KeyList.Add(Keys.E);
			KeyList.Add(Keys.F);
			KeyList.Add(Keys.G);
			KeyList.Add(Keys.H);
			KeyList.Add(Keys.I);
			KeyList.Add(Keys.J);
			KeyList.Add(Keys.K);
			KeyList.Add(Keys.L);
			KeyList.Add(Keys.M);
			KeyList.Add(Keys.N);
			KeyList.Add(Keys.O);
			KeyList.Add(Keys.P);
			KeyList.Add(Keys.Q);
			KeyList.Add(Keys.R);
			KeyList.Add(Keys.S);
			KeyList.Add(Keys.T);
			KeyList.Add(Keys.U);
			KeyList.Add(Keys.V);
			KeyList.Add(Keys.W);
			KeyList.Add(Keys.X);
			KeyList.Add(Keys.Y);
			KeyList.Add(Keys.Z);
			KeyList.Add(Keys.F1);
			KeyList.Add(Keys.F2);
			KeyList.Add(Keys.F3);
			KeyList.Add(Keys.F4);
			KeyList.Add(Keys.F5);
			KeyList.Add(Keys.F6);
			KeyList.Add(Keys.F7);
			KeyList.Add(Keys.F8);
			KeyList.Add(Keys.F9);
			KeyList.Add(Keys.F10);
			KeyList.Add(Keys.Insert);
			KeyList.Add(Keys.Delete);
			KeyList.Add(Keys.Home);
			KeyList.Add(Keys.End);
			KeyList.Add(Keys.PageUp);
			KeyList.Add(Keys.PageDown);
			KeyList.Add(Keys.Up);
			KeyList.Add(Keys.Down);
			KeyList.Add(Keys.Left);
			KeyList.Add(Keys.Right);
			KeyList.Add(Keys.OemOpenBrackets);
			KeyList.Add(Keys.OemCloseBrackets);
			KeyList.Add(Keys.OemPeriod);
			KeyList.Add(Keys.OemQuestion);
			//			KeyList.Add(Keys.OemSemicolon);
			//			KeyList.Add(Keys.OemQuotes);
			//			KeyList.Add(Keys.Oemcomma);
			//			KeyList.Add(Keys.OemPeriod);
			//			KeyList.Add(Keys.OemBackslash);
			//			KeyList.Add(Keys.OemQuestion);

			foreach(Control c in tpKeyboard.Controls)
			{
				if(c.GetType() == typeof(GroupBoxTS))
				{
					foreach(Control c2 in c.Controls)
					{
						if(c2.GetType() == typeof(ComboBoxTS))
						{
							ComboBoxTS combo = (ComboBoxTS)c2;
							combo.Items.Clear();
							foreach(Keys k in KeyList)
							{
								if(k.ToString().StartsWith("Oem"))
									combo.Items.Add(KeyToString(k));
								else
									combo.Items.Add(k.ToString());
							}
						}
					}
				}
				else if(c.GetType() == typeof(ComboBoxTS))
				{
					ComboBoxTS combo = (ComboBoxTS)c;
					combo.Items.Clear();
					foreach(Keys k in KeyList)
						combo.Items.Add(k.ToString());
				}
			}
		}

		private void ForceAllEvents()
		{
			EventArgs e = EventArgs.Empty;

			// General Tab
            comboFRSRegion_SelectedIndexChanged(this, e);			
            udDSPCWPitch_ValueChanged(this, e);

			// Audio Tab
			comboAudioDriver1_SelectedIndexChanged(this, e);
			comboAudioInput1_SelectedIndexChanged(this, e);
			comboAudioOutput1_SelectedIndexChanged(this, e);
			comboAudioSampleRate1_SelectedIndexChanged(this, e);
			udAudioLatency1_ValueChanged(this, e);
			chkAudioLatencyManual1_CheckedChanged(this, e);

			// Display Tab
			udDisplayGridMax_ValueChanged(this, e);
			udDisplayGridMin_ValueChanged(this, e);
			udDisplayGridStep_ValueChanged(this, e);
			udDisplayFPS_ValueChanged(this, e);
			udDisplayMeterDelay_ValueChanged(this, e);
			udDisplayPeakText_ValueChanged(this, e);
			udDisplayAVGTime_ValueChanged(this, e);
			udDisplayWaterfallLowLevel_ValueChanged(this, e);
			udDisplayWaterfallHighLevel_ValueChanged(this, e);
			udDisplayMultiPeakHoldTime_ValueChanged(this, e);

			// DSP Tab
			udLMSANF_ValueChanged(this, e);
			udLMSNR_ValueChanged(this, e);
			udDSPAGCFixedGaindB_ValueChanged(this, e);
			udDSPAGCMaxGaindB_ValueChanged(this, e);
			udDSPNB_ValueChanged(this, e);
			udDSPNB2_ValueChanged(this, e);
            chkLevelFades_CheckedChanged(this, e);
            radLSBUSB_CheckedChanged(this, e);
            radLSB_CheckedChanged(this, e);
            radUSB_CheckedChanged(this, e);
			comboDSPWindow_SelectedIndexChanged(this, e);

			// Keyboard Tab
			comboKBTuneUp1_SelectedIndexChanged(this, e);
			comboKBTuneUp2_SelectedIndexChanged(this, e);
			comboKBTuneUp3_SelectedIndexChanged(this, e);
			comboKBTuneUp4_SelectedIndexChanged(this, e);
			comboKBTuneUp5_SelectedIndexChanged(this, e);
			comboKBTuneUp6_SelectedIndexChanged(this, e);
			comboKBTuneDown1_SelectedIndexChanged(this, e);
			comboKBTuneDown2_SelectedIndexChanged(this, e);
			comboKBTuneDown3_SelectedIndexChanged(this, e);
			comboKBTuneDown4_SelectedIndexChanged(this, e);
			comboKBTuneDown5_SelectedIndexChanged(this, e);
			comboKBTuneDown6_SelectedIndexChanged(this, e);
			comboKBBandUp_SelectedIndexChanged(this, e);
			comboKBBandDown_SelectedIndexChanged(this, e);
			comboKBFilterUp_SelectedIndexChanged(this, e);
			comboKBFilterDown_SelectedIndexChanged(this, e);
			comboKBModeUp_SelectedIndexChanged(this, e);
			comboKBModeDown_SelectedIndexChanged(this, e);
            
			// Appearance Tab
			clrbtnBtnSel_Changed(this, e);
			clrbtnVFODark_Changed(this, e);
			clrbtnVFOLight_Changed(this, e);
			clrbtnPeakText_Changed(this, e);
			clrbtnBackground_Changed(this, e);
			clrbtnGrid_Changed(this, e);
			clrbtnZeroLine_Changed(this, e);
			clrbtnFilter_Changed(this, e);
			clrbtnText_Changed(this, e);
			clrbtnDataLine_Changed(this, e);
			udDisplayLineWidth_ValueChanged(this, e);
			clrbtnMeterLeft_Changed(this, e);
			clrbtnMeterRight_Changed(this, e);
        }

        public void UpdateLevels()
        {
            udDisplayWaterfallLowLevel.Value = (decimal)Display.WaterfallLowThreshold;
            udDisplayWaterfallHighLevel.Value = (decimal)Display.WaterfallHighThreshold;
            udDisplayGridMin.Value = (decimal)Display.SpectrumGridMin;
            udDisplayGridMax.Value = (decimal)Display.SpectrumGridMax;
        }

		public void logGeneral(string msg)
		{
			if (!this.checkBoxGeneral.Checked)
				return;

			if (this.tbGeneral.Text.Length > 0)
				msg = "\r\n" + msg;

			if (this.tbGeneral.Lines.Length == this.maxLogLines)
				tbGeneral.Text = tbGeneral.Text.Substring(this.tbGeneral.GetFirstCharIndexFromLine(1));

			this.tbGeneral.AppendText(msg);

			if (this.tbGeneral.Text.Length - msg.Length + 2 >= 0)
			{
				this.tbGeneral.SelectionStart = this.tbGeneral.Text.Length - msg.Length + 2;
				this.tbGeneral.ScrollToCaret();
			}
		}

		public void logOutgoingCAT(string msg)
		{
			if (this.checkBoxGeneral.Checked && this.chkIncludeCATLogging.Checked)
				this.logGeneral(msg);

			if (!this.checkBoxOutgoingCAT.Checked)
				return;

			// Strip off the directional text since we don't need it
/*
			int idx = msg.IndexOf(' ');
			if (idx != -1)
				msg = msg.Substring(idx + 1);
*/

			if (this.tbOutgoingCAT.Text.Length > 0)
				msg = "\r\n" + msg;

			if (this.tbOutgoingCAT.Lines.Length == this.maxLogLines)
				tbOutgoingCAT.Text = tbOutgoingCAT.Text.Substring(this.tbOutgoingCAT.GetFirstCharIndexFromLine(1));

			this.tbOutgoingCAT.AppendText(msg);

			if (this.tbOutgoingCAT.Text.Length - msg.Length + 2 >= 0)
			{
				this.tbOutgoingCAT.SelectionStart = this.tbOutgoingCAT.Text.Length - msg.Length + 2;
				this.tbOutgoingCAT.ScrollToCaret();
			}
		}

		public void logIncomingCAT(string msg)
		{
			if (this.checkBoxGeneral.Checked && this.chkIncludeCATLogging.Checked)
				this.logGeneral(msg);

			if (!this.checkBoxIncomingCAT.Checked)
				return;

			// Strip off the directional text since we don't need it
/*
			int idx = msg.IndexOf(' ');
			if (idx != -1)
				msg = msg.Substring(idx + 1);
*/

			if (this.tbIncomingCAT.Text.Length > 0)
				msg = "\r\n" + msg;

			if (this.tbIncomingCAT.Lines.Length == this.maxLogLines)
				tbIncomingCAT.Text = tbIncomingCAT.Text.Substring(this.tbIncomingCAT.GetFirstCharIndexFromLine(1));

			this.tbIncomingCAT.AppendText(msg);

			if (this.tbIncomingCAT.Text.Length - msg.Length + 2 >= 0)
			{
				this.tbIncomingCAT.SelectionStart = this.tbIncomingCAT.Text.Length - msg.Length + 2;
				this.tbIncomingCAT.ScrollToCaret();
			}
		}

		#endregion

		#region Properties

		public int AGCMaxGain
		{
			get
			{
				if(udDSPAGCMaxGaindB != null) return (int)udDSPAGCMaxGaindB.Value;
				else return -1;
			}
			set
			{
				if(udDSPAGCMaxGaindB != null) udDSPAGCMaxGaindB.Value = value;
			}
		}

		public int AGCFixedGain
		{
			get
			{
				if(udDSPAGCFixedGaindB != null) return (int)udDSPAGCFixedGaindB.Value;
				else return -1;
			}
			set
			{
				if(udDSPAGCFixedGaindB != null) udDSPAGCFixedGaindB.Value = value;
			}
		}

        public int AGCHangThreshold
        {
            set
            {
                if (tbDSPAGCHangThreshold != null)
                {
                    tbDSPAGCHangThreshold.Value = value;
                    // tbDSPAGCHangThreshold_Scroll(this, EventArgs.Empty);
                }

            }
        }

        public int SetAGCHangThres
        {
            set
            {
                if (tbDSPAGCHangThreshold != null)
                {
                    if (value > tbDSPAGCHangThreshold.Maximum) value = (int)tbDSPAGCHangThreshold.Maximum;
                    if (value < tbDSPAGCHangThreshold.Minimum) value = (int)tbDSPAGCHangThreshold.Minimum;

                    if (tbDSPAGCHangThreshold.Value == 0)
                    {
                        tbDSPAGCHangThreshold.Value = value + 1;
                        tbDSPAGCHangThreshold_Scroll(this, EventArgs.Empty);
                        tbDSPAGCHangThreshold.Value = tbDSPAGCHangThreshold.Value - 1;
                        tbDSPAGCHangThreshold_Scroll(this, EventArgs.Empty);
                    }
                    else
                    {
                        tbDSPAGCHangThreshold.Value = value - 1;
                        tbDSPAGCHangThreshold_Scroll(this, EventArgs.Empty);
                        tbDSPAGCHangThreshold.Value = tbDSPAGCHangThreshold.Value + 1;
                        tbDSPAGCHangThreshold_Scroll(this, EventArgs.Empty);
                    }
                }
            }
        }

		public int RXAGCAttack
		{
			get
			{
				if(udDSPAGCAttack != null) return (int)udDSPAGCAttack.Value;
				else return 0;
			}
			set
			{
				if(udDSPAGCAttack != null) udDSPAGCAttack.Value = value;
			}
		}

		public int RXAGCHang
		{
			get 
			{
				if(udDSPAGCHangTime != null) return (int)udDSPAGCHangTime.Value;
				else return 0;
			}
			set
			{
				if(udDSPAGCHangTime != null) udDSPAGCHangTime.Value = value;
			}
		}

		public int RXAGCDecay
		{
			get 
			{
				if(udDSPAGCDecay != null) return (int)udDSPAGCDecay.Value;
				else return 0;
			}
			set
			{
				if(udDSPAGCDecay != null) udDSPAGCDecay.Value = value;
			}
		}

		public bool CustomRXAGCEnabled
		{
			set
			{
				udDSPAGCAttack.Enabled = value;
				udDSPAGCDecay.Enabled = value;
				udDSPAGCHangTime.Enabled = value;

				if(value)
				{
					udDSPAGCAttack_ValueChanged(this, EventArgs.Empty);
					udDSPAGCDecay_ValueChanged(this, EventArgs.Empty);
					udDSPAGCHangTime_ValueChanged(this, EventArgs.Empty);
				}
			}
		}

        private float display_contrast = 1.0f;
        public float DisplayContrast
        {
            get { return display_contrast; }

            set { display_contrast = value; }
        }

		public bool DirectX
		{
			set
			{
				if(value)
				{
					if(!comboDisplayDriver.Items.Contains("DirectX"))
						comboDisplayDriver.Items.Add("DirectX");
				}
				else
				{
					if(comboDisplayDriver.Items.Contains("DirectX"))
					{
						comboDisplayDriver.Items.Remove("DirectX");
						if(comboDisplayDriver.SelectedIndex < 0)
							comboDisplayDriver.SelectedIndex = 0;
					}
				}
			}
		}

        public bool VACEnable
        {
            get { return chkAudioEnableVAC.Checked; }
            set { chkAudioEnableVAC.Checked = value; }
        }

        public bool DCBlock
        {
            set { console.radio.GetDSPRX(0, 0).DCBlock = value; }
        }

		#endregion

		#region Input Tab Event Handlers

        private void comboInputDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboInputDevice.Text)
            {
                case "Sound Card": // sound card
                    btnConfigureDevice.Visible = false;
                    lblSampleOffset.Visible = true;
                    udSampleOffset.Visible = true;
                    chkDCBlock.Visible = true;
                    break;
                case "FUNcube Dongle Pro+": // FCDPP
                    btnConfigureDevice.Visible = true;
                    StopInputStuff();
                    lblSampleOffset.Visible = false;
                    udSampleOffset.Visible = false;
                    chkDCBlock.Visible = true;
                    chkDCBlock.Checked = true;
                    break;

            }
        }

        private void btnSetLevel_Click(object sender, EventArgs e)
        {
            if (btnSetLevel.ForeColor == SystemColors.ControlText)
            {
                btnSetLevel.ForeColor = Color.Red;
                btnSetLevel.Text = "Set Display";
                console.SpectrumLevelSet = true;
            }
            /*else if (btnSetLevel.Text == "Set Display")
            {
                btnSetLevel.Text = "Set Meter";
                console.SpectrumLevelSet = false;
                console.MeterLevelSet = true;
            }*/
            else
            {
                btnSetLevel.ForeColor = SystemColors.ControlText;
                btnSetLevel.Text = "Set Level";
                // console.MeterLevelSet = false;
                console.SpectrumLevelSet = false;
            }
        }

        private void btnConfigureDevice_Click(object sender, EventArgs e)
        {
            console.WBIRsuspend(true);
            if (comboInputDevice.Text == "FUNcube Dongle Pro+")
            {
                if (btnConfigureDevice.ForeColor == SystemColors.ControlText)
                {
                    if (!FCDppForm.SetBiasTeeState(false))
                    {
                        MessageBox.Show(" No FUNcube Dongle Pro Plus found.\n " +
                                                "Shut down NaP3, connect one, start NaP3 again,\nset the Device and the Input to the FUNCube.",
                                                "Whoops!",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);
                    }
                    else
                    {
                        if (fcdpp == null || fcdpp.IsDisposed)
                            fcdpp = new FCDppForm(this, console);
                        fcdpp.Show();
                        fcdpp.Focus();
                        btnConfigureDevice.ForeColor = Color.Red;

                    }
                }
                else if (btnConfigureDevice.ForeColor == Color.Red)
                {
                    if (fcdpp != null)
                        fcdpp.Hide();
                    StopInputStuff();
                    btnConfigureDevice.ForeColor = SystemColors.ControlText;
                }
            }
            console.WBIRsuspend(false);
        }

		private void comboAudioDriver1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			if(comboAudioDriver1.SelectedIndex < 0) return;

			int old_host = Audio.Host1;
			int new_host = ((PADeviceInfo)comboAudioDriver1.SelectedItem).Index;
			bool power = console.PowerOn;

            if (power && old_host != new_host)
			{
				console.PowerOn = false;
				Thread.Sleep(100);
			}
			console.AudioDriverIndex1 = new_host;
			Audio.Host1 = new_host;
			GetDevices1();
			if(comboAudioInput1.Items.Count != 0)
				comboAudioInput1.SelectedIndex = 0;
			if(comboAudioOutput1.Items.Count != 0)
				comboAudioOutput1.SelectedIndex = 0;
            if (power && old_host != new_host)
            {
                console.PowerOn = true;
            }

            if (!chkAudioLatencyManual1.Checked)
            {
                if (comboAudioDriver1.Text == "MME" || comboAudioDriver1.Text == "DirectSound")
                    udAudioLatency1.Value = 25;
                //Audio.Latency1 = 100;
                else
                    //Audio.Latency1 = 0;
                    udAudioLatency1.Value = 10;
            }
        }

		private void comboAudioInput1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
            if (comboAudioInput1.SelectedIndex < 0) return;

			int old_input = Audio.Input1;
			int new_input = ((PADeviceInfo)comboAudioInput1.SelectedItem).Index;
			bool power = console.PowerOn;

			if(power && old_input != new_input)
			{
                console.PowerOn = false;
				Thread.Sleep(100);
			}

			console.AudioInputIndex1 = new_input;
			Audio.Input1 = new_input;

            if (power && old_input != new_input)
            {
                console.PowerOn = true;
            }
        }

		private void comboAudioOutput1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			if(comboAudioOutput1.SelectedIndex < 0) return;

			int old_output = Audio.Output1;
			int new_output = ((PADeviceInfo)comboAudioOutput1.SelectedItem).Index;
			bool power = console.PowerOn;

			if(power && new_output != old_output)
			{
                console.PowerOn = false;
				Thread.Sleep(100);
			}

			console.AudioOutputIndex1 = new_output;
			Audio.Output1 = new_output;

            if (power && new_output != old_output)
            {
                console.PowerOn = true;
            }
		}

		private void comboAudioSampleRate1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
            if (comboAudioSampleRate1.SelectedIndex < 0) return;

			int old_rate = console.SampleRate;
			int new_rate = Int32.Parse(comboAudioSampleRate1.Text);

			bool power = console.PowerOn;

			if(power && new_rate != old_rate)
			{
				console.PowerOn = false;
				Thread.Sleep(100);
			}

			console.SampleRate = new_rate;

			Display.DrawBackground();
			    
			if(!initializing)
			{       
                RadioDSP.SyncStatic();       
				
				for(int j=0; j<2; j++)
				{
					RadioDSPRX dsp_rx = console.radio.GetDSPRX(0, j);
					dsp_rx.Update = false;
					dsp_rx.Force = true;
					dsp_rx.Update = true;
					dsp_rx.Force = false;
				}
			}

			if(power && new_rate != old_rate)
			{
				console.PowerOn = true;		
			}
        }

        private void udSampleOffset_ValueChanged(object sender, EventArgs e)
        {
            DttSP.SetRingBufferOffset(0, (int)udSampleOffset.Value);
        }

		private void udAudioLatency1_ValueChanged(object sender, System.EventArgs e)
		{
			bool power = console.PowerOn;
            if (power)
			{
				console.PowerOn = false;
				Thread.Sleep(100);
			}

			Audio.Latency1 = (int)udAudioLatency1.Value;
			
			if(power) console.PowerOn = true;
        }

		private void chkAudioLatencyManual1_CheckedChanged(object sender, System.EventArgs e)
		{
			bool power = console.PowerOn;
            if (power)
			{
				console.PowerOn = false;
				Thread.Sleep(50);
			}
			Audio.Latency1 = (int)udAudioLatency1.Value;

			udAudioLatency1.Enabled = chkAudioLatencyManual1.Checked;

            if (!chkAudioLatencyManual1.Checked)
            {
                if (comboAudioDriver1.Text == "MME" || comboAudioDriver1.Text == "DirectSound")
                    Audio.Latency1 = 25;
                else Audio.Latency1 = 10;
            }

			if(power) console.PowerOn = true;
        }

		private void chkAudioSwap_CheckedChanged(object sender, System.EventArgs e)
		{
            Audio.SwapChannels = chkAudioSwap.Checked;
        }

        private void chkDCBlock_CheckedChanged(object sender, EventArgs e)
        {
            console.radio.GetDSPRX(0, 0).DCBlock = chkDCBlock.Checked;
        }

        private void comboAudioChannels1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* if (comboAudioChannels1.SelectedIndex < 0) return;

            int old_chan = Audio.NumChannels;
            int new_chan = Int32.Parse(comboAudioChannels1.Text);
            bool power = console.PowerOn;

            if (power && chkEnableVAC.Checked && old_chan != new_chan)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            //console.NumChannels = new_chan;
            Audio.NumChannels = new_chan;

            //RadioDSP.SetThreadNumber((uint)new_chan/2);
            if (power && chkEnableVAC.Checked && old_chan != new_chan)
                console.PowerOn = true; */
        }

        private void chkVACStereo_CheckedChanged(object sender, EventArgs e)
        {
            bool power = console.PowerOn;
            if (power && console.VACEnabled)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

             //console.SecondSoundCardStereo = chkVACStereo.Checked;

            if (power && console.VACEnabled)
                console.PowerOn = true;
        }

        public void StopInputStuff()
        {
            btnSetLevel.ForeColor = SystemColors.ControlText;
            btnConfigureDevice.ForeColor = SystemColors.ControlText;
            if (fcdpp != null)
                fcdpp.Hide();
        }

		#endregion

        #region Rig Tab Event Handlers

        private void comboRigType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool power_on = this.console.PowerOn;

            if ((this.console.PowerOn && this.comboRigType.Text.CompareTo(this.console.RigType) != 0))
            {
                DialogResult dr = MessageBox.Show("NaP3 will be turned off and on again to set the rig.\n\n" +
                    "If this is a temporary rig change, you may want to save your existing database." +
                    "Different rigs using the same database can have unwelcome effects.\n\n" +
                    "Would you like to set your rig now?",
                    "Change Rigs?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.No)
                {
                    this.comboRigType.Text = this.console.RigType;
                    return;
                }
                else
                {
                    this.console.PowerOn = false;
                }
            }

            this.console.RigType = this.comboRigType.Text;
            if (this.console.RigType == "Elecraft K3")
                grpIFOffsets.Visible = false;
            else
                grpIFOffsets.Visible = true;

            this.console.updateConsoleTitle();
            
            if (!initializing)
                this.console.SetRigPanels(this.comboRigType.Text);

            if (this.rigHW.hasSerialConnection())
            {
                this.grpRigSerialBox.Enabled = true;
                this.udRigPollingInterval.Enabled = true;
                this.udRigTuningPollingInterval.Enabled = true;
                this.udRigTuningCATInterval.Enabled = true;
                this.chkRigPollVFOB.Enabled = true;
                this.chkRigPollIFFreq.Enabled = true;

                this.comboRigBaud.Text = this.rigHW.defaultBaudRate().ToString();

                if (this.console.K3 || this.console.KX3 || this.console.K2 || this.console.Orion)
                    this.console.RigCOMStopBits = StopBits.One;
                else
                    this.console.RigCOMStopBits = StopBits.Two;

                this.chkRigPollVFOB.Checked = this.rigHW.needsPollVFOB();

                if (this.rigHW.supportsIFFreq())
                {
                    this.chkRigPollIFFreq.Enabled = true;
                    this.chkRigPollIFFreq.Checked = true;
                }
                else
                {
                    this.chkRigPollIFFreq.Enabled = false;
                    this.chkRigPollIFFreq.Checked = false;
                }

                if (this.rigHW.supportsFilterWidth())
                {
                    this.chkRigPollFilterWidth.Enabled = true;
                    this.chkRigPollFilterWidth.Checked = true;
                }
                else
                {
                    this.chkRigPollFilterWidth.Enabled = false;
                    this.chkRigPollFilterWidth.Checked = false;
                }

                if (this.rigHW.supportsFilterShift())
                {
                    this.chkRigPollFilterShift.Enabled = true;
                    this.chkRigPollFilterShift.Checked = true;
                }
                else
                {
                    this.chkRigPollFilterShift.Enabled = false;
                    this.chkRigPollFilterShift.Checked = false;
                }
            }
            else
            {
                this.grpRigSerialBox.Enabled = false;
                this.udRigPollingInterval.Enabled = false;
                this.udRigTuningPollingInterval.Enabled = false;
                this.udRigTuningCATInterval.Enabled = false;
                this.chkRigPollVFOB.Enabled = false;
                this.chkRigPollIFFreq.Enabled = false;
                this.chkRigPollVFOB.Checked = false;
                this.chkRigPollIFFreq.Checked = false;
            }
            /*
            if (this.rigHW.iqSwapFreq() == -1)
            {
                this.console.SWAPIQ = false;
            }
            else
            {
                this.console.SwapIQFreq = this.rigHW.iqSwapFreq();
                this.console.SWAPIQ = true;
            }
            */
            this.console.SwapIQFreq = this.rigHW.iqSwapFreq();      // +ve for K3
            this.console.SWAPIQ = (this.rigHW.iqSwapFreq() > 0);    // true for K3

            // :NOTE: Since console.MinFreq and console.MaxFreq are not part
            //        of IF-Stage, they are initialized with different values.
            //        We will just force them to be reinitialized here.
            this.udMinFrequency.Value = (decimal)this.rigHW.minFreq();
            this.console.MinFreq = this.rigHW.minFreq();
            this.udMaxFrequency.Value = (decimal)this.rigHW.maxFreq();
            this.console.MaxFreq = this.rigHW.maxFreq();

            this.udIFCWL.Enabled = this.rigHW.hasCWL();
            this.udIFCWU.Enabled = this.rigHW.hasCWU();
            this.udIFFSKL.Enabled = this.rigHW.hasFSKL();
            this.udIFFSKU.Enabled = this.rigHW.hasFSKU();
            this.udIFPKTL.Enabled = this.rigHW.hasPKTL();
            this.udIFPKTU.Enabled = this.rigHW.hasPKTU();

            Thread.Sleep(100);
            if (!initializing && power_on)
                this.console.PowerOn = true;
        }

        private void comboRigPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            if (this.console.PowerOn && this.comboRigPort.Text.Substring(3).CompareTo(this.console.RigCOMPort.ToString()) != 0)
            {
                DialogResult dr = MessageBox.Show("NaP3 must be powered off to change this setting.\n" +
                    "Would you like to power it off, now?",
                    "Power off NaP3?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.No)
                {
                    this.comboRigPort.Text = "COM" + this.console.RigCOMPort.ToString();
                    return;
                }
                else
                {
                    this.console.menuPower.Text = "      RUN       ";
                    this.console.PowerOn = false;
                }
            }

            if (this.comboRigPort.Text.StartsWith("COM"))
                this.console.RigCOMPort = Int32.Parse(this.comboRigPort.Text.Substring(3));
        }

        private void comboRigBaud_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;
            string baud = this.comboRigBaud.Text;

            if (this.console.PowerOn && (this.console.CAToff || baud.CompareTo(this.console.RigCOMBaudRate.ToString()) != 0))
            {
                DialogResult dr = MessageBox.Show("NaP3 must be powered off to change this setting.\n" +
                    "Would you like to power it off, now?",
                    "Power off NaP3?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.No)
                {
                    if (this.console.CAToff)
                        baud = "OFF";
                    else
                        baud = this.console.RigCOMBaudRate.ToString();
                    return;
                }
                else
                {
                    this.console.menuPower.Text = "      RUN       ";
                    this.console.PowerOn = false;
                }
            }

            if (this.comboRigBaud.SelectedIndex > 0) // not OFF
            {
                this.console.RigCOMBaudRate = Int32.Parse(baud);
                Thread.Sleep(10);
                this.console.CAToff = false;
            }
            else
                this.console.CAToff = true;
        }

        private void udIFLSB_ValueChanged(object sender, System.EventArgs e)
        {
            console.IFLSB = (double)udIFLSB.Value * 1e-6;
        }

        private void udIFUSB_ValueChanged(object sender, System.EventArgs e)
        {
            console.IFUSB = (double)udIFUSB.Value * 1e-6;
        }

        private void udIFCWL_ValueChanged(object sender, EventArgs e)
        {
            console.IFCWL = (double)udIFCWL.Value * 1e-6;
        }

        private void udIFCWU_ValueChanged(object sender, EventArgs e)
        {
            console.IFCWU = (double)udIFCWU.Value * 1e-6;
        }

        private void udIFAM_ValueChanged(object sender, System.EventArgs e)
        {
            console.IFAM = (double)udIFAM.Value * 1e-6;
        }

        private void udIFFM_ValueChanged(object sender, System.EventArgs e)
        {
            console.IFFM = (double)udIFFM.Value * 1e-6;
        }

        private void udIFFSKL_ValueChanged(object sender, EventArgs e)
        {
            console.IFFSKL = (double)udIFFSKL.Value * 1e-6;
        }

        private void udIFFSKU_ValueChanged(object sender, EventArgs e)
        {
            console.IFFSKU = (double)udIFFSKU.Value * 1e-6;
        }

        private void udIFPKTL_ValueChanged(object sender, EventArgs e)
        {
            console.IFPKTL = (double)udIFPKTL.Value * 1e-6;
        }

        private void udIFPKTU_ValueChanged(object sender, EventArgs e)
        {
            console.IFPKTU = (double)udIFPKTU.Value * 1e-6;
        }

        private void udRigPollingInterval_ValueChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            // Force RigTuningCATInterval down if we go under its value.
            if ((int)this.udRigPollingInterval.Value < (int)this.udRigTuningCATInterval.Value)
                this.udRigTuningCATInterval.Value = this.udRigPollingInterval.Value;

            this.console.RigPollingInterval = (int)this.udRigPollingInterval.Value;
        }

        private void udRigTuningPollingInterval_ValueChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigTuningPollingInterval = (int)this.udRigTuningPollingInterval.Value;
        }

        private void udRigTuningCATInterval_ValueChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            // Can't be more than the polling interval.
            if ((int)this.udRigTuningCATInterval.Value > (int)this.udRigPollingInterval.Value)
                this.udRigPollingInterval.Value = this.udRigTuningCATInterval.Value;

            this.console.RigTuningCATInterval = (int)this.udRigTuningCATInterval.Value;
        }

        private void udRigPollingLockoutTime_ValueChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigPollingLockoutTime = (int)this.udRigPollingLockoutTime.Value;
        }

        private void chkRigPollVFOB_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigPollVFOB = this.chkRigPollVFOB.Checked;
        }

        private void chkRigPollIFFreq_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigPollIFFreq = this.chkRigPollIFFreq.Checked;
        }

        private void chkRigPollFilterWidth_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigPollFilterWidth = this.chkRigPollFilterWidth.Checked;
        }

        private void chkRigPollFilterShift_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rigHW == null)
                return;

            this.console.RigPollFilterShift = this.chkRigPollFilterShift.Checked;
        }

        private void udIFGlobalOffset_ValueChanged(object sender, EventArgs e)
        {
            console.globalIFOffset = (double)udIFGlobalOffset.Value * 1e-6;
        }

        private void udMinFrequency_ValueChanged(object sender, EventArgs e)
        {
            this.console.MinFreq = (double)this.udMinFrequency.Value;
        }

        private void udMaxFrequency_ValueChanged(object sender, EventArgs e)
        {
            this.console.MaxFreq = (double)this.udMaxFrequency.Value;
        }

        #endregion IF Frequencies Tab Event Handlers

		#region Options Tab Event Handlers

        private void udDSPCWPitch_ValueChanged(object sender, EventArgs e)
        {
            console.CWPitch = (int)udDSPCWPitch.Value;
        }

        private void comboTonePairs_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboTonePairs.Text)
            {
                case "  915/1085":
                    console.TonePair = 1000;    // centre freq of pair
                    break;
                case "1275/1445":
                    console.TonePair = 1360;
                    break;
                case "1445/1615":
                    console.TonePair = 1530;
                    break;
                case "2125/2295":
                    console.TonePair = 2210;
                    break;
            }
        }

		private void chkOptQuickQSY_CheckedChanged(object sender, System.EventArgs e)
		{
			console.QuickQSY = chkOptQuickQSY.Checked;
		}

		private void chkOptAlwaysOnTop_CheckedChanged(object sender, System.EventArgs e)
		{
			console.AlwaysOnTop = chkOptAlwaysOnTop.Checked;
		}

		private void udOptClickTuneOffsetDIGL_ValueChanged(object sender, System.EventArgs e)
		{
			console.DIGLClickTuneOffset = (int)udOptClickTuneOffsetDIGL.Value;
		}

		private void udOptClickTuneOffsetDIGU_ValueChanged(object sender, System.EventArgs e)
		{
			console.DIGUClickTuneOffset = (int)udOptClickTuneOffsetDIGU.Value;
		}

		private void chkOptEnableKBShortcuts_CheckedChanged(object sender, System.EventArgs e)
		{
			console.EnableKBShortcuts = chkOptEnableKBShortcuts.Checked;
			chkOptQuickQSY.Enabled = chkOptEnableKBShortcuts.Checked;
		}

        private void chkDisableToolTips_CheckedChanged(object sender, System.EventArgs e)
        {
            toolTip1.Active = !chkDisableToolTips.Checked;
            console.DisableToolTips = chkDisableToolTips.Checked;
        }

        private void chkSnapClickTune_CheckedChanged(object sender, System.EventArgs e)
        {
            console.SnapToClickTuning = chkSnapClickTune.Checked;
        }

        private void chkMouseTuneStep_CheckedChanged(object sender, System.EventArgs e)
        {
        }

        private void chkWheelTuneVFOB_CheckedChanged(object sender, EventArgs e)
        {
            console.WheelTunesVFOB = chkWheelTuneVFOB.Checked;
        }

        private void chkWaterfall_CheckedChanged(object sender, EventArgs e)
        {
            console.MarkWaterfall = chkWaterfall.Checked;
            console.MarkSequence = chkWaterfall.Checked;
        }

        private void chkClickTuneFilter_CheckedChanged(object sender, EventArgs e)
        {
            console.ClickTuneFilter = chkClickTuneFilter.Checked;
            Display.ClickTuneFilter = chkClickTuneFilter.Checked;
        }

        private void chkShowCTHLine_CheckedChanged(object sender, EventArgs e)
        {
            Display.ShowCTHLine = chkShowCTHLine.Checked;
        }

        private void chkStackModes_CheckedChanged(object sender, EventArgs e)
        {
            console.StackModes = chkStackModes.Checked;
        }

        private void chkStackFilters_CheckedChanged(object sender, EventArgs e)
        {
            console.StackFilters = chkStackFilters.Checked;
        }

        private void chkCombinedDisplays_CheckedChanged(object sender, EventArgs e)
        {
            console.CombinedDisplays = chkCombinedDisplays.Checked;
        }

		#endregion

		#region Display Tab Event Handlers
		// ======================================================
		// Display Tab Event Handlers
		// ======================================================

        private void comboFRSRegion_SelectedIndexChanged(object sender, EventArgs e) //w5wc
        {
            if (comboFRSRegion.Text == "") return;

            FRSRegion region = console.CurrentRegion;
            switch (comboFRSRegion.Text)
            {
                case "Region 1":
                    region = FRSRegion.Region1;
                    break;
                case "Region 2":
                    region = FRSRegion.Region2;
                    break;
                case "Region 3":
                    region = FRSRegion.Region3;
                    break;
                case "Broadcast":
                    region = FRSRegion.SWB;
                    break;
            }
            console.CurrentRegion = region;

            //if (!console.initializing) DB.UpdateRegion(console.CurrentRegion);
        }

		private void udDisplayFPS_ValueChanged(object sender, System.EventArgs e)
		{
			console.DisplayFPS = (int)udDisplayFPS.Value;
			udDisplayAVGTime_ValueChanged(this, EventArgs.Empty);
		}

        private void udDisplayGridMax_ValueChanged(object sender, EventArgs e)
        {
            if (udDisplayGridMax.Value <= udDisplayGridMin.Value)
                udDisplayGridMax.Value = udDisplayGridMin.Value + 10;
            Display.SpectrumGridMax = (int)udDisplayGridMax.Value;
            this.console.display_levels_table[(int)this.console.RX1Band][1] = Display.SpectrumGridMax;
        }

        private void udDisplayGridMin_ValueChanged(object sender, EventArgs e)
        {
            if (udDisplayGridMin.Value >= udDisplayGridMax.Value)
                udDisplayGridMin.Value = udDisplayGridMax.Value - 10;
            Display.SpectrumGridMin = (int)udDisplayGridMin.Value;
            this.console.display_levels_table[(int)this.console.RX1Band][0] = Display.SpectrumGridMin;
        }

		private void udDisplayGridStep_ValueChanged(object sender, System.EventArgs e)
		{
			Display.SpectrumGridStep = (int)udDisplayGridStep.Value;
		}

		private void comboDisplayLabelAlign_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			switch(comboDisplayLabelAlign.Text)
			{
				case "Left":
					Display.DisplayLabelAlign = DisplayLabelAlignment.LEFT;
					break;
				case "Cntr":
					Display.DisplayLabelAlign = DisplayLabelAlignment.CENTER;
					break;
				case "Right":
					Display.DisplayLabelAlign = DisplayLabelAlignment.RIGHT;
					break;
				case "Auto":
					Display.DisplayLabelAlign = DisplayLabelAlignment.AUTO;
					break;
				case "Off":
					Display.DisplayLabelAlign = DisplayLabelAlignment.OFF;
					break;
				default:
					Display.DisplayLabelAlign = DisplayLabelAlignment.LEFT;
					break;
			}
		}

		private void udDisplayAVGTime_ValueChanged(object sender, System.EventArgs e)
		{
			double display_time = 1/(double)udDisplayFPS.Value;
			int buffersToAvg = (int)((float)udDisplayAVGTime.Value * 0.001 / display_time);
			Display.DisplayAvgBlocks = (int)Math.Max(2, buffersToAvg);
		}

		private void udDisplayMeterDelay_ValueChanged(object sender, System.EventArgs e)
		{
			console.MeterDelay = (int)udDisplayMeterDelay.Value;
		}

		private void udDisplayPeakText_ValueChanged(object sender, System.EventArgs e)
		{
			console.PeakTextDelay = (int)udDisplayPeakText.Value;
		}

		private void udDisplayCPUMeter_ValueChanged(object sender, System.EventArgs e)
		{
		}

		private void udDisplayMultiPeakHoldTime_ValueChanged(object sender, System.EventArgs e)
		{
			console.MultimeterPeakHoldTime = (int)udDisplayMultiPeakHoldTime.Value;
		}

		private void udDisplayScopeTime_ValueChanged(object sender, System.EventArgs e)
		{
			//console.ScopeTime = (int)udDisplayScopeTime.Value;
			int samples = (int)((double)udDisplayScopeTime.Value*console.SampleRate/1000000.0);
			//Debug.WriteLine("sample: "+samples);
			Audio.ScopeSamplesPerPixel = samples;
		}

		private void udDisplayMeterAvg_ValueChanged(object sender, System.EventArgs e)
		{
			double block_time = (double)udDisplayMeterDelay.Value * 0.001;
			int blocksToAvg = (int)((float)udDisplayMeterAvg.Value * 0.001 / block_time);
			blocksToAvg = Math.Max(2, blocksToAvg);
			console.MultiMeterAvgBlocks = blocksToAvg;	
		}

		private void comboDisplayDriver_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			switch(comboDisplayDriver.Text)
			{
				case "GDI+":
					console.CurrentDisplayEngine = DisplayEngine.GDI_PLUS;
					break;
				/*case "DirectX":
					console.CurrentDisplayEngine = DisplayEngine.DIRECT_X;
					break;*/
			}
		}

        private void chkShowFreqOffset_CheckedChanged(object sender, System.EventArgs e)
        {
            Display.ShowFreqOffset = chkShowFreqOffset.Checked;
        }

        private void chkGridControl_CheckedChanged(object sender, EventArgs e)
        {
            Display.GridControl = chkGridControl.Checked;
        }

        private void udDisplayWaterfallAvgTime_ValueChanged(object sender, System.EventArgs e)
        {
            double buffer_time = (double)console.BlockSize / (double)console.SampleRate;
            int buffersToAvg = (int)((float)udDisplayWaterfallAvgTime.Value * 0.001 / buffer_time);
            buffersToAvg = Math.Max(2, buffersToAvg);
            Display.WaterfallAvgBlocks = buffersToAvg;
        }

        private void udDisplayWaterfallLowLevel_ValueChanged(object sender, EventArgs e)
        {
            Display.WaterfallLowThreshold = (float)udDisplayWaterfallLowLevel.Value;
            this.console.display_levels_table[(int)this.console.RX1Band][2] = (int)Display.WaterfallLowThreshold;
        }

        private void udDisplayWaterfallHighLevel_ValueChanged(object sender, EventArgs e)
        {
            Display.WaterfallHighThreshold = (float)udDisplayWaterfallHighLevel.Value;
            this.console.display_levels_table[(int)this.console.RX1Band][3] = (int)Display.WaterfallHighThreshold;
        }

        private void udDisplayWaterfallUpdatePeriod_ValueChanged(object sender, System.EventArgs e)
        {
            Display.WaterfallUpdatePeriod = (int)udDisplayWaterfallUpdatePeriod.Value;
        }

        private void udMeterDigitalDelay_ValueChanged(object sender, System.EventArgs e)
        {
            console.MeterDigDelay = (int)udMeterDigitalDelay.Value;
        }

        private void chkDisplayPanFill_CheckedChanged(object sender, System.EventArgs e)
        {
            Display.PanFill = chkDisplayPanFill.Checked;
        }

        private void chkDisplayMeterShowDecimal_CheckedChanged(object sender, System.EventArgs e)
        {
            console.MeterDetail = chkDisplayMeterShowDecimal.Checked;
        }

		#endregion

		#region DSP Tab Event Handlers
		// ======================================================
		// DSP Tab Event Handlers
		// ======================================================

		private void udLMSANF_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).SetANFVals(
				(int)udLMSANFtaps.Value,
				(int)udLMSANFdelay.Value,
				0.00001*(double)udLMSANFgain.Value,
				0.00005);
		}

		private void udLMSNR_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).SetNRVals(
				(int)udLMSNRtaps.Value,
				(int)udLMSNRdelay.Value,
				0.00001*(double)udLMSNRgain.Value,
				0.0000001*(double)udLMSNRLeak.Value);
			console.radio.GetDSPRX(0, 1).SetNRVals(
				(int)udLMSNRtaps.Value,
				(int)udLMSNRdelay.Value,
				0.00001*(double)udLMSNRgain.Value,
				0.0000001*(double)udLMSNRLeak.Value);
		}

		private void udDSPNB_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).NBThreshold = 0.165*(double)(udDSPNB.Value);
			console.radio.GetDSPRX(0, 1).NBThreshold = 0.165*(double)(udDSPNB.Value);
		}

		private void udDSPNB2_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).SDROMThreshold = 0.165*(double)(udDSPNB2.Value);
			console.radio.GetDSPRX(0, 1).SDROMThreshold = 0.165*(double)(udDSPNB2.Value);
		}

        private void udLMSNRLeak_ValueChanged(object sender, System.EventArgs e)
        {
            console.radio.GetDSPRX(0, 0).SetNRVals(
                (int)udLMSNRtaps.Value,
                (int)udLMSNRdelay.Value,
                0.00001 * (double)udLMSNRgain.Value,
                0.0000001 * (double)udLMSNRLeak.Value);
            console.radio.GetDSPRX(0, 1).SetNRVals(
                (int)udLMSNRtaps.Value,
                (int)udLMSNRdelay.Value,
                0.00001 * (double)udLMSNRgain.Value,
                0.0000001 * (double)udLMSNRLeak.Value);

        }

        private void udLMSANFLeak_ValueChanged(object sender, System.EventArgs e)
        {
            console.radio.GetDSPRX(0, 0).SetANFVals(
                (int)udLMSANFtaps.Value,
                (int)udLMSANFdelay.Value,
                0.00001 * (double)udLMSANFgain.Value,
                0.0000001 * (double)udLMSANFLeak.Value);
            console.radio.GetDSPRX(0, 1).SetANFVals(
                (int)udLMSANFtaps.Value,
                (int)udLMSANFdelay.Value,
                0.00001 * (double)udLMSANFgain.Value,
                0.0000001 * (double)udLMSANFLeak.Value);
        }

        private void radANFPreAGC_CheckedChanged(object sender, EventArgs e)
        {
            int position;
            if (radANFPreAGC.Checked)
                position = 0;
            else
                position = 1;
            DttSP.SetANFposition(0, 0, position);
            DttSP.SetANFposition(0, 1, position);
            DttSP.SetNRposition(0, 0, position);
            DttSP.SetNRposition(0, 1, position);
        }

        private void chkLevelFades_CheckedChanged(object sender, EventArgs e)
        {
            if (chkLevelFades.Checked)
            {
                DttSP.SetFadeLevel(0, 0, 1);
                DttSP.SetFadeLevel(0, 1, 1);
            }
            else
            {
                DttSP.SetFadeLevel(0, 0, 0);
                DttSP.SetFadeLevel(0, 1, 0);
            }
        }

        private void radLSBUSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radLSBUSB.Checked)
            {
                DttSP.SetSBMode(0, 0, 0);
                DttSP.SetSBMode(0, 1, 0);
            }
        }

        private void radLSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radLSB.Checked)
            {
                DttSP.SetSBMode(0, 0, 1);
                DttSP.SetSBMode(0, 1, 1);
            }
        }

        private void radUSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radUSB.Checked)
            {
                DttSP.SetSBMode(0, 0, 2);
                DttSP.SetSBMode(0, 1, 2);
            }
        }

        private bool checked_button = false;
        private void btnWBIRSeed_Click(object sender, EventArgs e)
        {
            if (Audio.allow_cal)
            {
                console.VFOLock = true;
                btnWBIRSeed.ForeColor = Color.Red;
                btnWBIRSeed.Enabled = false;
                checked_button = (radWBIRmanual.Checked) ? true : false;

                radWBIRauto.Enabled = false;
                radWBIRauto.ForeColor = SystemColors.ControlText;
                radWBIRmanual.Enabled = false;
                radWBIRmanual.ForeColor = SystemColors.ControlText;

                udGain.Enabled = false;
                udPhase.Enabled = false;

                // do stuff
                console.WBIRSeed = true;
            }
            else
                Overdriven();

        }

        private void Overdriven()
        {
            MessageBox.Show(
                "       ***************************************" + "\n" +
                "         CALIBRATION SIGNAL TOO HIGH!" + "\n" +
                "            REDUCE SIGNAL TO CALIBRATE!" + "\n" +
                "       ***************************************");
        }

        public void WBIRSeedEnded()
        {
            // restore
            console.VFOLock = false;
            radWBIRauto.Enabled = true;
            btnWBIRSeed.ForeColor = SystemColors.ControlText;
            radWBIRmanual.Enabled = true;
            console.WBIRMode = checked_button;
            if (checked_button)
            {
                radWBIRmanual.ForeColor = Color.Red;
                udGain.Enabled = true;
                udPhase.Enabled = true;
            }
            else
            {
                radWBIRauto.ForeColor = Color.Red;
                udGain.Enabled = false;
                udPhase.Enabled = false;
            }
            btnWBIRSeed.Enabled = true;
        }

        private void radWBIRauto_CheckedChanged(object sender, EventArgs e)
        {
            console.WBIRMode = !radWBIRauto.Checked;
            if (radWBIRauto.Checked)
            {
                radWBIRmanual.ForeColor = SystemColors.ControlText;
                radWBIRauto.ForeColor = Color.Red;

                udGain.Enabled = false;
                udPhase.Enabled = false;
            }
        }

        private void radWBIRmanual_CheckedChanged(object sender, EventArgs e)
        {
            console.WBIRMode = radWBIRmanual.Checked;
            if (radWBIRmanual.Checked)
            {
                radWBIRauto.ForeColor = SystemColors.ControlText;
                radWBIRmanual.ForeColor = Color.Red;

                udGain.Enabled = true;
                udPhase.Enabled = true;
            }
        }

        private void udGain_ValueChanged(object sender, EventArgs e)
        {
            image_gain = (float)((double)udGain.Value / 10e3);
            if (radWBIRmanual.Checked)
                console.ImageGain = image_gain;
        }

        private void udPhase_ValueChanged(object sender, EventArgs e)
        {
            image_phase = (float)((double)udPhase.Value / 10e3);
            if (radWBIRmanual.Checked)
                console.ImagePhase = image_phase;
        }

        private float image_gain = 0.0f;
        public float ImageGain
        {
            get { return image_gain; }
            set
            {
                if (radWBIRauto.Checked || console.seeding)
                    udGain.Value = (decimal)console.ImageGain * 10000;
                image_gain = value;
            }
        }

        private float image_phase = 0.0f;
        public float ImagePhase
        {
            get { return image_phase; }
            set
            {
                if (radWBIRauto.Checked || console.seeding)
                    udPhase.Value = (decimal)console.ImagePhase * 10000;
                image_phase = value;
            }
        }

        private void comboDSPWindow_SelectedIndexChanged(object sender, EventArgs e)
        {
            console.radio.GetDSPRX(0, 0).CurrentWindow = (Window)comboDSPWindow.SelectedIndex;
            console.radio.GetDSPRX(0, 1).CurrentWindow = (Window)comboDSPWindow.SelectedIndex;
        }

		#region AGC

		private void udDSPAGCFixedGaindB_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).RXFixedAGC = (double)udDSPAGCFixedGaindB.Value;
			console.radio.GetDSPRX(0, 1).RXFixedAGC = (double)udDSPAGCFixedGaindB.Value;

			if(console.RX1AGCMode == AGCMode.FIXD)
				console.RF = (int)udDSPAGCFixedGaindB.Value;
		}

		private void udDSPAGCMaxGaindB_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).RXAGCMaxGain = (double)udDSPAGCMaxGaindB.Value;
			console.radio.GetDSPRX(0, 1).RXAGCMaxGain = (double)udDSPAGCMaxGaindB.Value;

			if(console.RX1AGCMode != AGCMode.FIXD)
				console.RF = (int)udDSPAGCMaxGaindB.Value;
		}

		private void udDSPAGCAttack_ValueChanged(object sender, System.EventArgs e)
		{
			if(udDSPAGCAttack.Enabled)
			{
				console.radio.GetDSPRX(0, 0).RXAGCAttack = (int)udDSPAGCAttack.Value;
				console.radio.GetDSPRX(0, 1).RXAGCAttack = (int)udDSPAGCAttack.Value;
			}
		}

		private void udDSPAGCDecay_ValueChanged(object sender, System.EventArgs e)
		{
			if(udDSPAGCDecay.Enabled)
			{
				console.radio.GetDSPRX(0, 0).RXAGCDecay = (int)udDSPAGCDecay.Value;
				console.radio.GetDSPRX(0, 1).RXAGCDecay = (int)udDSPAGCDecay.Value;
			}
		}

		private void udDSPAGCSlope_ValueChanged(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).RXAGCSlope = 10*(int)(udDSPAGCSlope.Value);
			console.radio.GetDSPRX(0, 1).RXAGCSlope = 10*(int)(udDSPAGCSlope.Value);
		}

		private void udDSPAGCHangTime_ValueChanged(object sender, System.EventArgs e)
		{
			if(udDSPAGCHangTime.Enabled)
			{
				console.radio.GetDSPRX(0, 0).RXAGCHang = (int)udDSPAGCHangTime.Value;
				console.radio.GetDSPRX(0, 1).RXAGCHang = (int)udDSPAGCHangTime.Value;
			}
		}

		private void tbDSPAGCHangThreshold_Scroll(object sender, System.EventArgs e)
		{
			console.radio.GetDSPRX(0, 0).RXAGCHangThreshold = (int)tbDSPAGCHangThreshold.Value;
			console.radio.GetDSPRX(0, 1).RXAGCHangThreshold = (int)tbDSPAGCHangThreshold.Value;
		}

		#endregion

		#endregion

		#region Colours Tab Event Handlers

        private void clrbtnTXFilter_Changed(object sender, System.EventArgs e)
        {
            Display.DisplayFilterTXColor = Color.FromArgb(tbTXFilterAlpha.Value, clrbtnTXFilter.Color);
        }

        private void clrbtnBandEdge_Changed(object sender, System.EventArgs e)
        {
            Display.BandEdgeColor = clrbtnBandEdge.Color;
        }

        private void clrbtnMeterEdgeLow_Changed(object sender, System.EventArgs e)
        {
            console.EdgeLowColor = clrbtnMeterEdgeLow.Color;
        }

        private void clrbtnMeterEdgeHigh_Changed(object sender, System.EventArgs e)
        {
            console.EdgeHighColor = clrbtnMeterEdgeHigh.Color;
        }

        private void clrbtnMeterEdgeBackground_Changed(object sender, System.EventArgs e)
        {
            console.EdgeMeterBackgroundColor = clrbtnMeterEdgeBackground.Color;
        }

        private void clrbtnEdgeIndicator_Changed(object sender, System.EventArgs e)
        {
            console.EdgeAVGColor = clrbtnEdgeIndicator.Color;
        }

        private void clrbtnMeterDigText_Changed(object sender, System.EventArgs e)
        {
            console.MeterDigitalTextColor = clrbtnMeterDigText.Color;
        }

        private void clrbtnMeterDigBackground_Changed(object sender, System.EventArgs e)
        {
            console.MeterDigitalBackgroundColor = clrbtnMeterDigBackground.Color;
        }

        private void clrbtnSubRXFilter_Changed(object sender, System.EventArgs e)
        {
            Display.SubRXFilterColor = Color.FromArgb(tbMultiRXFilterAlpha.Value, clrbtnSubRXFilter.Color);
        }

        private void clrbtnSubRXZero_Changed(object sender, System.EventArgs e)
        {
            Display.SubRXZeroLine = clrbtnSubRXZero.Color;
        }

        private void clrbtnPanFill_Changed(object sender, EventArgs e)
        {
            Display.PanFillColor = Color.FromArgb(tbPanFillAlpha.Value, clrbtnPanFill.Color);
        }

        private void clrbtnSpotLabel_Changed(object sender, EventArgs e)
        {
            Display.SpotLabelColor = Color.FromArgb(tbSpotLabelAlpha.Value, clrbtnSpotLabel.Color);
        }

        private void tbRX1FilterAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnFilter_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbRX1FilterAlpha, tbRX1FilterAlpha.Value.ToString());
        }

        private void tbTXFilterAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnTXFilter_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbTXFilterAlpha, tbTXFilterAlpha.Value.ToString());
        }

        private void tbMultiRXFilterAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnSubRXFilter_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbMultiRXFilterAlpha, tbMultiRXFilterAlpha.Value.ToString());
        }

        private void tbPanFillAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnPanFill_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbPanFillAlpha, tbPanFillAlpha.Value.ToString());
        }

        private void tbSpotLabelAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnSpotLabel_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbSpotLabelAlpha, tbSpotLabelAlpha.Value.ToString());
        }

        private void comboColorPalette_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboColorPalette.Text == "Original")
            {
                console.color_scheme = ColorScheme.Original;
                clrbtnWaterfallLow.Visible = true;
                clrbtnWaterfallHigh.Visible = true;
                clrbtnWaterfallMid.Visible = true;
                lblDisplayWaterfallHighColor.Visible = true;
                lblDisplayWaterfallLowColor.Visible = true;
                lblDisplayWaterfallMidColor.Visible = true;
            }
            if (comboColorPalette.Text == "Enhanced")
            {
                console.color_scheme = ColorScheme.Enhanced;
                clrbtnWaterfallLow.Visible = true;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = true;
                lblDisplayWaterfallMidColor.Visible = false;
            }
            if (comboColorPalette.Text == "Spectran")
            {
                clrbtnWaterfallLow.Visible = false;
                console.color_scheme = ColorScheme.SPECTRAN;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = false;
                lblDisplayWaterfallMidColor.Visible = false;
            }
            if (comboColorPalette.Text == "BlackWhite")
            {
                console.color_scheme = ColorScheme.BLACKWHITE;
                clrbtnWaterfallLow.Visible = false;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = false;
                lblDisplayWaterfallMidColor.Visible = false;
            }
            if (comboColorPalette.Text == "LinLog")
            {
                console.color_scheme = ColorScheme.LinLog;
                clrbtnWaterfallLow.Visible = false;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = false;
                lblDisplayWaterfallMidColor.Visible = false;
            }
            if (comboColorPalette.Text == "LinRad")
            {
                console.color_scheme = ColorScheme.LinRad;
                clrbtnWaterfallLow.Visible = false;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = false;
                lblDisplayWaterfallMidColor.Visible = false;
            }
            if (comboColorPalette.Text == "LinAuto")
            {
                console.color_scheme = ColorScheme.LinAuto;
                clrbtnWaterfallLow.Visible = false;
                clrbtnWaterfallHigh.Visible = false;
                clrbtnWaterfallMid.Visible = false;
                lblDisplayWaterfallHighColor.Visible = false;
                lblDisplayWaterfallLowColor.Visible = false;
                lblDisplayWaterfallMidColor.Visible = false;
            }
        }

        private void comboAppSkin_SelectedIndexChanged(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\Skins\\";
            if (Directory.Exists(path + comboAppSkin.Text))
                Skin.Restore(comboAppSkin.Text, path, console);
        }

        private void btnSkinExport_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath + "\\Skins\\";
            if (Directory.Exists(path + comboAppSkin.Text))
                Skin.Save(comboAppSkin.Text, path, console);
        }

		private void clrbtnBackground_Changed(object sender, System.EventArgs e)
		{
            Display.DisplayBackgroundColor = Color.FromArgb(tbBackgroundAlpha.Value, clrbtnBackground.Color);
            //Display.DisplayBackgroundColor = clrbtnBackground.Color;
        }

		private void clrbtnGrid_Changed(object sender, System.EventArgs e)
		{
            Display.GridColor = Color.FromArgb(tbGridCourseAlpha.Value, clrbtnGrid.Color);
            //Display.GridColor = clrbtnGrid.Color;
        }

        private void clrbtnGridFine_Changed(object sender, EventArgs e)
        {
            Display.GridPenDark = Color.FromArgb(tbGridFineAlpha.Value, clrbtnGridFine.Color);
            //Display.GridPenDark = clrbtnGridFine.Color;
        }

        private void clrbtnHGridColor_Changed(object sender, EventArgs e)
        {
            Display.HGridColor = Color.FromArgb(tbHGridColorAlpha.Value, clrbtnHGridColor.Color);
        }

		private void clrbtnZeroLine_Changed(object sender, System.EventArgs e)
		{
            Display.GridZeroColor = Color.FromArgb(tbZeroLineAlpha.Value, clrbtnZeroLine.Color);
        }

		private void clrbtnText_Changed(object sender, System.EventArgs e)
		{
            Display.GridTextColor = Color.FromArgb(tbTextAlpha.Value, clrbtnText.Color);
        }

		private void clrbtnDataLine_Changed(object sender, System.EventArgs e)
		{
			Display.DataLineColor = clrbtnDataLine.Color;
		}

		private void clrbtnFilter_Changed(object sender, System.EventArgs e)
		{
			Display.DisplayFilterColor = Color.FromArgb(tbRX1FilterAlpha.Value, clrbtnFilter.Color);
		}

		private void udDisplayLineWidth_ValueChanged(object sender, System.EventArgs e)
		{
			Display.DisplayLineWidth = (float)udDisplayLineWidth.Value;
		}

		private void clrbtnMeterLeft_Changed(object sender, System.EventArgs e)
		{
			console.MeterLeftColor = clrbtnMeterLeft.Color;
		}

		private void clrbtnMeterRight_Changed(object sender, System.EventArgs e)
		{
			console.MeterRightColor = clrbtnMeterRight.Color;
		}

		private void clrbtnBtnSel_Changed(object sender, System.EventArgs e)
		{
			console.ButtonSelectedColor = clrbtnBtnSel.Color;
		}

		private void clrbtnVFODark_Changed(object sender, System.EventArgs e)
		{
			console.VFOTextDarkColor = clrbtnVFODark.Color;
		}

		private void clrbtnVFOLight_Changed(object sender, System.EventArgs e)
		{
			console.VFOTextLightColor = clrbtnVFOLight.Color;
		}

		private void clrbtnPeakText_Changed(object sender, System.EventArgs e)
		{
			console.PeakTextColor = clrbtnPeakText.Color;
		}

		private void chkVFOSmallLSD_CheckedChanged(object sender, System.EventArgs e)
		{
			console.SmallLSD = chkVFOSmallLSD.Checked;
		}

		private void clrbtnVFOSmallColor_Changed(object sender, System.EventArgs e)
		{
			console.SmallVFOColor = clrbtnVFOSmallColor.Color;
		}

		private void clrbtnPeakBackground_Changed(object sender, System.EventArgs e)
		{
			console.PeakBackgroundColor = clrbtnPeakBackground.Color;
		}

		private void clrbtnMeterBackground_Changed(object sender, System.EventArgs e)
		{
			console.MeterBackgroundColor = clrbtnMeterBackground.Color;
		}

		private void clrbtnVFOBackground_Changed(object sender, System.EventArgs e)
		{
			console.VFOBackgroundColor = clrbtnVFOBackground.Color;
		}

        private void clrbtnWaterfallLow_Changed(object sender, System.EventArgs e)
        {
            Display.WaterfallLowColor = clrbtnWaterfallLow.Color;
        }

        private void clrbtnWaterfallHigh_Changed(object sender, System.EventArgs e)
        {
            Display.WaterfallHighColor = clrbtnWaterfallHigh.Color;
        }

        private void clrbtnWaterfallMid_Changed(object sender, System.EventArgs e)
        {
            Display.WaterfallMidColor = clrbtnWaterfallMid.Color;
        }

        private void tbBackgroundAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnBackground_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbBackgroundAlpha, tbBackgroundAlpha.Value.ToString());
        }

        private void tbGridCourseAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnGrid_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbGridCourseAlpha, tbGridCourseAlpha.Value.ToString());
        }

        private void tbGridFineAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnGridFine_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbGridFineAlpha, tbGridFineAlpha.Value.ToString());
        }

        private void tbHGridColorAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnHGridColor_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbHGridColorAlpha, tbHGridColorAlpha.Value.ToString());
        }

        private void tbZeroLineAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnZeroLine_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbZeroLineAlpha, tbZeroLineAlpha.Value.ToString());
        }

        private void tbTextAlpha_Scroll(object sender, EventArgs e)
        {
            clrbtnText_Changed(this, EventArgs.Empty);
            toolTip1.SetToolTip(tbTextAlpha, tbTextAlpha.Value.ToString());
        }

		#endregion

		#region Keyboard Tab Event Handlers

		private void comboKBTuneUp1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp1 = (Keys)KeyList[comboKBTuneUp1.SelectedIndex];
		}

		private void comboKBTuneDown1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown1 = (Keys)KeyList[comboKBTuneDown1.SelectedIndex];
		}

		private void comboKBTuneUp2_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp2 = (Keys)KeyList[comboKBTuneUp2.SelectedIndex];
		}

		private void comboKBTuneDown2_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown2 = (Keys)KeyList[comboKBTuneDown2.SelectedIndex];
		}

		private void comboKBTuneUp3_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp3 = (Keys)KeyList[comboKBTuneUp3.SelectedIndex];
		}

		private void comboKBTuneDown3_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown3 = (Keys)KeyList[comboKBTuneDown3.SelectedIndex];
		}

		private void comboKBTuneUp4_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp4 = (Keys)KeyList[comboKBTuneUp4.SelectedIndex];
		}

		private void comboKBTuneDown4_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown4 = (Keys)KeyList[comboKBTuneDown4.SelectedIndex];
		}

		private void comboKBTuneUp5_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp5 = (Keys)KeyList[comboKBTuneUp5.SelectedIndex];
		}

		private void comboKBTuneDown5_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown5 = (Keys)KeyList[comboKBTuneDown5.SelectedIndex];
		}

		private void comboKBTuneUp6_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp6 = (Keys)KeyList[comboKBTuneUp6.SelectedIndex];
		}

		private void comboKBTuneDown6_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown6 = (Keys)KeyList[comboKBTuneDown6.SelectedIndex];
		}

		private void comboKBTuneUp7_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneUp7 = (Keys)KeyList[comboKBTuneUp7.SelectedIndex];
		}

		private void comboKBTuneDown7_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyTuneDown7 = (Keys)KeyList[comboKBTuneDown7.SelectedIndex];
		}

		private void comboKBBandUp_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyBandUp = (Keys)KeyList[comboKBBandUp.SelectedIndex];
		}

		private void comboKBBandDown_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyBandDown = (Keys)KeyList[comboKBBandDown.SelectedIndex];
		}

		private void comboKBFilterUp_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyFilterUp = (Keys)KeyList[comboKBFilterUp.SelectedIndex];
		}

		private void comboKBFilterDown_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyFilterDown = (Keys)KeyList[comboKBFilterDown.SelectedIndex];
		}

		private void comboKBModeUp_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyModeUp = (Keys)KeyList[comboKBModeUp.SelectedIndex];
		}

		private void comboKBModeDown_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			console.KeyModeDown = (Keys)KeyList[comboKBModeDown.SelectedIndex];
		}

		#endregion

        #region VAC Tab Event Handlers

        private void chkAudioEnableVAC_CheckedChanged(object sender, EventArgs e)
        {
            bool val = chkAudioEnableVAC.Checked;
            bool old_val = console.VACEnabled;

            if (val)
            {
                if (comboAudioDriver2.SelectedIndex < 0 &&
                    comboAudioDriver2.Items.Count > 0)
                    comboAudioDriver2.SelectedIndex = 0;
            }

            bool power = console.PowerOn;
            if (power && val != old_val)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.VACEnabled = val;
            if (power && val != old_val) console.PowerOn = true;
        }

        private void comboAudioDriver2_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (comboAudioDriver2.SelectedIndex < 0) return;

            int old_driver = Audio.Host2;
            int new_driver = ((PADeviceInfo)comboAudioDriver2.SelectedItem).Index;
            bool power = console.PowerOn;

            if (power && chkAudioEnableVAC.Checked && old_driver != new_driver)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.AudioDriverIndex2 = new_driver;
            Audio.Host2 = new_driver;
            GetDevices2();
            if (comboAudioInput2.Items.Count != 0)
                comboAudioInput2.SelectedIndex = 0;
            if (comboAudioOutput2.Items.Count != 0)
                comboAudioOutput2.SelectedIndex = 0;

            if (power && chkAudioEnableVAC.Checked && old_driver != new_driver)
                console.PowerOn = true;
        }

        private void comboAudioInput2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboAudioInput2.SelectedIndex < 0) return;

            int old_input = Audio.Input2;
            int new_input = ((PADeviceInfo)comboAudioInput2.SelectedItem).Index;
            bool power = console.PowerOn;

            if (power && chkAudioEnableVAC.Checked && old_input != new_input)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.AudioInputIndex2 = new_input;
            Audio.Input2 = new_input;

            if (power && chkAudioEnableVAC.Checked && old_input != new_input)
                console.PowerOn = true;
        }

        private void comboAudioOutput2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboAudioOutput2.SelectedIndex < 0) return;

            int old_output = Audio.Output2;
            int new_output = ((PADeviceInfo)comboAudioOutput2.SelectedItem).Index;
            bool power = console.PowerOn;
            if (power && chkAudioEnableVAC.Checked && old_output != new_output)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.AudioOutputIndex2 = new_output;
            Audio.Output2 = new_output;

            if (power && chkAudioEnableVAC.Checked && old_output != new_output)
                console.PowerOn = true;
        }

        private void udAudioLatency2_ValueChanged(object sender, EventArgs e)
        {
            bool power = console.PowerOn;
            if (power && chkAudioEnableVAC.Checked)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            Audio.Latency2 = (int)udAudioLatency2.Value;

            if (power && chkAudioEnableVAC.Checked)
                console.PowerOn = true;
        }

        private void chkAudioLatencyManual2_CheckedChanged(object sender, EventArgs e)
        {
            bool power = console.PowerOn;
            if (power && chkAudioEnableVAC.Checked)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            udAudioLatency2.Enabled = chkAudioLatencyManual2.Checked;

            if (!chkAudioLatencyManual2.Checked)
                Audio.Latency2 = 120;

            if (power && chkAudioEnableVAC.Checked)
                console.PowerOn = true;
        }

        private void udAudioVACGainRX_ValueChanged(object sender, EventArgs e)
        {
            Audio.VACRXScale = Math.Pow(10.0, (int)udAudioVACGainRX.Value / 20.0);
        }

        private void chkAudioCorrectIQ_CheckedChanged(object sender, EventArgs e)
        {
            Audio.VACCorrectIQ = chkAudioCorrectIQ.Checked;
        }

        private void chkAudioIQtoVAC_CheckedChanged(object sender, EventArgs e)
        {
            bool power = console.PowerOn;
            if (power && chkAudioEnableVAC.Checked)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            Audio.VACOutputIQ = chkAudioIQtoVAC.Checked;

            if (power && chkAudioEnableVAC.Checked)
                console.PowerOn = true;

            chkAudioCorrectIQ.Enabled = chkAudioIQtoVAC.Checked;
        }

        private void comboAudioBuffer2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboAudioBuffer2.SelectedIndex < 0) return;

            int old_size = console.BlockSize2;
            int new_size = Int32.Parse(comboAudioBuffer2.Text);
            bool power = console.PowerOn;

            if (power && chkAudioEnableVAC.Checked && old_size != new_size)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.BlockSize2 = new_size;

            if (power && chkAudioEnableVAC.Checked && old_size != new_size)
                console.PowerOn = true;
        }

        private void comboAudioSampleRate2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboAudioSampleRate2.SelectedIndex < 0) return;

            int old_rate = console.SampleRate2;
            int new_rate = Int32.Parse(comboAudioSampleRate2.Text);
            bool poweron = console.PowerOn;

            if (poweron && chkAudioEnableVAC.Checked && new_rate != old_rate)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.SampleRate2 = new_rate;

            if (poweron && chkAudioEnableVAC.Checked && new_rate != old_rate)
                console.PowerOn = true;
        }

        private void chkAudio2Stereo_CheckedChanged(object sender, EventArgs e)
        {
            bool power = console.PowerOn;
            if (power && chkAudioEnableVAC.Checked)
            {
                console.PowerOn = false;
                Thread.Sleep(100);
            }

            console.SecondSoundCardStereo = chkAudio2Stereo.Checked;
            chkVACCombine.Enabled = chkAudio2Stereo.Checked;

            if (power && chkAudioEnableVAC.Checked)
                console.PowerOn = true;
        }

        private void chkAudioVACAutoEnable_CheckedChanged(object sender, EventArgs e)
        {
            console.VACAutoEnable = chkAudioVACAutoEnable.Checked;
        }


        #endregion VAC Tab Event Handlers

        #region Other Event Handlers
        // ======================================================
		// Display Tab Event Handlers
		// ======================================================

		private void btnOK_Click(object sender, System.EventArgs e)
		{
            StopInputStuff();
			Thread t = new Thread(new ThreadStart(SaveOptions));
			t.Name = "Save Options Thread";
			t.IsBackground = true;
			t.Priority = ThreadPriority.Lowest;
			t.Start();
			this.Hide();
		}

		private void btnCancel_Click(object sender, System.EventArgs e)
		{
            StopInputStuff();
			Thread t = new Thread(new ThreadStart(GetOptions));
			t.Name = "Save Options Thread";
			t.IsBackground = true;
			t.Priority = ThreadPriority.Lowest;
			t.Start();
			this.Hide();
		}

		private void btnApply_Click(object sender, System.EventArgs e)
		{
            StopInputStuff();
			Thread t = new Thread(new ThreadStart(ApplyOptions));
			t.Name = "Save Options Thread";
			t.IsBackground = true;
			t.Priority = ThreadPriority.Lowest;
			t.Start();
		}

		private void ApplyOptions()
		{
			if(saving) return;
			SaveOptions();
			DB.Update();
		}

		private void Setup_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
            if (console.seeding)
            {
                console.seeding = false;
                WBIRSeedEnded();
            }
            console.SpectrumLevelSet = false;
            StopInputStuff();
            this.Hide();
			e.Cancel = true;
            SaveOptions();
		}

		private void btnResetDB_Click(object sender, System.EventArgs e)
		{
			DialogResult dr = MessageBox.Show("This will close NaP3, make a dated & timed copy\n"+
				"of the current database to your desktop, and reset the\n"+
				"active database the next time NaP3 is launched.\n\n"+
				"Are you sure you want to reset the database?",
				"Reset Database?",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning);

			if(dr == DialogResult.No) return;

			console.reset_db = true;
			console.Close();
		}

        private void btnExportDB_Click(object sender, EventArgs e)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop); 
            string datetime = DateTime.Now.ToShortDateString().Replace("/", "-")+"_"+
					DateTime.Now.ToShortTimeString().Replace(":", ".");
            saveFileDialog1.FileName = desktop+"\\NaP3_" + datetime + ".xml";
            saveFileDialog1.ShowDialog();
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            DB.ds.WriteXml(saveFileDialog1.FileName, XmlWriteMode.WriteSchema);
        }

		private void btnImportDB_Click(object sender, System.EventArgs e)
		{
            string path = console.AppDataPath;
			path = path.Substring(0, path.LastIndexOf("\\"));
			openFileDialog1.InitialDirectory = path;
			openFileDialog1.ShowDialog();
		}

		private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			CompleteImport();
		}

		private void CompleteImport()
		{
			if(DB.ImportDatabase(openFileDialog1.FileName))
				MessageBox.Show("Database Imported Successfully");

			GetOptions();					// load all database values
			console.GetState();				

			SaveOptions();					// save all database values
			console.SaveState();

            if(console.EQForm != null) Common.SaveForm(console.EQForm, "EQForm");
		}

        private bool shift_key = false;
        private bool ctrl_key = false;
        private bool alt_key = false;
        private bool windows_key = false;
        private bool menu_key = false;

        private void txtKB_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            Debug.WriteLine("KeyCode: " + e.KeyCode + " KeyData: " + e.KeyData + " KeyValue: " + e.KeyValue);
            shift_key = e.Shift;
            ctrl_key = e.Control;
            alt_key = e.Alt;

            if (e.KeyCode == Keys.LWin ||
                e.KeyCode == Keys.RWin)
                windows_key = true;

            if (e.KeyCode == Keys.Apps)
                menu_key = true;

            TextBoxTS txtbox = (TextBoxTS)sender;

            string s = "";

            if (ctrl_key) s += "Ctrl+";
            if (alt_key) s += "Alt+";
            if (shift_key) s += "Shift+";
            if (windows_key)
                s += "Win+";
            if (menu_key)
                s += "Menu+";

            if (e.KeyCode != Keys.ShiftKey &&
                e.KeyCode != Keys.ControlKey &&
                e.KeyCode != Keys.Menu &&
                e.KeyCode != Keys.RMenu &&
                e.KeyCode != Keys.LWin &&
                e.KeyCode != Keys.RWin &&
                e.KeyCode != Keys.Apps)
                s += KeyToString(e.KeyCode);

            txtbox.Text = s;
            e.Handled = true;
        }

        private void txtKB_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txtKB_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            //Debug.WriteLine("KeyUp: "+e.KeyCode.ToString());
            shift_key = e.Shift;
            ctrl_key = e.Control;
            alt_key = e.Alt;

            if (e.KeyCode == Keys.LWin ||
                e.KeyCode == Keys.RWin)
                windows_key = false;

            if (e.KeyCode == Keys.Apps)
                menu_key = false;


            TextBoxTS txtbox = (TextBoxTS)sender;

            if (txtbox.Text.EndsWith("+"))
            {
                if (shift_key || ctrl_key || alt_key ||
                    windows_key || menu_key)
                {
                    string s = "";

                    if (ctrl_key) s += "Ctrl+";
                    if (alt_key) s += "Alt+";
                    if (shift_key) s += "Shift+";
                    if (windows_key)
                        s += "Win+";
                    if (menu_key)
                        s += "Menu+";

                    txtbox.Text = s;
                }
                else
                    txtbox.Text = "Not Assigned";
            }
        }

        private void Setup_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control == true && e.Alt == true)
            {
                switch (e.KeyCode)
                {
                    case Keys.A:
                        break;
                    case Keys.O:
                        break;
                }
            }
        }

		#endregion				

		#region Lost Focus Event Handlers

        void udIFGlobalOffset_LostFocus(object sender, EventArgs e)
        {
            udIFGlobalOffset.Value = udIFGlobalOffset.Value;
        }

        private void udDSPCWPitch_LostFocus(object sender, EventArgs e)
        {
            udDSPCWPitch.Value = udDSPCWPitch.Value;
        }

		private void udOptClickTuneOffsetDIGL_LostFocus(object sender, EventArgs e)
		{
			udOptClickTuneOffsetDIGL.Value = udOptClickTuneOffsetDIGL.Value;
		}

		private void udOptClickTuneOffsetDIGU_LostFocus(object sender, EventArgs e)
		{
			udOptClickTuneOffsetDIGU.Value = udOptClickTuneOffsetDIGU.Value;
		}

        private void udSampleOffset_LostFocus(object sender, EventArgs e)
        {
            udSampleOffset.Value = udSampleOffset.Value;
        }

		private void udAudioLatency1_LostFocus(object sender, EventArgs e)
		{
			udAudioLatency1.Value = udAudioLatency1.Value;
		}

		private void udAudioLatency2_LostFocus(object sender, EventArgs e)
		{
			udAudioLatency2.Value = udAudioLatency2.Value;
		}

		private void udDisplayScopeTime_LostFocus(object sender, EventArgs e)
		{
			udDisplayScopeTime.Value = udDisplayScopeTime.Value;
		}

		private void udDisplayMeterAvg_LostFocus(object sender, EventArgs e)
		{
			udDisplayMeterAvg.Value = udDisplayMeterAvg.Value;
		}

		private void udDisplayMultiPeakHoldTime_LostFocus(object sender, EventArgs e)
		{
			udDisplayMultiPeakHoldTime.Value = udDisplayMultiPeakHoldTime.Value;
		}

        private void udDisplayWaterfallLowLevel_LostFocus(object sender, EventArgs e)
        {
            udDisplayWaterfallLowLevel.Value = udDisplayWaterfallLowLevel.Value;
        }

        private void udDisplayWaterfallHighLevel_LostFocus(object sender, EventArgs e)
        {
            udDisplayWaterfallHighLevel.Value = udDisplayWaterfallHighLevel.Value;
        }

		private void udDisplayPeakText_LostFocus(object sender, EventArgs e)
		{
			udDisplayPeakText.Value = udDisplayPeakText.Value;
		}

		private void udDisplayMeterDelay_LostFocus(object sender, EventArgs e)
		{
			udDisplayMeterDelay.Value = udDisplayMeterDelay.Value;
		}

		private void udDisplayFPS_LostFocus(object sender, EventArgs e)
		{
			udDisplayFPS.Value = udDisplayFPS.Value;
		}

		private void udDisplayAVGTime_LostFocus(object sender, EventArgs e)
		{
			udDisplayAVGTime.Value = udDisplayAVGTime.Value;
		}

		private void udDisplayGridStep_LostFocus(object sender, EventArgs e)
		{
			udDisplayGridStep.Value = udDisplayGridStep.Value;
		}

        private void udDisplayGridMax_LostFocus(object sender, System.EventArgs e)
        {
            Display.SpectrumGridMax = (int)udDisplayGridMax.Value;
        }

        private void udDisplayGridMin_LostFocus(object sender, EventArgs e)
        {
            udDisplayGridMin.Value = udDisplayGridMin.Value;
        }

		private void udDSPNB_LostFocus(object sender, EventArgs e)
		{
			udDSPNB.Value = udDSPNB.Value;
		}

		private void udLMSNRgain_LostFocus(object sender, EventArgs e)
		{
			udLMSNRgain.Value = udLMSNRgain.Value;
		}

		private void udLMSNRdelay_LostFocus(object sender, EventArgs e)
		{
			udLMSNRdelay.Value = udLMSNRdelay.Value;
		}

		private void udLMSNRtaps_LostFocus(object sender, EventArgs e)
		{
			udLMSNRtaps.Value = udLMSNRtaps.Value;
		}

		private void udLMSANFgain_LostFocus(object sender, EventArgs e)
		{
			udLMSANFgain.Value = udLMSANFgain.Value;
		}

		private void udLMSANFdelay_LostFocus(object sender, EventArgs e)
		{
			udLMSANFdelay.Value = udLMSANFdelay.Value;
		}

		private void udLMSANFtaps_LostFocus(object sender, EventArgs e)
		{
			udLMSANFtaps.Value = udLMSANFtaps.Value;
		}

		private void udDSPNB2_LostFocus(object sender, EventArgs e)
		{
			udDSPNB2.Value = udDSPNB2.Value;
		}

        private void udPhase_LostFocus(object sender, EventArgs e)
        {
            udPhase.Value = udPhase.Value;
        }

        private void udGain_LostFocus(object sender, EventArgs e)
        {
            udGain.Value = udGain.Value;
        }

		private void udDSPAGCHangTime_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCHangTime.Value = udDSPAGCHangTime.Value;
		}

		private void udDSPAGCMaxGaindB_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCMaxGaindB.Value = udDSPAGCMaxGaindB.Value;
		}

		private void udDSPAGCSlope_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCSlope.Value = udDSPAGCSlope.Value;
		}

		private void udDSPAGCDecay_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCDecay.Value = udDSPAGCDecay.Value;
		}

		private void udDSPAGCAttack_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCAttack.Value = udDSPAGCAttack.Value;
		}

		private void udDSPAGCFixedGaindB_LostFocus(object sender, EventArgs e)
		{
			udDSPAGCFixedGaindB.Value = udDSPAGCFixedGaindB.Value;
		}

		private void udDisplayLineWidth_LostFocus(object sender, EventArgs e)
		{
			udDisplayLineWidth.Value = udDisplayLineWidth.Value;
		}

        private void udRigPollingInterval_LostFocus(object sender, EventArgs e)
        {
            this.udRigPollingInterval.Value = this.udRigPollingInterval.Value;
        }

        private void udRigTuningPollingInterval_LostFocus(object sender, EventArgs e)
        {
            this.udRigTuningPollingInterval.Value = this.udRigTuningPollingInterval.Value;
        }

        private void udRigTuningCATInterval_LostFocus(object sender, EventArgs e)
        {
            this.udRigTuningCATInterval.Value = this.udRigTuningCATInterval.Value;
        }

        private void udRigPollingLockoutTime_LostFocus(object sender, EventArgs e)
        {
            this.console.RigPollingLockoutTime = (int)this.udRigPollingLockoutTime.Value;
        }

		#endregion
	}

	#region PADeviceInfo Helper Class

	public class PADeviceInfo
	{
		private string 	_Name;
		private int		_Index;

		public string Name
		{
			get { return _Name;	}
		}

		public int Index
		{
			get { return _Index; }
		}

		public PADeviceInfo(String argName, int argIndex)
		{
			_Name = argName;
			_Index = argIndex;
		}

		public override string ToString()
		{
			return _Name;
		}
	}

	#endregion
}
