//=================================================================
// console.cs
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
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Win32;

namespace NaP3
{
	#region Enums

	public enum Window
	{
		FIRST = -1,
		RECTANGULAR,
		HANNING,
		WELCH,
		PARZEN,
		BARTLETT,
		HAMMING,
		BLACKMAN2,
		BLACKMAN3,
		BLACKMAN4,
		EXPONENTIAL,
		RIEMANN,
		BLKHARRIS, // locked on this for tight filter skirts
		LAST,
	}

	public enum RenderType
	{
		HARDWARE = 0,
		SOFTWARE,
		NONE,
	}

    public enum ColorScheme
    {
        Original = 0,
        Enhanced,
        SPECTRAN,
        BLACKWHITE,
        LinLog,
        LinRad,
        LinAuto,
        off,
    }

	public enum MeterDisplayMode
	{
		Original = 0,
		Edge,
		Analog,
        dBm,
	}

	public enum DisplayEngine
	{
		GDI_PLUS = 0,
		DIRECT_X,
	}

	public enum DisplayMode
	{
		FIRST = -1,
		PANADAPTER,
		WATERFALL,
		PANAFALL,
		SCOPE,
		PANASCOPE,
		SPECTRUM,
        SPECTRASCOPE,
		HISTOGRAM,
		OFF,
		LAST,
	}

	public enum AGCMode
	{
		FIRST = -1,
		FIXD,
		LONG,
		SLOW,
		MED,
		FAST,
		CUSTOM,
		LAST,
	}

	public enum MeterRXMode
	{
		FIRST = -1,
		SIGNAL_STRENGTH,
		SIGNAL_AVERAGE,
 		OFF,
		LAST,
	}

    public enum FRSRegion
    {
        FIRST = -1,
        Region1 = 0,
        Region2 = 1,
        Region3 = 2,
        SWB = 3,
        LAST,
    }

    public enum DSPMode
    {
        FIRST = -1,
        LSB,
        USB,
        DSB,
        CWL,
        CWU,
        FMN,
        AM,
        DIGU,
        SPEC,
        DIGL,
        SAM,
        DRM,
        LAST,
    }

	public enum Band
	{
		FIRST = -1,
		GEN,
		B160M,
		B80M,
		B60M,
		B40M,
		B30M,
		B20M,
		B17M,
		B15M,
		B12M,
		B10M,
		B6M,
		B2M,
		VHF0,
		VHF1,
		VHF2,
		VHF3,
		VHF4,
		VHF5,
		VHF6,
		VHF7,
		VHF8,
		VHF9,
		VHF10,
		LAST,
	}

	public enum Filter
	{
		FIRST = -1,
		F1,
		F2,
		F3,
		F4,
		F5,
		F6,
		F7,
		VAR,
		NONE,
		LAST,
	}

	public enum DisplayLabelAlignment
	{
		FIRST = -1,
		LEFT,
		CENTER,
		RIGHT,
		AUTO,
		OFF,
		LAST,
	}

	public enum ClickTuneMode
	{
		Off = 0,
		VFOA,
		VFOB,
	}

	#endregion

	unsafe public class Console : System.Windows.Forms.Form
	{
		#region Variable Declarations
		// ======================================================
		// Variable Declarations
		// ======================================================

        public Radio radio;

		private Thread[] audio_process_thread;				// threads to run DttSP functions
		private Thread draw_display_thread;					// draws the main display 
		private Thread multimeter_thread;					// updates the rx1/tx meter data
		private Thread sql_update_thread;					// polls the RX signal strength
        private Thread wbir_thread;
        //private bool diagnosticLogInitialized = false;
        public Setup SetupForm;
		public EQForm EQForm;
		public FilterForm filterRX1Form;
        public AboutForm AboutForm; 
        public K3Form K3Form;
        public MacroForm MacroForm;
        public WaveControl WaveForm;
        public FCDppForm FCDppForm;
        ClusterForm DXClusterForm;

        //public MemoryForm memoryForm;
        //public MemoryList MemoryList { get; private set; }

        private int rx1_squelch_threshold_scroll = -160;
        private bool rx1_squelch_on = false;
        private int rx1_fm_squelch_threshold_scroll = 0;

        // F5VNB: RigHW changed
        private RigHW hw;								    // can be an array of rigs to support multiple radios

        private int band_160m_index;						// These band indexes are used to keep track of which
		private int band_80m_index;							// location in the bandstack was last saved/recalled
		private int band_60m_index;
		private int band_40m_index;
		private int band_30m_index;
		private int band_20m_index;
		private int band_17m_index;
		private int band_15m_index;
		private int band_12m_index;
		private int band_10m_index;
		private int band_6m_index;
		private int band_2m_index;
		private int band_gen_index;
		private int band_vhf0_index;
		private int band_vhf1_index;
		private int band_vhf2_index;
		private int band_vhf3_index;
		private int band_vhf4_index;
		private int band_vhf5_index;
		private int band_vhf6_index;
		private int band_vhf7_index;
		private int band_vhf8_index;
		private int band_vhf9_index;
		private int band_vhf10_index;

		private int band_160m_register;						// These integers are the number of band stack registers
		private int band_80m_register;						// found in the database for each band
		private int band_60m_register;
		private int band_40m_register;
		private int band_30m_register;
		private int band_20m_register;
		private int band_17m_register;
		private int band_15m_register;
		private int band_12m_register;
		private int band_10m_register;
		private int band_6m_register;
		private int band_2m_register;
		private int band_gen_register;

		public float rx1_meter_cal_offset;					// multimeter calibration offset per volume setting in dB
        public float rx1_preamp_offset;                     // PRE and/or ATT offset

		private bool meter_data_ready;						// used to synchronize the new DSP data with the multimeter
		private float new_meter_data;						// new data for the multimeter from the DSP
		private float current_meter_data;					// current data for the multimeter
        private float s_meter_offset;
		private int meter_peak_count;						// Counter for peak hold on multimeter
		private int meter_peak_value;						// Value for peak hold on multimeter

        public int[][] display_levels_table;				// table used to store spectrum and waterfall level settings
        private float preamp_offset = 0f;
        private float atten_offset = 0f;

        public bool savespan = false;
        public bool setspan = false;
        public int[] res_mode_table;                        // holds the preferred resolution for mode
        private int[] step_mode_table;                      // holds the preferred wheeltune step for mode
        private int[] span_mode_table;                      // holds the preferred span factor for mode
        private double[][] freq_mode_band_table;            // holds the preferred centre freq, -ve if fixed, for mode, band.

        public bool fullspan = true;                        // 'over the edge' passband moves spectrum full or half span

        private bool[] kx3_offset;                          // KX3 8k offset per band
        private bool kx3_offset_band = false;
        private bool kx3_offset_mode = false;
        private bool kx3_offset_active = false;

		private bool shift_down;							// used to modify key & mouseclick responses

        // W1CEG
        private bool control_down;                          // used to turn VFO-B

		private int vfo_char_width;							// Used to calibrate mousewheel tuning
		private int vfo_char_space;							// Used to calibrate mousewheel tuning
		private int vfo_small_char_width;					// Used to calibrate mousewheel tuning
		private int vfo_small_char_space;					// Used to calibrate mousewheel tuning
		private int vfo_decimal_width;						// Used to calibrate mousewheel tuning
		private int vfo_decimal_space;						// Used to calibrate mousewheel tuning		
		private int vfo_pixel_offset;						// Used to calibrate mousewheel tuning
		private int vfoa_hover_digit;						// Digit for hover display
		private int vfob_hover_digit;						// Digit for hover display
		private string last_band;							// Used in bandstacking algorithm

		private string separator;							// contains the locations specific decimal separator

		private double rx1_avg_last_ddsfreq = 0;			// Used to move the display average when tuning
		private double rx1_avg_last_dttsp_osc = 0;
		private double rx1_last_bin_shift_leftover = 0;

		public bool initializing = true;

        private double zoom_factor = 1;     //f5vnb 
        private int h_delta = 0;		//k6jca 1/15/08
		private int v_delta = 0;		//k6jca 1/15/08

		private int previous_delta = 0;  //k6jca

		private Size console_basis_size = new Size (100,100);		        //k6jca

		private Point gr_VFOA_basis_location = new Point (100,100);		    //k6jca
		private Point gr_VFOB_basis_location = new Point (100,100);		    //k6jca
		private Point gr_Multimeter_basis_location = new Point (100,100);		//k6jca

		private Size gr_display_size_basis = new Size (100,100);		    //k6jca
		private Size pic_display_size_basis = new Size (100,100);		    //k6jca

		private Point txt_display_peak_freq_basis = new Point (100,100);		//k6jca
		private Point txt_display_peak_power_basis = new Point (100,100);		//k6jca
		private Point txt_display_peak_offset_basis = new Point (100,100);		//k6jca
		private Size textbox1_size_basis = new Size (100,100);		        //k6jca
		private Point textbox1_basis = new Point (100,100);		            //k6jca
		private Point txt_display_cursor_freq_basis = new Point (100,100);		//k6jca
		private Point txt_display_cursor_power_basis = new Point (100,100);		//k6jca
		private Point txt_display_cursor_offset_basis = new Point (100,100);		//k6jca

        private Point gr_Span_basis_location = new Point(100, 100);        // f5vnb
		private Point gr_BandHF_basis_location = new Point (100,100);		//k6jca
		private Point gr_BandVHF_basis_location = new Point (100,100);		//k6jca
		private Point gr_Mode_basis_location = new Point (100,100);		    //k6jca
        private Point gr_Filter_basis_location = new Point(100, 100);		//k6jca
		private Point gr_SDR_basis_location = new Point(100,100);		//k6jca

        private Point chk_enable_subrx_basis = new Point(100, 100);
        private Point btn_vfo_swap_basis = new Point(100, 100);
        private Point chk_vfo_split_basis = new Point(100, 100);
        private Point btn_vfoatob_basis = new Point(100, 100);
        private Point btn_zero_beat_basis = new Point(100, 100);

        private Point chk_display_avg_basis = new Point(100, 100);          // f5vnb
        private Point combo_display_mode_basis = new Point(100, 100);       // f5vnb
        private Point chk_display_peak_basis = new Point(100, 100);         // f5vnb
        private Point chk_display_fixed_basis = new Point(100, 100);        // f5vnb
		private Point btn_display_pan_center_basis = new Point (100,100);		//k6jca
		private Point ptb_span_basis = new Point (100,100);		//k6jca
        private Size ptb_span_size_basis = new Size(100, 100);

        private Size gr_Span_basis_size = new Size(100, 100);               // f5vnb
        private Size gr_BandHF_basis_size = new Size(100, 100);             // f5vnb
        private Size gr_BandVHF_basis_size = new Size(100, 100);            //f5vnb
        private Size gr_Mode_basis_size = new Size(100, 100);               // f5vnb
        private Size gr_Filter_basis_size = new Size(100, 100);             // f5vnb
		
		// :W1CEG:
		private Size gr_multi_meter_size_basis = new Size(100, 100);
		private Point pic_multi_meter_digital_basis = new Point(100, 100);
		private Point gr_display_basis = new Point(100, 100);
		private Point pic_display_basis = new Point(100, 100);

		private Point rad_bandgen_basis = new Point(100, 100);
		private Point rad_band160_basis = new Point(100, 100);
		private Point rad_band80_basis = new Point(100, 100);
		private Point rad_band60_basis = new Point(100, 100);
		private Point rad_band40_basis = new Point(100, 100);
		private Point rad_band30_basis = new Point(100, 100);
		private Point rad_band20_basis = new Point(100, 100);
		private Point rad_band17_basis = new Point(100, 100);
		private Point rad_band15_basis = new Point(100, 100);
		private Point rad_band12_basis = new Point(100, 100);
		private Point rad_band10_basis = new Point(100, 100);
		private Point rad_band6_basis = new Point(100, 100);
		private Point rad_band2_basis = new Point(100, 100);
		private Point rad_mode_lsb_basis = new Point(100, 100);
		private Point rad_mode_usb_basis = new Point(100, 100);
		private Point rad_mode_cwl_basis = new Point(100, 100);
		private Point rad_mode_cwu_basis = new Point(100, 100);
		private Point rad_mode_fmn_basis = new Point(100, 100);
		private Point rad_mode_am_basis = new Point(100, 100);
		private Point rad_mode_sam_basis = new Point(100, 100);
		private Point rad_mode_digl_basis = new Point(100, 100);
		private Point rad_mode_digu_basis = new Point(100, 100);

        // :F5VNB
        private Point rad_filter1_basis = new Point(100, 100);
        private Point rad_filter2_basis = new Point(100, 100);
        private Point rad_filter3_basis = new Point(100, 100);
        private Point rad_filter4_basis = new Point(100, 100);
        private Point rad_filter5_basis = new Point(100, 100);
        private Point rad_filter6_basis = new Point(100, 100);
        private Point rad_filter7_basis = new Point(100, 100);
        private Point rad_filterVAR_basis = new Point(100, 100);

		#endregion

		#region Windows Form Generated Code

		private System.Windows.Forms.ButtonTS btnHidden;
        public System.Windows.Forms.TextBoxTS txtVFOAFreq;
        public System.Windows.Forms.TextBoxTS txtVFOBFreq;
		private System.Windows.Forms.PictureBox picDisplay;
		private System.Windows.Forms.GroupBoxTS grpVFOA;
        private System.Windows.Forms.GroupBoxTS grpVFOB;
        private System.Windows.Forms.ComboBoxTS comboDisplayMode;
        public System.Windows.Forms.RadioButtonTS radFilterVAR;
		private System.Windows.Forms.RadioButtonTS radModeLSB;
		private System.Windows.Forms.RadioButtonTS radModeDIGL;
        private System.Windows.Forms.RadioButtonTS radModeCWU;
		private System.Windows.Forms.RadioButtonTS radModeSAM;
		private System.Windows.Forms.RadioButtonTS radModeAM;
		private System.Windows.Forms.RadioButtonTS radModeCWL;
		private System.Windows.Forms.RadioButtonTS radModeUSB;
        private System.Windows.Forms.RadioButtonTS radModeFMN;
		private System.Windows.Forms.LabelTS lblAGC;
		private System.Windows.Forms.ComboBoxTS comboAGC;
		private System.Windows.Forms.CheckBoxTS chkNB;
		private System.Windows.Forms.CheckBoxTS chkANF;
        private System.Windows.Forms.CheckBoxTS chkNR;
        private System.Windows.Forms.CheckBoxTS chkMUT;
		private System.Windows.Forms.CheckBoxTS chkBIN;
        private System.Windows.Forms.GroupBoxTS grpMultimeter;
        private System.Windows.Forms.CheckBoxTS chkDisplayAVG;
		private System.Windows.Forms.LabelTS lblMultiSMeter;
        private System.Windows.Forms.PictureBox picMultiMeterDigital;
		private System.Windows.Forms.CheckBoxTS chkSquelch;
        private System.Windows.Forms.Timer timer_peak_text;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Timer timer_clock;
		private System.Windows.Forms.Panel panelVFOAHover;
		private System.Windows.Forms.Panel panelVFOBHover;
        private System.Windows.Forms.ComboBoxTS comboMeterRXMode;
        private System.Windows.Forms.CheckBoxTS chkDSPNB2;
        private System.Windows.Forms.RadioButtonTS radModeDIGU;
		public System.Windows.Forms.RadioButtonTS radFilter1;
		public System.Windows.Forms.RadioButtonTS radFilter2;
		public System.Windows.Forms.RadioButtonTS radFilter3;
		public System.Windows.Forms.RadioButtonTS radFilter4;
		public System.Windows.Forms.RadioButtonTS radFilter5;
		public System.Windows.Forms.RadioButtonTS radFilter6;
        public System.Windows.Forms.RadioButtonTS radFilter7;
        private System.Windows.Forms.LabelTS lblRF;
        public TextBox textBox1;
		private System.Windows.Forms.TextBoxTS txtDisplayCursorOffset;
		private System.Windows.Forms.TextBoxTS txtDisplayCursorPower;
		private System.Windows.Forms.TextBoxTS txtDisplayCursorFreq;
		private System.Windows.Forms.TextBoxTS txtDisplayPeakOffset;
		private System.Windows.Forms.TextBoxTS txtDisplayPeakFreq;
		private System.Windows.Forms.TextBoxTS txtDisplayPeakPower;
		private System.Windows.Forms.LabelTS lblVFOBLSD;
		private System.Windows.Forms.TextBoxTS txtVFOAMSD;
		private System.Windows.Forms.TextBoxTS txtVFOBMSD;
        private System.Windows.Forms.TextBoxTS txtVFOALSD;
        private System.Windows.Forms.ButtonTS btnDisplayPanCenter;
        private System.Windows.Forms.CheckBoxTS chkRXEQ;
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.CheckBoxTS chkDisplayPeak;
        private System.Windows.Forms.PictureBox picSquelch;
        private PanelTS panelBandHF;
        private PanelTS panelMode;
        private PanelTS panelFilter;
        private PanelTS panelDisplay;
        private PanelTS panelSDR;
        private RadioButtonTS radBand160;
        private RadioButtonTS radBand80;
        private RadioButtonTS radBand60;
        private RadioButtonTS radBand40;
        private RadioButtonTS radBand30;
        private RadioButtonTS radBand20;
        private RadioButtonTS radBand17;
        private RadioButtonTS radBand15;
        private RadioButtonTS radBand12;
        private RadioButtonTS radBand10;
        private RadioButtonTS radBand6;
        private RadioButtonTS radBand2;
        private PrettyTrackBar ptbRF;
        private PrettyTrackBar ptbSquelch;
        private PrettyTrackBar ptbSubRXGain;
        private PrettyTrackBar ptbMainRXGain;
        private ContextMenuStrip contextMenuStripFilterRX1;
        private ToolStripMenuItem toolStripMenuItemRX1FilterConfigure;
        private ToolStripMenuItem toolStripMenuItemRX1FilterReset;
        private System.Windows.Forms.Timer timer_navigate;
        private ComboBoxTS comboMeterDisplayMode;
        private CheckBoxTS chkDisplayFixed;
        private LabelTS lblAFSub;
        private LabelTS lblAFMain;
        private ContextMenuStrip contextMenuStripAlignSpan;
        private ToolStripMenuItem toolStripMenuItemWholeSpan;
        private ToolStripMenuItem toolStripMenuItemHalfSpan;
        private RadioButtonTS radBandGEN;
        private ContextMenuStrip contextMenuStripShowTX;
        private ToolStripMenuItem toolStripMenuItemShowTX;
        private PanelTS panelModeK3;
        private RadioButtonTS radModeK3AM;
        private RadioButtonTS radModeK3CW;
        private RadioButtonTS radModeK3FM;
        private RadioButtonTS radModeK3DATA;
        private PanelTS panelModeY;
        private RadioButtonTS radModeYAMFM;
        private RadioButtonTS radModeYUSB;
        private RadioButtonTS radModeYLSB;
        private RadioButtonTS radModeYCW;
        private RadioButtonTS radModePKT;
        private RadioButtonTS radModeRTTY;
        private RadioButtonTS radModeK3SSB;
        private PrettyTrackBar ptbSpan;
        public ComboBoxTS comboDSPFFTBufSize;
        private ButtonTS btnTuneStepChangeLarger;
        private ButtonTS btnTuneStepChangeSmaller;
        private TextBoxTS txtWheelTune;
        private ContextMenuStrip contextMenuStripAMS;
        private ToolStripMenuItem toolStripMenuItemAMSusb;
        private ToolStripMenuItem toolStripMenuItemAMSlsb;
        private ContextMenuStrip contextMenuStripVAC;
        private ToolStripMenuItem toolStripMenuItemVACon;
        private TextBoxTS txtVFOBLSD;
        public TextBoxTS txtRigAnsInjection;
        private ToolStripMenuItem toolStripMenuItemChangeGroup;
        private ContextMenuStrip contextMenuStrip8k;
        private ToolStripMenuItem toolStripMenuItemOffsetBand;
        private LabelTS lblFilterLabel;
        private LabelTS lblModeLabel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuSetup;
        public ToolStripMenuItem menuPower;
        private ToolStripMenuItem menuMemory;
        private ToolStripMenuItem menuDataText;
        private ToolStripMenuItem menuWave;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem mnuHelpContents;
        private ToolStripMenuItem mnuAbout;
        private ToolStripMenuItem menuDisplayControls;
        public ToolStripMenuItem mnuShowTopControls;
        public ToolStripMenuItem mnuShowBandControls;
        public ToolStripMenuItem mnuShowModeControls;
        private ToolStripMenuItem mnuShowSpanControls;
        private ToolStripMenuItem mnuShowFilterControls;
        private ToolStripMenuItem mnuShowSDRControls;
        private ToolStripMenuItem menuSpots;
        private CheckBoxTS chkEnableSubRX;
        private ContextMenuStrip contextMenuStripShowEQ;
        private ToolStripMenuItem toolStripMenuItemShowEQ;
        private ToolStripMenuItem toolStripMenuItemIncBandstack;
        private System.Windows.Forms.CheckBoxTS chkVFOSplit;
        private System.Windows.Forms.ButtonTS btnVFOSwap;
        private System.Windows.Forms.ButtonTS btnVFOAtoB;
        private System.Windows.Forms.ButtonTS btnZeroBeat;
        private PanelTS panelModeOrion;
        private RadioButtonTS radModeOAM;
        private RadioButtonTS radModeOLSB;
        private RadioButtonTS radModeOUSB;
        private RadioButtonTS radModeOLCW;
        private RadioButtonTS radModeOUCW;
        private RadioButtonTS radModeOFM;
        private RadioButtonTS radModeOFSK;
        private ToolStripMenuItem toolStripMenuItemDecBandstack;
        private ToolStripMenuItem mnuHelpIndex;
        private ToolStripMenuItem mnuMacros;
        private ToolStripMenuItem mnuHideAll;
        private PanelTS panelSpan;

		#endregion

		#region Constructor and Destructor
		// ======================================================
		// Constructor and Destructor
		// ======================================================

		public Console(string[] args)
		{
            foreach (string s in args)
            {
                if (s.StartsWith("-datapath:"))
                {
                    string path = s.Trim().Substring(s.Trim().IndexOf(":") + 1);
                    if (path.EndsWith("\"")) path = path.Substring(0, path.Length - 1);
                    if (!path.EndsWith("\\")) path += "\\";
                    if (Directory.Exists(path))
                        AppDataPath = path;
                }
            }

            if (app_data_path == "")
            {
                //Assembly assembly = Assembly.GetExecutingAssembly();
                //FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
                //string version = fvi.FileVersion.Substring(0, fvi.FileVersion.LastIndexOf("."));
                AppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                    + "\\NaP3\\";
            }

#if(DEBUG)
            AppDataPath += "Debug\\";
#endif
            if (!Directory.Exists(app_data_path))
                Directory.CreateDirectory(app_data_path);

			Splash.ShowSplashScreen();							// Start splash screen
			InitializeComponent();								// Windows Forms Generated Code

            // for resizing
            GrabConsoleSizeBasis();
            MinimumSize = this.Size;

			Splash.SetStatus("Initializing Database");			// Set progress point
			DB.Init();											// Initialize the database

            Application.DoEvents();
			Splash.SetStatus("Initializing DSP Radio");			// Set progress point
			radio = new Radio(this.AppDataPath);				// Initialize the Radio processor

            Splash.SetStatus("Initializing PortAudio");			// Set progress point
		    PA19.PA_Initialize();							// Initialize the audio interface
			Splash.SetStatus("Loading NaP3");				    // Set progress point
			Splash.SplashForm.Owner = this;						// So that main form will show/focus when splash disappears

            InitConsole();										// Initialize all forms and main variables
			
			Splash.SetStatus("Finished");						// Set progress point
			// Activates double buffering
			//SetStyle(ControlStyles.DoubleBuffer, true);

            this.SetStyle(ControlStyles.UserPaint |
               ControlStyles.AllPaintingInWmPaint |
               ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

			Splash.CloseForm();									// End splash screen

			// W1CEG: Add Rig Name to Title.
			this.updateConsoleTitle();

            // permanent offset 
            rx1_meter_cal_offset = -48.9f;
            //rx1_meter_cal_offset = -37.45f;
            // rx1_meter_cal_offset = -22.43533f; // orig

            // permanent offset 
            RX1DisplayCalOffset = -88.0f;
            //RX1DisplayCalOffset = -76.25f;
            // RX1DisplayCalOffset = -48.62103f; // orig

			foreach(string s in args)
			{
				if(s == "-autostart")
					PowerOn = true;
			}

//#if (DEBUG)
//            this.txtRigAnsInjection.Visible = true;
//#else
            this.txtRigAnsInjection.Visible = false;
//#endif
            initializing = false;
		}

        private int dispose_count = 0;
		public bool reset_db = false;
		protected override void Dispose( bool disposing )
		{
            dispose_count++;
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
            SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged; // detach powerstate event handler
            ExitConsole();
			if(reset_db)
			{
				string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop); 
				string datetime = DateTime.Now.ToShortDateString().Replace("/", "-")+"_"+
					DateTime.Now.ToShortTimeString().Replace(":", ".");

                File.Copy(app_data_path + "\\NaP3.xml", desktop + "\\NaP3_database_" + datetime + ".xml");
                File.Delete(app_data_path + "\\NaP3.xml");
			}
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Console));
            this.timer_peak_text = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnZeroBeat = new System.Windows.Forms.ButtonTS();
            this.chkVFOSplit = new System.Windows.Forms.CheckBoxTS();
            this.contextMenuStripShowTX = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemShowTX = new System.Windows.Forms.ToolStripMenuItem();
            this.btnVFOSwap = new System.Windows.Forms.ButtonTS();
            this.btnVFOAtoB = new System.Windows.Forms.ButtonTS();
            this.chkEnableSubRX = new System.Windows.Forms.CheckBoxTS();
            this.ptbSpan = new NaP3.PrettyTrackBar();
            this.chkDisplayFixed = new System.Windows.Forms.CheckBoxTS();
            this.contextMenuStripAlignSpan = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemWholeSpan = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemHalfSpan = new System.Windows.Forms.ToolStripMenuItem();
            this.chkDisplayPeak = new System.Windows.Forms.CheckBoxTS();
            this.comboDisplayMode = new System.Windows.Forms.ComboBoxTS();
            this.chkDisplayAVG = new System.Windows.Forms.CheckBoxTS();
            this.btnDisplayPanCenter = new System.Windows.Forms.ButtonTS();
            this.radFilter1 = new System.Windows.Forms.RadioButtonTS();
            this.contextMenuStripFilterRX1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemRX1FilterConfigure = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemRX1FilterReset = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemChangeGroup = new System.Windows.Forms.ToolStripMenuItem();
            this.radFilter2 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter7 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter3 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter6 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter4 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter5 = new System.Windows.Forms.RadioButtonTS();
            this.radFilterVAR = new System.Windows.Forms.RadioButtonTS();
            this.radModeK3AM = new System.Windows.Forms.RadioButtonTS();
            this.radModeK3SSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeK3CW = new System.Windows.Forms.RadioButtonTS();
            this.radModeK3FM = new System.Windows.Forms.RadioButtonTS();
            this.radModeK3DATA = new System.Windows.Forms.RadioButtonTS();
            this.radBand6 = new System.Windows.Forms.RadioButtonTS();
            this.contextMenuStrip8k = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemIncBandstack = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemDecBandstack = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemOffsetBand = new System.Windows.Forms.ToolStripMenuItem();
            this.radBandGEN = new System.Windows.Forms.RadioButtonTS();
            this.radBand2 = new System.Windows.Forms.RadioButtonTS();
            this.radBand10 = new System.Windows.Forms.RadioButtonTS();
            this.radBand12 = new System.Windows.Forms.RadioButtonTS();
            this.radBand15 = new System.Windows.Forms.RadioButtonTS();
            this.radBand17 = new System.Windows.Forms.RadioButtonTS();
            this.radBand20 = new System.Windows.Forms.RadioButtonTS();
            this.radBand30 = new System.Windows.Forms.RadioButtonTS();
            this.radBand40 = new System.Windows.Forms.RadioButtonTS();
            this.radBand60 = new System.Windows.Forms.RadioButtonTS();
            this.radBand160 = new System.Windows.Forms.RadioButtonTS();
            this.radBand80 = new System.Windows.Forms.RadioButtonTS();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.chkNR = new System.Windows.Forms.CheckBoxTS();
            this.comboAGC = new System.Windows.Forms.ComboBoxTS();
            this.lblAGC = new System.Windows.Forms.LabelTS();
            this.chkBIN = new System.Windows.Forms.CheckBoxTS();
            this.chkANF = new System.Windows.Forms.CheckBoxTS();
            this.chkDSPNB2 = new System.Windows.Forms.CheckBoxTS();
            this.ptbSubRXGain = new NaP3.PrettyTrackBar();
            this.contextMenuStripVAC = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemVACon = new System.Windows.Forms.ToolStripMenuItem();
            this.chkRXEQ = new System.Windows.Forms.CheckBoxTS();
            this.contextMenuStripShowEQ = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemShowEQ = new System.Windows.Forms.ToolStripMenuItem();
            this.chkNB = new System.Windows.Forms.CheckBoxTS();
            this.ptbMainRXGain = new NaP3.PrettyTrackBar();
            this.chkMUT = new System.Windows.Forms.CheckBoxTS();
            this.ptbRF = new NaP3.PrettyTrackBar();
            this.lblRF = new System.Windows.Forms.LabelTS();
            this.chkSquelch = new System.Windows.Forms.CheckBoxTS();
            this.ptbSquelch = new NaP3.PrettyTrackBar();
            this.comboMeterDisplayMode = new System.Windows.Forms.ComboBoxTS();
            this.comboDSPFFTBufSize = new System.Windows.Forms.ComboBoxTS();
            this.radModeAM = new System.Windows.Forms.RadioButtonTS();
            this.radModeLSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeSAM = new System.Windows.Forms.RadioButtonTS();
            this.radModeCWL = new System.Windows.Forms.RadioButtonTS();
            this.radModeUSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeCWU = new System.Windows.Forms.RadioButtonTS();
            this.radModeFMN = new System.Windows.Forms.RadioButtonTS();
            this.radModeDIGU = new System.Windows.Forms.RadioButtonTS();
            this.radModeDIGL = new System.Windows.Forms.RadioButtonTS();
            this.radModeYAMFM = new System.Windows.Forms.RadioButtonTS();
            this.radModeYUSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeYLSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeYCW = new System.Windows.Forms.RadioButtonTS();
            this.radModePKT = new System.Windows.Forms.RadioButtonTS();
            this.radModeRTTY = new System.Windows.Forms.RadioButtonTS();
            this.comboMeterRXMode = new System.Windows.Forms.ComboBoxTS();
            this.btnTuneStepChangeLarger = new System.Windows.Forms.ButtonTS();
            this.btnTuneStepChangeSmaller = new System.Windows.Forms.ButtonTS();
            this.txtWheelTune = new System.Windows.Forms.TextBoxTS();
            this.radModeOLSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeOUSB = new System.Windows.Forms.RadioButtonTS();
            this.radModeOFSK = new System.Windows.Forms.RadioButtonTS();
            this.timer_clock = new System.Windows.Forms.Timer(this.components);
            this.timer_navigate = new System.Windows.Forms.Timer(this.components);
            this.contextMenuStripAMS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemAMSusb = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAMSlsb = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPower = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMemory = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataText = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDisplayControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowTopControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowSpanControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowBandControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowModeControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowFilterControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShowSDRControls = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHideAll = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSpots = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMacros = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelpContents = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelpIndex = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.panelSpan = new System.Windows.Forms.PanelTS();
            this.panelFilter = new System.Windows.Forms.PanelTS();
            this.panelModeK3 = new System.Windows.Forms.PanelTS();
            this.txtRigAnsInjection = new System.Windows.Forms.TextBoxTS();
            this.panelBandHF = new System.Windows.Forms.PanelTS();
            this.panelDisplay = new System.Windows.Forms.PanelTS();
            this.picDisplay = new System.Windows.Forms.PictureBox();
            this.txtDisplayPeakOffset = new System.Windows.Forms.TextBoxTS();
            this.txtDisplayCursorOffset = new System.Windows.Forms.TextBoxTS();
            this.txtDisplayCursorPower = new System.Windows.Forms.TextBoxTS();
            this.txtDisplayCursorFreq = new System.Windows.Forms.TextBoxTS();
            this.txtDisplayPeakPower = new System.Windows.Forms.TextBoxTS();
            this.txtDisplayPeakFreq = new System.Windows.Forms.TextBoxTS();
            this.btnHidden = new System.Windows.Forms.ButtonTS();
            this.panelSDR = new System.Windows.Forms.PanelTS();
            this.lblAFSub = new System.Windows.Forms.LabelTS();
            this.lblAFMain = new System.Windows.Forms.LabelTS();
            this.picSquelch = new System.Windows.Forms.PictureBox();
            this.grpVFOA = new System.Windows.Forms.GroupBoxTS();
            this.lblFilterLabel = new System.Windows.Forms.LabelTS();
            this.lblModeLabel = new System.Windows.Forms.LabelTS();
            this.panelVFOAHover = new System.Windows.Forms.Panel();
            this.txtVFOALSD = new System.Windows.Forms.TextBoxTS();
            this.txtVFOAMSD = new System.Windows.Forms.TextBoxTS();
            this.txtVFOAFreq = new System.Windows.Forms.TextBoxTS();
            this.grpMultimeter = new System.Windows.Forms.GroupBoxTS();
            this.picMultiMeterDigital = new System.Windows.Forms.PictureBox();
            this.lblMultiSMeter = new System.Windows.Forms.LabelTS();
            this.panelMode = new System.Windows.Forms.PanelTS();
            this.panelModeY = new System.Windows.Forms.PanelTS();
            this.grpVFOB = new System.Windows.Forms.GroupBoxTS();
            this.txtVFOBLSD = new System.Windows.Forms.TextBoxTS();
            this.panelVFOBHover = new System.Windows.Forms.Panel();
            this.txtVFOBMSD = new System.Windows.Forms.TextBoxTS();
            this.lblVFOBLSD = new System.Windows.Forms.LabelTS();
            this.txtVFOBFreq = new System.Windows.Forms.TextBoxTS();
            this.panelModeOrion = new System.Windows.Forms.PanelTS();
            this.radModeOAM = new System.Windows.Forms.RadioButtonTS();
            this.radModeOLCW = new System.Windows.Forms.RadioButtonTS();
            this.radModeOUCW = new System.Windows.Forms.RadioButtonTS();
            this.radModeOFM = new System.Windows.Forms.RadioButtonTS();
            this.contextMenuStripShowTX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbSpan)).BeginInit();
            this.contextMenuStripAlignSpan.SuspendLayout();
            this.contextMenuStripFilterRX1.SuspendLayout();
            this.contextMenuStrip8k.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbSubRXGain)).BeginInit();
            this.contextMenuStripVAC.SuspendLayout();
            this.contextMenuStripShowEQ.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbMainRXGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbRF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbSquelch)).BeginInit();
            this.contextMenuStripAMS.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panelSpan.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.panelModeK3.SuspendLayout();
            this.panelBandHF.SuspendLayout();
            this.panelDisplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).BeginInit();
            this.panelSDR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSquelch)).BeginInit();
            this.grpVFOA.SuspendLayout();
            this.grpMultimeter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMultiMeterDigital)).BeginInit();
            this.panelMode.SuspendLayout();
            this.panelModeY.SuspendLayout();
            this.grpVFOB.SuspendLayout();
            this.panelModeOrion.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer_peak_text
            // 
            this.timer_peak_text.Interval = 500;
            this.timer_peak_text.Tick += new System.EventHandler(this.timer_peak_text_Tick);
            // 
            // btnZeroBeat
            // 
            resources.ApplyResources(this.btnZeroBeat, "btnZeroBeat");
            this.btnZeroBeat.FlatAppearance.BorderSize = 0;
            this.btnZeroBeat.ForeColor = System.Drawing.SystemColors.Control;
            this.btnZeroBeat.Name = "btnZeroBeat";
            this.toolTip1.SetToolTip(this.btnZeroBeat, resources.GetString("btnZeroBeat.ToolTip"));
            this.btnZeroBeat.Click += new System.EventHandler(this.btnZeroBeat_Click);
            // 
            // chkVFOSplit
            // 
            resources.ApplyResources(this.chkVFOSplit, "chkVFOSplit");
            this.chkVFOSplit.ContextMenuStrip = this.contextMenuStripShowTX;
            this.chkVFOSplit.FlatAppearance.BorderSize = 0;
            this.chkVFOSplit.ForeColor = System.Drawing.SystemColors.Control;
            this.chkVFOSplit.Name = "chkVFOSplit";
            this.toolTip1.SetToolTip(this.chkVFOSplit, resources.GetString("chkVFOSplit.ToolTip"));
            this.chkVFOSplit.CheckedChanged += new System.EventHandler(this.chkVFOSplit_CheckedChanged);
            // 
            // contextMenuStripShowTX
            // 
            this.contextMenuStripShowTX.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemShowTX});
            this.contextMenuStripShowTX.Name = "contextMenuStripShowTX";
            resources.ApplyResources(this.contextMenuStripShowTX, "contextMenuStripShowTX");
            // 
            // toolStripMenuItemShowTX
            // 
            this.toolStripMenuItemShowTX.Checked = true;
            this.toolStripMenuItemShowTX.CheckState = System.Windows.Forms.CheckState.Checked;
            this.toolStripMenuItemShowTX.Name = "toolStripMenuItemShowTX";
            resources.ApplyResources(this.toolStripMenuItemShowTX, "toolStripMenuItemShowTX");
            this.toolStripMenuItemShowTX.Click += new System.EventHandler(this.toolStripMenuItemShowTX_Click);
            // 
            // btnVFOSwap
            // 
            this.btnVFOSwap.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnVFOSwap, "btnVFOSwap");
            this.btnVFOSwap.ForeColor = System.Drawing.SystemColors.Control;
            this.btnVFOSwap.Name = "btnVFOSwap";
            this.toolTip1.SetToolTip(this.btnVFOSwap, resources.GetString("btnVFOSwap.ToolTip"));
            this.btnVFOSwap.Click += new System.EventHandler(this.btnVFOSwap_Click);
            // 
            // btnVFOAtoB
            // 
            this.btnVFOAtoB.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnVFOAtoB, "btnVFOAtoB");
            this.btnVFOAtoB.ForeColor = System.Drawing.SystemColors.Control;
            this.btnVFOAtoB.Name = "btnVFOAtoB";
            this.toolTip1.SetToolTip(this.btnVFOAtoB, resources.GetString("btnVFOAtoB.ToolTip"));
            this.btnVFOAtoB.Click += new System.EventHandler(this.btnVFOAtoB_Click);
            // 
            // chkEnableSubRX
            // 
            resources.ApplyResources(this.chkEnableSubRX, "chkEnableSubRX");
            this.chkEnableSubRX.FlatAppearance.BorderSize = 0;
            this.chkEnableSubRX.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkEnableSubRX.Name = "chkEnableSubRX";
            this.toolTip1.SetToolTip(this.chkEnableSubRX, resources.GetString("chkEnableSubRX.ToolTip"));
            this.chkEnableSubRX.CheckedChanged += new System.EventHandler(this.chkEnableSubRX_CheckedChanged);
            // 
            // ptbSpan
            // 
            resources.ApplyResources(this.ptbSpan, "ptbSpan");
            this.ptbSpan.HeadImage = null;
            this.ptbSpan.LargeChange = 1;
            this.ptbSpan.Maximum = 192;
            this.ptbSpan.Minimum = 1;
            this.ptbSpan.Name = "ptbSpan";
            this.ptbSpan.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ptbSpan.SmallChange = 1;
            this.ptbSpan.TabStop = false;
            this.toolTip1.SetToolTip(this.ptbSpan, resources.GetString("ptbSpan.ToolTip"));
            this.ptbSpan.Value = 1;
            this.ptbSpan.Scroll += new NaP3.PrettyTrackBar.ScrollHandler(this.ptbSpan_Scroll);
            this.ptbSpan.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ptbSpan_MouseClick);
            // 
            // chkDisplayFixed
            // 
            resources.ApplyResources(this.chkDisplayFixed, "chkDisplayFixed");
            this.chkDisplayFixed.ContextMenuStrip = this.contextMenuStripAlignSpan;
            this.chkDisplayFixed.FlatAppearance.BorderSize = 0;
            this.chkDisplayFixed.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkDisplayFixed.Name = "chkDisplayFixed";
            this.toolTip1.SetToolTip(this.chkDisplayFixed, resources.GetString("chkDisplayFixed.ToolTip"));
            this.chkDisplayFixed.CheckedChanged += new System.EventHandler(this.chkDisplayFixed_CheckedChanged);
            // 
            // contextMenuStripAlignSpan
            // 
            this.contextMenuStripAlignSpan.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemWholeSpan,
            this.toolStripMenuItemHalfSpan});
            this.contextMenuStripAlignSpan.Name = "contextMenuStripAlignSpan";
            resources.ApplyResources(this.contextMenuStripAlignSpan, "contextMenuStripAlignSpan");
            // 
            // toolStripMenuItemWholeSpan
            // 
            this.toolStripMenuItemWholeSpan.Checked = true;
            this.toolStripMenuItemWholeSpan.CheckOnClick = true;
            this.toolStripMenuItemWholeSpan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.toolStripMenuItemWholeSpan.Name = "toolStripMenuItemWholeSpan";
            resources.ApplyResources(this.toolStripMenuItemWholeSpan, "toolStripMenuItemWholeSpan");
            this.toolStripMenuItemWholeSpan.Click += new System.EventHandler(this.toolStripMenuItemWholeSpan_Click);
            // 
            // toolStripMenuItemHalfSpan
            // 
            this.toolStripMenuItemHalfSpan.CheckOnClick = true;
            this.toolStripMenuItemHalfSpan.Name = "toolStripMenuItemHalfSpan";
            resources.ApplyResources(this.toolStripMenuItemHalfSpan, "toolStripMenuItemHalfSpan");
            this.toolStripMenuItemHalfSpan.Click += new System.EventHandler(this.toolStripMenuItemHalfSpan_Click);
            // 
            // chkDisplayPeak
            // 
            resources.ApplyResources(this.chkDisplayPeak, "chkDisplayPeak");
            this.chkDisplayPeak.FlatAppearance.BorderSize = 0;
            this.chkDisplayPeak.ForeColor = System.Drawing.SystemColors.Control;
            this.chkDisplayPeak.Name = "chkDisplayPeak";
            this.toolTip1.SetToolTip(this.chkDisplayPeak, resources.GetString("chkDisplayPeak.ToolTip"));
            this.chkDisplayPeak.CheckedChanged += new System.EventHandler(this.chkDisplayPeak_CheckedChanged);
            // 
            // comboDisplayMode
            // 
            this.comboDisplayMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.comboDisplayMode.DisplayMember = "0";
            this.comboDisplayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDisplayMode.DropDownWidth = 88;
            resources.ApplyResources(this.comboDisplayMode, "comboDisplayMode");
            this.comboDisplayMode.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.comboDisplayMode.Name = "comboDisplayMode";
            this.toolTip1.SetToolTip(this.comboDisplayMode, resources.GetString("comboDisplayMode.ToolTip"));
            this.comboDisplayMode.SelectedIndexChanged += new System.EventHandler(this.comboDisplayMode_SelectedIndexChanged);
            // 
            // chkDisplayAVG
            // 
            resources.ApplyResources(this.chkDisplayAVG, "chkDisplayAVG");
            this.chkDisplayAVG.FlatAppearance.BorderSize = 0;
            this.chkDisplayAVG.ForeColor = System.Drawing.SystemColors.Control;
            this.chkDisplayAVG.Name = "chkDisplayAVG";
            this.toolTip1.SetToolTip(this.chkDisplayAVG, resources.GetString("chkDisplayAVG.ToolTip"));
            this.chkDisplayAVG.CheckedChanged += new System.EventHandler(this.chkDisplayAVG_CheckedChanged);
            // 
            // btnDisplayPanCenter
            // 
            this.btnDisplayPanCenter.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnDisplayPanCenter, "btnDisplayPanCenter");
            this.btnDisplayPanCenter.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDisplayPanCenter.Name = "btnDisplayPanCenter";
            this.btnDisplayPanCenter.Tag = "";
            this.toolTip1.SetToolTip(this.btnDisplayPanCenter, resources.GetString("btnDisplayPanCenter.ToolTip"));
            this.btnDisplayPanCenter.UseVisualStyleBackColor = false;
            this.btnDisplayPanCenter.Click += new System.EventHandler(this.btnDisplayPanCenter_Click);
            // 
            // radFilter1
            // 
            resources.ApplyResources(this.radFilter1, "radFilter1");
            this.radFilter1.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter1.FlatAppearance.BorderSize = 0;
            this.radFilter1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter1.Name = "radFilter1";
            this.toolTip1.SetToolTip(this.radFilter1, resources.GetString("radFilter1.ToolTip"));
            this.radFilter1.CheckedChanged += new System.EventHandler(this.radFilter1_CheckedChanged);
            this.radFilter1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // contextMenuStripFilterRX1
            // 
            this.contextMenuStripFilterRX1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemRX1FilterConfigure,
            this.toolStripMenuItemRX1FilterReset,
            this.toolStripMenuItemChangeGroup});
            this.contextMenuStripFilterRX1.Name = "contextMenuStripFilterRX1";
            resources.ApplyResources(this.contextMenuStripFilterRX1, "contextMenuStripFilterRX1");
            // 
            // toolStripMenuItemRX1FilterConfigure
            // 
            this.toolStripMenuItemRX1FilterConfigure.Name = "toolStripMenuItemRX1FilterConfigure";
            resources.ApplyResources(this.toolStripMenuItemRX1FilterConfigure, "toolStripMenuItemRX1FilterConfigure");
            this.toolStripMenuItemRX1FilterConfigure.Click += new System.EventHandler(this.toolStripMenuItemRX1FilterConfigure_Click);
            // 
            // toolStripMenuItemRX1FilterReset
            // 
            this.toolStripMenuItemRX1FilterReset.Name = "toolStripMenuItemRX1FilterReset";
            resources.ApplyResources(this.toolStripMenuItemRX1FilterReset, "toolStripMenuItemRX1FilterReset");
            this.toolStripMenuItemRX1FilterReset.Click += new System.EventHandler(this.toolStripMenuItemRX1FilterReset_Click);
            // 
            // toolStripMenuItemChangeGroup
            // 
            this.toolStripMenuItemChangeGroup.Name = "toolStripMenuItemChangeGroup";
            resources.ApplyResources(this.toolStripMenuItemChangeGroup, "toolStripMenuItemChangeGroup");
            this.toolStripMenuItemChangeGroup.Click += new System.EventHandler(this.toolStripMenuItemChangeGroup_Click);
            // 
            // radFilter2
            // 
            resources.ApplyResources(this.radFilter2, "radFilter2");
            this.radFilter2.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter2.FlatAppearance.BorderSize = 0;
            this.radFilter2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter2.Name = "radFilter2";
            this.toolTip1.SetToolTip(this.radFilter2, resources.GetString("radFilter2.ToolTip"));
            this.radFilter2.CheckedChanged += new System.EventHandler(this.radFilter2_CheckedChanged);
            this.radFilter2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilter7
            // 
            resources.ApplyResources(this.radFilter7, "radFilter7");
            this.radFilter7.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter7.FlatAppearance.BorderSize = 0;
            this.radFilter7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter7.Name = "radFilter7";
            this.toolTip1.SetToolTip(this.radFilter7, resources.GetString("radFilter7.ToolTip"));
            this.radFilter7.CheckedChanged += new System.EventHandler(this.radFilter7_CheckedChanged);
            this.radFilter7.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilter3
            // 
            resources.ApplyResources(this.radFilter3, "radFilter3");
            this.radFilter3.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter3.FlatAppearance.BorderSize = 0;
            this.radFilter3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter3.Name = "radFilter3";
            this.toolTip1.SetToolTip(this.radFilter3, resources.GetString("radFilter3.ToolTip"));
            this.radFilter3.CheckedChanged += new System.EventHandler(this.radFilter3_CheckedChanged);
            this.radFilter3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilter6
            // 
            resources.ApplyResources(this.radFilter6, "radFilter6");
            this.radFilter6.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter6.FlatAppearance.BorderSize = 0;
            this.radFilter6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter6.Name = "radFilter6";
            this.toolTip1.SetToolTip(this.radFilter6, resources.GetString("radFilter6.ToolTip"));
            this.radFilter6.CheckedChanged += new System.EventHandler(this.radFilter6_CheckedChanged);
            this.radFilter6.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilter4
            // 
            resources.ApplyResources(this.radFilter4, "radFilter4");
            this.radFilter4.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter4.FlatAppearance.BorderSize = 0;
            this.radFilter4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter4.Name = "radFilter4";
            this.toolTip1.SetToolTip(this.radFilter4, resources.GetString("radFilter4.ToolTip"));
            this.radFilter4.CheckedChanged += new System.EventHandler(this.radFilter4_CheckedChanged);
            this.radFilter4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilter5
            // 
            resources.ApplyResources(this.radFilter5, "radFilter5");
            this.radFilter5.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilter5.FlatAppearance.BorderSize = 0;
            this.radFilter5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilter5.Name = "radFilter5";
            this.toolTip1.SetToolTip(this.radFilter5, resources.GetString("radFilter5.ToolTip"));
            this.radFilter5.CheckedChanged += new System.EventHandler(this.radFilter5_CheckedChanged);
            this.radFilter5.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radFilterVAR
            // 
            resources.ApplyResources(this.radFilterVAR, "radFilterVAR");
            this.radFilterVAR.ContextMenuStrip = this.contextMenuStripFilterRX1;
            this.radFilterVAR.FlatAppearance.BorderSize = 0;
            this.radFilterVAR.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radFilterVAR.Name = "radFilterVAR";
            this.toolTip1.SetToolTip(this.radFilterVAR, resources.GetString("radFilterVAR.ToolTip"));
            this.radFilterVAR.CheckedChanged += new System.EventHandler(this.radFilterVAR_CheckedChanged);
            this.radFilterVAR.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radFilter_MouseDown);
            // 
            // radModeK3AM
            // 
            resources.ApplyResources(this.radModeK3AM, "radModeK3AM");
            this.radModeK3AM.FlatAppearance.BorderSize = 0;
            this.radModeK3AM.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeK3AM.Name = "radModeK3AM";
            this.toolTip1.SetToolTip(this.radModeK3AM, resources.GetString("radModeK3AM.ToolTip"));
            this.radModeK3AM.Click += new System.EventHandler(this.radModeK3AM_Click);
            this.radModeK3AM.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radModeK3AM_MouseDown);
            // 
            // radModeK3SSB
            // 
            resources.ApplyResources(this.radModeK3SSB, "radModeK3SSB");
            this.radModeK3SSB.FlatAppearance.BorderSize = 0;
            this.radModeK3SSB.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeK3SSB.Name = "radModeK3SSB";
            this.toolTip1.SetToolTip(this.radModeK3SSB, resources.GetString("radModeK3SSB.ToolTip"));
            this.radModeK3SSB.Click += new System.EventHandler(this.radModeK3SSB_Click);
            // 
            // radModeK3CW
            // 
            resources.ApplyResources(this.radModeK3CW, "radModeK3CW");
            this.radModeK3CW.FlatAppearance.BorderSize = 0;
            this.radModeK3CW.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeK3CW.Name = "radModeK3CW";
            this.toolTip1.SetToolTip(this.radModeK3CW, resources.GetString("radModeK3CW.ToolTip"));
            this.radModeK3CW.Click += new System.EventHandler(this.radModeK3CW_Click);
            // 
            // radModeK3FM
            // 
            resources.ApplyResources(this.radModeK3FM, "radModeK3FM");
            this.radModeK3FM.FlatAppearance.BorderSize = 0;
            this.radModeK3FM.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeK3FM.Name = "radModeK3FM";
            this.toolTip1.SetToolTip(this.radModeK3FM, resources.GetString("radModeK3FM.ToolTip"));
            this.radModeK3FM.Click += new System.EventHandler(this.radModeK3FM_Click);
            // 
            // radModeK3DATA
            // 
            resources.ApplyResources(this.radModeK3DATA, "radModeK3DATA");
            this.radModeK3DATA.FlatAppearance.BorderSize = 0;
            this.radModeK3DATA.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeK3DATA.Name = "radModeK3DATA";
            this.toolTip1.SetToolTip(this.radModeK3DATA, resources.GetString("radModeK3DATA.ToolTip"));
            this.radModeK3DATA.Click += new System.EventHandler(this.radModeK3DATA_Click);
            // 
            // radBand6
            // 
            resources.ApplyResources(this.radBand6, "radBand6");
            this.radBand6.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand6.FlatAppearance.BorderSize = 0;
            this.radBand6.ForeColor = System.Drawing.Color.White;
            this.radBand6.Name = "radBand6";
            this.radBand6.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand6, resources.GetString("radBand6.ToolTip"));
            this.radBand6.UseVisualStyleBackColor = true;
            this.radBand6.Click += new System.EventHandler(this.radBand6_Click);
            this.radBand6.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // contextMenuStrip8k
            // 
            this.contextMenuStrip8k.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemIncBandstack,
            this.toolStripMenuItemDecBandstack,
            this.toolStripMenuItemOffsetBand});
            this.contextMenuStrip8k.Name = "contextMenuStrip8k";
            resources.ApplyResources(this.contextMenuStrip8k, "contextMenuStrip8k");
            // 
            // toolStripMenuItemIncBandstack
            // 
            this.toolStripMenuItemIncBandstack.Name = "toolStripMenuItemIncBandstack";
            resources.ApplyResources(this.toolStripMenuItemIncBandstack, "toolStripMenuItemIncBandstack");
            this.toolStripMenuItemIncBandstack.Click += new System.EventHandler(this.toolStripMenuItemIncBandstack_Click);
            // 
            // toolStripMenuItemDecBandstack
            // 
            this.toolStripMenuItemDecBandstack.Name = "toolStripMenuItemDecBandstack";
            resources.ApplyResources(this.toolStripMenuItemDecBandstack, "toolStripMenuItemDecBandstack");
            this.toolStripMenuItemDecBandstack.Click += new System.EventHandler(this.toolStripMenuItemDecBandstack_Click);
            // 
            // toolStripMenuItemOffsetBand
            // 
            this.toolStripMenuItemOffsetBand.Name = "toolStripMenuItemOffsetBand";
            resources.ApplyResources(this.toolStripMenuItemOffsetBand, "toolStripMenuItemOffsetBand");
            this.toolStripMenuItemOffsetBand.Click += new System.EventHandler(this.toolStripMenuItemOffsetBand_Click);
            // 
            // radBandGEN
            // 
            resources.ApplyResources(this.radBandGEN, "radBandGEN");
            this.radBandGEN.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBandGEN.FlatAppearance.BorderSize = 0;
            this.radBandGEN.ForeColor = System.Drawing.Color.White;
            this.radBandGEN.Name = "radBandGEN";
            this.radBandGEN.TabStop = true;
            this.toolTip1.SetToolTip(this.radBandGEN, resources.GetString("radBandGEN.ToolTip"));
            this.radBandGEN.UseVisualStyleBackColor = true;
            this.radBandGEN.Click += new System.EventHandler(this.radBandGEN_Click);
            this.radBandGEN.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand2
            // 
            resources.ApplyResources(this.radBand2, "radBand2");
            this.radBand2.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand2.FlatAppearance.BorderSize = 0;
            this.radBand2.ForeColor = System.Drawing.Color.White;
            this.radBand2.Name = "radBand2";
            this.radBand2.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand2, resources.GetString("radBand2.ToolTip"));
            this.radBand2.UseVisualStyleBackColor = true;
            this.radBand2.Click += new System.EventHandler(this.radBand2_Click);
            this.radBand2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand10
            // 
            resources.ApplyResources(this.radBand10, "radBand10");
            this.radBand10.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand10.FlatAppearance.BorderSize = 0;
            this.radBand10.ForeColor = System.Drawing.Color.White;
            this.radBand10.Name = "radBand10";
            this.radBand10.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand10, resources.GetString("radBand10.ToolTip"));
            this.radBand10.UseVisualStyleBackColor = true;
            this.radBand10.Click += new System.EventHandler(this.radBand10_Click);
            this.radBand10.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand12
            // 
            resources.ApplyResources(this.radBand12, "radBand12");
            this.radBand12.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand12.FlatAppearance.BorderSize = 0;
            this.radBand12.ForeColor = System.Drawing.Color.White;
            this.radBand12.Name = "radBand12";
            this.radBand12.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand12, resources.GetString("radBand12.ToolTip"));
            this.radBand12.UseVisualStyleBackColor = true;
            this.radBand12.Click += new System.EventHandler(this.radBand12_Click);
            this.radBand12.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand15
            // 
            resources.ApplyResources(this.radBand15, "radBand15");
            this.radBand15.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand15.FlatAppearance.BorderSize = 0;
            this.radBand15.ForeColor = System.Drawing.Color.White;
            this.radBand15.Name = "radBand15";
            this.radBand15.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand15, resources.GetString("radBand15.ToolTip"));
            this.radBand15.UseVisualStyleBackColor = true;
            this.radBand15.Click += new System.EventHandler(this.radBand15_Click);
            this.radBand15.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand17
            // 
            resources.ApplyResources(this.radBand17, "radBand17");
            this.radBand17.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand17.FlatAppearance.BorderSize = 0;
            this.radBand17.ForeColor = System.Drawing.Color.White;
            this.radBand17.Name = "radBand17";
            this.radBand17.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand17, resources.GetString("radBand17.ToolTip"));
            this.radBand17.UseVisualStyleBackColor = true;
            this.radBand17.Click += new System.EventHandler(this.radBand17_Click);
            this.radBand17.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand20
            // 
            resources.ApplyResources(this.radBand20, "radBand20");
            this.radBand20.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand20.FlatAppearance.BorderSize = 0;
            this.radBand20.ForeColor = System.Drawing.Color.White;
            this.radBand20.Name = "radBand20";
            this.radBand20.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand20, resources.GetString("radBand20.ToolTip"));
            this.radBand20.UseVisualStyleBackColor = true;
            this.radBand20.Click += new System.EventHandler(this.radBand20_Click);
            this.radBand20.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand30
            // 
            resources.ApplyResources(this.radBand30, "radBand30");
            this.radBand30.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand30.FlatAppearance.BorderSize = 0;
            this.radBand30.ForeColor = System.Drawing.Color.White;
            this.radBand30.Name = "radBand30";
            this.radBand30.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand30, resources.GetString("radBand30.ToolTip"));
            this.radBand30.UseVisualStyleBackColor = true;
            this.radBand30.Click += new System.EventHandler(this.radBand30_Click);
            this.radBand30.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand40
            // 
            resources.ApplyResources(this.radBand40, "radBand40");
            this.radBand40.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand40.FlatAppearance.BorderSize = 0;
            this.radBand40.ForeColor = System.Drawing.Color.White;
            this.radBand40.Name = "radBand40";
            this.radBand40.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand40, resources.GetString("radBand40.ToolTip"));
            this.radBand40.UseVisualStyleBackColor = true;
            this.radBand40.Click += new System.EventHandler(this.radBand40_Click);
            this.radBand40.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand60
            // 
            resources.ApplyResources(this.radBand60, "radBand60");
            this.radBand60.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand60.FlatAppearance.BorderSize = 0;
            this.radBand60.ForeColor = System.Drawing.Color.White;
            this.radBand60.Name = "radBand60";
            this.radBand60.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand60, resources.GetString("radBand60.ToolTip"));
            this.radBand60.UseVisualStyleBackColor = true;
            this.radBand60.Click += new System.EventHandler(this.radBand60_Click);
            this.radBand60.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand160
            // 
            resources.ApplyResources(this.radBand160, "radBand160");
            this.radBand160.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand160.FlatAppearance.BorderSize = 0;
            this.radBand160.ForeColor = System.Drawing.Color.White;
            this.radBand160.Name = "radBand160";
            this.radBand160.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand160, resources.GetString("radBand160.ToolTip"));
            this.radBand160.UseVisualStyleBackColor = true;
            this.radBand160.Click += new System.EventHandler(this.radBand160_Click);
            this.radBand160.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // radBand80
            // 
            resources.ApplyResources(this.radBand80, "radBand80");
            this.radBand80.ContextMenuStrip = this.contextMenuStrip8k;
            this.radBand80.FlatAppearance.BorderSize = 0;
            this.radBand80.ForeColor = System.Drawing.Color.White;
            this.radBand80.Name = "radBand80";
            this.radBand80.TabStop = true;
            this.toolTip1.SetToolTip(this.radBand80, resources.GetString("radBand80.ToolTip"));
            this.radBand80.UseVisualStyleBackColor = true;
            this.radBand80.Click += new System.EventHandler(this.radBand80_Click);
            this.radBand80.MouseDown += new System.Windows.Forms.MouseEventHandler(this.radBand_MouseDown);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Black;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.textBox1, "textBox1");
            this.textBox1.ForeColor = System.Drawing.Color.LightSalmon;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.toolTip1.SetToolTip(this.textBox1, resources.GetString("textBox1.ToolTip"));
            this.textBox1.Click += new System.EventHandler(this.textBox1_Click);
            // 
            // chkNR
            // 
            resources.ApplyResources(this.chkNR, "chkNR");
            this.chkNR.FlatAppearance.BorderSize = 0;
            this.chkNR.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkNR.Name = "chkNR";
            this.toolTip1.SetToolTip(this.chkNR, resources.GetString("chkNR.ToolTip"));
            this.chkNR.CheckedChanged += new System.EventHandler(this.chkNR_CheckedChanged);
            // 
            // comboAGC
            // 
            this.comboAGC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.comboAGC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAGC.DropDownWidth = 48;
            this.comboAGC.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(this.comboAGC, "comboAGC");
            this.comboAGC.Name = "comboAGC";
            this.toolTip1.SetToolTip(this.comboAGC, resources.GetString("comboAGC.ToolTip"));
            this.comboAGC.SelectedIndexChanged += new System.EventHandler(this.comboAGC_SelectedIndexChanged);
            // 
            // lblAGC
            // 
            this.lblAGC.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblAGC, "lblAGC");
            this.lblAGC.Name = "lblAGC";
            this.toolTip1.SetToolTip(this.lblAGC, resources.GetString("lblAGC.ToolTip"));
            // 
            // chkBIN
            // 
            resources.ApplyResources(this.chkBIN, "chkBIN");
            this.chkBIN.FlatAppearance.BorderSize = 0;
            this.chkBIN.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkBIN.Name = "chkBIN";
            this.toolTip1.SetToolTip(this.chkBIN, resources.GetString("chkBIN.ToolTip"));
            this.chkBIN.CheckedChanged += new System.EventHandler(this.chkBIN_CheckedChanged);
            // 
            // chkANF
            // 
            resources.ApplyResources(this.chkANF, "chkANF");
            this.chkANF.FlatAppearance.BorderSize = 0;
            this.chkANF.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkANF.Name = "chkANF";
            this.toolTip1.SetToolTip(this.chkANF, resources.GetString("chkANF.ToolTip"));
            this.chkANF.CheckedChanged += new System.EventHandler(this.chkANF_CheckedChanged);
            // 
            // chkDSPNB2
            // 
            resources.ApplyResources(this.chkDSPNB2, "chkDSPNB2");
            this.chkDSPNB2.FlatAppearance.BorderSize = 0;
            this.chkDSPNB2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkDSPNB2.Name = "chkDSPNB2";
            this.toolTip1.SetToolTip(this.chkDSPNB2, resources.GetString("chkDSPNB2.ToolTip"));
            this.chkDSPNB2.CheckedChanged += new System.EventHandler(this.chkDSPNB2_CheckedChanged);
            // 
            // ptbSubRXGain
            // 
            resources.ApplyResources(this.ptbSubRXGain, "ptbSubRXGain");
            this.ptbSubRXGain.ContextMenuStrip = this.contextMenuStripVAC;
            this.ptbSubRXGain.HeadImage = null;
            this.ptbSubRXGain.LargeChange = 1;
            this.ptbSubRXGain.Maximum = 100;
            this.ptbSubRXGain.Minimum = 0;
            this.ptbSubRXGain.Name = "ptbSubRXGain";
            this.ptbSubRXGain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ptbSubRXGain.SmallChange = 1;
            this.ptbSubRXGain.TabStop = false;
            this.toolTip1.SetToolTip(this.ptbSubRXGain, resources.GetString("ptbSubRXGain.ToolTip"));
            this.ptbSubRXGain.Value = 15;
            this.ptbSubRXGain.Scroll += new NaP3.PrettyTrackBar.ScrollHandler(this.ptbSubRXGain_Scroll);
            // 
            // contextMenuStripVAC
            // 
            this.contextMenuStripVAC.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemVACon});
            this.contextMenuStripVAC.Name = "contextMenuStripVAC";
            resources.ApplyResources(this.contextMenuStripVAC, "contextMenuStripVAC");
            // 
            // toolStripMenuItemVACon
            // 
            this.toolStripMenuItemVACon.CheckOnClick = true;
            this.toolStripMenuItemVACon.Name = "toolStripMenuItemVACon";
            resources.ApplyResources(this.toolStripMenuItemVACon, "toolStripMenuItemVACon");
            this.toolStripMenuItemVACon.Click += new System.EventHandler(this.toolStripMenuItemVACon_Click);
            // 
            // chkRXEQ
            // 
            resources.ApplyResources(this.chkRXEQ, "chkRXEQ");
            this.chkRXEQ.ContextMenuStrip = this.contextMenuStripShowEQ;
            this.chkRXEQ.FlatAppearance.BorderSize = 0;
            this.chkRXEQ.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkRXEQ.Name = "chkRXEQ";
            this.toolTip1.SetToolTip(this.chkRXEQ, resources.GetString("chkRXEQ.ToolTip"));
            this.chkRXEQ.CheckedChanged += new System.EventHandler(this.chkRXEQ_CheckedChanged);
            // 
            // contextMenuStripShowEQ
            // 
            this.contextMenuStripShowEQ.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemShowEQ});
            this.contextMenuStripShowEQ.Name = "contextMenuStripShowEQ";
            resources.ApplyResources(this.contextMenuStripShowEQ, "contextMenuStripShowEQ");
            // 
            // toolStripMenuItemShowEQ
            // 
            this.toolStripMenuItemShowEQ.CheckOnClick = true;
            this.toolStripMenuItemShowEQ.Name = "toolStripMenuItemShowEQ";
            resources.ApplyResources(this.toolStripMenuItemShowEQ, "toolStripMenuItemShowEQ");
            this.toolStripMenuItemShowEQ.Click += new System.EventHandler(this.toolStripMenuItemShowEQ_Click);
            // 
            // chkNB
            // 
            resources.ApplyResources(this.chkNB, "chkNB");
            this.chkNB.FlatAppearance.BorderSize = 0;
            this.chkNB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkNB.Name = "chkNB";
            this.toolTip1.SetToolTip(this.chkNB, resources.GetString("chkNB.ToolTip"));
            this.chkNB.CheckedChanged += new System.EventHandler(this.chkNB_CheckedChanged);
            // 
            // ptbMainRXGain
            // 
            resources.ApplyResources(this.ptbMainRXGain, "ptbMainRXGain");
            this.ptbMainRXGain.ContextMenuStrip = this.contextMenuStripVAC;
            this.ptbMainRXGain.HeadImage = null;
            this.ptbMainRXGain.LargeChange = 1;
            this.ptbMainRXGain.Maximum = 100;
            this.ptbMainRXGain.Minimum = 0;
            this.ptbMainRXGain.Name = "ptbMainRXGain";
            this.ptbMainRXGain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ptbMainRXGain.SmallChange = 1;
            this.ptbMainRXGain.TabStop = false;
            this.toolTip1.SetToolTip(this.ptbMainRXGain, resources.GetString("ptbMainRXGain.ToolTip"));
            this.ptbMainRXGain.Value = 15;
            this.ptbMainRXGain.Scroll += new NaP3.PrettyTrackBar.ScrollHandler(this.ptbMainRXGain_Scroll);
            // 
            // chkMUT
            // 
            resources.ApplyResources(this.chkMUT, "chkMUT");
            this.chkMUT.Checked = true;
            this.chkMUT.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMUT.FlatAppearance.BorderSize = 0;
            this.chkMUT.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkMUT.Name = "chkMUT";
            this.toolTip1.SetToolTip(this.chkMUT, resources.GetString("chkMUT.ToolTip"));
            this.chkMUT.CheckedChanged += new System.EventHandler(this.chkMUT_CheckedChanged);
            // 
            // ptbRF
            // 
            resources.ApplyResources(this.ptbRF, "ptbRF");
            this.ptbRF.HeadImage = null;
            this.ptbRF.LargeChange = 1;
            this.ptbRF.Maximum = 120;
            this.ptbRF.Minimum = -20;
            this.ptbRF.Name = "ptbRF";
            this.ptbRF.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ptbRF.SmallChange = 1;
            this.ptbRF.TabStop = false;
            this.toolTip1.SetToolTip(this.ptbRF, resources.GetString("ptbRF.ToolTip"));
            this.ptbRF.Value = 70;
            this.ptbRF.Scroll += new NaP3.PrettyTrackBar.ScrollHandler(this.ptbRF_Scroll);
            // 
            // lblRF
            // 
            this.lblRF.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblRF, "lblRF");
            this.lblRF.Name = "lblRF";
            this.toolTip1.SetToolTip(this.lblRF, resources.GetString("lblRF.ToolTip"));
            // 
            // chkSquelch
            // 
            resources.ApplyResources(this.chkSquelch, "chkSquelch");
            this.chkSquelch.FlatAppearance.BorderSize = 0;
            this.chkSquelch.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkSquelch.Name = "chkSquelch";
            this.toolTip1.SetToolTip(this.chkSquelch, resources.GetString("chkSquelch.ToolTip"));
            this.chkSquelch.CheckedChanged += new System.EventHandler(this.chkSquelch_CheckedChanged);
            // 
            // ptbSquelch
            // 
            resources.ApplyResources(this.ptbSquelch, "ptbSquelch");
            this.ptbSquelch.HeadImage = null;
            this.ptbSquelch.LargeChange = 1;
            this.ptbSquelch.Maximum = 0;
            this.ptbSquelch.Minimum = -160;
            this.ptbSquelch.Name = "ptbSquelch";
            this.ptbSquelch.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.ptbSquelch.SmallChange = 1;
            this.ptbSquelch.TabStop = false;
            this.toolTip1.SetToolTip(this.ptbSquelch, resources.GetString("ptbSquelch.ToolTip"));
            this.ptbSquelch.Value = -150;
            this.ptbSquelch.Scroll += new NaP3.PrettyTrackBar.ScrollHandler(this.ptbSquelch_Scroll);
            // 
            // comboMeterDisplayMode
            // 
            this.comboMeterDisplayMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.comboMeterDisplayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMeterDisplayMode.DropDownWidth = 72;
            this.comboMeterDisplayMode.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(this.comboMeterDisplayMode, "comboMeterDisplayMode");
            this.comboMeterDisplayMode.Name = "comboMeterDisplayMode";
            this.toolTip1.SetToolTip(this.comboMeterDisplayMode, resources.GetString("comboMeterDisplayMode.ToolTip"));
            this.comboMeterDisplayMode.SelectedIndexChanged += new System.EventHandler(this.comboMeterDisplayMode_SelectedIndexChanged);
            this.comboMeterDisplayMode.LostFocus += new System.EventHandler(this.comboMeterDisplayMode_LostFocus);
            // 
            // comboDSPFFTBufSize
            // 
            this.comboDSPFFTBufSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPFFTBufSize.DropDownWidth = 64;
            resources.ApplyResources(this.comboDSPFFTBufSize, "comboDSPFFTBufSize");
            this.comboDSPFFTBufSize.Items.AddRange(new object[] {
            resources.GetString("comboDSPFFTBufSize.Items"),
            resources.GetString("comboDSPFFTBufSize.Items1"),
            resources.GetString("comboDSPFFTBufSize.Items2"),
            resources.GetString("comboDSPFFTBufSize.Items3"),
            resources.GetString("comboDSPFFTBufSize.Items4"),
            resources.GetString("comboDSPFFTBufSize.Items5")});
            this.comboDSPFFTBufSize.Name = "comboDSPFFTBufSize";
            this.toolTip1.SetToolTip(this.comboDSPFFTBufSize, resources.GetString("comboDSPFFTBufSize.ToolTip"));
            this.comboDSPFFTBufSize.SelectedIndexChanged += new System.EventHandler(this.comboDSPFFTBufSize_SelectedIndexChanged);
            // 
            // radModeAM
            // 
            resources.ApplyResources(this.radModeAM, "radModeAM");
            this.radModeAM.FlatAppearance.BorderSize = 0;
            this.radModeAM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeAM.Name = "radModeAM";
            this.toolTip1.SetToolTip(this.radModeAM, resources.GetString("radModeAM.ToolTip"));
            this.radModeAM.CheckedChanged += new System.EventHandler(this.radModeAM_CheckedChanged);
            // 
            // radModeLSB
            // 
            resources.ApplyResources(this.radModeLSB, "radModeLSB");
            this.radModeLSB.FlatAppearance.BorderSize = 0;
            this.radModeLSB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeLSB.Name = "radModeLSB";
            this.toolTip1.SetToolTip(this.radModeLSB, resources.GetString("radModeLSB.ToolTip"));
            this.radModeLSB.CheckedChanged += new System.EventHandler(this.radModeLSB_CheckedChanged);
            // 
            // radModeSAM
            // 
            resources.ApplyResources(this.radModeSAM, "radModeSAM");
            this.radModeSAM.FlatAppearance.BorderSize = 0;
            this.radModeSAM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeSAM.Name = "radModeSAM";
            this.toolTip1.SetToolTip(this.radModeSAM, resources.GetString("radModeSAM.ToolTip"));
            this.radModeSAM.CheckedChanged += new System.EventHandler(this.radModeSAM_CheckedChanged);
            // 
            // radModeCWL
            // 
            resources.ApplyResources(this.radModeCWL, "radModeCWL");
            this.radModeCWL.FlatAppearance.BorderSize = 0;
            this.radModeCWL.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeCWL.Name = "radModeCWL";
            this.toolTip1.SetToolTip(this.radModeCWL, resources.GetString("radModeCWL.ToolTip"));
            this.radModeCWL.CheckedChanged += new System.EventHandler(this.radModeCWL_CheckedChanged);
            // 
            // radModeUSB
            // 
            resources.ApplyResources(this.radModeUSB, "radModeUSB");
            this.radModeUSB.BackColor = System.Drawing.SystemColors.Control;
            this.radModeUSB.FlatAppearance.BorderSize = 0;
            this.radModeUSB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeUSB.Name = "radModeUSB";
            this.toolTip1.SetToolTip(this.radModeUSB, resources.GetString("radModeUSB.ToolTip"));
            this.radModeUSB.UseVisualStyleBackColor = false;
            this.radModeUSB.CheckedChanged += new System.EventHandler(this.radModeUSB_CheckedChanged);
            // 
            // radModeCWU
            // 
            resources.ApplyResources(this.radModeCWU, "radModeCWU");
            this.radModeCWU.FlatAppearance.BorderSize = 0;
            this.radModeCWU.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeCWU.Name = "radModeCWU";
            this.toolTip1.SetToolTip(this.radModeCWU, resources.GetString("radModeCWU.ToolTip"));
            this.radModeCWU.CheckedChanged += new System.EventHandler(this.radModeCWU_CheckedChanged);
            // 
            // radModeFMN
            // 
            resources.ApplyResources(this.radModeFMN, "radModeFMN");
            this.radModeFMN.FlatAppearance.BorderSize = 0;
            this.radModeFMN.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeFMN.Name = "radModeFMN";
            this.toolTip1.SetToolTip(this.radModeFMN, resources.GetString("radModeFMN.ToolTip"));
            this.radModeFMN.CheckedChanged += new System.EventHandler(this.radModeFMN_CheckedChanged);
            // 
            // radModeDIGU
            // 
            resources.ApplyResources(this.radModeDIGU, "radModeDIGU");
            this.radModeDIGU.FlatAppearance.BorderSize = 0;
            this.radModeDIGU.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeDIGU.Name = "radModeDIGU";
            this.toolTip1.SetToolTip(this.radModeDIGU, resources.GetString("radModeDIGU.ToolTip"));
            this.radModeDIGU.CheckedChanged += new System.EventHandler(this.radModeDIGU_CheckedChanged);
            // 
            // radModeDIGL
            // 
            resources.ApplyResources(this.radModeDIGL, "radModeDIGL");
            this.radModeDIGL.FlatAppearance.BorderSize = 0;
            this.radModeDIGL.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeDIGL.Name = "radModeDIGL";
            this.toolTip1.SetToolTip(this.radModeDIGL, resources.GetString("radModeDIGL.ToolTip"));
            this.radModeDIGL.CheckedChanged += new System.EventHandler(this.radModeDIGL_CheckedChanged);
            // 
            // radModeYAMFM
            // 
            resources.ApplyResources(this.radModeYAMFM, "radModeYAMFM");
            this.radModeYAMFM.FlatAppearance.BorderSize = 0;
            this.radModeYAMFM.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeYAMFM.Name = "radModeYAMFM";
            this.toolTip1.SetToolTip(this.radModeYAMFM, resources.GetString("radModeYAMFM.ToolTip"));
            this.radModeYAMFM.Click += new System.EventHandler(this.radModeYAMFM_Click);
            // 
            // radModeYUSB
            // 
            resources.ApplyResources(this.radModeYUSB, "radModeYUSB");
            this.radModeYUSB.FlatAppearance.BorderSize = 0;
            this.radModeYUSB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeYUSB.Name = "radModeYUSB";
            this.toolTip1.SetToolTip(this.radModeYUSB, resources.GetString("radModeYUSB.ToolTip"));
            this.radModeYUSB.CheckedChanged += new System.EventHandler(this.radModeYUSB_CheckedChanged);
            // 
            // radModeYLSB
            // 
            resources.ApplyResources(this.radModeYLSB, "radModeYLSB");
            this.radModeYLSB.FlatAppearance.BorderSize = 0;
            this.radModeYLSB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeYLSB.Name = "radModeYLSB";
            this.toolTip1.SetToolTip(this.radModeYLSB, resources.GetString("radModeYLSB.ToolTip"));
            this.radModeYLSB.CheckedChanged += new System.EventHandler(this.radModeYLSB_CheckedChanged);
            // 
            // radModeYCW
            // 
            resources.ApplyResources(this.radModeYCW, "radModeYCW");
            this.radModeYCW.FlatAppearance.BorderSize = 0;
            this.radModeYCW.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeYCW.Name = "radModeYCW";
            this.toolTip1.SetToolTip(this.radModeYCW, resources.GetString("radModeYCW.ToolTip"));
            this.radModeYCW.Click += new System.EventHandler(this.radModeYCW_Click);
            // 
            // radModePKT
            // 
            resources.ApplyResources(this.radModePKT, "radModePKT");
            this.radModePKT.FlatAppearance.BorderSize = 0;
            this.radModePKT.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModePKT.Name = "radModePKT";
            this.toolTip1.SetToolTip(this.radModePKT, resources.GetString("radModePKT.ToolTip"));
            this.radModePKT.Click += new System.EventHandler(this.radModePKT_Click);
            // 
            // radModeRTTY
            // 
            resources.ApplyResources(this.radModeRTTY, "radModeRTTY");
            this.radModeRTTY.FlatAppearance.BorderSize = 0;
            this.radModeRTTY.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radModeRTTY.Name = "radModeRTTY";
            this.toolTip1.SetToolTip(this.radModeRTTY, resources.GetString("radModeRTTY.ToolTip"));
            this.radModeRTTY.Click += new System.EventHandler(this.radModeRTTY_Click);
            // 
            // comboMeterRXMode
            // 
            this.comboMeterRXMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.comboMeterRXMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMeterRXMode.DropDownWidth = 72;
            this.comboMeterRXMode.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(this.comboMeterRXMode, "comboMeterRXMode");
            this.comboMeterRXMode.Name = "comboMeterRXMode";
            this.toolTip1.SetToolTip(this.comboMeterRXMode, resources.GetString("comboMeterRXMode.ToolTip"));
            this.comboMeterRXMode.SelectedIndexChanged += new System.EventHandler(this.comboMeterRXMode_SelectedIndexChanged);
            this.comboMeterRXMode.LostFocus += new System.EventHandler(this.comboMeterRXMode_LostFocus);
            // 
            // btnTuneStepChangeLarger
            // 
            this.btnTuneStepChangeLarger.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTuneStepChangeLarger, "btnTuneStepChangeLarger");
            this.btnTuneStepChangeLarger.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnTuneStepChangeLarger.Name = "btnTuneStepChangeLarger";
            this.toolTip1.SetToolTip(this.btnTuneStepChangeLarger, resources.GetString("btnTuneStepChangeLarger.ToolTip"));
            this.btnTuneStepChangeLarger.Click += new System.EventHandler(this.btnTuneStepChangeLarger_Click);
            // 
            // btnTuneStepChangeSmaller
            // 
            this.btnTuneStepChangeSmaller.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnTuneStepChangeSmaller, "btnTuneStepChangeSmaller");
            this.btnTuneStepChangeSmaller.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnTuneStepChangeSmaller.Name = "btnTuneStepChangeSmaller";
            this.toolTip1.SetToolTip(this.btnTuneStepChangeSmaller, resources.GetString("btnTuneStepChangeSmaller.ToolTip"));
            this.btnTuneStepChangeSmaller.Click += new System.EventHandler(this.btnTuneStepChangeSmaller_Click);
            // 
            // txtWheelTune
            // 
            this.txtWheelTune.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(46)))), ((int)(((byte)(46)))));
            this.txtWheelTune.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWheelTune.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtWheelTune, "txtWheelTune");
            this.txtWheelTune.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtWheelTune.Name = "txtWheelTune";
            this.txtWheelTune.ReadOnly = true;
            this.toolTip1.SetToolTip(this.txtWheelTune, resources.GetString("txtWheelTune.ToolTip"));
            // 
            // radModeOLSB
            // 
            resources.ApplyResources(this.radModeOLSB, "radModeOLSB");
            this.radModeOLSB.FlatAppearance.BorderSize = 0;
            this.radModeOLSB.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOLSB.Name = "radModeOLSB";
            this.toolTip1.SetToolTip(this.radModeOLSB, resources.GetString("radModeOLSB.ToolTip"));
            this.radModeOLSB.CheckedChanged += new System.EventHandler(this.radModeOLSB_CheckedChanged);
            // 
            // radModeOUSB
            // 
            resources.ApplyResources(this.radModeOUSB, "radModeOUSB");
            this.radModeOUSB.FlatAppearance.BorderSize = 0;
            this.radModeOUSB.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOUSB.Name = "radModeOUSB";
            this.toolTip1.SetToolTip(this.radModeOUSB, resources.GetString("radModeOUSB.ToolTip"));
            this.radModeOUSB.CheckedChanged += new System.EventHandler(this.radModeOUSB_CheckedChanged);
            // 
            // radModeOFSK
            // 
            resources.ApplyResources(this.radModeOFSK, "radModeOFSK");
            this.radModeOFSK.FlatAppearance.BorderSize = 0;
            this.radModeOFSK.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOFSK.Name = "radModeOFSK";
            this.toolTip1.SetToolTip(this.radModeOFSK, resources.GetString("radModeOFSK.ToolTip"));
            this.radModeOFSK.CheckedChanged += new System.EventHandler(this.radModeOFSK_CheckedChanged);
            // 
            // contextMenuStripAMS
            // 
            this.contextMenuStripAMS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemAMSusb,
            this.toolStripMenuItemAMSlsb});
            this.contextMenuStripAMS.Name = "contextMenuStripAMS";
            resources.ApplyResources(this.contextMenuStripAMS, "contextMenuStripAMS");
            this.contextMenuStripAMS.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStripAMS_Opening);
            // 
            // toolStripMenuItemAMSusb
            // 
            this.toolStripMenuItemAMSusb.CheckOnClick = true;
            this.toolStripMenuItemAMSusb.Name = "toolStripMenuItemAMSusb";
            resources.ApplyResources(this.toolStripMenuItemAMSusb, "toolStripMenuItemAMSusb");
            this.toolStripMenuItemAMSusb.Click += new System.EventHandler(this.toolStripMenuItemAMSusb_Click);
            // 
            // toolStripMenuItemAMSlsb
            // 
            this.toolStripMenuItemAMSlsb.CheckOnClick = true;
            this.toolStripMenuItemAMSlsb.Name = "toolStripMenuItemAMSlsb";
            resources.ApplyResources(this.toolStripMenuItemAMSlsb, "toolStripMenuItemAMSlsb");
            this.toolStripMenuItemAMSlsb.Click += new System.EventHandler(this.toolStripMenuItemAMSlsb_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.MenuBar;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetup,
            this.menuPower,
            this.menuMemory,
            this.menuDataText,
            this.menuWave,
            this.menuDisplayControls,
            this.menuSpots,
            this.mnuMacros,
            this.menuHelp});
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.Name = "menuStrip1";
            // 
            // menuSetup
            // 
            this.menuSetup.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuSetup.Name = "menuSetup";
            resources.ApplyResources(this.menuSetup, "menuSetup");
            this.menuSetup.Click += new System.EventHandler(this.menuSetup_Click);
            // 
            // menuPower
            // 
            this.menuPower.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuPower.Name = "menuPower";
            resources.ApplyResources(this.menuPower, "menuPower");
            this.menuPower.Click += new System.EventHandler(this.menuPower_Click);
            // 
            // menuMemory
            // 
            this.menuMemory.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuMemory.Name = "menuMemory";
            resources.ApplyResources(this.menuMemory, "menuMemory");
            this.menuMemory.Click += new System.EventHandler(this.menuMemory_Click);
            // 
            // menuDataText
            // 
            this.menuDataText.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuDataText.Name = "menuDataText";
            resources.ApplyResources(this.menuDataText, "menuDataText");
            this.menuDataText.Click += new System.EventHandler(this.menuDataText_Click);
            // 
            // menuWave
            // 
            this.menuWave.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuWave.Name = "menuWave";
            resources.ApplyResources(this.menuWave, "menuWave");
            this.menuWave.Click += new System.EventHandler(this.menuWave_Click);
            // 
            // menuDisplayControls
            // 
            this.menuDisplayControls.CheckOnClick = true;
            this.menuDisplayControls.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuShowTopControls,
            this.mnuShowSpanControls,
            this.mnuShowBandControls,
            this.mnuShowModeControls,
            this.mnuShowFilterControls,
            this.mnuShowSDRControls,
            this.mnuHideAll});
            this.menuDisplayControls.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuDisplayControls.Name = "menuDisplayControls";
            resources.ApplyResources(this.menuDisplayControls, "menuDisplayControls");
            // 
            // mnuShowTopControls
            // 
            this.mnuShowTopControls.CheckOnClick = true;
            this.mnuShowTopControls.ForeColor = System.Drawing.SystemColors.ControlText;
            this.mnuShowTopControls.Name = "mnuShowTopControls";
            resources.ApplyResources(this.mnuShowTopControls, "mnuShowTopControls");
            this.mnuShowTopControls.Click += new System.EventHandler(this.mnuShowTopControls_Click);
            // 
            // mnuShowSpanControls
            // 
            this.mnuShowSpanControls.CheckOnClick = true;
            this.mnuShowSpanControls.Name = "mnuShowSpanControls";
            resources.ApplyResources(this.mnuShowSpanControls, "mnuShowSpanControls");
            this.mnuShowSpanControls.Click += new System.EventHandler(this.mnuShowSpanControls_Click);
            // 
            // mnuShowBandControls
            // 
            this.mnuShowBandControls.CheckOnClick = true;
            this.mnuShowBandControls.Name = "mnuShowBandControls";
            resources.ApplyResources(this.mnuShowBandControls, "mnuShowBandControls");
            this.mnuShowBandControls.Click += new System.EventHandler(this.mnuShowBandControls_Click);
            // 
            // mnuShowModeControls
            // 
            this.mnuShowModeControls.CheckOnClick = true;
            this.mnuShowModeControls.Name = "mnuShowModeControls";
            resources.ApplyResources(this.mnuShowModeControls, "mnuShowModeControls");
            this.mnuShowModeControls.Click += new System.EventHandler(this.mnuShowModeControls_Click);
            // 
            // mnuShowFilterControls
            // 
            this.mnuShowFilterControls.CheckOnClick = true;
            this.mnuShowFilterControls.Name = "mnuShowFilterControls";
            resources.ApplyResources(this.mnuShowFilterControls, "mnuShowFilterControls");
            this.mnuShowFilterControls.Click += new System.EventHandler(this.mnuShowFilterControls_Click);
            // 
            // mnuShowSDRControls
            // 
            this.mnuShowSDRControls.CheckOnClick = true;
            this.mnuShowSDRControls.Name = "mnuShowSDRControls";
            resources.ApplyResources(this.mnuShowSDRControls, "mnuShowSDRControls");
            this.mnuShowSDRControls.Click += new System.EventHandler(this.mnuShowSDRControls_Click);
            // 
            // mnuHideAll
            // 
            this.mnuHideAll.Name = "mnuHideAll";
            resources.ApplyResources(this.mnuHideAll, "mnuHideAll");
            this.mnuHideAll.Click += new System.EventHandler(this.mnuHideAll_Click);
            // 
            // menuSpots
            // 
            this.menuSpots.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuSpots.Name = "menuSpots";
            resources.ApplyResources(this.menuSpots, "menuSpots");
            this.menuSpots.Click += new System.EventHandler(this.menuSpots_Click);
            // 
            // mnuMacros
            // 
            this.mnuMacros.Name = "mnuMacros";
            resources.ApplyResources(this.mnuMacros, "mnuMacros");
            this.mnuMacros.Click += new System.EventHandler(this.mnuMacros_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHelpContents,
            this.mnuHelpIndex,
            this.mnuAbout});
            this.menuHelp.ForeColor = System.Drawing.SystemColors.MenuText;
            this.menuHelp.Name = "menuHelp";
            resources.ApplyResources(this.menuHelp, "menuHelp");
            // 
            // mnuHelpContents
            // 
            this.mnuHelpContents.Name = "mnuHelpContents";
            resources.ApplyResources(this.mnuHelpContents, "mnuHelpContents");
            this.mnuHelpContents.Click += new System.EventHandler(this.mnuHelpContents_Click);
            // 
            // mnuHelpIndex
            // 
            this.mnuHelpIndex.Name = "mnuHelpIndex";
            resources.ApplyResources(this.mnuHelpIndex, "mnuHelpIndex");
            this.mnuHelpIndex.Click += new System.EventHandler(this.mnuHelpIndex_Click);
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            resources.ApplyResources(this.mnuAbout, "mnuAbout");
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // panelSpan
            // 
            resources.ApplyResources(this.panelSpan, "panelSpan");
            this.panelSpan.BackColor = System.Drawing.Color.Transparent;
            this.panelSpan.Controls.Add(this.btnZeroBeat);
            this.panelSpan.Controls.Add(this.chkVFOSplit);
            this.panelSpan.Controls.Add(this.btnVFOSwap);
            this.panelSpan.Controls.Add(this.btnVFOAtoB);
            this.panelSpan.Controls.Add(this.chkEnableSubRX);
            this.panelSpan.Controls.Add(this.ptbSpan);
            this.panelSpan.Controls.Add(this.chkDisplayFixed);
            this.panelSpan.Controls.Add(this.chkDisplayPeak);
            this.panelSpan.Controls.Add(this.comboDisplayMode);
            this.panelSpan.Controls.Add(this.chkDisplayAVG);
            this.panelSpan.Controls.Add(this.btnDisplayPanCenter);
            this.panelSpan.Name = "panelSpan";
            // 
            // panelFilter
            // 
            resources.ApplyResources(this.panelFilter, "panelFilter");
            this.panelFilter.BackColor = System.Drawing.Color.Transparent;
            this.panelFilter.Controls.Add(this.radFilter1);
            this.panelFilter.Controls.Add(this.radFilter2);
            this.panelFilter.Controls.Add(this.radFilter7);
            this.panelFilter.Controls.Add(this.radFilter3);
            this.panelFilter.Controls.Add(this.radFilter6);
            this.panelFilter.Controls.Add(this.radFilter4);
            this.panelFilter.Controls.Add(this.radFilter5);
            this.panelFilter.Controls.Add(this.radFilterVAR);
            this.panelFilter.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelFilter.Name = "panelFilter";
            // 
            // panelModeK3
            // 
            resources.ApplyResources(this.panelModeK3, "panelModeK3");
            this.panelModeK3.BackColor = System.Drawing.Color.Transparent;
            this.panelModeK3.Controls.Add(this.radModeK3AM);
            this.panelModeK3.Controls.Add(this.radModeK3SSB);
            this.panelModeK3.Controls.Add(this.radModeK3CW);
            this.panelModeK3.Controls.Add(this.radModeK3FM);
            this.panelModeK3.Controls.Add(this.radModeK3DATA);
            this.panelModeK3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelModeK3.Name = "panelModeK3";
            // 
            // txtRigAnsInjection
            // 
            resources.ApplyResources(this.txtRigAnsInjection, "txtRigAnsInjection");
            this.txtRigAnsInjection.Name = "txtRigAnsInjection";
            this.txtRigAnsInjection.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRigAnsInjection_KeyPress);
            // 
            // panelBandHF
            // 
            resources.ApplyResources(this.panelBandHF, "panelBandHF");
            this.panelBandHF.BackColor = System.Drawing.Color.Transparent;
            this.panelBandHF.Controls.Add(this.radBand6);
            this.panelBandHF.Controls.Add(this.radBandGEN);
            this.panelBandHF.Controls.Add(this.radBand2);
            this.panelBandHF.Controls.Add(this.radBand10);
            this.panelBandHF.Controls.Add(this.radBand12);
            this.panelBandHF.Controls.Add(this.radBand15);
            this.panelBandHF.Controls.Add(this.radBand17);
            this.panelBandHF.Controls.Add(this.radBand20);
            this.panelBandHF.Controls.Add(this.radBand30);
            this.panelBandHF.Controls.Add(this.radBand40);
            this.panelBandHF.Controls.Add(this.radBand60);
            this.panelBandHF.Controls.Add(this.radBand160);
            this.panelBandHF.Controls.Add(this.radBand80);
            this.panelBandHF.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelBandHF.Name = "panelBandHF";
            // 
            // panelDisplay
            // 
            resources.ApplyResources(this.panelDisplay, "panelDisplay");
            this.panelDisplay.BackColor = System.Drawing.Color.Transparent;
            this.panelDisplay.Controls.Add(this.picDisplay);
            this.panelDisplay.Controls.Add(this.txtDisplayPeakOffset);
            this.panelDisplay.Controls.Add(this.txtDisplayCursorOffset);
            this.panelDisplay.Controls.Add(this.textBox1);
            this.panelDisplay.Controls.Add(this.txtDisplayCursorPower);
            this.panelDisplay.Controls.Add(this.txtDisplayCursorFreq);
            this.panelDisplay.Controls.Add(this.txtDisplayPeakPower);
            this.panelDisplay.Controls.Add(this.txtDisplayPeakFreq);
            this.panelDisplay.Controls.Add(this.btnHidden);
            this.panelDisplay.Name = "panelDisplay";
            // 
            // picDisplay
            // 
            this.picDisplay.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.picDisplay, "picDisplay");
            this.picDisplay.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picDisplay.Name = "picDisplay";
            this.picDisplay.TabStop = false;
            this.picDisplay.Paint += new System.Windows.Forms.PaintEventHandler(this.picDisplay_Paint);
            this.picDisplay.DoubleClick += new System.EventHandler(this.picDisplay_DoubleClick);
            this.picDisplay.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picDisplay_MouseDown);
            this.picDisplay.MouseLeave += new System.EventHandler(this.picDisplay_MouseLeave);
            this.picDisplay.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picDisplay_MouseMove);
            this.picDisplay.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picDisplay_MouseUp);
            this.picDisplay.Resize += new System.EventHandler(this.picDisplay_Resize);
            // 
            // txtDisplayPeakOffset
            // 
            this.txtDisplayPeakOffset.BackColor = System.Drawing.Color.Black;
            this.txtDisplayPeakOffset.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayPeakOffset.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayPeakOffset, "txtDisplayPeakOffset");
            this.txtDisplayPeakOffset.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayPeakOffset.Name = "txtDisplayPeakOffset";
            this.txtDisplayPeakOffset.ReadOnly = true;
            this.txtDisplayPeakOffset.GotFocus += new System.EventHandler(this.HideFocus);
            // 
            // txtDisplayCursorOffset
            // 
            this.txtDisplayCursorOffset.BackColor = System.Drawing.Color.Black;
            this.txtDisplayCursorOffset.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayCursorOffset.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayCursorOffset, "txtDisplayCursorOffset");
            this.txtDisplayCursorOffset.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayCursorOffset.Name = "txtDisplayCursorOffset";
            this.txtDisplayCursorOffset.ReadOnly = true;
            this.txtDisplayCursorOffset.GotFocus += new System.EventHandler(this.HideFocus);
            // 
            // txtDisplayCursorPower
            // 
            this.txtDisplayCursorPower.BackColor = System.Drawing.Color.Black;
            this.txtDisplayCursorPower.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayCursorPower.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayCursorPower, "txtDisplayCursorPower");
            this.txtDisplayCursorPower.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayCursorPower.Name = "txtDisplayCursorPower";
            this.txtDisplayCursorPower.ReadOnly = true;
            // 
            // txtDisplayCursorFreq
            // 
            this.txtDisplayCursorFreq.BackColor = System.Drawing.Color.Black;
            this.txtDisplayCursorFreq.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayCursorFreq.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayCursorFreq, "txtDisplayCursorFreq");
            this.txtDisplayCursorFreq.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayCursorFreq.Name = "txtDisplayCursorFreq";
            this.txtDisplayCursorFreq.ReadOnly = true;
            // 
            // txtDisplayPeakPower
            // 
            this.txtDisplayPeakPower.BackColor = System.Drawing.Color.Black;
            this.txtDisplayPeakPower.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayPeakPower.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayPeakPower, "txtDisplayPeakPower");
            this.txtDisplayPeakPower.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayPeakPower.Name = "txtDisplayPeakPower";
            this.txtDisplayPeakPower.ReadOnly = true;
            // 
            // txtDisplayPeakFreq
            // 
            this.txtDisplayPeakFreq.BackColor = System.Drawing.Color.Black;
            this.txtDisplayPeakFreq.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplayPeakFreq.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtDisplayPeakFreq, "txtDisplayPeakFreq");
            this.txtDisplayPeakFreq.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtDisplayPeakFreq.Name = "txtDisplayPeakFreq";
            this.txtDisplayPeakFreq.ReadOnly = true;
            // 
            // btnHidden
            // 
            resources.ApplyResources(this.btnHidden, "btnHidden");
            this.btnHidden.Name = "btnHidden";
            // 
            // panelSDR
            // 
            resources.ApplyResources(this.panelSDR, "panelSDR");
            this.panelSDR.BackColor = System.Drawing.Color.Transparent;
            this.panelSDR.Controls.Add(this.chkNR);
            this.panelSDR.Controls.Add(this.comboAGC);
            this.panelSDR.Controls.Add(this.lblAGC);
            this.panelSDR.Controls.Add(this.chkBIN);
            this.panelSDR.Controls.Add(this.lblAFSub);
            this.panelSDR.Controls.Add(this.chkANF);
            this.panelSDR.Controls.Add(this.chkDSPNB2);
            this.panelSDR.Controls.Add(this.lblAFMain);
            this.panelSDR.Controls.Add(this.ptbSubRXGain);
            this.panelSDR.Controls.Add(this.chkRXEQ);
            this.panelSDR.Controls.Add(this.chkNB);
            this.panelSDR.Controls.Add(this.ptbMainRXGain);
            this.panelSDR.Controls.Add(this.chkMUT);
            this.panelSDR.Controls.Add(this.ptbRF);
            this.panelSDR.Controls.Add(this.lblRF);
            this.panelSDR.Controls.Add(this.chkSquelch);
            this.panelSDR.Controls.Add(this.picSquelch);
            this.panelSDR.Controls.Add(this.ptbSquelch);
            this.panelSDR.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelSDR.Name = "panelSDR";
            // 
            // lblAFSub
            // 
            this.lblAFSub.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblAFSub, "lblAFSub");
            this.lblAFSub.Name = "lblAFSub";
            // 
            // lblAFMain
            // 
            this.lblAFMain.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblAFMain, "lblAFMain");
            this.lblAFMain.Name = "lblAFMain";
            // 
            // picSquelch
            // 
            this.picSquelch.BackColor = System.Drawing.SystemColors.ControlText;
            resources.ApplyResources(this.picSquelch, "picSquelch");
            this.picSquelch.Name = "picSquelch";
            this.picSquelch.TabStop = false;
            this.picSquelch.Paint += new System.Windows.Forms.PaintEventHandler(this.picSquelch_Paint);
            // 
            // grpVFOA
            // 
            this.grpVFOA.BackColor = System.Drawing.Color.Transparent;
            this.grpVFOA.Controls.Add(this.lblFilterLabel);
            this.grpVFOA.Controls.Add(this.lblModeLabel);
            this.grpVFOA.Controls.Add(this.panelVFOAHover);
            this.grpVFOA.Controls.Add(this.txtVFOALSD);
            this.grpVFOA.Controls.Add(this.txtVFOAMSD);
            this.grpVFOA.Controls.Add(this.txtVFOAFreq);
            resources.ApplyResources(this.grpVFOA, "grpVFOA");
            this.grpVFOA.ForeColor = System.Drawing.Color.Red;
            this.grpVFOA.Name = "grpVFOA";
            this.grpVFOA.TabStop = false;
            // 
            // lblFilterLabel
            // 
            resources.ApplyResources(this.lblFilterLabel, "lblFilterLabel");
            this.lblFilterLabel.BackColor = System.Drawing.Color.Black;
            this.lblFilterLabel.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblFilterLabel.Name = "lblFilterLabel";
            // 
            // lblModeLabel
            // 
            resources.ApplyResources(this.lblModeLabel, "lblModeLabel");
            this.lblModeLabel.BackColor = System.Drawing.Color.Black;
            this.lblModeLabel.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblModeLabel.Name = "lblModeLabel";
            // 
            // panelVFOAHover
            // 
            this.panelVFOAHover.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panelVFOAHover, "panelVFOAHover");
            this.panelVFOAHover.Name = "panelVFOAHover";
            this.panelVFOAHover.Paint += new System.Windows.Forms.PaintEventHandler(this.panelVFOAHover_Paint);
            this.panelVFOAHover.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelVFOAHover_MouseMove);
            // 
            // txtVFOALSD
            // 
            this.txtVFOALSD.BackColor = System.Drawing.Color.Black;
            this.txtVFOALSD.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVFOALSD.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOALSD, "txtVFOALSD");
            this.txtVFOALSD.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOALSD.Name = "txtVFOALSD";
            this.txtVFOALSD.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtVFOALSD_MouseDown);
            this.txtVFOALSD.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtVFOALSD_MouseMove);
            // 
            // txtVFOAMSD
            // 
            this.txtVFOAMSD.BackColor = System.Drawing.Color.Black;
            this.txtVFOAMSD.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOAMSD, "txtVFOAMSD");
            this.txtVFOAMSD.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOAMSD.Name = "txtVFOAMSD";
            this.txtVFOAMSD.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtVFOAMSD_MouseDown);
            this.txtVFOAMSD.MouseLeave += new System.EventHandler(this.txtVFOAMSD_MouseLeave);
            this.txtVFOAMSD.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtVFOAMSD_MouseMove);
            // 
            // txtVFOAFreq
            // 
            this.txtVFOAFreq.BackColor = System.Drawing.Color.Black;
            this.txtVFOAFreq.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOAFreq, "txtVFOAFreq");
            this.txtVFOAFreq.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOAFreq.Name = "txtVFOAFreq";
            this.txtVFOAFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVFOAFreq_KeyPress);
            this.txtVFOAFreq.LostFocus += new System.EventHandler(this.txtVFOAFreq_LostFocus);
            this.txtVFOAFreq.MouseLeave += new System.EventHandler(this.txtVFOAFreq_MouseLeave);
            this.txtVFOAFreq.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtVFOAFreq_MouseMove);
            // 
            // grpMultimeter
            // 
            this.grpMultimeter.BackColor = System.Drawing.Color.Transparent;
            this.grpMultimeter.Controls.Add(this.comboMeterDisplayMode);
            this.grpMultimeter.Controls.Add(this.comboDSPFFTBufSize);
            this.grpMultimeter.Controls.Add(this.btnTuneStepChangeLarger);
            this.grpMultimeter.Controls.Add(this.comboMeterRXMode);
            this.grpMultimeter.Controls.Add(this.btnTuneStepChangeSmaller);
            this.grpMultimeter.Controls.Add(this.picMultiMeterDigital);
            this.grpMultimeter.Controls.Add(this.txtWheelTune);
            this.grpMultimeter.Controls.Add(this.lblMultiSMeter);
            this.grpMultimeter.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.grpMultimeter, "grpMultimeter");
            this.grpMultimeter.Name = "grpMultimeter";
            this.grpMultimeter.TabStop = false;
            // 
            // picMultiMeterDigital
            // 
            this.picMultiMeterDigital.BackColor = System.Drawing.Color.Black;
            this.picMultiMeterDigital.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            resources.ApplyResources(this.picMultiMeterDigital, "picMultiMeterDigital");
            this.picMultiMeterDigital.Name = "picMultiMeterDigital";
            this.picMultiMeterDigital.TabStop = false;
            this.picMultiMeterDigital.Paint += new System.Windows.Forms.PaintEventHandler(this.picMultiMeterDigital_Paint);
            // 
            // lblMultiSMeter
            // 
            resources.ApplyResources(this.lblMultiSMeter, "lblMultiSMeter");
            this.lblMultiSMeter.Name = "lblMultiSMeter";
            // 
            // panelMode
            // 
            resources.ApplyResources(this.panelMode, "panelMode");
            this.panelMode.BackColor = System.Drawing.Color.Transparent;
            this.panelMode.Controls.Add(this.radModeAM);
            this.panelMode.Controls.Add(this.radModeLSB);
            this.panelMode.Controls.Add(this.radModeSAM);
            this.panelMode.Controls.Add(this.radModeCWL);
            this.panelMode.Controls.Add(this.radModeUSB);
            this.panelMode.Controls.Add(this.radModeCWU);
            this.panelMode.Controls.Add(this.radModeFMN);
            this.panelMode.Controls.Add(this.radModeDIGU);
            this.panelMode.Controls.Add(this.radModeDIGL);
            this.panelMode.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelMode.Name = "panelMode";
            // 
            // panelModeY
            // 
            resources.ApplyResources(this.panelModeY, "panelModeY");
            this.panelModeY.BackColor = System.Drawing.Color.Transparent;
            this.panelModeY.Controls.Add(this.radModeYAMFM);
            this.panelModeY.Controls.Add(this.radModeYUSB);
            this.panelModeY.Controls.Add(this.radModeYLSB);
            this.panelModeY.Controls.Add(this.radModeYCW);
            this.panelModeY.Controls.Add(this.radModePKT);
            this.panelModeY.Controls.Add(this.radModeRTTY);
            this.panelModeY.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelModeY.Name = "panelModeY";
            // 
            // grpVFOB
            // 
            this.grpVFOB.BackColor = System.Drawing.Color.Transparent;
            this.grpVFOB.Controls.Add(this.txtVFOBLSD);
            this.grpVFOB.Controls.Add(this.panelVFOBHover);
            this.grpVFOB.Controls.Add(this.txtVFOBMSD);
            this.grpVFOB.Controls.Add(this.lblVFOBLSD);
            this.grpVFOB.Controls.Add(this.txtVFOBFreq);
            this.grpVFOB.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.grpVFOB, "grpVFOB");
            this.grpVFOB.Name = "grpVFOB";
            this.grpVFOB.TabStop = false;
            // 
            // txtVFOBLSD
            // 
            this.txtVFOBLSD.BackColor = System.Drawing.Color.Black;
            this.txtVFOBLSD.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVFOBLSD.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOBLSD, "txtVFOBLSD");
            this.txtVFOBLSD.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOBLSD.Name = "txtVFOBLSD";
            // 
            // panelVFOBHover
            // 
            this.panelVFOBHover.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.panelVFOBHover, "panelVFOBHover");
            this.panelVFOBHover.Name = "panelVFOBHover";
            this.panelVFOBHover.Paint += new System.Windows.Forms.PaintEventHandler(this.panelVFOBHover_Paint);
            this.panelVFOBHover.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelVFOBHover_MouseMove);
            // 
            // txtVFOBMSD
            // 
            this.txtVFOBMSD.BackColor = System.Drawing.Color.Black;
            this.txtVFOBMSD.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOBMSD, "txtVFOBMSD");
            this.txtVFOBMSD.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOBMSD.Name = "txtVFOBMSD";
            this.txtVFOBMSD.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtVFOBMSD_MouseDown);
            this.txtVFOBMSD.MouseLeave += new System.EventHandler(this.txtVFOBMSD_MouseLeave);
            this.txtVFOBMSD.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtVFOBMSD_MouseMove);
            // 
            // lblVFOBLSD
            // 
            this.lblVFOBLSD.BackColor = System.Drawing.Color.Cyan;
            resources.ApplyResources(this.lblVFOBLSD, "lblVFOBLSD");
            this.lblVFOBLSD.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblVFOBLSD.Name = "lblVFOBLSD";
            // 
            // txtVFOBFreq
            // 
            this.txtVFOBFreq.BackColor = System.Drawing.Color.Black;
            this.txtVFOBFreq.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.txtVFOBFreq, "txtVFOBFreq");
            this.txtVFOBFreq.ForeColor = System.Drawing.Color.Olive;
            this.txtVFOBFreq.Name = "txtVFOBFreq";
            this.txtVFOBFreq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVFOBFreq_KeyPress);
            this.txtVFOBFreq.LostFocus += new System.EventHandler(this.txtVFOBFreq_LostFocus);
            this.txtVFOBFreq.MouseLeave += new System.EventHandler(this.txtVFOBFreq_MouseLeave);
            this.txtVFOBFreq.MouseMove += new System.Windows.Forms.MouseEventHandler(this.txtVFOBFreq_MouseMove);
            // 
            // panelModeOrion
            // 
            resources.ApplyResources(this.panelModeOrion, "panelModeOrion");
            this.panelModeOrion.BackColor = System.Drawing.Color.Transparent;
            this.panelModeOrion.Controls.Add(this.radModeOAM);
            this.panelModeOrion.Controls.Add(this.radModeOLSB);
            this.panelModeOrion.Controls.Add(this.radModeOUSB);
            this.panelModeOrion.Controls.Add(this.radModeOLCW);
            this.panelModeOrion.Controls.Add(this.radModeOUCW);
            this.panelModeOrion.Controls.Add(this.radModeOFM);
            this.panelModeOrion.Controls.Add(this.radModeOFSK);
            this.panelModeOrion.ForeColor = System.Drawing.SystemColors.Control;
            this.panelModeOrion.Name = "panelModeOrion";
            // 
            // radModeOAM
            // 
            resources.ApplyResources(this.radModeOAM, "radModeOAM");
            this.radModeOAM.FlatAppearance.BorderSize = 0;
            this.radModeOAM.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOAM.Name = "radModeOAM";
            this.radModeOAM.CheckedChanged += new System.EventHandler(this.radModeOAM_CheckedChanged);
            // 
            // radModeOLCW
            // 
            resources.ApplyResources(this.radModeOLCW, "radModeOLCW");
            this.radModeOLCW.FlatAppearance.BorderSize = 0;
            this.radModeOLCW.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOLCW.Name = "radModeOLCW";
            this.radModeOLCW.CheckedChanged += new System.EventHandler(this.radModeOLCW_CheckedChanged);
            // 
            // radModeOUCW
            // 
            resources.ApplyResources(this.radModeOUCW, "radModeOUCW");
            this.radModeOUCW.FlatAppearance.BorderSize = 0;
            this.radModeOUCW.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOUCW.Name = "radModeOUCW";
            this.radModeOUCW.CheckedChanged += new System.EventHandler(this.radModeOUCW_CheckedChanged);
            // 
            // radModeOFM
            // 
            resources.ApplyResources(this.radModeOFM, "radModeOFM");
            this.radModeOFM.FlatAppearance.BorderSize = 0;
            this.radModeOFM.ForeColor = System.Drawing.SystemColors.Control;
            this.radModeOFM.Name = "radModeOFM";
            this.radModeOFM.CheckedChanged += new System.EventHandler(this.radModeOFM_CheckedChanged);
            // 
            // Console
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.panelSpan);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panelModeK3);
            this.Controls.Add(this.txtRigAnsInjection);
            this.Controls.Add(this.panelBandHF);
            this.Controls.Add(this.panelDisplay);
            this.Controls.Add(this.panelSDR);
            this.Controls.Add(this.grpVFOA);
            this.Controls.Add(this.grpMultimeter);
            this.Controls.Add(this.grpVFOB);
            this.Controls.Add(this.panelModeY);
            this.Controls.Add(this.panelMode);
            this.Controls.Add(this.panelModeOrion);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Console";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.Console_Closing);
            this.LocationChanged += new System.EventHandler(this.Console_LocationChanged);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Console_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Console_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Console_KeyUp);
            this.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.Console_MouseWheel);
            this.Resize += new System.EventHandler(this.Console_Resize);
            this.contextMenuStripShowTX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptbSpan)).EndInit();
            this.contextMenuStripAlignSpan.ResumeLayout(false);
            this.contextMenuStripFilterRX1.ResumeLayout(false);
            this.contextMenuStrip8k.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptbSubRXGain)).EndInit();
            this.contextMenuStripVAC.ResumeLayout(false);
            this.contextMenuStripShowEQ.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptbMainRXGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbRF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbSquelch)).EndInit();
            this.contextMenuStripAMS.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelSpan.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelModeK3.ResumeLayout(false);
            this.panelBandHF.ResumeLayout(false);
            this.panelDisplay.ResumeLayout(false);
            this.panelDisplay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).EndInit();
            this.panelSDR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSquelch)).EndInit();
            this.grpVFOA.ResumeLayout(false);
            this.grpVFOA.PerformLayout();
            this.grpMultimeter.ResumeLayout(false);
            this.grpMultimeter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMultiMeterDigital)).EndInit();
            this.panelMode.ResumeLayout(false);
            this.panelModeY.ResumeLayout(false);
            this.grpVFOB.ResumeLayout(false);
            this.grpVFOB.PerformLayout();
            this.panelModeOrion.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

		#endregion

		#region Main
		// ======================================================
		// Main
		// ======================================================

		[STAThread]
		static void Main(string[] args) 
		{
            bool extra_instance = false;
            WisdomWait WisdomWait = new WisdomWait();

            try 
			{
				// :W1CEG: Duplicate the -datapath parsing code that is done in the Console constructor,
				//         as we need it here, too.
                string appDataPath = "";
                foreach (string s in args)
                {
                    if (s.StartsWith("-datapath:"))
                    {
                        extra_instance = true;
                        appDataPath = s.Trim().Substring(s.Trim().IndexOf(":") + 1);
                        if (appDataPath.EndsWith("\""))
                            appDataPath = appDataPath.Substring(0, appDataPath.Length - 1);
                        if (!appDataPath.EndsWith("\\"))
                            appDataPath += "\\";
                        //if (!Directory.Exists(appDataPath))
                        //    appDataPath = "";
                    }
                }

                if (appDataPath == "")
                {
                    //Assembly assembly = Assembly.GetExecutingAssembly();
                    //FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
                    //string version = fvi.FileVersion.Substring(0, fvi.FileVersion.LastIndexOf("."));
                    appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                        + "\\NaP3\\";
                }

#if(DEBUG)
				appDataPath += "Debug\\";
#endif
                if (!Directory.Exists(appDataPath))
                    Directory.CreateDirectory(appDataPath);     // create new appdata dir

                if (!File.Exists(appDataPath + "wisdom"))
				{
                    if (WisdomWait == null || WisdomWait.IsDisposed)
                        WisdomWait = new WisdomWait();
                    WisdomWait.Show();
                    WisdomWait.Focus();
                    System.Media.SystemSounds.Asterisk.Play();

					ProcessStartInfo psi = new ProcessStartInfo(Application.StartupPath + "\\fftw_wisdom.exe");
					psi.WorkingDirectory = appDataPath;

   

                    Process p = Process.Start(psi);
					p.WaitForExit();
                    if (p.HasExited)
                    {
                        WisdomWait.Hide();
                    }
                }

                try
                {
                    if (!extra_instance)
                        if (!CheckForOpenProcesses())
                            return;
                }
                catch (Exception)
				{
				}
				Application.EnableVisualStyles(); 
				Application.DoEvents(); 
				
				//Application.Run(new Console(args));
				// wjt hacked
				theConsole = new Console(args);
				Application.Run(theConsole);
			}
			catch(Exception ex)
			{
				string msg = ex.Message+"\n\n"+ex.StackTrace.ToString();
				if(ex.InnerException != null) msg += "\n\n"+ex.InnerException.Message;
				MessageBox.Show(msg, "Fatal Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion

		#region Misc Routines
		// ======================================================
		// Misc Routines
		// ======================================================

		private void InitConsole()
		{
            SystemEvents.PowerModeChanged += new PowerModeChangedEventHandler(SystemEvents_PowerModeChanged);

            Thread.Sleep(100);
			UpdateBandStackRegisters();
			Audio.console = this;
			Display.console = this;
			chkDSPNB2.Enabled = true;

			vfoa_hover_digit = -1;
			vfob_hover_digit = -1;

			rx1_agct_by_band = new int[(int)Band.LAST];
            for (int i = 0; i < (int)Band.LAST; i++)
                rx1_agct_by_band[i] = 80;

            display_levels_table = new int[(int)Band.LAST][];   // 4 settings per band (grid min, max, waterfall low, high)
            for (int i = 0; i < (int)Band.LAST; i++)
            {
                display_levels_table[i] = new int[4];	        // setup defaults;
                display_levels_table[i][0] = -135;
                display_levels_table[i][1] = -40;
                display_levels_table[i][2] = -135;
                display_levels_table[i][3] = -80;
            }

            res_mode_table = new int[12];   // resolution per mode, max case is K3: 12 x rig mode pairs with opposite sidebands

            step_mode_table = new int[12];  // wheeltune stepsize per mode
            for (int i = 0; i < 12; i++)
                step_mode_table[i] = 4;

            span_mode_table = new int[12];  // span per mode
            for (int i = 0; i < 12; i++)
                span_mode_table[i] = 1;

            freq_mode_band_table = new double[(int)Band.LAST][]; // 24 possible bands in NaP3
            for (int i = 0; i < (int)Band.LAST; i++)
            {
                freq_mode_band_table[i] = new double[12]; // modes
                for (int j = 0; j < 12; j++)
                    freq_mode_band_table[i][j] = 0.000000;
            }

            mode_list = new string[13];

            kx3_offset = new bool[24]; // KX3 8kHz offset flag

			// get culture specific decimal separator
			separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

			last_band = "";						    // initialize bandstack

            tune_step_list = new List<TuneStep>();  // initialize wheel tuning list array
            tune_step_list.Add(new TuneStep(1, "1Hz"));
            tune_step_list.Add(new TuneStep(10, "10Hz"));
            tune_step_list.Add(new TuneStep(20, "20Hz"));
            tune_step_list.Add(new TuneStep(50, "50Hz"));
            tune_step_list.Add(new TuneStep(100, "100Hz"));
            tune_step_list.Add(new TuneStep(250, "250Hz"));
            tune_step_list.Add(new TuneStep(500, "500Hz"));
            tune_step_list.Add(new TuneStep(1000, "1kHz"));
            tune_step_list.Add(new TuneStep(2500, "2.5kHz"));
            tune_step_list.Add(new TuneStep(5000, "5kHz"));
            tune_step_list.Add(new TuneStep(9000, "9kHz"));
            tune_step_list.Add(new TuneStep(10000, "10kHz"));
            tune_step_list.Add(new TuneStep(12500, "12.5kHz"));
            tune_step_list.Add(new TuneStep(25000, "25kHz"));

			current_meter_data = -200.0f;
            s_meter_offset = 0f;
            
			Display.Target = picDisplay;
			Display.Init();						// Initialize Display variables
			InitDisplayModes();					// Initialize Display Modes
			InitAGCModes();						// Initialize AGC Modes

			ProcessSampleThreadController[] pstc = new ProcessSampleThreadController[3];
			audio_process_thread = new Thread[3];
			for (uint proc_thread=0;proc_thread<3;proc_thread++)
			{
				pstc[proc_thread] = new ProcessSampleThreadController(proc_thread);
				audio_process_thread[proc_thread] = new Thread( new ThreadStart(pstc[proc_thread].ProcessSampleThread));
				audio_process_thread[proc_thread].Name = "Audio Process Thread "+proc_thread.ToString();
				audio_process_thread[proc_thread].Priority = ThreadPriority.Highest;
				audio_process_thread[proc_thread].IsBackground = true;
				audio_process_thread[proc_thread].Start();
			}

			EQForm = new EQForm(this);
			InitFilterPresets();				// Initialize filter values
			this.hw = new RigHW(this);              // instantiation before new Setup
            SetupForm = new Setup(this, this.hw);	// create Setup form
            K3Form = new K3Form(this);	            // create K3 data form
            MacroForm = new MacroForm(this);
            WaveForm = new WaveControl(this);	// create Wave form

            //MemoryList = MemoryList.Restore();
            //MemoryList.CheckVersion();

            InitMultiMeterModes();				// Initialize MultiMeter Modes
            InitMeterDisplayModes();			// Initialize MultiMeter Styles

            hw.DisconnectRig();					// disconnect from rig CAT to start from known state

			Common.RestoreForm(EQForm, "EQForm", false);

			comboDisplayMode.Text = "Spanafall";
            chkDisplayAVG.Checked = true;
			comboMeterRXMode.SelectedIndex = 0;
            comboMeterDisplayMode.SelectedIndex = 2;
            chkNB.Checked = true;
            comboDSPFFTBufSize.Text = "8192";

            GetState();							// recall saved state

            if (rx1_dsp_mode == DSPMode.FIRST || rx1_dsp_mode == DSPMode.LAST)
                radModeLSB.Checked = radModeYLSB.Checked = true;

			if(rx1_filter == Filter.FIRST || rx1_filter == Filter.LAST ||
				rx1_filter == Filter.NONE)
				radFilter3.Checked = true;

            // Set appearance for rig type
            SetRigPanels(this.RigType);

            // now restore display:
            ConfigureDisplay();
            if (controls_hidden)
                mnuHideAll_Click(this, EventArgs.Empty);

            toolStripMenuItemWholeSpan.Checked = fullspan;
            toolStripMenuItemHalfSpan.Checked = !fullspan;

            if (comboAGC.SelectedIndex < 0)
                RX1AGCMode = AGCMode.MED;

			txtVFOAFreq_LostFocus(this, EventArgs.Empty);
			txtVFOBFreq_LostFocus(this, EventArgs.Empty);
            ptbSquelch_Scroll(this, EventArgs.Empty);

			ptbMainRXGain_Scroll(this, EventArgs.Empty);
			ptbSubRXGain_Scroll(this, EventArgs.Empty);
            ptbRF_Scroll(this, EventArgs.Empty);
            ptbSquelch_Scroll(this, EventArgs.Empty);

            SetSpan();

			UpdateDisplayOffsets();
            Display.SpectrumGridMin = display_levels_table[(int)rx1_band][0];
            Display.SpectrumGridMax = display_levels_table[(int)rx1_band][1];
            Display.WaterfallLowThreshold = display_levels_table[(int)rx1_band][2];
            Display.WaterfallHighThreshold = display_levels_table[(int)rx1_band][3];

            for (int j = 0; j < 2; j++)
            {
                RadioDSPRX dsp_rx = radio.GetDSPRX(0, j);
                dsp_rx.Update = true;
                dsp_rx.Force = true;
                dsp_rx.BufferSize = dsp_rx.BufferSize;
                dsp_rx.Force = false;
            }

			RadioDSP.SyncStatic();

			for(int j=0; j<2; j++)
			{
				RadioDSPRX dsp_rx = radio.GetDSPRX(0, j);
                dsp_rx.Update = false;
				dsp_rx.Force = true;
				dsp_rx.Update = true;
				dsp_rx.Force = false;
			}
		}

		public void ExitConsole()
		{
            if (SetupForm != null)		// make sure Setup form is deallocated
				SetupForm.Dispose();
            SaveSpan();                 // save the exit values for span
            PowerOn = false;	        // make sure power is off		
			
			//			if(draw_display_thread != null)
			//				draw_display_thread.Abort();
			
			PA19.PA_Terminate();		// terminate audio interface
			DB.Exit();					// close and save database
			DttSP.Exit();				// deallocate DSP variables
		}

		public void SaveState()
		{
			// Automatically saves all control settings to the database 
            // of the following types: CheckBox, ComboBox, NumericUpDown,
			// RadioButton, TextBox, and TrackBar (slider)
			string s;
			PowerOn = false;		// turn off the power first

            ArrayList a = new ArrayList();

            foreach (Control c in this.Controls)			// For each control
            {
                // if it is a groupbox or panel, check for sub controls
                if (c.GetType() == typeof(GroupBoxTS) || c.GetType() == typeof(PanelTS))
                {
                    foreach (Control c2 in c.Controls)	// for each sub-control
                    {	// check to see if it is a value type we need to save
                        if (c2.Enabled)
                        {
                            if (c2.GetType() == typeof(CheckBoxTS))
                                a.Add(c2.Name + "/" + ((CheckBoxTS)c2).Checked.ToString());
                            else if (c2.GetType() == typeof(ComboBoxTS))
                            {
                                if (((ComboBoxTS)c2).Items.Count > 0)
                                    a.Add(c2.Name + "/" + ((ComboBoxTS)c2).Text);
                            }
                            else if (c2.GetType() == typeof(NumericUpDownTS))
                                a.Add(c2.Name + "/" + ((NumericUpDownTS)c2).Value.ToString());
                            else if (c2.GetType() == typeof(RadioButtonTS))
                                a.Add(c2.Name + "/" + ((RadioButtonTS)c2).Checked.ToString());
                            else if (c2.GetType() == typeof(TextBoxTS))
                            {
                                if (((TextBoxTS)c2).ReadOnly == false)
                                    a.Add(c2.Name + "/" + ((TextBoxTS)c2).Text);
                            }
                            else if (c2.GetType() == typeof(TrackBarTS))
                                a.Add(c2.Name + "/" + ((TrackBarTS)c2).Value.ToString());
                            else if (c2.GetType() == typeof(PrettyTrackBar))
                                a.Add(c2.Name + "/" + ((PrettyTrackBar)c2).Value.ToString());
                        }
                    }
                }
                else // it is not a group box
                {	// check to see if it is a value type we need to save
                    if (c.Enabled)
                    {
                        if (c.GetType() == typeof(CheckBoxTS))
                            a.Add(c.Name + "/" + ((CheckBoxTS)c).Checked.ToString());
                        else if (c.GetType() == typeof(ComboBoxTS))
                        {
                            if (((ComboBoxTS)c).SelectedIndex >= 0)
                                a.Add(c.Name + "/" + ((ComboBoxTS)c).Text);
                        }
                        else if (c.GetType() == typeof(NumericUpDownTS))
                            a.Add(c.Name + "/" + ((NumericUpDownTS)c).Value.ToString());
                        else if (c.GetType() == typeof(RadioButtonTS))
                            a.Add(c.Name + "/" + ((RadioButtonTS)c).Checked.ToString());
                        else if (c.GetType() == typeof(TextBoxTS))
                        {
                            if (((TextBoxTS)c).ReadOnly == false)
                                a.Add(c.Name + "/" + ((TextBoxTS)c).Text);
                        }
                        else if (c.GetType() == typeof(TrackBarTS))
                            a.Add(c.Name + "/" + ((TrackBarTS)c).Value.ToString());
                        else if (c.GetType() == typeof(PrettyTrackBar))
                            a.Add(c.Name + "/" + ((PrettyTrackBar)c).Value.ToString());
                    }
                }
            }
			a.Add("rx1_display_cal_offset/"+rx1_display_cal_offset.ToString("f3"));
			a.Add("rx1_meter_cal_offset/"+rx1_meter_cal_offset);

            //FM Squelch Save
            a.Add("rx1_squelch_on/" + rx1_squelch_on);
            a.Add("rx1_squelch_threshold_scroll/" + rx1_squelch_threshold_scroll);
            a.Add("rx1_fm_squelch_threshold_scroll/" + rx1_fm_squelch_threshold_scroll);

			for(int m=(int)DSPMode.FIRST+1; m<(int)DSPMode.LAST; m++)
			{	// save filter settings per mode
				for(Filter f=Filter.FIRST+1; f<Filter.LAST-1; f++)
				{
					a.Add("rx1_filters["+m.ToString()+"]["+((int)f).ToString()+"]/"+rx1_filters[m].ToString(f));
				}
			}

            for (int i = 0; i < (int)Band.LAST; i++)
            {
                s = "display_levels_table[" + i + "]/";
                for (int j = 0; j < 4; j++)
                    s += display_levels_table[i][j].ToString("f3") + "|";
                s = s.Substring(0, s.Length - 1);
                a.Add(s);
            }

            s = "res_mode_table/";
            for (int i = 0; i < 6; i++)
                s += res_mode_table[i].ToString() + "|";
            s = s.Substring(0, s.Length - 1);
            a.Add(s);

            s = "kx3_offset/";
            for (int i = 0; i < 23; i++)
                s += kx3_offset[i].ToString() + "|";
            a.Add(s);

            s = "step_mode_table/";
            for (int i = 0; i < 12; i++)
                s += step_mode_table[i].ToString() + "|";
            s = s.Substring(0, s.Length - 1);
            a.Add(s);

            s = "span_mode_table/";
            for (int i = 0; i < 12; i++)
                s += span_mode_table[i].ToString() + "|";
            s = s.Substring(0, s.Length - 1);
            a.Add(s);

			for(int i=0; i<(int)Band.LAST; i++)
			{
                s = "freq_mode_band_table[" + i + "]/";
				for(int j=0; j<12; j++)
                    s += freq_mode_band_table[i][j].ToString("f6") + "|";
				s = s.Substring(0, s.Length-1);
				a.Add(s);
			}

			s = "rx1_agct_by_band/";
			for(int i=0; i<(int)Band.LAST; i++)
				s += rx1_agct_by_band[i].ToString()+"|";
			s = s.Substring(0, s.Length-1);
			a.Add(s);

            a.Add("fixed_track/" + fixed_track);
            a.Add("listen_through/" + vac_enabled);
            a.Add("panwater/" + Display.PanWater);
            a.Add("stepspan_full/" + fullspan);
            a.Add("image_gain/" + image_gain.ToString());
            a.Add("image_phase/" + image_phase.ToString());
            a.Add("card_level/" + card_level.ToString());
            a.Add("s_meter_offset/" + s_meter_offset.ToString());

			a.Add("band_160m_index/"+band_160m_index.ToString());
			a.Add("band_80m_index/"+band_80m_index.ToString());
			a.Add("band_60m_index/"+band_60m_index.ToString());
			a.Add("band_40m_index/"+band_40m_index.ToString());
			a.Add("band_30m_index/"+band_30m_index.ToString());
			a.Add("band_20m_index/"+band_20m_index.ToString());
			a.Add("band_17m_index/"+band_17m_index.ToString());
			a.Add("band_15m_index/"+band_15m_index.ToString());
			a.Add("band_12m_index/"+band_12m_index.ToString());
			a.Add("band_10m_index/"+band_10m_index.ToString());
			a.Add("band_6m_index/"+band_6m_index.ToString());
			a.Add("band_2m_index/"+band_2m_index.ToString());
			a.Add("band_gen_index/"+band_gen_index.ToString());
			a.Add("band_vhf0_index/"+band_vhf0_index.ToString());
			a.Add("band_vhf1_index/"+band_vhf1_index.ToString());
			a.Add("band_vhf2_index/"+band_vhf2_index.ToString());
			a.Add("band_vhf3_index/"+band_vhf3_index.ToString());
			a.Add("band_vhf4_index/"+band_vhf4_index.ToString());
			a.Add("band_vhf5_index/"+band_vhf5_index.ToString());
			a.Add("band_vhf6_index/"+band_vhf6_index.ToString());
			a.Add("band_vhf7_index/"+band_vhf7_index.ToString());
			a.Add("band_vhf8_index/"+band_vhf8_index.ToString());
			a.Add("band_vhf9_index/"+band_vhf9_index.ToString());
			a.Add("band_vhf10_index/"+band_vhf10_index.ToString());

            a.Add("wheel_tune_index/" + tune_step_index.ToString());		// Save wheel tune value

            a.Add("window_state/" + this.WindowState.ToString());
            a.Add("save_collapse/" + collapsedDisplay);
            a.Add("console_left/" + this.Left.ToString());

            a.Add("collapsed_top/" + this.collapsedTop.ToString());
            a.Add("collapsed_width/" + this.collapsedWidth.ToString());
            a.Add("collapsed_height/" + this.collapsedHeight.ToString());

            a.Add("save_top/" + this.save_top);
            a.Add("save_span/" + this.save_span);
            a.Add("save_band/" + this.save_band);
            a.Add("save_mode/" + this.save_mode);
            a.Add("save_filter/" + this.save_filter);
            a.Add("save_sdr/" + this.save_sdr);
            a.Add("controls_hidden/" + this.controls_hidden);

            /*a.Add("show_top/" + this.showTopControls);
            a.Add("show_span/" + this.showSpanControls);
            a.Add("show_band/" + this.showBandControls);
            a.Add("show_mode/" + this.showModeControls);
            a.Add("show_filter/" + this.showFilterControls);
            a.Add("show_sdr/" + this.showSDRControls);*/

			a.Add("setup_top/" + SetupForm.Top.ToString());
			a.Add("setup_left/" + SetupForm.Left.ToString());

			a.Add("Version/"+this.Text);		// save the current version

			DB.SaveVars("State", ref a);		// save the values to the DB
		}

		public void GetState()
		{
            // Automatically restores all control settings of the following types: CheckBoxTS,
            //  ComboBox, NumericUpDown, RadioButton, TextBox, TrackBar (slider), and Button

            ArrayList checkbox_list = new ArrayList();
            ArrayList combobox_list = new ArrayList();
            ArrayList numericupdown_list = new ArrayList();
            ArrayList radiobutton_list = new ArrayList();
            ArrayList textbox_list = new ArrayList();
            ArrayList trackbar_list = new ArrayList();

            //ArrayList controls = new ArrayList();	// list of controls to restore
            foreach (Control c in this.Controls)
            {
                // if control is a groupbox or panel, retrieve all subcontrols
                if (c.GetType() == typeof(GroupBoxTS) || c.GetType() == typeof(PanelTS))
                {
                    foreach (Control c2 in c.Controls)
                    {
                        if (c2.Enabled)
                        {
                            if (c2.GetType() == typeof(CheckBoxTS))			// the control is a CheckBox
                                checkbox_list.Add(c2);
                            else if (c2.GetType() == typeof(ComboBoxTS))		// the control is a ComboBox
                                combobox_list.Add(c2);
                            else if (c2.GetType() == typeof(NumericUpDownTS))	// the control is a NumericUpDown
                                numericupdown_list.Add(c2);
                            else if (c2.GetType() == typeof(RadioButtonTS))	// the control is a RadioButton
                                radiobutton_list.Add(c2);
                            else if (c2.GetType() == typeof(TextBoxTS))		// the control is a TextBox
                                textbox_list.Add(c2);
                            else if (c2.GetType() == typeof(PrettyTrackBar))		// the control is a TrackBar (slider)
                                trackbar_list.Add(c2);
                        }
                    }
                }
                else
                {
                    if (c.Enabled)
                    {
                        if (c.GetType() == typeof(CheckBoxTS))				// the control is a CheckBox
                            checkbox_list.Add(c);
                        else if (c.GetType() == typeof(ComboBoxTS))		// the control is a ComboBox
                            combobox_list.Add(c);
                        else if (c.GetType() == typeof(NumericUpDownTS))	// the control is a NumericUpDown
                            numericupdown_list.Add(c);
                        else if (c.GetType() == typeof(RadioButtonTS))		// the control is a RadioButton
                            radiobutton_list.Add(c);
                        else if (c.GetType() == typeof(TextBoxTS))			// the control is a TextBox
                            textbox_list.Add(c);
                        else if (c.GetType() == typeof(PrettyTrackBar))		// the control is a TrackBar (slider)
                            trackbar_list.Add(c);
                    }
                }
            }

			ArrayList a = DB.GetVars("State");							// Get the saved list of controls
			a.Sort();
			int num_controls = checkbox_list.Count + combobox_list.Count +
				numericupdown_list.Count + radiobutton_list.Count +
				textbox_list.Count + trackbar_list.Count;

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
				int num = 0;

				if(name.StartsWith("rx1_filters["))
				{
					int start = name.IndexOf("[")+1;
					int length = name.IndexOf("]")-start;
					int mode_index = Int32.Parse(name.Substring(start, length));

					start = name.LastIndexOf("[")+1;
					length = name.LastIndexOf("]")-start;
					int filter_mode = Int32.Parse(name.Substring(start, length));

					length = val.IndexOf(":");
					string n = val.Substring(0, length);

                    if (!val.Contains("|"))
                        val = val.Replace(",", "|");

					start = val.IndexOf(":")+2;
					length = val.IndexOf("|")-start;
					int low = Int32.Parse(val.Substring(start, length));

					start = val.IndexOf("|")+1;
					int high = Int32.Parse(val.Substring(start));
					
					rx1_filters[mode_index].SetFilter((Filter)filter_mode, low, high, n);
				}
                else if (name.StartsWith("display_levels_table"))
                {
                    int start = name.IndexOf("[") + 1;
                    int length = name.IndexOf("]") - start;
                    int index = int.Parse(name.Substring(start, length));

                    string[] list = val.Split('|');
                    for (int i = 0; i < 4; i++)
                        display_levels_table[index][i] = (int)Math.Round(float.Parse(list[i]), 3);
                }
                else if (name.StartsWith("res_mode_table"))
                {
                    string[] list = val.Split('|');
                    for (int i = 0; i < 6; i++)
                        res_mode_table[i] = Int32.Parse(list[i]);
                }
                else if (name.StartsWith("kx3_offset"))
                {
                    string[] list = val.Split('|');
                    if ((bool.Parse(list[0]).GetType() == typeof(Boolean)))
                        for (int i = 0; i < 23; i++)
                            kx3_offset[i] = Convert.ToBoolean(list[i]);
                }
                else if (name.StartsWith("step_mode_table"))
                {
                    string[] list = val.Split('|');
                    for (int i = 0; i < 12; i++)
                        step_mode_table[i] = Int32.Parse(list[i]);
                }
                else if (name.StartsWith("span_mode_table"))
                {
                    string[] list = val.Split('|');
                    for (int i = 0; i < 12; i++)
                        span_mode_table[i] = Int32.Parse(list[i]);
                }
                else if (name.StartsWith("freq_mode_band_table"))
                {
                    int start = name.IndexOf("[") + 1;
                    int length = name.IndexOf("]") - start;
                    int band = int.Parse(name.Substring(start, length));

                    string[] list = val.Split('|');
                    for (int i = 0; i < 12; i++)
                        freq_mode_band_table[band][i] = double.Parse(list[i]);
                }
                else if (name.StartsWith("rx1_agct_by_band"))
				{
					string[] list = val.Split('|');
					for(int i=0; i<(int)Band.LAST; i++)
						rx1_agct_by_band[i] = Int32.Parse(list[i]);
				}

				switch(name)
				{
					case "band_160m_index":
						band_160m_index = Int32.Parse(val);
						break;
					case "band_80m_index":
						band_80m_index = Int32.Parse(val);
						break;
					case "band_60m_index":
						band_60m_index = Int32.Parse(val);
						break;
					case "band_40m_index":
						band_40m_index = Int32.Parse(val);
						break;
					case "band_30m_index":
						band_30m_index = Int32.Parse(val);
						break;
					case "band_20m_index":
						band_20m_index = Int32.Parse(val);
						break;
					case "band_17m_index":
						band_17m_index = Int32.Parse(val);
						break;
					case "band_15m_index":
						band_15m_index = Int32.Parse(val);
						break;
					case "band_12m_index":
						band_12m_index = Int32.Parse(val);
						break;
					case "band_10m_index":
						band_10m_index = Int32.Parse(val);
						break;
					case "band_6m_index":
						band_6m_index = Int32.Parse(val);
						break;
					case "band_2m_index":
						band_2m_index = Int32.Parse(val);
						break;
					case "band_gen_index":
						band_gen_index = Int32.Parse(val);
						break;
					case "band_vhf0_index":
						band_vhf0_index = Int32.Parse(val);
						break;
					case "band_vhf1_index":
						band_vhf1_index = Int32.Parse(val);
						break;
					case "band_vhf2_index":
						band_vhf2_index = Int32.Parse(val);
						break;
					case "band_vhf3_index":
						band_vhf3_index = Int32.Parse(val);
						break;
					case "band_vhf4_index":
						band_vhf4_index = Int32.Parse(val);
						break;
					case "band_vhf5_index":
						band_vhf5_index = Int32.Parse(val);
						break;
					case "band_vhf6_index":
						band_vhf6_index = Int32.Parse(val);
						break;
					case "band_vhf7_index":
						band_vhf7_index = Int32.Parse(val);
						break;
					case "band_vhf8_index":
						band_vhf8_index = Int32.Parse(val);
						break;
					case "band_vhf9_index":
						band_vhf9_index = Int32.Parse(val);
						break;
					case "band_vhf10_index":
						band_vhf10_index = Int32.Parse(val);
						break;
					case "wheel_tune_index":
                        tune_step_index = Int32.Parse(val);
						break;
					case "card_level":
						card_level = float.Parse(val);
                        break;
                    case "s_meter_offset":
                        s_meter_offset = float.Parse(val);
						break;
                    case "window_state":
                        if (val == "Normal")
                            this.WindowState = FormWindowState.Normal;
                        else if (val == "Maximized")
                            this.WindowState = FormWindowState.Maximized;
                        else
                            this.WindowState = FormWindowState.Normal;
                            break;
                    case "save_collapse":
                        collapsedDisplay = bool.Parse(val);
                        break;
                    case "collapsed_top":
                        this.Top = int.Parse(val);
                        break;
                    case "collapsed_width":
                        this.Width = int.Parse(val);
                        break;
                    case "collapsed_height":
                        this.Height = int.Parse(val);
                        break;
                    case "save_top":
                        ShowTopControls = bool.Parse(val);
                        break;
                    case "save_span":
                        ShowSpanControls = bool.Parse(val);
                        break;
                    case "save_band":
                        ShowBandControls = bool.Parse(val);
                        break;
                    case "save_mode":
                        ShowModeControls = bool.Parse(val);
                        break;
                    case "save_filter":
                        ShowFilterControls = bool.Parse(val);
                        break;
                    case "save_sdr":
                        ShowSDRControls = bool.Parse(val);
                        break;
                    case "controls_hidden":
                        controls_hidden = bool.Parse(val);
                        break;
                    /*case "show_top":
                        showTopControls = bool.Parse(val);
                        break;
                    case "show_span":
                        showSpanControls = bool.Parse(val);
                        break;
                    case "show_band":
                        showBandControls = bool.Parse(val);
                        break;
                    case "show_mode":
                        showModeControls = bool.Parse(val);
                        break;
                    case "show_filter":
                        showFilterControls  = bool.Parse(val);
                        break;
                    case "show_sdr":
                        showSDRControls = bool.Parse(val);
                        break;*/
                    case "console_left":
						num = int.Parse(val);
						this.Left = num;
						break;
					case "setup_top":
						num = Int32.Parse(val);
						SetupForm.Top = num;
						break;
					case "setup_left":
						num = Int32.Parse(val);
						SetupForm.Left = num;
						break;
                    case "fixed_track":
                        fixed_track = bool.Parse(val);
                        break;
                    case "listen_through":
                        vac_enabled = bool.Parse(val);
                        break;
                    case "panwater":
                        Display.PanWater = Int32.Parse(val);
                        break;
                    case "stepspan_full":
                        fullspan = Boolean.Parse(val);
                        break;
                    case "image_gain":
						ImageGain = float.Parse(val);
						break;
					case "image_phase":
						ImagePhase = float.Parse(val);
						break;
                    case "rx1_display_cal_offset":
                        RX1DisplayCalOffset = float.Parse(val);
                        break;
                    case "rx1_squelch_on":
                        rx1_squelch_on = bool.Parse(val);
                        break;
                    case "rx1_squelch_threshold_scroll":
                        rx1_squelch_threshold_scroll = int.Parse(val);
                        break;
                    case "rx1_fm_squelch_threshold_scroll":
                        rx1_fm_squelch_threshold_scroll = int.Parse(val);
                        break;
                }
			}

			// restore saved values to the controls
			foreach(string s in a)				// string is in the format "name,value"
			{
				string[] vals = s.Split('/');
				string name = vals[0];
				string val = vals[1];

				if(s.StartsWith("chk"))			// control is a CheckBox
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
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
					}
				}
				else if(s.StartsWith("combo"))	// control is a ComboBox
				{
					for(int i=0; i<combobox_list.Count; i++)
					{	// look through each control to find the matching name
						ComboBoxTS c = (ComboBoxTS)combobox_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Text = val;	// restore value
							i = combobox_list.Count+1;
						}
						if(i == combobox_list.Count)
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);	
					}
				}
				else if(s.StartsWith("rad"))
				{	// look through each control to find the matching name
					for(int i=0; i<radiobutton_list.Count; i++)
					{
						RadioButtonTS c = (RadioButtonTS)radiobutton_list[i];
						if(c.Name.Equals(name))		// name found
						{
							if(!val.ToLower().Equals("true") && !val.ToLower().Equals("false"))
								val = "True";
							c.Checked = bool.Parse(val);	// restore value
							i = radiobutton_list.Count+1;
						}
						if(i == radiobutton_list.Count)
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
					}
				}
				else if(s.StartsWith("ptb"))
				{
					// look through each control to find the matching name
					for(int i=0; i<trackbar_list.Count; i++)
					{
						PrettyTrackBar c = (PrettyTrackBar)trackbar_list[i];
						if(c.Name.Equals(name))		// name found
						{
							c.Value = Int32.Parse(val);
							i = trackbar_list.Count+1;
						}
						if(i == trackbar_list.Count)
							MessageBox.Show("Control not found: "+name, "GetState Error",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
					}
				}
			}
			Common.ForceFormOnScreen(this);
			Common.ForceFormOnScreen(SetupForm);
        }

        private void ControlList(Control c, ref ArrayList a)
        {
            if (c.Controls.Count > 0)
            {
                foreach (Control c2 in c.Controls)
                    ControlList(c2, ref a);
            }

            if (c.GetType() == typeof(CheckBoxTS) || c.GetType() == typeof(CheckBox) ||
                c.GetType() == typeof(ComboBoxTS) || c.GetType() == typeof(ComboBox) ||
                c.GetType() == typeof(NumericUpDownTS) || c.GetType() == typeof(NumericUpDown) ||
                c.GetType() == typeof(RadioButtonTS) || c.GetType() == typeof(RadioButton) ||
                c.GetType() == typeof(TextBoxTS) || c.GetType() == typeof(TextBox) ||
                c.GetType() == typeof(PrettyTrackBar) || c.GetType() == typeof(TrackBar))
                a.Add(c);
        }

		public FilterPreset[] rx1_filters = new FilterPreset[(int)DSPMode.LAST];

		private void InitFilterPresets()
		{
			InitFilterPresets(rx1_filters);
		}

		private void InitFilterPresets(FilterPreset[] preset)
		{
			// used to initialize all the filter variables

			for(int m=(int)DSPMode.FIRST+1; m<(int)DSPMode.LAST; m++)
			{
				preset[m] = new FilterPreset();
				for(Filter f=Filter.F1; f != Filter.LAST; f++)	
				{
					switch(m)
					{
						case (int)DSPMode.LSB:
						    switch(f)
						    {
							    case Filter.F1:
								    preset[m].SetFilter(f, -3000, 0, "3.0k");
								    break;
							    case Filter.F2:
								    preset[m].SetFilter(f, -2900, -100, "2.8k");
								    break;
							    case Filter.F3:
								    preset[m].SetFilter(f, -2700, -100, "2.6k");
								    break;
							    case Filter.F4:
								    preset[m].SetFilter(f, -2550, -150, "2.4k");
								    break;
							    case Filter.F5:
								    preset[m].SetFilter(f, -2400, -200, "2.2k");
								    break;
							    case Filter.F6:
								    preset[m].SetFilter(f, -2250, -250, "2.0k");
								    break;
							    case Filter.F7:
								    preset[m].SetFilter(f, -2100, -300, "1.8k");
								    break;
							    case Filter.VAR:
								    preset[m].SetFilter(f, -2100, -400, "VAR");
								    break;
						    }
							break;
						case (int)DSPMode.USB:
						    switch(f)
						    {
							    case Filter.F1:
								    preset[m].SetFilter(f, 0, 3000, "3.0k");
								    break;
							    case Filter.F2:
								    preset[m].SetFilter(f, 100, 2900, "2.8k");
								    break;
							    case Filter.F3:
								    preset[m].SetFilter(f, 100, 2700, "2.6k");
								    break;
							    case Filter.F4:
								    preset[m].SetFilter(f, 150, 2550, "2.4k");
								    break;
							    case Filter.F5:
								    preset[m].SetFilter(f, 200, 2400, "2.2k");
								    break;
							    case Filter.F6:
								    preset[m].SetFilter(f, 250, 2250, "2.0k");
								    break;
							    case Filter.F7:
								    preset[m].SetFilter(f, 300, 2100, "1.8k");
								    break;
							    case Filter.VAR:
								    preset[m].SetFilter(f, 400, 2100, "VAR");
								    break;
						    }
							break;
						case (int)DSPMode.CWL:
						    switch(f)
						    {
							    case Filter.F1:
								    preset[m].SetFilter(f, -cw_pitch-500, -cw_pitch+500, "1.0k");
								    break;
							    case Filter.F2:
								    preset[m].SetFilter(f, -cw_pitch-400, -cw_pitch+400, "800");
								    break;
							    case Filter.F3:
								    preset[m].SetFilter(f, -cw_pitch-300, -cw_pitch+300, "600");
								    break;
							    case Filter.F4:
								    preset[m].SetFilter(f, -cw_pitch-200, -cw_pitch+200, "400");
								    break;
							    case Filter.F5:
								    preset[m].SetFilter(f, -cw_pitch-100, -cw_pitch+100, "200");
								    break;
							    case Filter.F6:
								    preset[m].SetFilter(f, -cw_pitch-50, -cw_pitch+50, "100");
								    break;
							    case Filter.F7:
								    preset[m].SetFilter(f, -cw_pitch-25, -cw_pitch+25, "50");
								    break;
							    case Filter.VAR:
								    preset[m].SetFilter(f, -cw_pitch-250, -cw_pitch+250, "VAR");
								    break;
						    }
							break;
						case (int)DSPMode.CWU:
						    switch(f)
						    {
							    case Filter.F1:
								    preset[m].SetFilter(f, cw_pitch-500, cw_pitch+500, "1.0k");
								    break;
							    case Filter.F2:
								    preset[m].SetFilter(f, cw_pitch-400, cw_pitch+400, "800");
								    break;
							    case Filter.F3:
								    preset[m].SetFilter(f, cw_pitch-300, cw_pitch+300, "600");
								    break;
							    case Filter.F4:
								    preset[m].SetFilter(f, cw_pitch-200, cw_pitch+200, "400");
								    break;
							    case Filter.F5:
								    preset[m].SetFilter(f, cw_pitch-100, cw_pitch+100, "200");
								    break;
							    case Filter.F6:
								    preset[m].SetFilter(f, cw_pitch-50, cw_pitch+50, "100");
								    break;
							    case Filter.F7:
								    preset[m].SetFilter(f, cw_pitch-25, cw_pitch+25, "50");
								    break;
							    case Filter.VAR:
								    preset[m].SetFilter(f, cw_pitch-250, cw_pitch+250, "VAR");
								    break;
						    }
							break;
                        case (int)DSPMode.DIGL:
                            switch (f)
                            {
                                case Filter.F1:
                                    preset[m].SetFilter(f, -digimode_offset - 1500, -digimode_offset + 1500, "3.0k");
                                    break;
                                case Filter.F2:
                                    preset[m].SetFilter(f, -digimode_offset - 500, -digimode_offset + 500, "1.0k");
                                    break;
                                case Filter.F3:
                                    preset[m].SetFilter(f, -digimode_offset - 200, -digimode_offset + 200, "400");
                                    break;
                                case Filter.F4:
                                    preset[m].SetFilter(f, -digimode_offset - 150, -digimode_offset + 150, "300");
                                    break;
                                case Filter.F5:
                                    preset[m].SetFilter(f, -digimode_offset - 125, -digimode_offset + 125, "250");
                                    break;
                                case Filter.F6:
                                    preset[m].SetFilter(f, -digimode_offset - 100, -digimode_offset + 100, "200");
                                    break;
                                case Filter.F7:
                                    preset[m].SetFilter(f, -digimode_offset - 25, -digimode_offset + 25, "50");
                                    break;
                                case Filter.VAR:
                                    preset[m].SetFilter(f, -digimode_offset - 200, -digimode_offset + 200, "VAR");
                                    break;
                            }
                            break;
                        case (int)DSPMode.DIGU:
                            switch (f)
                            {
                                case Filter.F1:
                                    preset[m].SetFilter(f, digimode_offset - 1500, digimode_offset + 1500, "3.0k");
                                    break;
                                case Filter.F2:
                                    preset[m].SetFilter(f, digimode_offset - 500, digimode_offset + 500, "1.0k");
                                    break;
                                case Filter.F3:
                                    preset[m].SetFilter(f, digimode_offset - 200, digimode_offset + 200, "400");
                                    break;
                                case Filter.F4:
                                    preset[m].SetFilter(f, digimode_offset - 150, digimode_offset + 150, "300");
                                    break;
                                case Filter.F5:
                                    preset[m].SetFilter(f, digimode_offset - 125, digimode_offset + 125, "250");
                                    break;
                                case Filter.F6:
                                    preset[m].SetFilter(f, digimode_offset - 100, digimode_offset + 100, "200");
                                    break;
                                case Filter.F7:
                                    preset[m].SetFilter(f, digimode_offset - 25, digimode_offset + 25, "50");
                                    break;
                                case Filter.VAR:
                                    preset[m].SetFilter(f, digimode_offset - 200, digimode_offset + 200, "VAR");
                                    break;
                            }
                            break;
                        case (int)DSPMode.AM:
						case (int)DSPMode.SAM:
						case (int)DSPMode.FMN:
						switch(f)
						    {
							    case Filter.F1:
								    preset[m].SetFilter(f, -8000, 8000, "16k");
								    break;
							    case Filter.F2:
								    preset[m].SetFilter(f, -6500, 6500, "13k");
								    break;
							    case Filter.F3:
								    preset[m].SetFilter(f, -5000, 5000, "10k");
								    break;
							    case Filter.F4:
								    preset[m].SetFilter(f, -4000, 4000, "8.0k");
								    break;
							    case Filter.F5:
								    preset[m].SetFilter(f, -3000, 3000, "6.0k");
								    break;
							    case Filter.F6:
								    preset[m].SetFilter(f, -2500, 2500, "5.0k");
								    break;
							    case Filter.F7:
								    preset[m].SetFilter(f, -2200, 2200, "4.4k");
								    break;
							    case Filter.VAR:
								    preset[m].SetFilter(f, -3300, 3300, "VAR");
								    break;
						    }
							break;
					}
				}
			}
		}

		private void InitDisplayModes()
		{
            // populate the display mode list
            //for(DisplayMode dm=DisplayMode.FIRST+1; dm<DisplayMode.LAST; dm++)
            //{
            //	string s = dm.ToString().ToLower();
            //	s = s.Substring(0, 1).ToUpper() + s.Substring(1, s.Length-1);
            comboDisplayMode.Items.Add("Spanadapter");
            comboDisplayMode.Items.Add("WaterFall");
            comboDisplayMode.Items.Add("Spanafall");
            comboDisplayMode.Items.Add("Scope");
            comboDisplayMode.Items.Add("Spanascope");
            comboDisplayMode.Items.Add("Spectrum");
            comboDisplayMode.Items.Add("Spectrascope");
            comboDisplayMode.Items.Add("Histogram");
            //}
        }

		private void InitAGCModes()
		{
			// populate the AGC mode list
			for(AGCMode agc=AGCMode.FIRST+1; agc<AGCMode.LAST; agc++)
			{
				string s = agc.ToString().ToLower();
				s = s.Substring(0, 1).ToUpper() + s.Substring(1, s.Length-1);
				comboAGC.Items.Add(s);
			}
		}

		private void InitMultiMeterModes()
		{
			comboMeterRXMode.Items.Add("Signal");
			comboMeterRXMode.Items.Add("Sig Avg");
			comboMeterRXMode.Items.Add("Off");
		}

        private void InitMeterDisplayModes()
        {
            comboMeterDisplayMode.Items.Add("dBm");
            comboMeterDisplayMode.Items.Add("LED");
            comboMeterDisplayMode.Items.Add("Edge");
        }

		private void DisableAllFilters()
		{
			foreach(Control c in panelFilter.Controls)
			{
				if(c.GetType() == typeof(RadioButtonTS))
				{
					c.Enabled = false;
				}
			}
		}

		private void EnableAllFilters()
		{
            foreach (Control c in panelFilter.Controls)
			{
				if(c.GetType() == typeof(RadioButtonTS))
				{
					c.Enabled = true;

					if(c.BackColor == vfo_text_dark_color)
					{
						c.BackColor = button_selected_color;
					}
				}
			}
		}

		private void DisableAllBands()
		{
			foreach(Control c in panelBandHF.Controls)
			{
				c.Enabled = false;

                RadioButtonTS b = c as RadioButtonTS;
                if (b != null)
                {
                    if (b.BackColor == button_selected_color)
                    {
                        b.BackColor = vfo_text_dark_color;
                    }
                }
			}
		}

		private void EnableAllBands()
		{
            foreach (Control c in panelBandHF.Controls)
			{
                RadioButtonTS b = c as RadioButtonTS;
                if (b != null)
                {
                    b.Enabled = true;
                    if (b.BackColor == vfo_text_dark_color)
                        b.BackColor = button_selected_color;
                }
                else c.Enabled = true;
			}
		}

		private void DisableAllModes()
		{
			foreach(RadioButtonTS r in panelMode.Controls)
			{
				r.Enabled = false;
				if(r.BackColor == button_selected_color)
					r.BackColor = vfo_text_dark_color;
			}
		}

		private void EnableAllModes()
		{
			foreach(RadioButtonTS r in panelMode.Controls)
			{
				if(r.Text != "")
					r.Enabled = true;
				if(r.BackColor == vfo_text_dark_color)
					r.BackColor = button_selected_color;
			}
		}

		private void DisableFilters(int lowcutoff)
		{
			// Disables all filters below the number passed in. 
			// For example, DisableFilters(100) would cause the
			// 100Hz, 50Hz and 25Hz filters to be disabled.

            foreach (Control c in panelFilter.Controls)
			{
				if(c.GetType() == typeof(RadioButtonTS) && c.Name.IndexOf("Var") < 0)
				{
					string name = c.Name;
					int begin, len;
					begin = name.IndexOf("Filter")+6;
					len = name.Length-begin;

					int filter_width = Int32.Parse(name.Substring(begin, len));
					if(filter_width < lowcutoff)
					{
						c.Enabled = false;
						((RadioButtonTS)c).Checked = false;
					}
				}
			}
		}

		private void GetVFOCharWidth()
		{
			// This function calculates the pixel width of the VFO display.
			// This information is used for mouse wheel hover tuning.

			Graphics g = txtVFOAFreq.CreateGraphics();
			
			SizeF size = g.MeasureString("0", txtVFOAFreq.Font, 1000, StringFormat.GenericTypographic);
			vfo_char_width = (int)Math.Round(size.Width-2.0f, 0);	// subtract 2 since measure string includes 1 pixel border on each side
			float float_char_width = size.Width-2.0f;

			size = g.MeasureString("00", txtVFOAFreq.Font, 1000, StringFormat.GenericTypographic);
			vfo_char_space = (int)Math.Round(size.Width-2.0f - 2*float_char_width, 0);
			
			size = g.MeasureString(separator, txtVFOAFreq.Font, 1000, StringFormat.GenericTypographic);
			vfo_decimal_width = (int)(size.Width-2.0f);

			size = g.MeasureString("0"+separator+"0", txtVFOAFreq.Font, 1000, StringFormat.GenericTypographic);
			vfo_decimal_space = (int)Math.Round(size.Width-2.0f - 2*float_char_width, 0);

			size = g.MeasureString("1234.678901", txtVFOAFreq.Font, 1000, StringFormat.GenericTypographic);
			vfo_pixel_offset = (int)Math.Round(size.Width - 2.0f, 0);

			size = g.MeasureString("0", txtVFOALSD.Font, 1000, StringFormat.GenericTypographic);
			vfo_small_char_width = (int)Math.Round(size.Width-2.0f, 0);
			float_char_width = size.Width-2.0f;

			size = g.MeasureString("00", txtVFOALSD.Font, 1000, StringFormat.GenericTypographic);
			vfo_small_char_space = (int)Math.Round(size.Width-2.0f - 2*float_char_width, 0);

			g.Dispose();
		}

        private void SetRX1BandButton(Band b)
        {
            radBand160.ForeColor = SystemColors.Control;
            radBand80.ForeColor = SystemColors.Control;
            radBand60.ForeColor = SystemColors.Control;
            radBand40.ForeColor = SystemColors.Control;
            radBand30.ForeColor = SystemColors.Control;
            radBand20.ForeColor = SystemColors.Control;
            radBand17.ForeColor = SystemColors.Control;
            radBand15.ForeColor = SystemColors.Control;
            radBand12.ForeColor = SystemColors.Control;
            radBand10.ForeColor = SystemColors.Control;
            radBand6.ForeColor = SystemColors.Control;
            radBand2.ForeColor = SystemColors.Control;
            radBandGEN.ForeColor = SystemColors.Control;

            switch (b)
            {
                case Band.B160M:
                    radBand160.Checked = true;
                    radBand160.ForeColor = button_selected_color;
                    break;
                case Band.B80M:
                    radBand80.Checked = true;
                    radBand80.ForeColor = button_selected_color;
                    break;
                case Band.B60M:
                    radBand60.Checked = true;
                    radBand60.ForeColor = button_selected_color;
                    break;
                case Band.B40M:
                    radBand40.Checked = true;
                    radBand40.ForeColor = button_selected_color;
                    break;
                case Band.B30M:
                    radBand30.Checked = true;
                    radBand30.ForeColor = button_selected_color;
                    break;
                case Band.B20M:
                    radBand20.Checked = true;
                    radBand20.ForeColor = button_selected_color;
                    break;
                case Band.B17M:
                    radBand17.Checked = true;
                    radBand17.ForeColor = button_selected_color;
                    break;
                case Band.B15M:
                    radBand15.Checked = true;
                    radBand15.ForeColor = button_selected_color;
                    break;
                case Band.B12M:
                    radBand12.Checked = true;
                    radBand12.ForeColor = button_selected_color;
                    break;
                case Band.B10M:
                    radBand10.Checked = true;
                    radBand10.ForeColor = button_selected_color;
                    break;
                case Band.B6M:
                    radBand6.Checked = true;
                    radBand6.ForeColor = button_selected_color;
                    break;
                case Band.B2M:
                    radBand2.Checked = true;
                    radBand2.ForeColor = button_selected_color;
                    break;
                case Band.GEN:
                    radBandGEN.Checked = true;
                    radBandGEN.ForeColor = button_selected_color;
                    break;
            }
        }

        // F5VNB: modified for band limit overlap
        private Band BandByFreq(double freq)
        {

            if (freq >= 1.790000 && freq <= 2.010000)
                return Band.B160M;
            else if (freq >= 3.490000 && freq <= 4.010000)
                return Band.B80M;
            else if (freq >= 5.010000 && freq <= 5.990000)
                return Band.B60M;
            else if (freq >= 6.990000 && freq <= 7.310000)
                return Band.B40M;
            else if (freq >= 9.99900 && freq <= 10.160000)
                return Band.B30M;
            else if (freq >= 13.990000 && freq <= 14.360000)
                return Band.B20M;
            else if (freq >= 18.058000 && freq <= 18.178000)
                return Band.B17M;
            else if (freq >= 20.990000 && freq <= 21.460000)
                return Band.B15M;
            else if (freq >= 24.880000 && freq <= 25.000000)
                return Band.B12M;
            else if (freq >= 27.990000 && freq <= 30.000000)
                return Band.B10M;
            else if (freq >= 49.990000 && freq <= 54.010000)
                return Band.B6M;
            else if (freq >= 143.990000 && freq <= 148.010000)
                return Band.B2M;
            else
                return Band.GEN;
        }

		private void SetRX1Band(Band b)
		{
			RX1Band = b;
            SetRX1BandButton(rx1_band);
        }

		public void CheckSelectedButtonColor()
		{
			// used when changing the foreground color of selected buttons
			foreach(Control c in this.Controls)
			{
				if(c.GetType() == typeof(PanelTS))
				{
					foreach(Control c2 in ((PanelTS)c).Controls)
					{
						if(c2.GetType() == typeof(RadioButtonTS))
						{
							RadioButtonTS r = (RadioButtonTS)c2;
							if(r.Checked && r.ForeColor != SystemColors.Control)
							{
								c2.ForeColor = button_selected_color;
							}
						}
						else if(c2.GetType() == typeof(CheckBoxTS))
						{
							CheckBoxTS chk = (CheckBoxTS)c2;
							if(chk.Checked && chk.ForeColor != SystemColors.Control)
							{
								c2.ForeColor = button_selected_color;
							}
						}
						else if(c2.GetType() == typeof(ButtonTS))
						{
							ButtonTS b = (ButtonTS)c2;
							if(b.ForeColor != SystemColors.Control && b != btnDisplayPanCenter)
							{
								c2.ForeColor = button_selected_color;
							}
						}
					}
				}
				else if(c.GetType() == typeof(RadioButtonTS))
				{
					RadioButtonTS r = (RadioButtonTS)c;
					if(r.Checked && r.ForeColor != SystemColors.Control)
						c.ForeColor = button_selected_color;
				}
				else if(c.GetType() == typeof(CheckBoxTS))
				{
					CheckBoxTS chk = (CheckBoxTS)c;
					if(chk.Checked && chk.ForeColor != SystemColors.Control)
						c.ForeColor = button_selected_color;
				}
				else if(c.GetType() == typeof(ButtonTS))
				{
					ButtonTS b = (ButtonTS)c;
					if(b.ForeColor != SystemColors.Control)
						c.ForeColor = button_selected_color;
				}
			}
		}

		private static bool CheckForOpenProcesses()
		{
			// find all open NaP3 processes
			Process[] p = Process.GetProcessesByName("NaP3");
			if(p.Length > 1)
			{
				DialogResult dr = MessageBox.Show("There are other NaP3 instances running.\n"+
					"Are you sure you want to continue?",
					"Continue?",
					MessageBoxButtons.YesNo,
					MessageBoxIcon.Question);
				if(dr == DialogResult.No)
				{
					return false;
				}
			}
			return true;
		}

		public int VersionTextToInt(string version)	// takes a version string like "1.0.6" 
		{											// and converts it to an int like 010006.
			string[] nums = version.Split('.');
			if(nums.Length < 3 || nums.Length > 4) return -1;

			int num1 = Int32.Parse(nums[0]);
			int num2 = Int32.Parse(nums[1]);
			int num3 = Int32.Parse(nums[2]);
			int num4 = 0;
			if(nums.Length == 4) num4 = Int32.Parse(nums[3]);

			return num1*1000000+num2*10000+num3*100+num4;
		}

		public void SelectRX1VarFilter() 
		{ 
			if ( rx1_filter == Filter.VAR ) return; 

			// save current filter bounds, reset to var, set filter bounds 
			int high = rx1_filter_high;
			int low = rx1_filter_low; 
			radFilterVAR.Checked = true;

            UpdateRX1Filters(low, high);
		} 

        private void UpdateBandStackRegisters()
		{
			int[] band_stacks = DB.GetBandStackNum();
			band_160m_register = band_stacks[0];
			band_80m_register = band_stacks[1];
			band_60m_register = band_stacks[2];
			band_40m_register = band_stacks[3];
			band_30m_register = band_stacks[4];
			band_20m_register = band_stacks[5];
			band_17m_register = band_stacks[6];
			band_15m_register = band_stacks[7];
			band_12m_register = band_stacks[8];
			band_10m_register = band_stacks[9];
			band_6m_register = band_stacks[10];
			band_2m_register = band_stacks[11];
			band_gen_register = band_stacks[12];
		}

        public void DoWidthShift()
        {
            if (RX1FilterWidth < 0 || RX1FilterShift == -1 || this.rx1_dsp_mode == DSPMode.FIRST || this.rx1_dsp_mode == DSPMode.LAST)
                return;
            int width = RX1FilterWidth;
            int shift = RX1FilterShift;

            if (!(k3 || kx3)) // for zero IF rig add the K3 default shift values
                shift += this.DefaultShift;

            // convert K3/KX3 am mode bandwidth (using the simple equation but true K3 am width is more complex)
            if (k3 || kx3)
            {
                if (this.rx1_dsp_mode == DSPMode.AM || this.rx1_dsp_mode == DSPMode.SAM)
                    width *= 2;
            }

            // All rigs find low, high from width, shift
            int low = 0, high = 0;
            switch (this.rx1_dsp_mode)
            {
                case DSPMode.LSB:
                case DSPMode.DIGL:
                case DSPMode.CWL:
                    low = -shift - width / 2;
                    high = -shift + width / 2;
                    break;
                case DSPMode.USB:
                case DSPMode.DIGU:
                case DSPMode.CWU:
                    low = shift - width / 2;
                    high = shift + width / 2;
                    break;
                case DSPMode.AM:
                case DSPMode.SAM:
                    if (!kx3)
                    {
                        shift -= 1500;  // remove offset
                        low = shift - width / 2;
                        high = shift + width / 2;
                    }
                    else                // trust the KX3 to come up with weirdness
                    {
                        low = width / 2;
                        high = width / 2;
                    }
                    break;
                case DSPMode.FMN:
                    if (yaesu)          // just for AM/FM/AM-N/FM-N set values
                    {
                        low = shift - width / 2;
                        high = shift + width / 2;
                    }
                    else
                    {
                        low = -width / 2;
                        high = +width / 2;
                    }
                    break;
            }

            this.UpdateRX1Filters(low, high); // DoWidthShift

            // Find if there is a filter preset at this width.
            FilterPreset preset = this.rx1_filters[(int)this.RX1DSPMode];
            Filter filter = this.findRX1Filter(preset, high, low);

            if (filter != Filter.NONE)
            {
                switch (filter)
                {
                    case Filter.F1:
                        this.radFilter1.Checked = true;
                        return;
                    case Filter.F2:
                        this.radFilter2.Checked = true;
                        return;
                    case Filter.F3:
                        this.radFilter3.Checked = true;
                        return;
                    case Filter.F4:
                        this.radFilter4.Checked = true;
                        return;
                    case Filter.F5:
                        this.radFilter5.Checked = true;
                        return;
                    case Filter.F6:
                        this.radFilter6.Checked = true;
                        return;
                    case Filter.F7:
                        this.radFilter7.Checked = true;
                        return;
                    //case Filter.VAR:
                    //    this.radFilterVAR.Checked = true;
                    //    return;
                }
            }

            //if (this.RX1Filter == Filter.VAR)
            //    this.UpdateRX1Filters(low, high);
            //else
            {
                preset.SetLow(Filter.VAR, low);
                preset.SetHigh(Filter.VAR, high);
                this.radFilterVAR.Checked = true;
            }
        }

        private void UncheckFilters()
        {
            // uncheck any presets that are selected
            foreach (Control c in panelFilter.Controls)
            {
                if (c.GetType() == typeof(RadioButtonTS))
                {
                    ((RadioButtonTS)c).Checked = false;

                    if (c.ForeColor != SystemColors.Control)
                        ((RadioButtonTS)c).ForeColor = SystemColors.Control;
                }
            }
        }

        private Filter findRX1Filter(FilterPreset preset, int high, int low)
        {
            for (Filter filter = Filter.F1; filter != Filter.LAST; filter++)
                if (preset.GetHigh(filter) == high && preset.GetLow(filter) == low)
                    return filter;

            return Filter.NONE;
        }

        public void UpdateRX1Filters(int low, int high)
        {
            if (rx1_dsp_mode == DSPMode.FIRST || rx1_dsp_mode == DSPMode.LAST)
                return;

            // avoid zero crossing for dsprx and display
            if ((RX1DSPMode == DSPMode.LSB) || (RX1DSPMode == DSPMode.DIGL && digimode == 0))
            {
                if (high > 0)
                    high = 0;
            }
            if ((RX1DSPMode == DSPMode.USB) || (RX1DSPMode == DSPMode.DIGU && digimode == 0))
            {
                if (low < 0)
                    low = 0;
            }

            if (low == high) return;
            // send the settings to the DSP
            radio.GetDSPRX(0, 0).SetRXFilter(low, high);
            radio.GetDSPRX(0, 1).SetRXFilter(low, high);

            Display.RX1FilterLow = low;
            Display.RX1FilterHigh = high;

            // update var filter controls
            rx1_filter_low = low;
            rx1_filter_high = high;

            // Update Display span for non-panadapter modes
            if (!radio.GetDSPRX(0, 0).SpectrumPreFilter)
                UpdateRXDisplayVars(low, high);

            SetNominalTXpassband(low, high);

            if (filterRX1Form != null && !filterRX1Form.IsDisposed)
            {
                if (filterRX1Form.DSPMode == rx1_dsp_mode)
                    filterRX1Form.CurrentFilter = rx1_filter;
            }

            // Find if there is a filter preset at this width.
            FilterPreset preset = this.rx1_filters[(int)this.RX1DSPMode];
            Filter filter = this.findRX1Filter(preset, high, low);

            if (filter != Filter.NONE)
            {
                switch (filter)
                {
                    case Filter.F1:
                        this.radFilter1.Checked = true;
                        return;
                    case Filter.F2:
                        this.radFilter2.Checked = true;
                        return;
                    case Filter.F3:
                        this.radFilter3.Checked = true;
                        return;
                    case Filter.F4:
                        this.radFilter4.Checked = true;
                        return;
                    case Filter.F5:
                        this.radFilter5.Checked = true;
                        return;
                    case Filter.F6:
                        this.radFilter6.Checked = true;
                        return;
                    case Filter.F7:
                        this.radFilter7.Checked = true;
                        return;
                    //case Filter.VAR:
                    //    this.radFilterVAR.Checked = true;
                    //    return;
                }
            }

            if (this.RX1Filter == Filter.VAR)
            //    this.UpdateRX1Filters(low, high);
            //else
            {
                preset.SetLow(Filter.VAR, low);
                preset.SetHigh(Filter.VAR, high);
                this.radFilterVAR.Checked = true;
            }
        }

        private void SetNominalTXpassband(int low, int high)
        {
            // now calculate the tx display settings for rit/xit
            int tx_width = 0;
            int tx_centre = 0;
            if (digimode == 1 || digimode == 2)                 // all fsk
            {
                tx_centre = 85;
                tx_width = 170;    // width is 170Hz
            }
            else if (digimode == 3)                             // K3 psk
                tx_width = 32;     // width is as close to 31.5Hz as we need!
            else                    // digimode 0 and non-K3
            {
                tx_centre = (low + high) / 2;
                tx_width = Math.Abs(high - low);
            }

            if (RX1DSPMode == DSPMode.LSB)
            {
                Display.TXFilterLow = -2900;
                Display.TXFilterHigh = -200;
            }
            else if (RX1DSPMode == DSPMode.USB)
            {
                Display.TXFilterLow = 200;
                Display.TXFilterHigh = 2900;
            }
            else if (RX1DSPMode == DSPMode.DIGL)
            {
                Display.TXFilterLow = -tx_centre - tx_width / 2;      // non-K3 imitates the rx filter
                Display.TXFilterHigh = -tx_centre + tx_width / 2;
            }
            else if (RX1DSPMode == DSPMode.DIGU)
            {
                Display.TXFilterLow = tx_centre - tx_width / 2;      // non-K3 imitates the rx filter
                Display.TXFilterHigh = tx_centre + tx_width / 2;
            }
            else if (RX1DSPMode == DSPMode.AM)
            {
                Display.TXFilterLow = -3000;
                Display.TXFilterHigh = 3000;
            }
            else if (RX1DSPMode == DSPMode.FMN)
            {
                Display.TXFilterLow = -6250;
                Display.TXFilterHigh = 6250;
            }
        }

		public void UpdateRX1FilterNames(Filter f)
		{
			switch(f)
			{
				case Filter.F1:
					radFilter1.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F1);
					break;
				case Filter.F2:
					radFilter2.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F2);
					break;
				case Filter.F3:
					radFilter3.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F3);
					break;
				case Filter.F4:
					radFilter4.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F4);
					break;
				case Filter.F5:
					radFilter5.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F5);
					break;
				case Filter.F6:
					radFilter6.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F6);
					break;
				case Filter.F7:
					radFilter7.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F7);
					break;
				case Filter.VAR:
					radFilterVAR.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.VAR);
					break;
			}
			
			if(f == rx1_filter)
                panelFilter.Text = "Filter - " + rx1_filters[(int)rx1_dsp_mode].GetName(f);
		}

		public void UpdateRX1FilterPresetLow(int val)
		{
			UpdateRX1Filters(val, rx1_filter_high);
		}

		public void UpdateRX1FilterPresetHigh(int val)
		{
			UpdateRX1Filters(rx1_filter_low, val);
		}

		public void UpdateVFOAFreq(string freq)
		{	
            // only do this routine if there are six digits after the decimal point.
			txtVFOAFreq.Text = freq;
			txtVFOAMSD.Text = freq;
				
			string temp = freq;
			int index = temp.IndexOf(separator)+4;
            GetVFOCharWidth();
            txtVFOALSD.Width = 3 * (vfo_char_width + vfo_char_space);
            txtVFOALSD.Location = new Point(txtVFOAMSD.Width - 3 * (vfo_char_width), txtVFOAMSD.Location.Y + 9);
			txtVFOALSD.Text = temp.Remove(0, index);
		}

		public void UpdateVFOBFreq(string freq)
		{	// only do this routine if there are six digits after the decimal point.
			txtVFOBFreq.Text = freq;
			txtVFOBMSD.Text = freq;
				
			string temp = freq;
			int index = temp.IndexOf(separator)+4;
            GetVFOCharWidth();
            txtVFOBLSD.Width = 3 * (vfo_char_width + vfo_char_space);
            txtVFOBLSD.Location = new Point(txtVFOBMSD.Width - 3 * (vfo_char_width), txtVFOBMSD.Location.Y + 9);
			txtVFOBLSD.Text = temp.Remove(0, index);
		}

        public void CalcDisplayFreq(bool centre_it)
        {
            if (Display.CurrentDisplayMode != DisplayMode.PANADAPTER &&
                Display.CurrentDisplayMode != DisplayMode.WATERFALL &&
                Display.CurrentDisplayMode != DisplayMode.PANAFALL &&
                Display.CurrentDisplayMode != DisplayMode.PANASCOPE)
                return;

            // if fixed tune get current span centre
            int offset = 0;
            if (fixed_track)
                offset = (Display.RXDisplayHigh + Display.RXDisplayLow)/2;
            if (centre_it)
                offset = 0;

            if (zoom_factor < 1)
                zoom_factor = 1;
            else if (zoom_factor > 192)
                zoom_factor = 192;

            // Get the new non-fixed tune upper and lower span edges
            double zoomed_low = -sample_rate / (2 * zoom_factor);
            double low = zoomed_low;
            double high = -low;
            double width = high - low;
            if (width > sample_rate)
                width = sample_rate;

            // Add any current fixed tune offset
            low = low + offset;
            high = high + offset;

            // Get maximum upper and lower edge values for this sample rate,
            // including the mysterious grey bits each side of max span in fixed.
            double abs_low = -sample_rate;
            double abs_high = sample_rate;

            // make sure actual values have not exceeded limits
            if (high > abs_high)
            {
                high = abs_high;
                low = high - width;
            }

            if (low < abs_low)
            {
                low = abs_low;
                high = low + width;
            }

            // Panadapter upper and lower bounds:
            Display.RXDisplayLow = (int)low;
            Display.RXDisplayHigh = (int)high;
            textBox1.Text = Math.Round(high - low).ToString();
        }

        // only used the Spectrum display mode
		private void UpdateRXDisplayVars(int l, int h)
		{
            if (Display.CurrentDisplayMode != DisplayMode.SPECTRUM &&
               Display.CurrentDisplayMode != DisplayMode.HISTOGRAM &&
               Display.CurrentDisplayMode != DisplayMode.SPECTRASCOPE)
                return;

            int low = 0, high = 0;
			if(l < 0 && h <= 0)
			{
				high = 0;
				if(l >= -910)
					low = -1000;
				else
					low = (int)(l*1.1);
			}
			else if(l >= 0 && h > 0)
			{
				low = 0;
				if(h <= 910)
					high = 1000;
				else
					high = (int)(h*1.1);
			}
			else if(l < 0 && h > 0)
			{
				int max_edge = Math.Max(-l, h);
				low = (int)(max_edge*-1.1);
				high = (int)(max_edge*1.1);
			}
			Display.RXDisplayLow = low;
			Display.RXDisplayHigh = high;
		}

		public string GetFilterPresets(int mode_ndx)
		{
			string mode_info = "";
			for(Filter f = Filter.F1; f < Filter.NONE; f++)
			{
				
				mode_info += rx1_filters[mode_ndx].GetName(f).PadLeft(5, ' ');
				mode_info += rx1_filters[mode_ndx].GetHigh(f).ToString().PadLeft(5, ' ');
				mode_info += rx1_filters[mode_ndx].GetLow(f).ToString().PadLeft(5, ' ');
			}
			return mode_info;
		}

        private void SaveBand()
        {
            this.WBIRsuspend(true);

            // Used in Bandstacking algorithm
            double freq = Math.Round(VFOAFreq, 6); // vfoa freq
            string filter = Filter.F1.ToString();
            if (rx1_filter != Filter.FIRST && rx1_filter != Filter.LAST)
                filter = rx1_filter.ToString();

            string mode = rig_mode;

            switch (rx1_band)
            {
                case Band.B160M:
                    if (freq >= 1.8 && freq < 2.0)
                        DB.SaveBandStack("160M", band_160m_index, mode, filter, freq);
                    break;
                case Band.B80M:
                    if (freq >= 3.5 && freq < 4.0)
                        DB.SaveBandStack("80M", band_80m_index, mode, filter, freq);
                    break;
                case Band.B60M:
                    if (freq >= 5.0 && freq < 6.0)
                        DB.SaveBandStack("60M", band_60m_index, mode, filter, freq);
                    break;
                case Band.B40M:
                    if (freq >= 7.0 && freq < 7.3)
                        DB.SaveBandStack("40M", band_40m_index, mode, filter, freq);
                    break;
                case Band.B30M:
                    if (freq >= 10.1 && freq < 10.15)
                        DB.SaveBandStack("30M", band_30m_index, mode, filter, freq);
                    break;
                case Band.B20M:
                    if (freq >= 14.0 && freq < 14.350)
                        DB.SaveBandStack("20M", band_20m_index, mode, filter, freq);
                    break;
                case Band.B17M:
                    if (freq >= 18.068 && freq < 18.168)
                        DB.SaveBandStack("17M", band_17m_index, mode, filter, freq);
                    break;
                case Band.B15M:
                    if (freq >= 21.0 && freq < 21.45)
                        DB.SaveBandStack("15M", band_15m_index, mode, filter, freq);
                    break;
                case Band.B12M:
                    if (freq >= 24.890 && freq < 24.990)
                        DB.SaveBandStack("12M", band_12m_index, mode, filter, freq);
                    break;
                case Band.B10M:
                    if (freq >= 28.0 && freq < 29.7)
                        DB.SaveBandStack("10M", band_10m_index, mode, filter, freq);
                    break;
                case Band.B6M:
                    if (freq >= 50.0 && freq < 54.0)
                        DB.SaveBandStack("6M", band_6m_index, mode, filter, freq);
                    break;
                case Band.B2M:
                    if (freq >= 144.0 && freq < 148.0)
                        DB.SaveBandStack("2M", band_2m_index, mode, filter, freq);
                    break;
                case Band.GEN:
                    DB.SaveBandStack("GEN", band_gen_index, mode, filter, freq);
                    break;
            }
        }

        private void SetBand(string mode, string filter, double freq)
        {
            VFOAFreq = freq;
            if (stack_modes) // avoid empty entry for unsaved rig mode
            {
                if ((k3 || kx3) && mode.Length == 5) // K3 has digimode concatenated
                {
                    int rig_digi_mode = Convert.ToInt32(mode.Substring(4, 1));  // get digimode

                    if (rig_digi_mode == 1 || rig_digi_mode == 2)   // normally lsb modes
                    {
                        if (mode.Substring(0, 4) == "DIGL")
                            RX1DSPMode = DSPMode.DIGL;
                        else
                            RX1DSPMode = DSPMode.DIGU;
                    }
                    else                                    // normally usb modes
                    {
                        if (mode.Substring(0, 4) == "DIGL")
                            RX1DSPMode = DSPMode.DIGU;
                        else
                            RX1DSPMode = DSPMode.DIGL;
                    }

                    this.hw.setDigiMode(rig_digi_mode);
                    this.DigiMode = rig_digi_mode;
                }
                else if (yaesu)
                    YaesuMode = mode;
                else // the rest, inc non-digi K3
                    RX1DSPMode = (DSPMode)Enum.Parse(typeof(DSPMode), mode, true);
            }
            if (stack_filters)
                SetRX1Filter((Filter)Enum.Parse(typeof(Filter), filter, true));
            CalcDisplayFreq(true);
            Thread.Sleep(200);
            this.WBIRsuspend(false);
        }

        private string rig_mode = string.Empty;
        public string RigMode
        {
            get { return rig_mode;}
            set { rig_mode = value; }
        }

        private int getRigModeIndex(string rigmode)
        {
            int mode_index = 0;
            if (k3 || kx3)
            {
                switch (rigmode)
                {
                    case "LSB":
                    case "USB":
                        mode_index = 1;
                        break;
                    case "CWL":
                    case "CWU":
                        mode_index = 2;
                        break;
                    case "AM":
                    case "SAM":
                        mode_index = 3;
                        break;
                    case "FMN":
                        mode_index = 4;
                        break;
                    case "DIGU0": // dataa inc. inverted
                    case "DIGL0":
                        mode_index = 5;
                        break;
                    case "DIGL1": // afska inc. inverted
                    case "DIGU1":
                    case "DIGL2": //  fskd inc. inverted
                    case "DIGU2":
                        mode_index = 6;
                        break;
                    case "DIGU3": //  pskd inc. inverted
                    case "DIGL3":
                        mode_index = 7;
                        break;
                    default:
                        break;
                }
            }
            else if (yaesu)
            {
                switch (rigmode)
                {
                    case "1": // ssb
                    case "2":
                        mode_index = 1;
                        break;
                    case "3": // cw
                    case "7":
                        mode_index = 2;
                        break;
                    case "5": // am
                    case "D":
                        mode_index = 3;
                        break;
                    case "4": // fm
                    case "B":
                        mode_index = 4;
                        break;
                    case "6": // rtty
                    case "9":
                        mode_index = 5;
                        break;
                    case "8": // pkt
                    case "C":
                        mode_index = 6;
                        break;
                    case "A": // pkt-fm
                        mode_index = 7;
                        break;
                }
            }
            else if (k2)
            {
                switch (rigmode)
                {
                    case "LSB":
                    case "USB":
                        mode_index = 1;
                        break;
                    case "CWL":
                    case "CWU":
                        mode_index = 2;
                        break;
                    case "RTTY":
                    case "YTTR":
                        mode_index = 3;
                        break;
                }
            }
            else
            {
                switch (rigmode)
                {
                    case "LSB":
                    case "USB":
                        mode_index = 1;
                        break;
                    case "CWU":
                    case "CWL":
                        mode_index = 2;
                        break;
                    case "AM":
                    case "SAM":
                        mode_index = 3;
                        break;
                    case "FMN":
                        mode_index = 4;
                        break;
                    case "DIGL":
                        mode_index = 5;
                        break;
                    case "DIGU":
                        mode_index = 6;
                        break;
                }
            }
            return mode_index;
        }

        public void SaveSpan()
        {
            if (!savespan) // disable during startup
                return;
            int mode_index = getRigModeIndex(rig_mode);

            if (fixed_track)
                span_mode_table[mode_index] = -ptbSpan.Value;
            else
                span_mode_table[mode_index] = ptbSpan.Value;
            res_mode_table[mode_index] = Display.BUFFER_SIZE;
            step_mode_table[mode_index] = tune_step_index;
        }

        public void SetSpan()
        {
            //if (!setspan)
            //    return;
            savespan = true;
            if (rx1_dsp_mode == DSPMode.FIRST || rx1_dsp_mode == DSPMode.LAST)
                return;
            int mode_index = getRigModeIndex(rig_mode);
            double centre = freq_mode_band_table[(int)rx1_band][mode_index];

            CalcDisplayFreq(true); // centre it

            ptbSpan.Value = Math.Abs(span_mode_table[mode_index]); // strip the sign
            ptbSpan_Scroll(this, EventArgs.Empty);              // does CalcDisplayFreq

            comboDSPFFTBufSize.Text = res_mode_table[mode_index].ToString();

            TuneStepIndex = step_mode_table[mode_index];

            if (IsSignNeg(centre) || span_mode_table[mode_index] < 0) // detects -ve zero!
                chkDisplayFixed.Checked = true;
            else
                chkDisplayFixed.Checked = false;
        }

        private readonly static long signBit = BitConverter.DoubleToInt64Bits(-0.0);
        public static bool IsSignNeg(double x)
        {
            long bits = BitConverter.DoubleToInt64Bits(x);

            return ((bits & signBit) != 0);
        }

        public void SetRigPanels(string the_rig)
        {
            switch (the_rig)    // enable the rig code branching
            {
                case "Elecraft K2":
                    this.K3 = false;
                    this.KX3 = false;
                    this.Yaesu = false;
                    this.Orion = false;
                    this.K2 = true;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = true;
                    this.menuDataText.Visible = false;
                    this.SetupForm.udDSPCWPitch.Enabled = true;
                    this.RX1FilterShift = 0; // no shift
                    DigiMode = 1;
                    this.panelModeK3.Hide();
                    this.panelModeY.Hide();
                    this.toolStripMenuItemOffsetBand.Visible = false;
                    this.toolStripMenuItemChangeGroup.Visible = false;
                    this.radModeDIGL.Text = "RTTY";
                    this.radModeDIGU.Text = "YTTR";
                    this.panelMode.Show();
                    this.CAToff = false;
                    break;
                case "TenTec Orion":
                    this.K2 = false;
                    this.K3 = false;
                    this.KX3 = false;
                    this.Yaesu = false;
                    this.Orion = true;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = true;
                    this.menuDataText.Visible = false;
                    this.SetupForm.udDSPCWPitch.Enabled = false;
                    DigiMode = 2;
                    this.panelMode.Hide();
                    this.panelModeK3.Hide();
                    this.panelModeY.Hide();
                    this.toolStripMenuItemChangeGroup.Visible = false;
                    this.panelModeOrion.Show();
                    this.CAToff = false;
                    break;
                case "Elecraft K3":
                    this.K2 = false;
                    this.KX3 = false;
                    this.Yaesu = false;
                    this.Orion = false;
                    this.K3 = true;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = true;
                    this.menuDataText.Visible = true;
                    this.SetupForm.udDSPCWPitch.Enabled = false;
                    this.panelMode.Hide();
                    this.panelModeOrion.Hide();
                    this.panelModeY.Hide();
                    //this.toolStripMenuItemChangeGroup.Text = "Rig Filter I";
                    this.toolStripMenuItemOffsetBand.Visible = false;
                    this.toolStripMenuItemChangeGroup.Visible = true;
                    this.panelModeK3.Show();
                    this.CAToff = false;
                    break;
                case "Elecraft KX3":
                    this.K2 = false;
                    this.K3 = false;
                    this.Yaesu = false;
                    this.Orion = false;
                    this.KX3 = true;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = true;
                    this.menuDataText.Visible = true;
                    this.SetupForm.udDSPCWPitch.Enabled = false;
                    this.panelMode.Hide();
                    this.panelModeOrion.Hide();
                    this.panelModeY.Hide();
                    this.toolStripMenuItemOffsetBand.Visible = true;
                    this.toolStripMenuItemChangeGroup.Visible = true;
                    this.panelModeK3.Show();
                    this.CAToff = false;
                    break;
                case "Yaesu FT-950":
                case "Yaesu FT-2000":
                case "Yaesu FT-5000":
                    this.K2 = false;
                    this.K3 = false;
                    this.KX3 = false;
                    this.Orion = false;
                    this.Yaesu = true;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = false;
                    this.menuDataText.Visible = false;
                    this.SetupForm.udDSPCWPitch.Enabled = false;
                    this.panelMode.Hide();
                    this.panelModeK3.Hide();
                    this.panelModeOrion.Hide();
                    this.toolStripMenuItemOffsetBand.Visible = false;
                    this.toolStripMenuItemChangeGroup.Text = "not NAR Rig Filter";
                    this.toolStripMenuItemChangeGroup.Visible = true;
                    this.panelModeY.Show();
                    this.CAToff = false;
                    for (Band b = Band.GEN; b < Band.VHF0; b++) // forgotten what this does?
                    {
                        string band = b.ToString();
                        int depth = 0;
                        if (band.StartsWith("B"))
                            band = band.Substring(1, band.Length - 1);
                        if (band == "GEN")
                            depth = band_gen_register;
                        else if (band == "160M")
                            depth = band_160m_register;
                        else if (band == "80M")
                            depth = band_80m_register;
                        else if (band == "60M")
                            depth = band_60m_register;
                        else if (band == "40M")
                            depth = band_40m_register;
                        else if (band == "30M")
                            depth = band_30m_register;
                        else if (band == "20M")
                            depth = band_20m_register;
                        else if (band == "17M")
                            depth = band_17m_register;
                        else if (band == "15M")
                            depth = band_15m_register;
                        else if (band == "12M")
                            depth = band_12m_register;
                        else if (band == "10M")
                            depth = band_10m_register;
                        else if (band == "6M")
                            depth = band_6m_register;
                        else if (band == "2M")
                            depth = band_2m_register;
                        DB.ChangeModeStack(band, depth);
                        DB.Update();
                    }
                    break;
                case "Kenwood TS-940S":
                case "Kenwood TS-950":
                    this.K2 = false;
                    this.K3 = false;
                    this.KX3 = false;
                    this.Yaesu = false;
                    this.Orion = false;
                    this.FCDPP = false;
                    //this.menuMemory.Visible = true;
                    this.menuDataText.Visible = false;
                    this.SetupForm.udDSPCWPitch.Enabled = true;
                    DigiMode = 1;
                    this.panelModeK3.Hide();
                    this.panelModeY.Hide();
                    this.panelModeOrion.Hide();
                    this.toolStripMenuItemOffsetBand.Visible = false;
                    this.toolStripMenuItemChangeGroup.Visible = false;
                    this.radModeDIGL.Text = "DIGL";
                    this.radModeDIGU.Text = "DIGU";
                    this.panelMode.Show();
                    this.CAToff = false;
                    break;
            }
        }

        public void StopThreads()
        {
            if (draw_display_thread != null)
            {
                if (!draw_display_thread.Join(100))
                    draw_display_thread.Abort();
            }
            if (multimeter_thread != null)
            {
                if (!multimeter_thread.Join(100))
                    multimeter_thread.Abort();
            }
            if (sql_update_thread != null)
            {
                if (!sql_update_thread.Join(100))
                    sql_update_thread.Abort();
            }
            if (wbir_thread != null)
            {
                if (!wbir_thread.Join(100))
                    wbir_thread.Abort();
            }
        }

        public void StartThreads()
        {
            if (draw_display_thread == null || !draw_display_thread.IsAlive)
            {
                draw_display_thread = new Thread(new ThreadStart(RunDisplay));
                draw_display_thread.Name = "Draw Display Thread";
                draw_display_thread.Priority = ThreadPriority.BelowNormal;
                draw_display_thread.IsBackground = true;
                draw_display_thread.Start();
            }

            if (multimeter_thread == null || !multimeter_thread.IsAlive)
            {
                multimeter_thread = new Thread(new ThreadStart(UpdateMultimeter));
                multimeter_thread.Name = "Multimeter Thread";
                multimeter_thread.Priority = ThreadPriority.Lowest;
                multimeter_thread.IsBackground = true;
                multimeter_thread.Start();
            }

            if (sql_update_thread == null || !sql_update_thread.IsAlive)
            {
                sql_update_thread = new Thread(new ThreadStart(UpdateSQL));
                sql_update_thread.Name = "Update SQL";
                sql_update_thread.Priority = ThreadPriority.Normal;
                sql_update_thread.IsBackground = true;
                sql_update_thread.Start();
            }

            if (wbir_thread == null || !wbir_thread.IsAlive)
            {
                wbir_thread = new Thread(new ThreadStart(WBIR));
                wbir_thread.Name = "WBIR Thread";
                wbir_thread.Priority = ThreadPriority.Normal;
                wbir_thread.IsBackground = true;
                wbir_thread.Start();
            }

            timer_peak_text.Enabled = true;
        }

        public void DoMacro(string macrostring)
        {
            this.hw.doMacro(macrostring);
            Thread.Sleep(10);
        }

		#endregion

		// ======================================================
		// Properties
		// ======================================================

        #region Rig Properties

        private bool fcdpp = false;
        public bool FCDPP
        {
            get { return fcdpp; }
            set { fcdpp = value; }
        }

        private bool orion = false;
        public bool Orion
        {
            get { return orion; }
            set { orion = value; }
        }

        private bool k3 = false;
        public bool K3
        {
            get { return k3; }
            set { k3 = value; }
        }

        private bool kx3 = false;
        public bool KX3
        {
            get { return kx3; }
            set { kx3 = value; }
        }

        public bool KX3OffsetBand
        {
            get { return kx3_offset[(int)rx1_band]; }
            set { kx3_offset[(int)rx1_band] = value; }
        }

        private bool k3_ams = false;
        public bool K3ams
        {
            get { return k3_ams; }
            set
            {
                if (k3_ams != value && !(radModeLSB.Checked || radModeUSB.Checked || radModeCWL.Checked ||
                    radModeCWU.Checked || radModeFMN.Checked || radModeDIGL.Checked || radModeDIGU.Checked))
                {
                    k3_ams = value;
                    radModeAM.Checked = !k3_ams;
                    radModeSAM.Checked = k3_ams;
                    if (k3_ams)
                    {
                        radModeK3AM.Text = "AM-S";
                        toolStripMenuItemAMSusb.Checked = ams_usb;
                        toolStripMenuItemAMSlsb.Checked = !ams_usb;
                    }
                    else
                    {
                        radModeK3AM.Text = "AM";
                    }
                }
            }
        }

        private bool ams_usb = false;
        public bool AMS_usb
        {
            get { return ams_usb; }
            set
            {
                ams_usb = value;
                //if (k3_ams)
                {
                    toolStripMenuItemAMSusb.Checked = ams_usb;
                    toolStripMenuItemAMSlsb.Checked = !ams_usb;
                }
            }
        }

        private int k3_fm = 4;
        public int K3fm
        {
            get { return k3_fm; }
            set
            {
                if (k3_fm != value)
                {
                    k3_fm = value;
                    if (k3_fm == 1)
                        radModeK3FM.Text = "FM—";
                    else if (k3_fm == 2)
                        radModeK3FM.Text = "FM+";
                    else if (k3_fm == 0)
                        radModeK3FM.Text = "FM";
                }
           }
        }

        private bool k3_filterII = false;
        public bool K3FilterII
        {
            get { return k3_filterII; }
            set
            {
                k3_filterII = value;
                if (k3_filterII)
                    toolStripMenuItemChangeGroup.Text = "In Group II";
                else
                    toolStripMenuItemChangeGroup.Text = "In Group I";
            }
        }

        private int preamp_on = 0;
        public int PreampOn
        {
            get { return preamp_on; }
            set
            {
                if (yaesu)
                {
                    switch (value)
                    {
                        case 0:     // Yaesu IPO1, 0dB
                            preamp_offset = 0.0f;
                            break;
                        case 1:    // Yaesu AMP1, 10dB
                            preamp_offset = -10.0f;
                            break;
                        case 2:     // Yaesu AMP2, 17dB
                            preamp_offset = -17.0f;
                            break;
                        case 3:     // Yaesu IPO2, 0dB?
                            preamp_offset = 0.0f;
                            break;
                    }
                }
                else if(k3)
                {
                    switch (value)
                    {
                        case 0:     // off
                            preamp_offset = 0.0f;
                            break;
                        case 1: // K3/K3S preamp1 on, 11dB gain - reference point
                            preamp_offset = -10.0f;
                            break;
                        case 2: // K3S preamp2 on, 14dB
                            preamp_offset = -20.0f;
                            break;
                    }
                }
                else if (orion)
                    preamp_offset = -12.0f;
                else // kenwood, K2
                    // default to 14dB
                    preamp_offset = -14.0f;

                UpdateDisplayOffsets();
            }
        }

        private bool thirdrx = false;
        public bool ThirdRx
        {
            get { return thirdrx; }
            set { thirdrx = value; }
        }

        private int atten_on = 0;
        public int AttenOn
        {
            get { return atten_on; }
            set
            {
                if (yaesu || orion)
                {
                    switch (value)
                    {
                        case 0:        // atten off
                            atten_offset = 0.0f;
                            break;
                        case 1:    // Yaesu 1, Orion 1
                            atten_offset = 6.0f;
                            break;
                        case 2:    // Yaesu 2, Orion 2
                            atten_offset = 12.0f;
                            break;
                        case 3:    // Yaesu 3, Orion 2
                            atten_offset = 18.0f;
                            break;
                    }
                }
                else if (k3)    // K3 on
                    switch (value)
                    {
                        case 0:        // atten off
                            atten_offset = 0.0f;
                            break;
                        case 1:    // K3/K3S atten 1
                            atten_offset = 10.0f;
                            break;
                        case 5:    // K3S atten 2
                            atten_offset = 5.0f;
                            break;
                        case 10:    // K3S atten 3
                            atten_offset = 10.0f;
                            break;
                        case 15:    // K3S atten 3
                            atten_offset = 15.0f;
                            break;
                     }
                UpdateDisplayOffsets();
            }
        }

        private bool sub_rx_on = false;
        public bool SubOn
        {
            get { return sub_rx_on; }
            set
            {
                sub_rx_on = value;
                chkEnableSubRX.Checked = sub_rx_on;
            }
        }

        private bool k2 = false;
        public bool K2
        {
            get { return k2; }
            set { k2 = value; }
        }

        private int k2_filter = 0;
        public int K2Filter
        {
            get { return k2_filter; }
            set { k2_filter = value; }
        }

        private bool yaesu = false;
        public bool Yaesu
        {
            get { return yaesu; }
            set { yaesu = value; }
        }

        private bool yaesu_narrow = false;
        public bool YaesuNAR
        {
            get { return yaesu_narrow; }
            set
            {
                yaesu_narrow = value;
                if (yaesu_narrow)
                    toolStripMenuItemChangeGroup.Text = "  NAR  ";
                else
                    toolStripMenuItemChangeGroup.Text = "not NAR";
            }
        }

        #endregion Rig Properties
 
        #region Display Properties

        private FRSRegion current_region = FRSRegion.Region2; 
        public FRSRegion CurrentRegion
        {
            get { return current_region; }
            set
            {
                current_region = value;
                Display.CurrentRegion = value;
            }
        }

		private int display_fps = 15;
		private int display_delay = 1000 / 15;
		public int DisplayFPS
		{
			get{ return display_fps;}
			set
			{
				display_fps = value;
				display_delay = 1000 / display_fps;
			}
		}

		private int scope_time = 50;
		public int ScopeTime
		{
			get { return scope_time; }
			set
			{
				scope_time = value;
				Display.ScopeTime = value;
			}
		}

		private int peak_text_delay = 500;
		public int PeakTextDelay
		{
			get { return peak_text_delay; }
			set
			{
				peak_text_delay = value;
				timer_peak_text.Interval = value;
			}
		}

        private bool show_tx = false;
        public bool ShowTX
        {
            get { return show_tx; }
            set
            {
                show_tx = value;
                if (toolStripMenuItemShowTX.Checked)
                    Display.DrawTXSignal = show_tx;
                else
                    Display.DrawTXSignal = false;
            }
        }

		private int histogram_hang_time = 100;
		public int HistogramHangTime
		{
			get { return histogram_hang_time; }
			set { histogram_hang_time = value; }
		}

		private bool snap_to_click_tuning = true;
		public bool SnapToClickTuning
		{
			get { return snap_to_click_tuning; }
			set { snap_to_click_tuning = value; }
		}

        private bool click_tune_filter = true;
        public bool ClickTuneFilter
        {
            get { return click_tune_filter; }
            set { click_tune_filter = value; }
        }

		private float rx1_display_cal_offset;					// display calibration offset per volume setting in dB
		public float RX1DisplayCalOffset
		{
			get { return rx1_display_cal_offset; }
			set
			{
				rx1_display_cal_offset = value;
				//Display.RX1DisplayCalOffset = value;
				UpdateDisplayOffsets();
			}
		}

        private float card_level = 0.0f;
		private void UpdateDisplayOffsets()
		{
            Display.RX1DisplayCalOffset = rx1_display_cal_offset
                    + preamp_offset + atten_offset + card_level;
        }

		private int display_cursor_x;						// x-coord of the cursor when over the display
		public int DisplayCursorX
		{
			get { return display_cursor_x; }
			set
			{
				display_cursor_x = value;
				Display.DisplayCursorX = value;
			}
		}

		private int display_cursor_y;						// y-coord of the cursor when over the display
		public int DisplayCursorY
		{
			get { return display_cursor_y; }
			set
			{
				display_cursor_y = value;
				Display.DisplayCursorY = value;
			}
		}

        private bool mark_waterfall = false;
        public bool MarkWaterfall
        {
            get { return mark_waterfall; }
            set { mark_waterfall = value; }
        }

        private bool mark_sequence = false;
        public bool MarkSequence
        {
            get { return mark_sequence; }
            set 
            {
                Display.EndSequence = value;
                mark_sequence = value;
            }
        }
        private bool stack_modes = false;
        public bool StackModes
        {
            get { return stack_modes; }
            set { stack_modes = value; }
        }

        private bool stack_filters = false;
        public bool StackFilters
        {
            get { return stack_filters; }
            set { stack_filters = value; }
        }

        private bool combined_displays = false;
        public bool CombinedDisplays
        {
            get { return combined_displays; }
            set { combined_displays = value; }
        }

        private bool fixed_track = false;                    // flag for fixed spectrum tuning
        public bool FixedTrack
        {
            get { return fixed_track; }
            set
            {
                fixed_track = value;
                chkDisplayFixed.Checked = value;
            }
        }

        private bool spectrum_level_set = false;
        public bool SpectrumLevelSet
        {
            get { return spectrum_level_set; }
            set { spectrum_level_set = value; }
        }

        private bool meter_level_set = false;
        public bool MeterLevelSet
        {
            get { return meter_level_set; }
            set { meter_level_set = value; }
        }

        #endregion Display Properties

        #region Mode Properties

        private int digimode = -1; // default for non-digimode rigs, bandstack
        public int DigiMode
        {
            get { return digimode; }
            set
            {
                digimode = value;
                Display.Digimode = value;
                string t = String.Empty;

                switch (digimode)
                {
                    case 0:
                        t = "DATA  A";
                        DigiModeOffset = 1500; // not a centred mode
                        break;
                    case 1:
                        t = "AFSK  A";
                        DigiModeOffset = tone_pair;
                        break;
                    case 2:
                        t = "FSK  D";
                        DigiModeOffset = tone_pair;
                        break;
                    case 3:
                        t = "PSK  D";
                        DigiModeOffset = 1010;
                        break;
                    case 4:
                        DigiModeOffset = this.pkt_offset;
                        break;
                    default:
                        t = "Error";
                        break;
                }
                radModeK3DATA.Text = t;
                if (radModeDIGL.Checked)
                    radModeDIGL_CheckedChanged(this, EventArgs.Empty);
                else if (radModeDIGU.Checked)
                    radModeDIGU_CheckedChanged(this, EventArgs.Empty);
            }
        }

        private int digimode_offset = 0;
        public int DigiModeOffset               // for centred filters
        {
            get { return digimode_offset; }
            set
            {
                digimode_offset = value;
                Display.DigiModeOffset = value;
                int tweak = digimode_offset;

                // centre the passband on the offset
                for (DSPMode m = DSPMode.FIRST + 1; m < DSPMode.LAST; m++)
                {
                    for (Filter f = Filter.F1; f < Filter.LAST; f++)    // leave first two
                    {
                        switch (m)
                        {
                            case DSPMode.DIGL:
                                int low = rx1_filters[(int)m].GetLow(f);
                                int high = rx1_filters[(int)m].GetHigh(f);
                                string name = rx1_filters[(int)m].GetName(f);

                                int bw = high - low;
                                low = -tweak - bw / 2;
                                high = -tweak + bw / 2;
                                rx1_filters[(int)m].SetFilter(f, low, high, name);
                                break;
                            case DSPMode.DIGU:
                                low = rx1_filters[(int)m].GetLow(f);
                                high = rx1_filters[(int)m].GetHigh(f);
                                name = rx1_filters[(int)m].GetName(f);

                                bw = high - low;
                                low = tweak - bw / 2;
                                high = tweak + bw / 2;
                                rx1_filters[(int)m].SetFilter(f, low, high, name);
                                break;
                        }
                    }
                }
                //RX1Filter = rx1_filter;
                if (digimode == 0)
                {
                    DIGLClickTuneOffset = 1500;
                    DIGUClickTuneOffset = 1500;
                }
                else
                {
                    DIGLClickTuneOffset = 0;
                    DIGUClickTuneOffset = 0;
                }
            }
        }

        private int pkt_offset = 0;
        public int PKToffset
        {
            get { return pkt_offset; }
            set
            {
                if (pkt_offset != value)
                {
                    pkt_offset = value;
                    // If in Yaesu PKT mode
                    if ((RX1DSPMode == DSPMode.DIGL || RX1DSPMode == DSPMode.DIGU) && digimode == 4)
                        DigiModeOffset = pkt_offset;
                }
            }
        }

        private int cw_pitch = 600;
        public int CWPitch
        {
            get { return cw_pitch; }
            set
            {
                int diff = cw_pitch - value;
                cw_pitch = value;
                Display.CWPitch = value;

                for (Filter f = Filter.F1; f < Filter.LAST; f++)
                {
                    int low = rx1_filters[(int)DSPMode.CWL].GetLow(f);
                    int high = rx1_filters[(int)DSPMode.CWL].GetHigh(f);
                    string name = rx1_filters[(int)DSPMode.CWL].GetName(f);

                    int bw = high - low;
                    low = -cw_pitch - bw / 2;
                    high = -cw_pitch + bw / 2;
                    rx1_filters[(int)DSPMode.CWL].SetFilter(f, low, high, name);

                    low = rx1_filters[(int)DSPMode.CWU].GetLow(f);
                    high = rx1_filters[(int)DSPMode.CWU].GetHigh(f);
                    name = rx1_filters[(int)DSPMode.CWU].GetName(f);

                    bw = high - low;
                    low = cw_pitch - bw / 2;
                    high = cw_pitch + bw / 2;
                    rx1_filters[(int)DSPMode.CWU].SetFilter(f, low, high, name);
                }
                txtVFOAFreq_LostFocus(this, EventArgs.Empty);
                txtVFOBFreq_LostFocus(this, EventArgs.Empty); // n6vl
                //RX1Filter = rx1_filter;
            }
        }

        private string yaesu_mode = "";
        public string YaesuMode
        {
            get { return yaesu_mode; }
            set
            {
                yaesu_mode = value;

                // uncheck any presets that are selected
                foreach (Control c in panelModeY.Controls)
                {
                    if (c.ForeColor != SystemColors.Control)
                        ((RadioButtonTS)c).ForeColor = SystemColors.Control;
                }
                RadioButtonTS r = null;

                switch (yaesu_mode)
                {
                    case "1":
                        r = radModeYLSB;
                        radModeYLSB.ForeColor = button_selected_color;
                        radModeLSB.Checked = true;
                        break;
                    case "2":
                        r = radModeYUSB;
                        radModeYUSB.ForeColor = button_selected_color;
                        radModeUSB.Checked = true;
                        break;
                    case "3":
                        radModeYCW.Text = "CWU";
                        r = radModeYCW;
                        radModeYCW.ForeColor = button_selected_color;
                        radModeCWU.Checked = true;
                        break;
                    case "4":
                        radModeYAMFM.Text = "FM";
                        r = radModeYAMFM;
                        radModeYAMFM.ForeColor = button_selected_color;
                        radModeFMN.Checked = true;
                        UpdateRX1Filters(-8000, 8000);
                        break;
                    case "5":
                        radModeYAMFM.Text = "AM";
                        r = radModeYAMFM;
                        radModeYAMFM.ForeColor = button_selected_color;
                        radModeAM.Checked = true;
                        UpdateRX1Filters(-4500, 4500);
                        break;
                    case "X":
                        radModeYAMFM.Text = "SAM";
                        r = radModeYAMFM;
                        radModeYAMFM.ForeColor = button_selected_color;
                        radModeSAM.Checked = true;
                        UpdateRX1Filters(-4500, 4500);
                        break;
                    case "6":
                        DigiMode = 1;
                        radModeRTTY.Text = "RTTY-L";
                        r = radModeRTTY;
                        radModeRTTY.ForeColor = button_selected_color;
                        radModeDIGL.Checked = true;
                        break;
                    case "7":
                        radModeYCW.Text = "CWL";
                        r = radModeYCW;
                        radModeYCW.ForeColor = button_selected_color;
                        radModeCWL.Checked = true;
                        break;
                    case "8":
                        DigiMode = 4;
                        radModePKT.Text = "PKT-L";
                        r = radModePKT;
                        radModePKT.ForeColor = button_selected_color;
                        radModeDIGL.Checked = true;
                        break;
                    case "9":
                        DigiMode = 1;
                        radModeRTTY.Text = "RTTY-U";
                        r = radModeRTTY;
                        radModeRTTY.ForeColor = button_selected_color;
                        radModeDIGU.Checked = true;
                        break;
                    case "A":
                        radModePKT.Text = "PKT-FM";
                        r = radModePKT;
                        radModePKT.ForeColor = button_selected_color;
                        radModeFMN.Checked = true;
                        UpdateRX1Filters(-8000, 8000);
                        break;
                    case "B":
                        radModeYAMFM.Text = "FM-N";
                        r = radModeYAMFM;
                        radModeYAMFM.ForeColor = button_selected_color;
                        radModeFMN.Checked = true;
                        UpdateRX1Filters(-4500, 4500);
                        break;
                    case "C":
                        DigiMode = 4;
                        radModePKT.Text = "PKT-U";
                        r = radModePKT;
                        radModePKT.ForeColor = button_selected_color;
                        radModeDIGU.Checked = true;
                        break;
                    case "D":
                        radModeYAMFM.Text = "AM-N";
                        r = radModeYAMFM;
                        radModeYAMFM.ForeColor = button_selected_color;
                        radModeAM.Checked = true;
                        UpdateRX1Filters(-3000, 3000);
                        break;
                }
                r.Checked = true;
            }
        }

        private DSPMode rx1_dsp_mode = DSPMode.FIRST;
        public DSPMode RX1DSPMode
        {
            get { return rx1_dsp_mode; }
            set
            {
                RadioButtonTS r = null;

                switch (value)
                {
                    case DSPMode.LSB:
                        r = radModeLSB;
                        break;
                    case DSPMode.USB:
                        r = radModeUSB;
                        break;
                    case DSPMode.CWL:
                        r = radModeCWL;
                        break;
                    case DSPMode.CWU:
                        r = radModeCWU;
                        break;
                    case DSPMode.FMN:
                        r = radModeFMN;
                        break;
                    case DSPMode.AM:
                        r = radModeAM;
                        break;
                    case DSPMode.SAM:
                        r = radModeSAM;
                        break;
                    case DSPMode.DIGL:  // K3 data norm proxy
                        r = radModeDIGL;
                        break;
                    case DSPMode.DIGU:  // K3 data rev proxy = fsk usb, rest lsb
                        r = radModeDIGU;
                        break;
                }
                r.Checked = true;
            }
        }

        #endregion Mode Properties

        #region Color Settings

        private Color vfo_background_color = Color.Black;
        public Color VFOBackgroundColor
        {
            get { return vfo_background_color; }
            set
            {
                vfo_background_color = value;
                txtVFOAFreq.BackColor = value;
                txtVFOAMSD.BackColor = value;
                txtVFOALSD.BackColor = value;
                txtVFOBFreq.BackColor = value;
                txtVFOBMSD.BackColor = value;
                txtVFOBLSD.BackColor = value;
                panelVFOAHover.BackColor = value;
                panelVFOBHover.BackColor = value;
            }
        }

        private Color meter_digital_text_color = Color.Yellow;
        public Color MeterDigitalTextColor
        {
            get { return meter_digital_text_color; }
            set
            {
                meter_digital_text_color = value;
            }
        }

        private Color meter_digital_background_color = Color.Black;
        public Color MeterDigitalBackgroundColor
        {
            get { return meter_digital_background_color; }
            set
            {
                meter_digital_background_color = value;
            }
        }

        private Color edge_meter_background_color = Color.Black;
        public Color EdgeMeterBackgroundColor
        {
            get { return edge_meter_background_color; }
            set
            {
                edge_meter_background_color = value;
                if (current_meter_display_mode == MeterDisplayMode.Edge)
                {
                    picMultiMeterDigital.BackColor = value;
                    picMultiMeterDigital.Invalidate();
                }
            }
        }

        private Color edge_low_color = Color.White;
        public Color EdgeLowColor
        {
            get { return edge_low_color; }
            set
            {
                edge_low_color = value;
                if (current_meter_display_mode == MeterDisplayMode.Edge)
                {
                    picMultiMeterDigital.Invalidate();
                }
            }
        }

        private Color edge_high_color = Color.Red;
        public Color EdgeHighColor
        {
            get { return edge_high_color; }
            set
            {
                edge_high_color = value;
                if (current_meter_display_mode == MeterDisplayMode.Edge)
                {
                    picMultiMeterDigital.Invalidate();
                }
            }
        }

        private Color edge_avg_color = Color.Yellow;
        public Color EdgeAVGColor
        {
            get { return edge_avg_color; }
            set
            {
                edge_avg_color = value;
                if (current_meter_display_mode == MeterDisplayMode.Edge)
                    picMultiMeterDigital.Invalidate();
            }
        }

        private Color meter_background_color = Color.Black;
        public Color MeterBackgroundColor
        {
            get { return meter_background_color; }
            set
            {
                meter_background_color = value;
                if (current_meter_display_mode == MeterDisplayMode.Original)
                {
                    picMultiMeterDigital.BackColor = value;
                    picMultiMeterDigital.Invalidate();
                }
            }
        }

        private Color peak_background_color = Color.Black;
        public Color PeakBackgroundColor
        {
            get { return peak_background_color; }
            set
            {
                peak_background_color = value;
                txtDisplayCursorOffset.BackColor = value;
                txtDisplayCursorPower.BackColor = value;
                txtDisplayCursorFreq.BackColor = value;
                txtDisplayPeakOffset.BackColor = value;
                txtDisplayPeakPower.BackColor = value;
                txtDisplayPeakFreq.BackColor = value;
                textBox1.BackColor = value;
            }
        }

        private bool small_lsd = true;
        public bool SmallLSD
        {
            get { return small_lsd; }
            set
            {
                small_lsd = value;
                txtVFOALSD.Visible = value;
                txtVFOAMSD.Visible = value;
                txtVFOBLSD.Visible = value;
                txtVFOBMSD.Visible = value;
            }
        }

        private Color small_vfo_color = Color.OrangeRed;
        public Color SmallVFOColor
        {
            get { return small_vfo_color; }
            set
            {
                small_vfo_color = value;
                if (small_lsd && PowerOn)
                {
                    txtVFOALSD.ForeColor = small_vfo_color;
                    if (chkVFOSplit.Checked)
                        txtVFOBLSD.ForeColor = small_vfo_color;
                }
            }
        }

		private Color vfo_text_light_color = Color.Yellow;
		public Color VFOTextLightColor
		{
			get { return vfo_text_light_color; }
			set
			{
				if(PowerOn)
				{
					txtVFOAFreq.ForeColor = value;
					txtVFOAMSD.ForeColor = value;
				}

				vfo_text_light_color = value;
			}
		}

		private Color vfo_text_dark_color = Color.Olive;
		public Color VFOTextDarkColor
		{
			get { return vfo_text_dark_color; }
			set
			{
				if(!PowerOn)
				{
					txtVFOAFreq.ForeColor = value;
					txtVFOAMSD.ForeColor = value;
					txtVFOALSD.ForeColor = value;
				}
				if(!chkVFOSplit.Checked)
				{
					txtVFOBFreq.ForeColor = value;
					txtVFOBMSD.ForeColor = value;
					txtVFOBLSD.ForeColor = value;
				}

				vfo_text_dark_color = value;
			}
		}

		private Color peak_text_color = Color.DodgerBlue;
		public Color PeakTextColor
		{
			get { return peak_text_color; }
			set
			{
				peak_text_color = value;
				txtDisplayCursorOffset.ForeColor = value;
				txtDisplayCursorPower.ForeColor = value;
				txtDisplayCursorFreq.ForeColor = value;
				txtDisplayPeakOffset.ForeColor = value;
				txtDisplayPeakPower.ForeColor = value;
				txtDisplayPeakFreq.ForeColor = value;
			}
		}

		private Color button_selected_color = Color.Yellow;
		public Color ButtonSelectedColor
		{
			get { return button_selected_color; }
			set
			{
				button_selected_color = value;
				rx1_band_color = button_selected_color;
				CheckSelectedButtonColor();
			}
		}

		private Color meter_left_color = Color.Green;
		public Color MeterLeftColor
		{
			get { return meter_left_color; }
			set
			{
				meter_left_color = value;
				picMultiMeterDigital.Invalidate();
			}
		}

		private Color meter_right_color = Color.Lime;
		public Color MeterRightColor
		{
			get { return meter_right_color; }
			set
			{
				meter_right_color = value;
				picMultiMeterDigital.Invalidate();
			}
		}

		private Color rx1_band_color = Color.Yellow;
		public Color RX1BandColor
		{
			get { return rx1_band_color; }
			set
			{
				rx1_band_color = value;
			}
        }

        #endregion Color Settings

        #region Sound Settings

        private int audio_driver_index1 = 0;
        public int AudioDriverIndex1
        {
            get { return audio_driver_index1; }
            set { audio_driver_index1 = value; }
        }

        private int audio_input_index1 = 0;
        public int AudioInputIndex1
        {
            get { return audio_input_index1; }
            set { audio_input_index1 = value; }
        }

        private int audio_output_index1 = 0;
        public int AudioOutputIndex1
        {
            get { return audio_output_index1; }
            set { audio_output_index1 = value; }
        }

        private int sample_rate = 48000;
        public int SampleRate
        {
            get { return sample_rate; }
            set
            {
                sample_rate = value;

                if (sample_rate == 192000)
                    for (int i = 0; i < 12; i++)    // all modes to 16k res
                        res_mode_table[i] = 16384;
                else if (sample_rate == 96000)
                    for (int i = 0; i < 12; i++)    // all modes to 8k res
                        res_mode_table[i] = 8192;
                else if (sample_rate == 48000)
                    for (int i = 0; i < 12; i++)    // all modes to 4k res
                        res_mode_table[i] = 4096;
                else                                // default
                    for (int i = 0; i < 12; i++)    // all modes to 4k res
                        res_mode_table[i] = 4096;

                ptbSpan.Maximum = sample_rate / 1000; // 1.0kHz per increment


                RadioDSP.SampleRate = value;
                Audio.SampleRate1 = value;
                Display.SampleRate = value;

                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.WATERFALL:
                    case DisplayMode.PANAFALL:
                        CalcDisplayFreq(true);
                        btnDisplayPanCenter.PerformClick();
                        break;
                }
            }
        }

        private int block_size = 4096;
        public int BlockSize
        {
            get { return block_size; }
            set
            {
                block_size = value;
                Audio.BlockSize = value;
                radio.GetDSPRX(0, 0).AudioSize = value;
            }
        }

        private bool second_sound_card_stereo = true;
        public bool SecondSoundCardStereo
        {
            get { return second_sound_card_stereo; }
            set
            {
                second_sound_card_stereo = value;
                // Audio.VACStereo = value;
            }
        }

        private bool vac_enabled = false;
        public bool VACEnabled
        {
            get { return vac_enabled; }
            set
            {
                vac_enabled = value;
                Audio.VACEnabled = value;
                if (toolStripMenuItemVACon != null) toolStripMenuItemVACon.Checked = value;
                //toolStripMenuItemVACon.Checked = value;
            }
        }

        private int rxaf = 50;
        public int RXAF
        {
            get { return rxaf; }
            set { rxaf = value; }
        }

        #endregion Sound Settings

        #region Keyboard Settings

        private Keys key_tune_up_1 = Keys.Q;
		public Keys KeyTuneUp1
		{
			get{ return key_tune_up_1;}
			set{ key_tune_up_1 = value;}
		}

		private Keys key_tune_down_1 = Keys.A;
		public Keys KeyTuneDown1
		{
			get{ return key_tune_down_1;}
			set{ key_tune_down_1 = value;}
		}

		private Keys key_tune_up_2 = Keys.W;
		public Keys KeyTuneUp2
		{
			get{ return key_tune_up_2;}
			set{ key_tune_up_2 = value;}
		}

		private Keys key_tune_down_2 = Keys.S;
		public Keys KeyTuneDown2
		{
			get{ return key_tune_down_2;}
			set{ key_tune_down_2 = value;}
		}

		private Keys key_tune_up_3 = Keys.E;
		public Keys KeyTuneUp3
		{
			get{ return key_tune_up_3;}
			set{ key_tune_up_3 = value;}
		}

		private Keys key_tune_down_3 = Keys.D;
		public Keys KeyTuneDown3
		{
			get{ return key_tune_down_3;}
			set{ key_tune_down_3 = value;}
		}

		private Keys key_tune_up_4 = Keys.R;
		public Keys KeyTuneUp4
		{
			get{ return key_tune_up_4;}
			set{ key_tune_up_4 = value;}
		}

		private Keys key_tune_down_4 = Keys.F;
		public Keys KeyTuneDown4
		{
			get{ return key_tune_down_4;}
			set{ key_tune_down_4 = value;}
		}

		private Keys key_tune_up_5 = Keys.T;
		public Keys KeyTuneUp5
		{
			get{ return key_tune_up_5;}
			set{ key_tune_up_5 = value;}
		}

		private Keys key_tune_down_5 = Keys.G;
		public Keys KeyTuneDown5
		{
			get{ return key_tune_down_5;}
			set{ key_tune_down_5 = value;}
		}

		private Keys key_tune_up_6 = Keys.Y;
		public Keys KeyTuneUp6
		{
			get{ return key_tune_up_6;}
			set{ key_tune_up_6 = value;}
		}

		private Keys key_tune_down_6 = Keys.H;
		public Keys KeyTuneDown6
		{
			get{ return key_tune_down_6;}
			set{ key_tune_down_6 = value;}
		}

		private Keys key_tune_up_7 = Keys.U;
		public Keys KeyTuneUp7
		{
			get{ return key_tune_up_7;}
			set{ key_tune_up_7 = value;}
		}

		private Keys key_tune_down_7 = Keys.J;
		public Keys KeyTuneDown7
		{
			get{ return key_tune_down_7;}
			set{ key_tune_down_7 = value;}
		}

		private Keys key_rit_up = Keys.O;
		public Keys KeyRITUp
		{
			get { return key_rit_up; }
			set { key_rit_up = value; }
		}

		private Keys key_rit_down = Keys.I;
		public Keys KeyRITDown
		{
			get { return key_rit_down; }
			set { key_rit_down = value; }
		}

		private int rit_step_rate = 50;
		public int RITStepRate
		{
			get { return rit_step_rate; }
			set { rit_step_rate = value; }
		}

		private Keys key_xit_up = Keys.OemOpenBrackets;
		public Keys KeyXITUp
		{
			get { return key_xit_up; }
			set { key_xit_up = value; }
		}

		private Keys key_xit_down = Keys.P;
		public Keys KeyXITDown
		{
			get { return key_xit_down; }
			set { key_xit_down = value; }
		}

		private int xit_step_rate = 50;
		public int XITStepRate
		{
			get { return xit_step_rate; }
			set { xit_step_rate = value; }
		}

		private Keys key_band_up = Keys.M;
		public Keys KeyBandUp
		{
			get{ return key_band_up;}
			set{ key_band_up = value;}
		}

		private Keys key_band_down = Keys.N;
		public Keys KeyBandDown
		{
			get{ return key_band_down;}
			set{ key_band_down = value;}
		}

		private Keys key_filter_up = Keys.B;
		public Keys KeyFilterUp
		{
			get{ return key_filter_up;}
			set{ key_filter_up = value;}
		}

		private Keys key_filter_down = Keys.V;
		public Keys KeyFilterDown
		{
			get{ return key_filter_down;}
			set{ key_filter_down = value;}
		}

		private Keys key_mode_up = Keys.X;
		public Keys KeyModeUp
		{
			get{ return key_mode_up;}
			set{ key_mode_up = value;}
		}

		private Keys key_mode_down = Keys.Z;
		public Keys KeyModeDown
		{
			get{ return key_mode_down;}
			set{ key_mode_down = value;}
		}

		private Keys key_span_more = Keys.PageUp;
		public Keys KeySpanMore
		{
            get { return key_span_more; }
            set { key_span_more = value; }
		}

		private Keys key_span_less = Keys.PageDown;
		public Keys KeySpanLess
		{
            get { return key_span_less; }
            set { key_span_less = value; }
		}

        #endregion Keyboard Settings

        #region Other Properties

        private bool band_stack = false;
        public bool BandStack
        {
            get { return band_stack; }
            set { band_stack = value; }
        }

        private bool cache_tx = false;
        public bool CacheTX
        {
            get { return cache_tx; }
            set
            {
                this.cache_tx = value;
                this.WBIRsuspend(value);
            }
        }

        public void DoTX(bool tx)
        {
            string macro = (tx)? "TX" : "RX";
            this.hw.doMacro(macro);
        }

        // WA3OFF begin
        private bool swap_iq_cache;                         // WU2X: Locally stores state of i/q swap
        public bool IQSwapped
        {
            get { return swap_iq_cache; }
        }
        // WA3OFF end

        private Band rx1_band;
        public Band RX1Band
        {
            get { return rx1_band; }
            set
            {
                Band old_band = rx1_band;
                rx1_band = value;
                kx3_offset_band = kx3_offset[(int)rx1_band];

                if (rx1_band != old_band || initializing)
                {
                    // save values for old band
                    rx1_agct_by_band[(int)old_band] = ptbRF.Value;

                    RF = rx1_agct_by_band[(int)value];
                    ptbRF_Scroll(this, EventArgs.Empty);

                    if (!initializing)
                    {
                        // use the saved display values for this band
                        Display.SpectrumGridMin = display_levels_table[(int)rx1_band][0];
                        Display.SpectrumGridMax = display_levels_table[(int)rx1_band][1];
                        Display.WaterfallLowThreshold = display_levels_table[(int)rx1_band][2];
                        Display.WaterfallHighThreshold = display_levels_table[(int)rx1_band][3];
                        SetupForm.UpdateLevels();
                        Thread.Sleep(10);
                    }
                }
            }
        }

        private List<TuneStep> tune_step_list;				// A list of available tuning steps
        public List<TuneStep> TuneStepList
        {
            get { return tune_step_list; }
        }

        private int tune_step_index;						// An index into the above array
        public int TuneStepIndex
        {
            get { return tune_step_index; }
            set
            {
                if (value < 0 || value > tune_step_list.Count - 1)
                    return;

                tune_step_index = value;
                txtWheelTune.Text = tune_step_list[tune_step_index].Name;
            }
        }

        public int TuneStepLookup(string s)
        {
            for (int i = 0; i < tune_step_list.Count; i++)
            {
                if (tune_step_list[i].Name == s)
                    return i;
            }

            return -1;
        }

        public double TXFreq
        {
            get
            {
                double tx_freq = 0.0;

                if (!chkVFOSplit.Checked)
                    tx_freq = VFOAFreq;
                else
                    tx_freq = VFOBFreq;

                return tx_freq;
            }

            set
            {
                if (!chkVFOSplit.Checked)
                    VFOAFreq = value;
                else
                    VFOBFreq = value;
            }
        }

        private string app_data_path = "";
        public string AppDataPath
        {
            get { return app_data_path; }
            set
            {
                app_data_path = value;
                DB.AppDataPath = value;
                Skin.AppDataPath = value;
            }                
        }

        private bool wheel_tunes_vfob = false;
        public bool WheelTunesVFOB
        {
            get { return wheel_tunes_vfob; }
            set { wheel_tunes_vfob = value; }
        }

        private int tone_pair = 1360;
        public int TonePair
        {
            get { return tone_pair; }
            set
            {
                tone_pair = value;
                // If in an fsk digimode
                if ((RX1DSPMode == DSPMode.DIGL || RX1DSPMode == DSPMode.DIGU) && (digimode == 1 || digimode == 2))
                    DigiModeOffset = tone_pair;
            }
        }

        private int default_shift = 0;
        public int DefaultShift
        {
            get
            {
                switch (rx1_dsp_mode)
                {
                    case DSPMode.LSB:
                    case DSPMode.USB:
                        default_shift = 1500;
                        break;
                    case DSPMode.CWL:
                    case DSPMode.CWU:
                        default_shift = cw_pitch;
                        break;
                    case DSPMode.DIGL:
                    case DSPMode.DIGU:
                        default_shift = digimode_offset;
                        break;
                    case DSPMode.AM:
                    case DSPMode.SAM:
                        default_shift = 1500;
                        break;
                    case DSPMode.FMN:
                        default_shift = 0;
                        break;
                }
                return default_shift;
            }
            set { default_shift = value; }
        }

		private bool meter_detail = false;
		public bool MeterDetail
		{
			get { return meter_detail; }
			set { meter_detail = value; }
		}

        private int s_level = 0;
        public float rig_meter_data = -130f;
        public int S_Level
        {
            get { return s_level; }
            set
            {
                s_level = value;
                if (k3) // not the KX3
                    rig_meter_data = -133f +((float)s_level * 48/35);
                else if (yaesu)
                    rig_meter_data = -133f +((float)s_level * 114/255);
            }
        }

		public bool NB
		{
			get { return chkNB.Checked;  }
			set { chkNB.Checked = value; }
		}

		public bool NB2
		{
			get { return chkDSPNB2.Checked; }
			set { chkDSPNB2.Checked = value; }
		}
		
		private int[] rx1_agct_by_band;
		public void SetRFGain(Band b, int gain)
		{
			rx1_agct_by_band[(int)b] = gain;
			if(rx1_band == b) RF = gain;
		}

		public int GetRFGain(Band b)
		{
			return rx1_agct_by_band[(int)b];
		}

		public bool DisableToolTips
		{
			set
			{
				if(toolTip1 != null) toolTip1.Active = !value;
			}
		}

        private bool vac_auto_enable = false;
        public bool VACAutoEnable
        {
            get { return vac_auto_enable; }
            set
            {
                vac_auto_enable = value;
                if (SetupForm == null) return;
                if (vac_auto_enable)
                {
                    switch (rx1_dsp_mode)
                    {
                        case DSPMode.DIGL:
                        case DSPMode.DIGU:
                            SetupForm.VACEnable = true;
                            break;
                        default:
                            SetupForm.VACEnable = false;
                            break;
                    }
                }
                else SetupForm.VACEnable = false;
            }
        }

        private int audio_driver_index2 = 0;
        public int AudioDriverIndex2
        {
            get { return audio_driver_index2; }
            set { audio_driver_index2 = value; }
        }

        private int audio_input_index2 = 0;
        public int AudioInputIndex2
        {
            get { return audio_input_index2; }
            set { audio_input_index2 = value; }
        }

        private int audio_output_index2 = 0;
        public int AudioOutputIndex2
        {
            get { return audio_output_index2; }
            set { audio_output_index2 = value; }
        }

        private int block_size2;
        public int BlockSize2
        {
            get { return block_size2; }
            set
            {
                block_size2 = value;
                Audio.BlockSizeVAC = value;
            }
        }

        private int sample_rate2 = 48000;
        public int SampleRate2
        {
            get { return sample_rate2; }
            set
            {
                sample_rate2 = value;
                Audio.SampleRate2 = value;
            }
        }

        private bool allow_vac_bypass = true;
        public bool AllowVACBypass
        {
            get { return allow_vac_bypass; }
            set { allow_vac_bypass = value; }
        }

        private MeterDisplayMode current_meter_display_mode = MeterDisplayMode.dBm;
        public MeterDisplayMode CurrentMeterDisplayMode
        {
            get { return current_meter_display_mode; }
            set
            {
                switch (current_meter_display_mode)
                {
                    case MeterDisplayMode.Edge:
                    case MeterDisplayMode.dBm:
                        switch (value)
                        {
                            case MeterDisplayMode.Edge:
                            case MeterDisplayMode.dBm:
                                break;
                            default:
                                picMultiMeterDigital.Height -= lblMultiSMeter.ClientSize.Height;
                                picMultiMeterDigital.BackColor = meter_background_color;
                                break;
                        }
                        break;
                    default:
                        switch (value)
                        {
                            case MeterDisplayMode.Edge:
                            case MeterDisplayMode.dBm:
                                picMultiMeterDigital.Height += lblMultiSMeter.ClientSize.Height;
                                picMultiMeterDigital.BackColor = edge_meter_background_color;
                                break;
                        }
                        break;
                }
                current_meter_display_mode = value;
                picMultiMeterDigital.Invalidate();
            }
        }

		public int RF
		{
			get
			{
				if(ptbRF != null) return ptbRF.Value;
				else return -1;
			}
			set
			{
                if (ptbRF != null) ptbRF.Value = value;
			}
		}

		private bool enable_kb_shortcuts = true;
		public bool EnableKBShortcuts
		{
			get { return enable_kb_shortcuts; }
			set { enable_kb_shortcuts = value; }
		}

		private bool quick_qsy = true;
		public bool QuickQSY
		{
			get { return quick_qsy; }
			set { quick_qsy = value; }
		}

        private ColorScheme color_palette = ColorScheme.Enhanced;
        public ColorScheme color_scheme
        {
            get { return color_palette; }

            set
            {
                Display.ColorScheme = value;
                //#if DirectX
                //         Display_DirectX.ColorSheme = value;
                //#endif
                color_palette = value;
            }
        }

		private bool always_on_top = false;
		public bool AlwaysOnTop
		{
			get { return always_on_top; }
			set
			{
				always_on_top = value;
				if(value)
				{
					Win32.SetWindowPos(this.Handle.ToInt32(),
						-1, this.Left, this.Top, this.Width, this.Height, 0);
				}
				else
				{
					Win32.SetWindowPos(this.Handle.ToInt32(),
						-2, this.Left, this.Top, this.Width, this.Height, 0);
				}
			}
		}

		public bool HideTuneStep
		{
			get { return txtWheelTune.Visible; }
			set
			{
				if(SetupForm != null)
					txtWheelTune.Visible = value;
			}
		}

		public string DisplayModeText
		{
			get { return comboDisplayMode.Text; }
			set { comboDisplayMode.Text = value; }
		}

		private float multimeter_avg_mult_old = 1 - (float)1/10;
		private float multimeter_avg_mult_new = (float)1/10;
		private int multimeter_avg_num_blocks = 10;
		public int MultiMeterAvgBlocks
		{
			get { return multimeter_avg_num_blocks; }
			set
			{
				multimeter_avg_num_blocks = value;
				multimeter_avg_mult_old = 1 - (float)1/multimeter_avg_num_blocks;
				multimeter_avg_mult_new = (float)1/multimeter_avg_num_blocks;
			}
		}

		private ClickTuneMode current_click_tune_mode = ClickTuneMode.Off;
		public ClickTuneMode CurrentClickTuneMode
		{
			get { return current_click_tune_mode; }
			set
			{
				current_click_tune_mode = value;
				Display.CurrentClickTuneMode = value;
			}
		}

		private DisplayEngine current_display_engine = DisplayEngine.GDI_PLUS;
		public DisplayEngine CurrentDisplayEngine
		{
			get { return current_display_engine; }
			set
			{
				/*switch(value)
				{
					case DisplayEngine.GDI_PLUS:
						current_display_engine = value;
						Display.DirectXRelease();
						break;
					case DisplayEngine.DIRECT_X:
						Display.DirectXInit();
						current_display_engine = value;
						Display.PrepareDisplayVars(Display.CurrentDisplayMode);
						Display.DrawBackground();
						break;
				}*/
				Display.CurrentDisplayEngine = value;
			}
		}

		private int digu_click_tune_offset = 1500;
		public int DIGUClickTuneOffset
		{
			get { return digu_click_tune_offset; }
			set { digu_click_tune_offset = value; }
		}

		private int digl_click_tune_offset = 1500;
		public int DIGLClickTuneOffset
		{
			get { return digl_click_tune_offset; }
			set { digl_click_tune_offset = value; }
		}

		private double saved_vfoa_freq = 7.0;
        private double saved_vfob_freq = 7.0;

		private double dds_freq = 7.0;
		public double DDSFreq
		{
			get { return dds_freq; }
			set
			{
				dds_freq = value;

				double f = value;
				double dsp_osc_freq = 0;

				f -= if_freq;								// adjust for IF shift
				dsp_osc_freq = -if_freq*1e6;

				radio.GetDSPRX(0, 0).RXOsc = dsp_osc_freq;
			}
		}

		private double min_freq = 0.011025;
		public double MinFreq
		{
			get { return min_freq; }
			set 
			{
				min_freq = value;
				if(VFOAFreq < min_freq)
					VFOAFreq = min_freq;
			}
		}

		private double max_freq = 65.0;
		public double MaxFreq
		{
			get { return max_freq; }
			set
			{
				max_freq = value;
                if (max_freq > 144.0)
                {
                    radBand6.Show();
                    radBand2.Show();
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 13 / 2, panelBandHF.Location.Y);
                    //panelBandHF.Size = new Size(radBand160.Width * 13, radBand160.Height);
                }
                else if (max_freq > 50.0)
                {
                    radBand2.Hide();
                    radBand6.Show();
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 6, panelBandHF.Location.Y);
                    //panelBandHF.Size = new Size(radBand160.Width * 12, radBand160.Height);
                }
                else
                {
                    radBand6.Hide();
                    radBand2.Hide();
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 11 / 2, panelBandHF.Location.Y);
                    //panelBandHF.Size = new Size(radBand160.Width * 11, radBand160.Height);
                }
                if (SetupForm == null) return;
				if(VFOAFreq > max_freq)
					VFOAFreq = max_freq;
			}
		}

		private double vfo_offset = 0.0;
		public double VFOOffset
		{
			get	{ return vfo_offset; }
			set	{ vfo_offset = value; }
		}

		private double if_freq = 0.009000;
		public double IFFreq
		{
			get { return if_freq; }
			set
			{
				if_freq = value;
				if(SetupForm != null) 
					txtVFOAFreq_LostFocus(this, EventArgs.Empty);
			}
		}

		private bool if_shift = true;
		public bool IFShift
		{
			get { return if_shift; }
			set { if_shift = value; }
		}

		private Filter rx1_filter = Filter.FIRST;
		public Filter RX1Filter
		{
			get { return rx1_filter; }
			set
            {
                switch (rx1_filter)
                {
                    case Filter.F1:
                        radFilter1.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F2:
                        radFilter2.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F3:
                        radFilter3.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F4:
                        radFilter4.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F5:
                        radFilter5.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F6:
                        radFilter6.ForeColor = SystemColors.Control;
                        break;
                    case Filter.F7:
                        radFilter7.ForeColor = SystemColors.Control;
                        break;
                    case Filter.VAR:
                        radFilterVAR.ForeColor = SystemColors.Control;
                        break;
                }

                rx1_filter = value;
				RadioButtonTS r = null;
				switch(value)
				{
					case Filter.F1:
						r = radFilter1;
						break;
					case Filter.F2:
						r = radFilter2;
						break;
					case Filter.F3:
						r = radFilter3;
						break;
					case Filter.F4:
						r = radFilter4;
						break;
					case Filter.F5:
						r = radFilter5;
						break;
					case Filter.F6:
						r = radFilter6;
						break;
					case Filter.F7:
						r = radFilter7;
						break;
					case Filter.VAR:
						r = radFilterVAR;
						break;
					case Filter.NONE:
						SetRX1Filter(Filter.NONE);
						break;
				}

				if(r != null)
				{
					if(r.Checked)
					{
						r.Checked = false;
					}
					r.Checked = true;
				}
			}
		}

		private MeterRXMode current_meter_rx_mode = MeterRXMode.SIGNAL_STRENGTH;
		public MeterRXMode CurrentMeterRXMode
		{
			get { return current_meter_rx_mode; }
			set
			{
				string text = "";
				switch(value)
				{
					case MeterRXMode.SIGNAL_STRENGTH:
						text = "Signal";
						break;
					case MeterRXMode.SIGNAL_AVERAGE:
						text = "Sig Avg";
						break;
					case MeterRXMode.OFF:	// BT Added 7/24/05 for CAT commands
						text = "Off";
						break;
				}

				if(text == "") return;

				comboMeterRXMode.Text = text;
			}
		}

		public double VFOAFreq
		{
			get 
			{
				try
				{
					return double.Parse(txtVFOAFreq.Text);
				}
				catch(Exception)
				{
					return 0;
				}
			}
			set
			{
				txtVFOAFreq.Text = value.ToString("f6");
                
				txtVFOAFreq_LostFocus(this, EventArgs.Empty);
			}
		}

		public double VFOBFreq
		{
			get 
			{
				try
				{
					return double.Parse(txtVFOBFreq.Text);
				}
				catch(Exception)
				{
					return 0;
				}
			}
			set
			{
				value = Math.Max(0, value);
				txtVFOBFreq.Text = value.ToString("f6");
				txtVFOBFreq_LostFocus(this, EventArgs.Empty);
			}
		}

		public bool DisplayAVG
		{
			get { return chkDisplayAVG.Checked; }
			set	{ chkDisplayAVG.Checked = value; }
		}

		public bool MUT
		{
            get { return chkMUT.Checked; }
            set { chkMUT.Checked = value; }
        }

        private int rx1_filter_low = -3000;
		public int RX1FilterLow
		{
			get { return rx1_filter_low; }
			set { rx1_filter_low = value; }
		} 

        private int rx1_filter_high = 3000;
		public int RX1FilterHigh
		{
			get { return rx1_filter_high; }
			set	{ rx1_filter_high= value; }
		}

        private int rx1_filter_width = -1;
        public int RX1FilterWidth
        {
            get { return rx1_filter_width; }
            set { rx1_filter_width = value; }
        }

        private int rx1_filter_shift = -1;
        public int RX1FilterShift
        {
            get { return rx1_filter_shift; }
            set { rx1_filter_shift = value; }
        }

		public int Squelch
		{
			get { return ptbSquelch.Value; }
			set
            {
                ptbSquelch.Value = value;
                if (chkSquelch.Checked)
                    ptbSquelch_Scroll(this, EventArgs.Empty);
            }
		}

		public AGCMode RX1AGCMode
		{
			get { return (AGCMode)comboAGC.SelectedIndex; }
			set	{ comboAGC.SelectedIndex = (int)value; }
		}

        private bool vfo_split = false;
        public bool VFOSplit
        {
            get { return vfo_split; }
            set
            {
                vfo_split = value;
                chkVFOSplit.Checked = vfo_split;
            }
        }

        private bool riton = false;
        public bool RITOn
        {
            get { return riton; }
            set
            {
                riton = value;
                if (riton)
                {
                    Display.RIT = ritxit;
                    ShowTX = true;
                }
                else
                {
                    Display.RIT = 0;
                    if (!xiton)
                        ShowTX = false;
                }
            }
        }

        private bool xiton = false;
        public bool XITOn
        {
            get { return xiton; }
            set
            {
                xiton = value;
                if (xiton)
                {
                    Display.XIT = ritxit;
                    ShowTX = true;
                }
                else
                {
                    Display.XIT = 0;
                    if (!riton)
                        ShowTX = false;
                }
            }
        }

        private int ritxit = 0;
        public int RITXITValue
        {
            get { return ritxit; }
            set
            {
                ritxit = value;
                if (RITOn) Display.RIT = ritxit;
                if (XITOn) Display.XIT = ritxit;
            }

        }

        private bool power_on = false;
        public bool PowerOn
        {
            get { return power_on; }
            set
            {
                power_on = value;
                if (value)
                {
                    txtVFOAFreq.ForeColor = vfo_text_light_color;
                    txtVFOAMSD.ForeColor = vfo_text_light_color;
                    txtVFOALSD.ForeColor = small_vfo_color;

                    if (chkEnableSubRX.Checked) chkEnableSubRX_CheckedChanged(this, EventArgs.Empty);

                    if (!cat_off)
                        hw.ConnectRig();   // connect to rig unless just a resolution change power cycle

                    txtVFOAFreq_LostFocus(this, EventArgs.Empty);

                    Audio.callback_return = 0;
                    if (vac_enabled)
                    {
                        Audio.VACRBReset = true;
                        Audio.VACEnabled = true;
                    }
                    if (!Audio.Start())
                    {
                        PowerOn = false;
                        return;
                    }
                    StartThreads();
                    radio.GetDSPRX(0, 0).RXOutputGain = 0.6;
                    radio.GetDSPRX(0, 1).RXOutputGain = 0.6;
                    this.hw.getRX1FilterWidth();
                    this.hw.getRX1FilterShift();

                }
                else
                {
                    // WA3OFF begin
                    if (hw != null)
                        // WA3OFF end
                        if (!cat_off)
                            hw.DisconnectRig();   // disconnect from rig

                    txtVFOAFreq.ForeColor = vfo_text_dark_color;
                    txtVFOAMSD.ForeColor = vfo_text_dark_color;

                    Audio.callback_return = 2;
                    Audio.StopAudio();
                    if (vac_enabled)
                    {
                        Audio.StopAudioVAC();
                    }
                    StopThreads();

                    txtVFOALSD.ForeColor = vfo_text_dark_color;
                    txtVFOBFreq.ForeColor = vfo_text_dark_color;
                    txtVFOBMSD.ForeColor = vfo_text_dark_color;
                    txtVFOBLSD.ForeColor = vfo_text_dark_color;

                    timer_peak_text.Enabled = false;

                    Display.ResetRX1DisplayAverage();
                    Display.ResetRX1DisplayPeak();
                }

                panelVFOAHover.Invalidate();
                panelVFOBHover.Invalidate();
            }
        }

		private int meter_delay = 100;
		public int MeterDelay
		{
			get { return meter_delay; }
			set
			{
				meter_delay = value;
				MultimeterPeakHoldTime = MultimeterPeakHoldTime;
			}
		}

		private int meter_dig_delay = 500;
		public int MeterDigDelay
		{
			get { return meter_dig_delay; }
			set { meter_dig_delay = value; }
		}

		private int multimeter_peak_hold_time = 1000;
		private int multimeter_peak_hold_samples = 10;
		public int MultimeterPeakHoldTime
		{
			get { return multimeter_peak_hold_time; }
			set
			{
				multimeter_peak_hold_time = value;
				multimeter_peak_hold_samples = value / meter_delay;
			}
		}

		public bool RXEQ
		{
			get
			{
				if(chkRXEQ != null) return chkRXEQ.Checked;
				else return false;
			}
			set
			{
				if(chkRXEQ != null) chkRXEQ.Checked = value;
			}
		}

		public bool RXEQ_Show_Form
		{
			set
			{
                toolStripMenuItemShowEQ.Checked = value;
			}
		}

        private bool cat_off = false;
        public bool CAToff
        {
            get { return cat_off; }
            set
            {
                /*if (value)
                {
                    save_top = mnuShowTopControls.Checked;
                    save_span = mnuShowSpanControls.Checked;
                    save_band = mnuShowBandControls.Checked;
                    save_mode = mnuShowModeControls.Checked;
                    save_filter = mnuShowFilterControls.Checked;
                    save_sdr = mnuShowSDRControls.Checked;

                    showTopControls = showSpanControls = showBandControls = showModeControls = showFilterControls =
                        showSDRControls = !value;
                    controls_hidden = true;
                }
                else
                {
                    ShowTopControls = save_top;
                    ShowSpanControls = save_span;
                    ShowBandControls = save_band;
                    ShowModeControls = save_mode;
                    ShowFilterControls = save_filter;
                    ShowSDRControls = save_sdr;
                    controls_hidden = false;
                }

                ConfigureDisplay();*/
                cat_off = value;
            }
        }

        private bool vfo_lock = false;
        private double lock_freq = 0;
        public bool VFOLock
        {
            get { return vfo_lock; }
            set
            {
                vfo_lock = value;
                if (vfo_lock)
                    lock_freq = double.Parse(txtVFOAFreq.Text);

                bool enabled = !value;
                foreach (Control c in this.Controls)
                {
                    c.Enabled = enabled;
                }

                /*txtVFOAFreq.Enabled = enabled;
                
                radBand160.Enabled = enabled;
                radBand80.Enabled = enabled;
                radBand60.Enabled = enabled;
                radBand40.Enabled = enabled;
                radBand30.Enabled = enabled;
                radBand20.Enabled = enabled;
                radBand17.Enabled = enabled;
                radBand15.Enabled = enabled;
                radBand12.Enabled = enabled;
                radBand10.Enabled = enabled;
                radBand6.Enabled = enabled;
                radBand2.Enabled = enabled;
                radBandGEN.Enabled = enabled;

                radBandVHF0.Enabled = enabled;
                radBandVHF1.Enabled = enabled;
                radBandVHF2.Enabled = enabled;
                radBandVHF3.Enabled = enabled;
                radBandVHF4.Enabled = enabled;
                radBandVHF5.Enabled = enabled;
                radBandVHF6.Enabled = enabled;
                radBandVHF7.Enabled = enabled;
                radBandVHF8.Enabled = enabled;
                radBandVHF5.Enabled = enabled;
                radBandVHF9.Enabled = enabled;
                radBandVHF10.Enabled = enabled;
                
                radModeLSB.Enabled = enabled;
                radModeUSB.Enabled = enabled;
                radModeCWL.Enabled = enabled;
                radModeCWU.Enabled = enabled;
                radModeFMN.Enabled = enabled;
                radModeAM.Enabled = enabled;
                radModeSAM.Enabled = enabled;
                radModeDIGL.Enabled = enabled;
                radModeDIGU.Enabled = enabled;

                radModeK3SSB.Enabled = enabled;
                radModeK3CW.Enabled = enabled;
                radModeK3FM.Enabled = enabled;
                radModeK3AM.Enabled = enabled;
                radModeK3DATA.Enabled = enabled;

                radModeOUSB.Enabled = enabled;
                radModeOLSB.Enabled = enabled;
                radModeOLCW.Enabled = enabled;
                radModeOUCW.Enabled = enabled;
                radModeOFM.Enabled = enabled;
                radModeOAM.Enabled = enabled;
                radModeOFSK.Enabled = enabled;

                radModeYLSB.Enabled = enabled;
                radModeYUSB.Enabled = enabled;
                radModeYCW.Enabled = enabled;
                radModeYAMFM.Enabled = enabled;
                radModeRTTY.Enabled = enabled;
                radModePKT.Enabled = enabled;
                
                btnVFOSwap.Enabled = enabled;
                btnVFOAtoB.Enabled = enabled;
                btnZeroBeat.Enabled = enabled;
                chkVFOSplit.Enabled = enabled;*/
            }
        }

        private double wave_freq = 0.0;
        private bool wave_playback = false;
        public bool WavePlayback
        {
            get { return wave_playback; }
            set
            {
                wave_playback = value;
                if (wave_playback)
                {
                    VFOLock = true;
                    wave_freq = (VFOAFreq * 1e6) % sample_rate;
                }
                else
                {
                    VFOLock = false;
                    txtVFOAFreq_LostFocus(this, EventArgs.Empty);
                }
            }
        }

        private string[] mode_list;
        public string[] GetModeList
        {
            get
            {
                for (int i = 0; i < this.mode_list.Length; i++)
                {
                    if (k3 || kx3)
                    {
                        this.mode_list[0] = "LSB";
                        this.mode_list[1] = "USB";
                        this.mode_list[2] = "CW";
                        this.mode_list[3] = "CW-R";
                        this.mode_list[4] = "AM";
                        this.mode_list[5] = "AM-S";
                        this.mode_list[6] = "FM";
                        this.mode_list[7] = "FM-";
                        this.mode_list[8] = "FM+";
                        this.mode_list[9] = "DATA A";
                        this.mode_list[10] = "AFSK A";
                        this.mode_list[11] = "FSK D";
                        this.mode_list[12] = "PSK D";
                    }
                    else if (yaesu)
                    {
                        this.mode_list[0] = "LSB";
                        this.mode_list[1] = "USB";
                        this.mode_list[2] = "CWU";
                        this.mode_list[3] = "CWL";
                        this.mode_list[4] = "AM";
                        this.mode_list[5] = "FM";
                        this.mode_list[6] = "AM-N";
                        this.mode_list[7] = "FM-N";
                        this.mode_list[8] = "RTTY-L";
                        this.mode_list[9] = "RTTY-U";
                        this.mode_list[10] = "PKT-L";
                        this.mode_list[11] = "PKT-U";
                        this.mode_list[12] = "PKT-FM";
                    }
                    else
                    {
                        this.mode_list[0] = "LSB";
                        this.mode_list[1] = "USB";
                        this.mode_list[2] = "CWL";
                        this.mode_list[3] = "CWU";
                        this.mode_list[4] = "AM";
                        this.mode_list[5] = "FMN";
                        this.mode_list[6] = "SAM";
                        this.mode_list[7] = "DIGL";
                        this.mode_list[8] = "DIGU";
                    }
                }
                return mode_list;
            }
        }

        private string mode_text = "";
        public string GetModeText
        {
            get
            {
                if (k3 || kx3)
                {
                    for (int i = 0; i < this.panelModeK3.Controls.Count; i++)
                    {
                        RadioButton r = (RadioButton)this.panelModeK3.Controls[i];
                        if ((bool)r.Checked)
                        {
                            this.mode_text = r.Text;
                        }
                    }
                }
                else if (yaesu)
                {
                    for (int i = 0; i < this.panelModeY.Controls.Count; i++)
                    {
                        RadioButton r = (RadioButton)this.panelModeY.Controls[i];
                        if ((bool)r.Checked)
                        {
                            this.mode_text = r.Text;
                        }
                    }
                }
                else if (orion)
                {
                    for (int i = 0; i < this.panelModeOrion.Controls.Count; i++)
                    {
                        RadioButton r = (RadioButton)this.panelModeOrion.Controls[i];
                        if ((bool)r.Checked)
                        {
                            this.mode_text = r.Text;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < this.panelMode.Controls.Count; i++)
                    {
                        RadioButton r = (RadioButton)this.panelMode.Controls[i];
                        if ((bool)r.Checked)
                        {
                            this.mode_text = r.Text;
                        }
                    }
                }
                return mode_text;
            }
        }

        private string filter_text = "";
        public string GetFilterText
        {
            get
            {
                for (int i = 0; i < (this.panelFilter.Controls.Count)-2; i++) // avoid the rig filter group button!
                {
                    RadioButton r = (RadioButton)this.panelFilter.Controls[i];
                    if ((bool)r.Checked)
                    {
                        this.filter_text = r.Text;
                    }
                }
                return filter_text;
            }
        }

        #endregion Properties

        #region Display Routines

        private void UpdateDisplay()
		{
			switch(current_display_engine)
			{
				case DisplayEngine.GDI_PLUS:
					picDisplay.Invalidate(false);
					break;
					/*case DisplayEngine.DIRECT_X:
						Display.RenderDirectX();
						break;
						*/
			}
		}

		private void UpdatePeakText()
		{
			if(txtVFOAFreq.Text == "" ||
				txtVFOAFreq.Text == "." ||
				txtVFOAFreq.Text == ",")
				return;

			// update peak value
			float x = RawPixelToHz(Display.MaxX);
			float y = PixelToDb(Display.MaxY);
            y = Display.MaxY; // +Display.FFTSizeCalOffset + span_offset;

			double freq = double.Parse(txtVFOAFreq.Text) + (double)x*0.0000010;

			//if(rx1_dsp_mode == DSPMode.CWL)
			//	freq += (double)cw_pitch*0.0000010;
			//else if(rx1_dsp_mode == DSPMode.CWU)
			//	freq -= (double)cw_pitch*0.0000010;
			
			Display.MaxY = picDisplay.Height;
			txtDisplayPeakOffset.Text = x.ToString("f1") + "Hz";
			txtDisplayPeakPower.Text = y.ToString("f1") + "dBm";

			string temp_text = freq.ToString("f6") + " MHz";
			int jper = temp_text.IndexOf(separator)+4;
			txtDisplayPeakFreq.Text = String.Copy(temp_text.Insert(jper," "));
		}

		private float PixelToHz(float x)
		{
            int low, high;
            int passband_offset = 0;
            switch (rx1_dsp_mode)
            {
                case DSPMode.CWL:
                    passband_offset = DefaultShift;
                    break;
                case DSPMode.CWU:
                    passband_offset = -DefaultShift;
                    break;
                case DSPMode.DIGL:
                    if (digimode == 0)
                        passband_offset = DefaultShift;
                    else if (digimode == 1 || digimode == 2)
                        passband_offset = DefaultShift - 85;
                    else
                        passband_offset = 0;
                    break;
                case DSPMode.DIGU:
                    if (digimode != 0)
                        passband_offset = -DefaultShift;
                    else if (digimode == 1 || digimode == 2)
                        passband_offset = DefaultShift + 85;
                    else
                        passband_offset = 0;
                    break;
            }

            low = Display.RXDisplayLow - passband_offset;
            high = Display.RXDisplayHigh - passband_offset;

            int width = high - low;
            return (float)(low + (double)x / (double)picDisplay.Width * (double)width);
            //return (float)(low + ((double)x*(high - low)/picDisplay.Width));
        }

        private float PixelToHz(float x, int rx)
        {
            int low, high;
            low = Display.RXDisplayLow;
            high = Display.RXDisplayHigh;
            if (RITOn)
            {
                int offset = ritxit;
                low += offset;
                high += offset;
            }
            if (XITOn)
            {
                int offset = ritxit;
                low += offset;
                high += offset;
            }

            int width = high - low;
            return (float)(low + (double)x / (double)picDisplay.Width * (double)width);
            //return (float)(low + ((double)x*(high - low)/picDisplay.Width));
        }

        private float RawPixelToHz(float x)
        {
            int low, high;

            low = Display.RXDisplayLow;
            high = Display.RXDisplayHigh;

            int width = high - low;
            return (float)(low + (double)x / (double)picDisplay.Width * (double)width);
            //return (float)(low + ((double)x*(high - low)/picDisplay.Width));
        }

		private int HzToPixel(float freq)
		{
            int low, high;
            int passband_offset = 0;
            switch (rx1_dsp_mode)
            {
                case DSPMode.CWL:
                    passband_offset = DefaultShift;
                    break;
                case DSPMode.CWU:
                    passband_offset = -DefaultShift;
                    break;
                case DSPMode.DIGL:
                    if (digimode == 0)
                        passband_offset = DefaultShift;
                    else if (digimode == 1 || digimode == 2)
                        passband_offset = DefaultShift - 85;
                    else
                        passband_offset = 0;
                    break;
                case DSPMode.DIGU:
                    if (digimode != 0)
                        passband_offset = -DefaultShift;
                    else if (digimode == 1 || digimode == 2)
                        passband_offset = DefaultShift + 85;
                    else
                        passband_offset = 0;
                    break;
            }

            low = Display.RXDisplayLow;
            high = Display.RXDisplayHigh;

            int width = high - low;
            return (int)((double)(freq - low + passband_offset) / (double)width * (double)picDisplay.Width);
            //return picDisplay.Width/2+(int)(freq/(high-low)*picDisplay.Width);
        }

		private float PixelToDb(float y)
		{
			if(Display.CurrentDisplayMode == DisplayMode.PANAFALL ||
				Display.CurrentDisplayMode == DisplayMode.PANASCOPE)
			{
                // normalise y coordinate if Spanafall proportions non-default
                //y -= Display.PanWater;
				if(y <= (picDisplay.Height/2 + Display.PanWater)) y *= (2.0f * (picDisplay.Height/2)/(picDisplay.Height/2 + Display.PanWater));
				else y = (y-picDisplay.Height/2)*2.0f;
			}
			return (float)(Display.SpectrumGridMax - y * (double)(Display.SpectrumGridMax - Display.SpectrumGridMin) / picDisplay.Height);
		}

        private float WaterfallPixelToTime(float y)
        {
            if (Display.CurrentDisplayMode == DisplayMode.PANAFALL)
			{
				if(y <= picDisplay.Height/2) y *= 2.0f;
				else y = (y-picDisplay.Height/2)*2.0f;
			}
			if(y < 16) return 0f;
			int i;
			for(i=1; i*display_delay < Display.WaterfallUpdatePeriod; i++)
			{

			}
			return (y-16)*i*display_delay;
		}

        #endregion

        #region Paint Event Handlers
        // ======================================================
        // Paint Event Handlers
        // ======================================================

        private void picDisplay_Paint(object sender, PaintEventArgs e)
        {
            switch (current_display_engine)
            {
                case DisplayEngine.GDI_PLUS:
                    Display.RenderGDIPlus(ref e);
                    break;
                case DisplayEngine.DIRECT_X:
                    /*Thread t = new Thread(new ThreadStart(Display.RenderDirectX));
                        t.Name = "DirectX Background Update";
                        t.IsBackground = true;
                        t.Priority = ThreadPriority.Normal;
                        t.Start();*/
                    break;
            }
        }
        //private void picDisplay_Paint(object sender, PaintEventArgs e)
        //{
        //    string logDirectory = System.IO.Path.Combine(
        //        Environment.GetFolderPath(
        //            Environment.SpecialFolder.LocalApplicationData),
        //        "NaP3");

        //    string logPath = System.IO.Path.Combine(
        //        logDirectory,
        //        "NaP3_Panadapter_Diagnostic.log");

        //    switch (current_display_engine)
        //    {
        //        case DisplayEngine.GDI_PLUS:
        //            try
        //            {
        //                if (!diagnosticLogInitialized)
        //                {
        //                    System.IO.Directory.CreateDirectory(logDirectory);

        //                    string startup =
        //                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
        //                        Environment.NewLine +
        //                        "NaP3 diagnostic logging initialized." +
        //                        Environment.NewLine +
        //                        "Executable: " +
        //                        System.Reflection.Assembly.GetExecutingAssembly().Location +
        //                        Environment.NewLine +
        //                        "----------------------------------------" +
        //                        Environment.NewLine;

        //                    System.IO.File.AppendAllText(logPath, startup);
        //                    diagnosticLogInitialized = true;
        //                }

        //                Display.RenderGDIPlus(ref e);
        //            }
        //            catch (Exception ex)
        //            {
        //                try
        //                {
        //                    System.IO.Directory.CreateDirectory(logDirectory);

        //                    System.Text.StringBuilder report =
        //                        new System.Text.StringBuilder();

        //                    report.AppendLine();
        //                    report.AppendLine(
        //                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //                    report.AppendLine("PANADAPTER PAINT EXCEPTION");
        //                    report.AppendLine(ex.ToString());
        //                    report.AppendLine();
        //                    report.AppendLine(Display.GetPanadapterHistory());

        //                    report.AppendLine();
        //                    report.AppendLine("APPLICATION STATE");
        //                    report.AppendLine("Executable: " +
        //                        System.Reflection.Assembly.GetExecutingAssembly().Location);
        //                    report.AppendLine("Thread ID: " +
        //                        System.Threading.Thread.CurrentThread.ManagedThreadId);
        //                    report.AppendLine("Display engine: " + current_display_engine);
        //                    report.AppendLine("Window state: " + this.WindowState);
        //                    report.AppendLine("Window bounds: " + this.Bounds);
        //                    report.AppendLine("Panadapter bounds: " + picDisplay.Bounds);

        //                    report.AppendLine();
        //                    report.AppendLine("DISPLAY DPI");

        //                    try
        //                    {
        //                        using (System.Drawing.Graphics dpiGraphics =
        //                            picDisplay.CreateGraphics())
        //                        {
        //                            report.AppendLine("DPI X: " + dpiGraphics.DpiX);
        //                            report.AppendLine("DPI Y: " + dpiGraphics.DpiY);
        //                        }
        //                    }
        //                    catch (Exception dpiEx)
        //                    {
        //                        report.AppendLine("DPI unavailable: " + dpiEx.Message);
        //                    }

        //                    report.AppendLine();
        //                    report.AppendLine("MONITOR CONFIGURATION");

        //                    System.Windows.Forms.Screen[] screens =
        //                        System.Windows.Forms.Screen.AllScreens;

        //                    report.AppendLine("Monitor count: " + screens.Length);

        //                    foreach (System.Windows.Forms.Screen screen in screens)
        //                    {
        //                        report.AppendLine(
        //                            "Device: " + screen.DeviceName +
        //                            " | Primary: " + screen.Primary +
        //                            " | Bounds: " + screen.Bounds +
        //                            " | Working area: " + screen.WorkingArea);
        //                    }

        //                    report.AppendLine();
        //                    report.AppendLine("----------------------------------------");

        //                    System.IO.File.AppendAllText(
        //                        logPath, report.ToString());
        //                }
        //                catch
        //                {
        //                    // Diagnostic logging must not hide the original exception.
        //                }

        //                throw;
        //            }
        //            break;

        //        case DisplayEngine.DIRECT_X:
        //            /*Thread t = new Thread(new ThreadStart(Display.RenderDirectX));
        //                t.Name = "DirectX Background Update";
        //                t.IsBackground = true;
        //                t.Priority = ThreadPriority.Normal;
        //                t.Start();*/
        //            break;
        //    }
        //}

        private double avg_num = -130.0;
        private void picMultiMeterDigital_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            int H = picMultiMeterDigital.ClientSize.Height;
            int W = picMultiMeterDigital.ClientSize.Width;
            Graphics g = e.Graphics;
            double num;
            double num_dB = 0;
            int pixel_x = 0;
            SolidBrush back_brush = new SolidBrush(meter_digital_background_color);

            MeterDisplayMode mode = CurrentMeterDisplayMode;

            if (meter_data_ready)
            {
                current_meter_data = new_meter_data ;   // use trimmed value for meters
                num_dB = new_meter_data;                                // use DttSP for dB meter
            }

            num = current_meter_data;

            switch (mode)
            {
                case MeterDisplayMode.Original:
                    #region Original

                    switch (current_meter_rx_mode)
                    {
                        case MeterRXMode.SIGNAL_STRENGTH:
                        case MeterRXMode.SIGNAL_AVERAGE:
                            switch ((int)g.DpiX)
                            {
                                case 96:
                                    double s = (num + 127) / 6;
                                    if (s <= 9.0F)
                                        pixel_x = (int)((s * 7.5) + 2);
                                    else
                                    {
                                        double over_s9 = num + 73;
                                        pixel_x = 69 + (int)(over_s9 * 1.05);
                                    }
                                    break;
                                case 120:
                                    if (num <= -97.0f)
                                        pixel_x = (int)(0 + (num + 100.0) / 3.0 * 10);
                                    else if (num <= -91.0f)
                                        pixel_x = (int)(10 + (num + 97.0) / 6.0 * 17);
                                    else if (num <= -85.0f)
                                        pixel_x = (int)(27 + (num + 91.0) / 6.0 * 16);
                                    else if (num <= -79.0f)
                                        pixel_x = (int)(43 + (num + 85.0) / 6.0 * 17);
                                    else if (num <= -73.0f)
                                        pixel_x = (int)(60 + (num + 79.0) / 6.0 * 16);
                                    else if (num <= -53.0f)
                                        pixel_x = (int)(76 + (num + 73.0) / 20.0 * 24);
                                    else if (num <= -33.0f)
                                        pixel_x = (int)(100 + (num + 53.0) / 20.0 * 24);
                                    else if (num <= -13.0f)
                                        pixel_x = (int)(124 + (num + 33.0) / 20.0 * 24);
                                    else
                                        pixel_x = (int)(148 + (num + 13.0) / 20.0 * 19);
                                    break;
                            }
                            break;
                        case MeterRXMode.OFF:
                            break;
                    }

                    switch ((int)g.DpiX)
                    {
                        case 96:
                            if (pixel_x > 139) pixel_x = 139;
                            break;
                        case 120:
                            if (pixel_x > 167) pixel_x = 167;
                            break;
                    }

                    if (pixel_x <= 0) pixel_x = 1;

                    LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, pixel_x, H),
                        meter_left_color, meter_right_color, LinearGradientMode.Horizontal);

                    g.FillRectangle(brush, 0, 0, pixel_x, H);

                    for (int i = 0; i < 21; i++)
                        g.DrawLine(new Pen(meter_background_color), 6 + i * 8, 0, 6 + i * 8, H);

                    g.DrawLine(new Pen(Color.Red), pixel_x, 0, pixel_x, H);
                    g.FillRectangle(new SolidBrush(meter_background_color), pixel_x + 1, 0, W - pixel_x, H);

                    if (pixel_x >= meter_peak_value)
                    {
                        meter_peak_count = 0;
                        meter_peak_value = pixel_x;
                    }
                    else
                    {
                        if (meter_peak_count++ >= multimeter_peak_hold_samples)
                        {
                            meter_peak_count = 0;
                            meter_peak_value = pixel_x;
                        }
                        else
                        {
                            g.DrawLine(new Pen(Color.Red), meter_peak_value, 0, meter_peak_value, H);
                            g.DrawLine(new Pen(Color.Red), meter_peak_value - 1, 0, meter_peak_value - 1, H);
                        }
                    }

                    break;
                    #endregion

                case MeterDisplayMode.Edge:
                    #region Edge

                    if (avg_num == Display.CLEAR_FLAG) // reset average -- just use new value
                    {
                        num = avg_num = current_meter_data;
                    }
                    else
                    {
                        if (current_meter_data > avg_num)
                            num = avg_num = current_meter_data * 0.8 + avg_num * 0.2; // fast rise
                        else
                            num = avg_num = current_meter_data * 0.2 + avg_num * 0.8; // slow decay
                    }

                    g.DrawRectangle(new Pen(edge_meter_background_color), 0, 0, W, H);

                    SolidBrush low_brush = new SolidBrush(edge_low_color);
                    SolidBrush high_brush = new SolidBrush(edge_high_color);

                    switch (current_meter_rx_mode)
                    {
                        case MeterRXMode.SIGNAL_STRENGTH:
                        case MeterRXMode.SIGNAL_AVERAGE:
                            g.FillRectangle(low_brush, 0, H - 4, (int)(W * 0.5), 2);
                            g.FillRectangle(high_brush, (int)(W * 0.5), H - 4, (int)(W * 0.5) - 4, 2);
                            double spacing = (W * 0.5 - 2.0) / 5.0;
                            double string_height = 0;
                            for (int i = 1; i < 6; i++)
                            {
                                g.FillRectangle(low_brush, (int)(i * spacing - spacing * 0.5), H - 4 - 3, 1, 3);
                                g.FillRectangle(low_brush, (int)(i * spacing), H - 4 - 6, 2, 6);

                                Font f = new Font("Arial", 7.0f, FontStyle.Bold);
                                SizeF size = g.MeasureString((-1 + i * 2).ToString(), f, 1, StringFormat.GenericTypographic);
                                double string_width = size.Width - 2.0;
                                string_height = size.Height - 2.0;

                                //g.TextRenderingHint = TextRenderingHint.AntiAlias;
                                //g.SmoothingMode = SmoothingMode.AntiAlias;
                                g.DrawString((-1 + i * 2).ToString(), f, low_brush, (int)(i * spacing - string_width + (int)(i / 5)), (int)(H - 4 - 8 - string_height));
                                //g.SmoothingMode = SmoothingMode.None;
                            }
                            spacing = ((double)W * 0.5 - 2.0 - 4.0) / 3.0;
                            for (int i = 1; i < 4; i++)
                            {
                                g.FillRectangle(high_brush, (int)((double)W * 0.5 + i * spacing - spacing * 0.5), H - 4 - 3, 1, 3);
                                g.FillRectangle(high_brush, (int)((double)W * 0.5 + i * spacing), H - 4 - 6, 2, 6);

                                Font f = new Font("Arial", 7.0f, FontStyle.Bold);
                                SizeF size = g.MeasureString("+" + (i * 20).ToString(), f, 3, StringFormat.GenericTypographic);
                                double string_width = size.Width - 2.0;

                                //g.TextRenderingHint = TextRenderingHint.SystemDefault;
                                g.DrawString("+" + (i * 20).ToString(), f, high_brush, (int)(W * 0.5 + i * spacing - (int)string_width * 3 - i / 3 * 2), (int)(H - 4 - 8 - string_height));
                            }

                            if (num > -73.0) // high area
                            {
                                pixel_x = (int)(W * 0.5 + (73.0 + num) / 63.0 * (W * 0.5 - 3));
                            }
                            else
                            {
                                pixel_x = (int)((num + 133.0) / 60.0 * (W * 0.5));
                            }
                            break;
                        case MeterRXMode.OFF:
                            break;
                    }

                    if (current_meter_rx_mode != MeterRXMode.OFF)
                    {
                        pixel_x = Math.Max(0, pixel_x);
                        pixel_x = Math.Min(W - 3, pixel_x);

                        Pen line_pen = new Pen(Color.Yellow);
                        Pen line_dark_pen = new Pen(
                            Color.FromArgb((Color.Yellow.R + edge_meter_background_color.R) / 2,
                            (Color.Yellow.G + edge_meter_background_color.G) / 2,
                            (Color.Yellow.B + edge_meter_background_color.B) / 2));

                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.DrawLine(line_dark_pen, pixel_x - 1, 0, pixel_x - 1, H);
                        g.DrawLine(line_pen, pixel_x, 0, pixel_x, H);
                        g.DrawLine(line_dark_pen, pixel_x + 1, 0, pixel_x + 1, H);
                        g.InterpolationMode = InterpolationMode.Default;
                        g.SmoothingMode = SmoothingMode.Default;
                    }

                    break;
                    #endregion

                case MeterDisplayMode.dBm:
                    #region dBm

                    string format = "f0";
                    if (meter_detail) format = "f1";
                    switch (current_meter_rx_mode)
                    {
                        case MeterRXMode.SIGNAL_STRENGTH:
                        case MeterRXMode.SIGNAL_AVERAGE:
                            g.FillRectangle(back_brush, 0, 0, W, H);
                            Font f = new Font("Arial", 18, FontStyle.Regular);
                            StringFormat sf = new StringFormat();
                            sf.Alignment = StringAlignment.Far;

                            SolidBrush dBm_brush = new SolidBrush(meter_digital_text_color);
                            g.DrawString(num_dB.ToString(format) + " dBm", f, dBm_brush, (int)(W - 4), (int)(4), sf);
                            break;
                        case MeterRXMode.OFF:
                            break;
                    }
                    break;

                    #endregion

            }

            if (meter_data_ready)
                meter_data_ready = false;  //We do NOT want to do this before we have consumed it!!!! so do it here.
        }

		private void ResetMultiMeterPeak()
		{
			meter_peak_count = multimeter_peak_hold_samples;
			avg_num = Display.CLEAR_FLAG;
		}

		private void panelVFOAHover_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
		{
			if(vfoa_hover_digit < 0)
				return;

			int x = 0;
			int width = 0;

			if(small_lsd && txtVFOALSD.Visible)
			{
				x += (vfo_char_width+vfo_char_space)*vfoa_hover_digit;
				if(vfoa_hover_digit > 3)
					x += (vfo_decimal_space-vfo_char_space);
				
				if(vfoa_hover_digit > 6)
				{
					x += vfo_small_char_width;
					x += (vfo_small_char_width+vfo_small_char_space-vfo_char_width-vfo_char_space)*(vfoa_hover_digit-6);
					width = x+vfo_small_char_width;
				}
				else width = x+vfo_char_width;
			}
			else
			{
				x += (vfo_char_width+vfo_char_space)*vfoa_hover_digit;
				if(vfoa_hover_digit > 3)
					x += (vfo_decimal_space-vfo_char_space);
				width = x+vfo_char_width;
			}

			e.Graphics.DrawLine(new Pen(txtVFOAFreq.ForeColor, 2.0f), x, 1, width, 1);
		}

		private void panelVFOBHover_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
		{
			if(vfob_hover_digit < 0)
				return;

			int x = 0;
			int width = 0;

			if(small_lsd && txtVFOBLSD.Visible)
			{
				x += (vfo_char_width+vfo_char_space)*vfob_hover_digit;
				if(vfob_hover_digit > 3)
					x += (vfo_decimal_space-vfo_char_space);
				
				if(vfob_hover_digit > 6)
				{
					x += vfo_small_char_width;
					x += (vfo_small_char_width+vfo_small_char_space-vfo_char_width-vfo_char_space)*(vfob_hover_digit-6);
					width = x+vfo_small_char_width;
				}
				else width = x+vfo_char_width;
			}
			else
			{
				x += (vfo_char_width+vfo_char_space)*vfob_hover_digit;
				if(vfob_hover_digit > 3)
					x += (vfo_decimal_space-vfo_char_space);
				width = x+vfo_char_width;
			}

			e.Graphics.DrawLine(new Pen(txtVFOBFreq.ForeColor, 2.0f), x, 1, width, 1);
		}

		public void UpdateRX1DisplayAverage(float[] buffer, float[] new_data) 
		{
			double dttsp_osc = radio.GetDSPRX(0, 0).RXOsc;
			// Debug.WriteLine("last vfo: " + avg_last_ddsfreq + " vfo: " + DDSFreq); 
			if(buffer[0] == Display.CLEAR_FLAG)
			{
				//Debug.WriteLine("Clearing average buf"); 
				for(int i=0; i<Display.BUFFER_SIZE; i++)
					buffer[i] = new_data[i];
			}
			else
			{					
				// wjt added -- stop hosing the avg display when scrolling the vfo 
				if(rx1_avg_last_ddsfreq != 0 && rx1_avg_last_ddsfreq != DDSFreq)
                    // vfo has changed, need to shift things around 
				{ 
					//Debug.WriteLine("dttsp_osc: " + dttsp_osc); 
					double delta_vfo; 

                    delta_vfo = DDSFreq - rx1_avg_last_ddsfreq;
					delta_vfo *= 1e6; // vfo in mhz moron!

                        double hz_per_bin = sample_rate/Display.BUFFER_SIZE; 

					int bucket_shift = (int)(delta_vfo/hz_per_bin); 
					double leftover = delta_vfo - ((double)bucket_shift *  hz_per_bin); 
					leftover = leftover/hz_per_bin; // conver to fractions of bucket 
					double total_leftover = leftover + rx1_last_bin_shift_leftover; 
					if ( total_leftover < -0.5 ) 
					{ 
						bucket_shift -= 1; 
						total_leftover += 1;
						//Debug.WriteLine("bump down"); 
					} 
					else if  ( total_leftover > 0.5 ) 
					{  
						bucket_shift += 1; 
						total_leftover -= 1;
						//Debug.WriteLine("bump up"); 
					}
					rx1_last_bin_shift_leftover = total_leftover; 
					//Debug.WriteLine("leftover: " + leftover + " total_leftover: " + total_leftover); 
					
					// bucket_shift = bucket_shift/2; 						
					// indexed_value pre_max = findMax(average_buffer, display_buffer_size); 
					// Debug.WriteLine("\nPre max: " + pre_max.val + " " + pre_max.idx); 
					// Debug.WriteLine("bshift: " + bucket_shift + " delta_vfo: " + delta_vfo); 
					if ( bucket_shift > 0 ) // vfo increased, need to shift avgs to the left 
					{ 
						if ( bucket_shift >= Display.BUFFER_SIZE )  
						{ 
							buffer[0] = Display.CLEAR_FLAG; 
						} 
						else 
						{ 
							for ( int j = 0; j < Display.BUFFER_SIZE - bucket_shift; j++ ) 
								buffer[j]  = buffer[j+bucket_shift];  // wjt fix use memmove 

							// fill avg with last good data on the end
							for ( int j = Display.BUFFER_SIZE - bucket_shift; j < Display.BUFFER_SIZE; j++ ) 
								buffer[j] = buffer[Display.BUFFER_SIZE - bucket_shift - 1];  
						}
					} 
					else if ( bucket_shift < 0 ) // vfo decreased, move samples up 
					{ 
						if ( -bucket_shift >= Display.BUFFER_SIZE ) 
						{
							buffer[0] = Display.CLEAR_FLAG; 
						}
						else 
						{
							for ( int j = Display.BUFFER_SIZE - 1; j > -bucket_shift; j-- ) 
								buffer[j] = buffer[j+bucket_shift]; 								

							for ( int j = 0; j  < -bucket_shift; j++ ) 
								buffer[j] = buffer[-bucket_shift]; 
						}
					}						
					//					indexed_value post_max = findMax(average_buffer, display_buffer_size); 
					//					Debug.WriteLine("Post max: " + post_max.val + " " + post_max.idx); 
					//					indexed_value disp_max = findMax(display_data, display_buffer_size); 		
					//					Debug.WriteLine("Disp max: " + disp_max.val + " " + disp_max.idx); 
				}
				else
				{
					rx1_last_bin_shift_leftover = 0; // reset, this vfo = last vfo 
				} 

				float new_mult = 0.0f;
				float old_mult = 0.0f;

				switch(Display.CurrentDisplayMode)
				{
					case DisplayMode.WATERFALL:
						new_mult = Display.waterfall_avg_mult_new;
						old_mult = Display.waterfall_avg_mult_old;
						break;
					default:
						new_mult = Display.display_avg_mult_new;
						old_mult = Display.display_avg_mult_old;
						break;
				}

				for(int i=0; i<Display.BUFFER_SIZE; i++)
					buffer[i] = new_data[i] = 
						(float)(new_data[i]*new_mult + 
						buffer[i]*old_mult);					
			}			

			if ( buffer[0] == Display.CLEAR_FLAG )  
			{ 
				rx1_avg_last_ddsfreq = 0; 
				rx1_avg_last_dttsp_osc = 0; 
			}
			else 
			{
				rx1_avg_last_ddsfreq = DDSFreq; 
				rx1_avg_last_dttsp_osc = dttsp_osc; 
			}
		}

		#endregion

		#region Thread and Timer Routines
		// ======================================================
		// Thread Routines
		// ======================================================

		private void RunDisplay()
		{
			uint thread = 0;

			while(PowerOn && Display.CurrentDisplayMode != DisplayMode.OFF)
			{
                if (kx3_offset_band && kx3_offset_mode && !kx3_offset_active)
                {
                    kx3_offset_active = true;
                    globalIFOffset += 0.008;
                }
                else if (kx3_offset_band && !kx3_offset_mode && kx3_offset_active)
                {
                    kx3_offset_active = false;
                    globalIFOffset -= 0.008;
                }
                else if (!kx3_offset_band && kx3_offset_mode && kx3_offset_active)
                {
                    kx3_offset_active = false;
                    globalIFOffset -= 0.008;
                }
				thread = 0;
				
				if(!Display.DataReady)
				{
                    switch(Display.CurrentDisplayMode)
					{
						case DisplayMode.SPECTRUM:
						case DisplayMode.HISTOGRAM:
                        case DisplayMode.SPECTRASCOPE:
                            fixed (float* ptr = &Display.new_display_data[0])
								DttSP.GetSpectrum(thread, ptr);
							break;
						case DisplayMode.WATERFALL:
						case DisplayMode.PANADAPTER:
						case DisplayMode.PANAFALL:
						case DisplayMode.PANASCOPE:
                            fixed (float* ptr = &Display.new_display_data[0])
                                DttSP.GetPanadapter(thread, ptr);
							break;
						case DisplayMode.SCOPE:
							fixed(float *ptr = &Display.new_display_data[0])
								DttSP.GetScope(thread, ptr, (int)(scope_time*48));
							break;
					}

					Display.DataReady = true;
				}

				UpdateDisplay();

				if(PowerOn)
					Thread.Sleep(display_delay);
			}	
			//			display_running = false;
		}

        private HiPerfTimer meter_timer = new HiPerfTimer();
        private float multimeter_avg = Display.CLEAR_FLAG;
        private void UpdateMultimeter()
        {
            meter_timer.Start();
            while (PowerOn)
            {
                if (!meter_data_ready)
                {
                    MeterRXMode mode = CurrentMeterRXMode;
                    float num = 0f;

                    switch (mode)
                    {
                        case MeterRXMode.SIGNAL_STRENGTH:
                            num = DttSP.CalculateRXMeter(0, 0, DttSP.MeterType.SIGNAL_STRENGTH);

                            num = num +
                                rx1_meter_cal_offset +
                                preamp_offset +
                                atten_offset +
                                card_level;

                            new_meter_data = num;
                            break;
                        case MeterRXMode.SIGNAL_AVERAGE:
                            num = DttSP.CalculateRXMeter(0, 0, DttSP.MeterType.SIGNAL_STRENGTH);
                            if (multimeter_avg == Display.CLEAR_FLAG) multimeter_avg = num;
                            num = multimeter_avg_mult_old * multimeter_avg + multimeter_avg_mult_new * num;
                            multimeter_avg = num;

                            num = num +
                                rx1_meter_cal_offset +
                                preamp_offset +
                                atten_offset +
                                card_level;

                            new_meter_data = num;
                            break;
                        case MeterRXMode.OFF:
                            new_meter_data = -200.0f;
                            break;
                    }
                    meter_data_ready = true;
                    picMultiMeterDigital.Invalidate();
                }

                //end:
                if (PowerOn && CurrentMeterDisplayMode == MeterDisplayMode.dBm)
                    Thread.Sleep(meter_dig_delay);
                else
                    Thread.Sleep(meter_delay);
            }
        }

		private float sql_data = -200.0f;
		private void UpdateSQL()
		{
			while(PowerOn)
			{
				float num = DttSP.CalculateRXMeter(0, 0, DttSP.MeterType.SIGNAL_STRENGTH);
				num = num +
                rx1_meter_cal_offset +
                preamp_offset +
                atten_offset +
                card_level;
				sql_data = num;
				picSquelch.Invalidate();

				if(PowerOn) Thread.Sleep(100);
			}
		}

		private void timer_peak_text_Tick(object sender, System.EventArgs e)
		{
			switch(Display.CurrentDisplayMode)
			{
				case DisplayMode.HISTOGRAM:
				case DisplayMode.PANADAPTER:
				case DisplayMode.SPECTRUM:
				case DisplayMode.WATERFALL:
				case DisplayMode.PANAFALL:
				case DisplayMode.PANASCOPE:
                case DisplayMode.SPECTRASCOPE:
                    UpdatePeakText();
					break;
				default:
					txtDisplayPeakOffset.Text = "";
					txtDisplayPeakPower.Text = "";
					txtDisplayPeakFreq.Text = "";
					break;
			}
		}

		private void DelayedDisplayReset()
		{
			Thread.Sleep((int)((double)block_size/(double)sample_rate*1000.0));
			Display.ResetRX1DisplayAverage();
			Display.ResetRX1DisplayPeak();
		}

        #endregion Thread and Timer Routines

        #region Image Rejection

        private enum WBIR_State
        {
            ResetAdapt,
            SeedAdapt1,
            SeedAdapt2,
            FastAdapt,
            SlowAdapt,
            FixedValues,
        }

        WBIR_State state = WBIR_State.FixedValues;
        public bool seeding = false;
        private void WBIR()
        {
            int count = 0;

            DttSP.SetCorrectIQEnable(1);    // turn on I/Q correction
            DttSP.SetCorrectRXIQw(0, 0, image_gain, image_phase, 1); // use saved values

            while (PowerOn)
            {
                switch (state)
                {
                    case WBIR_State.ResetAdapt:
                        seeding = true;
                        DttSP.SetCorrectRXIQw(0, 0, 0f, 0f, 1); // start with saved values
                        state = WBIR_State.SeedAdapt1;
                        break;
                    case WBIR_State.SeedAdapt1:
                        DttSP.SetCorrectIQMu(0, 0, 5 - (count * 0.5));
                        count++;
                        MonitorValues();
                        if (count == 10)
                        {
                            count = 0;
                            state = WBIR_State.SeedAdapt2;
                        }
                        break;
                    case WBIR_State.SeedAdapt2:
                        DttSP.SetCorrectIQMu(0, 0, 0.5 - (count * 0.05));
                        count++;
                        MonitorValues();
                        if (count == 10)
                        {
                            count = 0;
                            state = WBIR_State.FastAdapt;
                        }
                        break;
                    case WBIR_State.FastAdapt:
                        DttSP.SetCorrectIQMu(0, 0, 0.05 - (count * 0.005));
                        count++;
                        //if (seeding)
                            MonitorValues();
                        if (count == 10)
                        {
                            count = 0;
                            state = WBIR_State.SlowAdapt;
                        }
                        break;
                    case WBIR_State.SlowAdapt:
                        count++;
                        //if (seeding)
                            MonitorValues();
                        if (count == 10)
                        {
                            count = 0;
                            if (!seeding)
                                state = WBIR_State.FastAdapt;
                            else
                                {
                                    seeding = false;
                                    SetupForm.WBIRSeedEnded();
                                }
                        }
                        break;
                    case WBIR_State.FixedValues:
                        DttSP.SetCorrectRXIQw(0, 0, image_gain, image_phase, 1); // use values from Setup
                        break;
                }

                Thread.Sleep(100);
            }
        }

        private void MonitorValues()
        {
            float real = 0.0f;
            float imag = 0.0f;

            DttSP.GetCorrectRXIQw(0, 0, &real, &imag, 1);
            // limit the range and bypass DttSP call if excessive
            if (real < -0.9999f)
                real = -0.9999f;
            else if (real > 0.9999f)
                real = 0.9999f;
            if (imag < -0.9999f)
                imag = -0.9999f;
            else if (imag > 0.9999f)
                imag = 0.9999f;
            ImageGain = real;              // these values saved
            ImagePhase = imag;
        }

        private float image_gain = 0.0f; // image null info
        public float ImageGain
        {
            get { return image_gain; }
            set
            {
                image_gain = value;
                if (!initializing)
                    SetupForm.ImageGain = value;
            }
        }

        private float image_phase = 0.0f; // image null info
        public float ImagePhase
        {
            get { return image_phase; }
            set
            {
                image_phase = value;
                if (!initializing)
                    SetupForm.ImagePhase = value;
            }
        }

        private bool wbir_mode = false;
        public bool WBIRMode
        {
            get { return wbir_mode; }
            set
            {
                wbir_mode = value;
                state = (wbir_mode) ? WBIR_State.FixedValues : WBIR_State.FastAdapt;
            }
        }

        public bool WBIRSeed
        {
            set { state = WBIR_State.ResetAdapt; }
        }

        private WBIR_State saved_state = WBIR_State.FixedValues;
        public void WBIRsuspend(bool halt)
        {
            if (halt)
            {
                saved_state = state;
                state = WBIR_State.FixedValues;
            }
            else
                state = saved_state;
        }

		#endregion Image Rejection

        #region Menu Event Handlers

        private void menuSetup_Click(object sender, EventArgs e)
        {
            if (SetupForm.IsDisposed)
                SetupForm = new Setup(this, this.hw);
            SetupForm.Show();
            SetupForm.Focus();
        }

        private void mnuNaP3_Click(object sender, EventArgs e)
        {
        }

        private void menuPower_Click(object sender, EventArgs e)
        {
            PowerOn = !PowerOn;
            if (PowerOn)
                menuPower.Text = "      STOP     ";
            else
                menuPower.Text = "      RUN       ";
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            if (AboutForm == null || AboutForm.IsDisposed)
                AboutForm = new AboutForm(this);
            AboutForm.Show();
            AboutForm.Focus();
        }

        private void mnuHelpContents_Click(object sender, EventArgs e)
        {
            showMyHelp();
        }

        private void mnuHelpIndex_Click(object sender, EventArgs e)
        {
            string path = Path.GetDirectoryName(Application.ExecutablePath);
            path = "file://" + Path.Combine(path, "NaP3 Help.chm");
            Help.ShowHelp(this, path, HelpNavigator.Index);

        }

        private void showMyHelp()
        {
            string path = Path.GetDirectoryName(Application.ExecutablePath);
            path = "file://" + Path.Combine(path, "NaP3 Help.chm");
            Help.ShowHelp(this, path);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                showMyHelp();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void mnuMacros_Click(object sender, EventArgs e)
        {
            if (MacroForm == null || MacroForm.IsDisposed)
            {
                MacroForm = new MacroForm(this);
                MacroForm.StartPosition = FormStartPosition.CenterParent;
            }
            MacroForm.Show();
            MacroForm.Focus();
        }

        private void menuWave_Click(object sender, EventArgs e)
        {
            if (WaveForm.IsDisposed)
                WaveForm = new WaveControl(this);
            WaveForm.Show();
            WaveForm.Focus();
        }

        private void menuMemory_Click(object sender, EventArgs e)
        {
            /*if (memoryForm == null || memoryForm.IsDisposed)
                memoryForm = new MemoryForm(this);
            memoryForm.Show();
            memoryForm.Focus();*/
        }

        private void menuDonate_Click(object sender, EventArgs e)
        {
            Thread t = new Thread(new ThreadStart(LaunchDonateLink));
            t.Name = "Launch Donate Link Thread";
            t.IsBackground = true;
            t.Priority = ThreadPriority.Normal;
            t.Start();
        }

        private void LaunchDonateLink()
        {
            try
            {
                Process.Start("https://www.paypal.com/cgi-bin/webscr?cmd=_s-xclick&hosted_button_id=9MYC6VS9SNV6J");
            }
            catch (Exception) { }
        }

        private bool save_top = false;
        private bool save_span = false;
        private bool save_band = false;
        private bool save_mode = false;
        private bool save_filter = false; 
        private bool save_sdr = false;
        private bool controls_hidden = false;

        private void SaveControls()
        {
            save_top = showTopControls;
            save_span = showSpanControls;
            save_band = showBandControls;
            save_mode = showModeControls;
            save_filter = showFilterControls;
            save_sdr = showSDRControls;
        }

        private void RestoreControls()
        {
            //if (!initializing)
            {
                ShowTopControls = save_top;
                ShowSpanControls = save_span;
                ShowBandControls = save_band;
                ShowModeControls = save_mode;
                ShowFilterControls = save_filter;
                ShowSDRControls = save_sdr;
                ConfigureDisplay();
            }
        }

        private void mnuHideAll_Click(object sender, EventArgs e)
        {
            mnuHideAll.Checked = !mnuHideAll.Checked;
            if (mnuHideAll.Checked)
            {
                SaveControls();
                showTopControls = showSpanControls = showBandControls = showModeControls = showFilterControls =
                    showSDRControls = !mnuHideAll.Checked;
                controls_hidden = true;
                ConfigureDisplay();
            }
            else
            {
                RestoreControls();
                controls_hidden = false;
            }
        }

        private void mnuShowTopControls_Click(object sender, EventArgs e)
        {
            ShowTopControls = mnuShowTopControls.Checked;
            this.ConfigureDisplay();
        }

        private void mnuShowSpanControls_Click(object sender, EventArgs e)
        {
            ShowSpanControls = mnuShowSpanControls.Checked;
            this.ConfigureDisplay();
        }

        private void mnuShowBandControls_Click(object sender, EventArgs e)
        {
            ShowBandControls = mnuShowBandControls.Checked;
            this.ConfigureDisplay();
        }

        private void mnuShowModeControls_Click(object sender, EventArgs e)
        {
            ShowModeControls = mnuShowModeControls.Checked;
            this.ConfigureDisplay();
        }

        private void mnuShowFilterControls_Click(object sender, EventArgs e)
        {
            ShowFilterControls = mnuShowFilterControls.Checked;
            this.ConfigureDisplay();
        }

        private void mnuShowSDRControls_Click(object sender, EventArgs e)
        {
            ShowSDRControls = mnuShowSDRControls.Checked;
            this.ConfigureDisplay();
        }

        private void DropDown_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                e.Cancel = true;
        }

        private void menuSpots_Click(object sender, EventArgs e)
        {
            try
            {
                if (DXClusterForm != null && !DXClusterForm.IsDisposed)
                    DXClusterForm.Show();
                else
                {
                    DXClusterForm = new ClusterForm();
                    DXClusterForm.Show();
                }
                DXClusterForm.Focus();
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        #endregion Menu Event Handlers

        #region Console Event Handlers
        // ======================================================
		// Event Handlers
		// ======================================================

		private void Console_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
		{
			if(e.KeyChar == (char)Keys.Enter)
				btnHidden.Focus();
		}

		private void Console_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			if(e.Shift == false && shift_down)
				shift_down = false;

            // W1CEG
            if (e.Control == false && this.control_down)
                this.control_down = false;
		}

        private void Console_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Shift == true && !shift_down)
                shift_down = true;

            // W1CEG
            if (e.Control == true && !this.control_down)
                this.control_down = true;

            if (e.KeyCode == Keys.PageDown && control_down)
            {
                menuPower_Click(this, EventArgs.Empty);
                this.control_down = false;
            }

            if (!enable_kb_shortcuts)
            {
                return;
            }
            else if (!e.Alt && !e.Control)
            {
                if (this.ActiveControl is TextBoxTS) return;
                if (this.ActiveControl is NumericUpDownTS) return;

                switch (e.KeyCode)
                {
                    case Keys.PageUp:   // these keys dec or inc span
                        ptbSpan.Value -= 1; // decrement
                        ptbSpan_Scroll(this, e);
                        break;
                    case Keys.PageDown:
                        ptbSpan.Value += 1; // increment
                        ptbSpan_Scroll(this, e);
                        break;
                }

                if (e.KeyCode == key_tune_up_1)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 1.0;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_1)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 1.0;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_2)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.1;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_2)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.1;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_3)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.01;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_3)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.01;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_4)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_4)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_5)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.0001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_5)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.0001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_6)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.00001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_6)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.00001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_up_7)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq += 0.000001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_tune_down_7)
                {
                    double freq = Double.Parse(txtVFOAFreq.Text);
                    freq -= 0.000001;
                    VFOAFreq = freq;
                }
                else if (e.KeyCode == key_filter_up)
                {
                    if (rx1_filter == Filter.NONE)
                        return;
                    if (rx1_filter == Filter.F7)
                        RX1Filter = Filter.F1;
                    else
                        RX1Filter++;
                }
                else if (e.KeyCode == key_filter_down)
                {
                    if (rx1_filter == Filter.NONE)
                        return;
                    if (rx1_filter == Filter.F1)
                        RX1Filter = Filter.F7;
                    else
                        RX1Filter--;
                }
                else if (e.KeyCode == key_mode_up)
                {
                    switch (rx1_dsp_mode)
                    {
                        case DSPMode.LSB:
                            RX1DSPMode = DSPMode.USB;
                            break;
                        case DSPMode.USB:
                            RX1DSPMode = DSPMode.CWL;
                            break;
                        case DSPMode.CWL:
                            RX1DSPMode = DSPMode.CWU;
                            break;
                        case DSPMode.CWU:
                            RX1DSPMode = DSPMode.FMN;
                            break;
                        case DSPMode.FMN:
                            RX1DSPMode = DSPMode.AM;
                            break;
                        case DSPMode.AM:
                            RX1DSPMode = DSPMode.SAM;
                            break;
                        case DSPMode.SAM:
                            RX1DSPMode = DSPMode.DIGL;
                            break;
                        case DSPMode.DIGL:
                            RX1DSPMode = DSPMode.DIGU;
                            break;
                        case DSPMode.DIGU:
                            RX1DSPMode = DSPMode.LSB;
                            break;
                    }
                }
                else if (e.KeyCode == key_mode_down)
                {
                    switch (rx1_dsp_mode)
                    {
                        case DSPMode.LSB:
                            RX1DSPMode = DSPMode.DIGU;
                            break;
                        case DSPMode.USB:
                            RX1DSPMode = DSPMode.LSB;
                            break;
                        case DSPMode.CWL:
                            RX1DSPMode = DSPMode.USB;
                            break;
                        case DSPMode.CWU:
                            RX1DSPMode = DSPMode.CWL;
                            break;
                        case DSPMode.FMN:
                            RX1DSPMode = DSPMode.CWU;
                            break;
                        case DSPMode.AM:
                            RX1DSPMode = DSPMode.FMN;
                            break;
                        case DSPMode.SAM:
                            RX1DSPMode = DSPMode.AM;
                            break;
                        case DSPMode.DIGL:
                            RX1DSPMode = DSPMode.SAM;
                            break;
                        case DSPMode.DIGU:
                            RX1DSPMode = DSPMode.DIGL;
                            break;
                    }
                }
                else if (e.KeyCode == key_band_up)
                {
                    switch (rx1_band)
                    {
                        case Band.B160M:
                            if (band_160m_index == 2)
                            {
                                band_80m_index = 0;
                                btnBand80_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand160_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B80M:
                            if (band_80m_index == 2)
                            {
                                band_60m_index = 0;
                                btnBand60_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand80_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B60M:
                            if (band_60m_index == 4)
                            {
                                band_40m_index = 0;
                                btnBand40_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand60_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B40M:
                            if (band_40m_index == 2)
                            {
                                band_30m_index = 0;
                                btnBand30_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand40_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B30M:
                            if (band_30m_index == 2)
                            {
                                band_20m_index = 0;
                                btnBand20_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand30_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B20M:
                            if (band_20m_index == 2)
                            {
                                band_17m_index = 0;
                                btnBand17_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand20_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B17M:
                            if (band_17m_index == 2)
                            {
                                band_15m_index = 0;
                                btnBand15_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand17_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B15M:
                            if (band_15m_index == 2)
                            {
                                band_12m_index = 0;
                                btnBand12_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand15_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B12M:
                            if (band_12m_index == 2)
                            {
                                band_10m_index = 0;
                                btnBand10_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand12_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B10M:
                            if (band_10m_index == 2)
                            {
                                band_6m_index = 0;
                                btnBand6_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand10_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B6M:
                            if (band_6m_index == 2)
                            {
                                band_2m_index = 0;
                                btnBand2_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand6_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B2M:
                            if (band_2m_index == 2)
                            {
                                band_gen_index = 0;
                                btnBandGEN_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBand2_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.GEN:
                            if (band_gen_index == 4)
                            {
                                band_160m_index = 0;
                                btnBand160_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                btnBandGEN_Click(this, EventArgs.Empty);
                            }
                            break;
                    }
                }
                else if (e.KeyCode == key_band_down)
                {
                    switch (rx1_band)
                    {
                        case Band.B160M:
                            if (band_160m_index == 0)
                            {
                                band_gen_index = 4;
                                btnBandGEN_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "160M";
                                band_160m_index = (band_160m_index + 1) % 3;
                                btnBand160_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B80M:
                            if (band_80m_index == 0)
                            {
                                band_160m_index = 2;
                                btnBand160_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "80M";
                                band_80m_index = (band_80m_index + 1) % 3;
                                btnBand80_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B60M:
                            if (band_60m_index == 0)
                            {
                                band_80m_index = 2;
                                btnBand80_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "60M";
                                band_60m_index = (band_60m_index + 3) % 5;
                                btnBand60_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B40M:
                            if (band_40m_index == 0)
                            {
                                band_60m_index = 4;
                                btnBand60_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "40M";
                                band_40m_index = (band_40m_index + 1) % 3;
                                btnBand40_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B30M:
                            if (band_30m_index == 0)
                            {
                                band_40m_index = 2;
                                btnBand40_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "30M";
                                band_30m_index = (band_30m_index + 1) % 3;
                                btnBand30_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B20M:
                            if (band_20m_index == 0)
                            {
                                band_30m_index = 2;
                                btnBand30_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "20M";
                                band_20m_index = (band_20m_index + 1) % 3;
                                btnBand20_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B17M:
                            if (band_17m_index == 0)
                            {
                                band_20m_index = 2;
                                btnBand20_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "17M";
                                band_17m_index = (band_17m_index + 1) % 3;
                                btnBand17_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B15M:
                            if (band_15m_index == 0)
                            {
                                band_17m_index = 2;
                                btnBand17_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "15M";
                                band_15m_index = (band_15m_index + 1) % 3;
                                btnBand15_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B12M:
                            if (band_12m_index == 0)
                            {
                                band_15m_index = 2;
                                btnBand15_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "12M";
                                band_12m_index = (band_12m_index + 1) % 3;
                                btnBand12_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B10M:
                            if (band_10m_index == 0)
                            {
                                band_12m_index = 2;
                                btnBand12_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "10M";
                                band_10m_index = (band_10m_index + 1) % 3;
                                btnBand10_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B6M:
                            if (band_6m_index == 0)
                            {
                                band_10m_index = 2;
                                btnBand10_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "6M";
                                band_6m_index = (band_6m_index + 1) % 3;
                                btnBand6_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.B2M:
                            if (band_2m_index == 0)
                            {
                                band_6m_index = 2;
                                btnBand6_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "2M";
                                band_2m_index = (band_2m_index + 1) % 3;
                                btnBand6_Click(this, EventArgs.Empty);
                            }
                            break;
                        case Band.GEN:
                            if (band_gen_index == 0)
                            {
                                band_2m_index = 2;
                                btnBand2_Click(this, EventArgs.Empty);
                            }
                            else
                            {
                                last_band = "GEN";
                                band_gen_index = (band_gen_index + 3) % 5;
                                btnBandGEN_Click(this, EventArgs.Empty);
                            }
                            break;
                    }

                }
                else if (!quick_qsy)
                {
                    return;
                }
                else if ((int)e.KeyCode >= 48 && (int)e.KeyCode <= 57)
                {
                    if (small_lsd)
                    {
                        txtVFOAMSD.Visible = false;
                        txtVFOALSD.Visible = false;
                    }
                    txtVFOAFreq.Focus();
                    txtVFOAFreq.Text = ((int)(e.KeyCode - 48)).ToString();
                    txtVFOAFreq.Select(1, 0);
                }
                else if ((int)e.KeyCode >= 96 && (int)e.KeyCode <= 105)
                {
                    if (small_lsd)
                    {
                        txtVFOAMSD.Visible = false;
                        txtVFOALSD.Visible = false;
                    }
                    txtVFOAFreq.Focus();
                    txtVFOAFreq.Text = ((int)e.KeyCode - 96).ToString();
                    txtVFOAFreq.Select(1, 0);
                }
                else if (e.KeyCode.Equals(Keys.Decimal) ||
                    (separator == "." && e.KeyCode.Equals(Keys.OemPeriod)) ||
                    (separator == "," && e.KeyCode.Equals(Keys.Oemcomma)))
                {
                    if (small_lsd)
                    {
                        txtVFOAMSD.Visible = false;
                        txtVFOALSD.Visible = false;
                    }
                    txtVFOAFreq.Focus();
                    txtVFOAFreq.Text = separator;
                    txtVFOAFreq.Select(1, 0);
                }
            }
        }

        public void comboDisplayMode_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            DisplayMode old_mode = Display.CurrentDisplayMode;

            switch (comboDisplayMode.Text)
            {
                case "Spanadapter":
                    Display.CurrentDisplayMode = DisplayMode.PANADAPTER;
                    CalcDisplayFreq(false);
                    break;
                case "WaterFall":
                    Display.CurrentDisplayMode = DisplayMode.WATERFALL;
                    CalcDisplayFreq(false);
                    break;
                case "Spanafall":
                    Display.CurrentDisplayMode = DisplayMode.PANAFALL;
                    CalcDisplayFreq(false);
                    break;
                case "Scope":
                    Display.CurrentDisplayMode = DisplayMode.SCOPE;
                    break;
                case "Spanascope":
                    Display.CurrentDisplayMode = DisplayMode.PANASCOPE;
                    CalcDisplayFreq(false);
                    break;
                case "Spectrum":
                    Display.CurrentDisplayMode = DisplayMode.SPECTRUM;
                    UpdateRXDisplayVars(rx1_filter_low, rx1_filter_high);
                    break;
                case "Spectrascope":
                    Display.CurrentDisplayMode = DisplayMode.SPECTRASCOPE;
                    UpdateRXDisplayVars(rx1_filter_low, rx1_filter_high);
                    break;
                case "Histogram":
                    Display.CurrentDisplayMode = DisplayMode.HISTOGRAM;
                    break;
                case "Off":
                    Display.CurrentDisplayMode = DisplayMode.OFF;
                    break;
            }

            if (old_mode == DisplayMode.OFF && (draw_display_thread == null || !draw_display_thread.IsAlive))
            {
                draw_display_thread = new Thread(new ThreadStart(RunDisplay));
                draw_display_thread.Name = "Draw Display Thread";
                draw_display_thread.Priority = ThreadPriority.BelowNormal;
                draw_display_thread.Start();
            }

            switch (old_mode)
            {
                case DisplayMode.PANADAPTER:
                case DisplayMode.WATERFALL:
                case DisplayMode.PANAFALL:
                case DisplayMode.PANASCOPE:
                    switch (Display.CurrentDisplayMode)
                    {
                        case DisplayMode.PANADAPTER:
                        case DisplayMode.WATERFALL:
                        case DisplayMode.PANAFALL:
                        case DisplayMode.PANASCOPE:
                            break;
                        default:
                            RX1Filter = rx1_filter; // reset filter display limits
                            break;
                    }
                    break;
            }

            switch (Display.CurrentDisplayMode)
            {
                case DisplayMode.SCOPE:
                case DisplayMode.OFF:
                    chkDisplayAVG.Enabled = false;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = SystemColors.Control;
                    //chkDisplayAVG.Checked = false;
                    chkDisplayPeak.Enabled = false;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = SystemColors.Control;
                    //chkDisplayPeak.Checked = false;
                    break;
                case DisplayMode.WATERFALL:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = true;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = true;
                    break;
                case DisplayMode.PANADAPTER:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = chkDisplayAVG.Checked;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = true;
                    break;
                case DisplayMode.SPECTRUM:
                case DisplayMode.HISTOGRAM:
                case DisplayMode.SPECTRASCOPE:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = chkDisplayAVG.Checked;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = false;
                    RX1Filter = rx1_filter;
                    break;
                case DisplayMode.PANAFALL:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = chkDisplayAVG.Checked;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = true;
                    break;
                case DisplayMode.PANASCOPE:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = chkDisplayAVG.Checked;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = true;
                    break;
                default:
                    chkDisplayAVG.Enabled = true;
                    if (chkDisplayAVG.Checked)
                        chkDisplayAVG.BackColor = button_selected_color;
                    chkDisplayPeak.Enabled = true;
                    if (chkDisplayPeak.Checked)
                        chkDisplayPeak.BackColor = button_selected_color;
                    btnZeroBeat.Enabled = chkDisplayAVG.Checked;
                    radio.GetDSPRX(0, 0).SpectrumPreFilter = false;
                    break;
            }

            if (chkDisplayAVG.Checked)
            {
                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.HISTOGRAM:
                    case DisplayMode.SPECTRUM:
                    case DisplayMode.WATERFALL:
                    case DisplayMode.PANAFALL:
                    case DisplayMode.PANASCOPE:
                    case DisplayMode.SPECTRASCOPE:
                        btnZeroBeat.Enabled = true;
                        break;
                    default:
                        btnZeroBeat.Enabled = false;
                        break;
                }
            }

            if (comboDisplayMode.Focused)
                btnHidden.Focus();
        }

		private void chkBIN_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkBIN.Checked) chkBIN.ForeColor = button_selected_color;
			else chkBIN.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).BinOn = chkBIN.Checked;
			radio.GetDSPRX(0, 1).BinOn = chkBIN.Checked;			
		}

        private void comboAGC_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (comboAGC.SelectedIndex < 0) return;
            radio.GetDSPRX(0, 0).RXAGCMode = (AGCMode)comboAGC.SelectedIndex;
            radio.GetDSPRX(0, 1).RXAGCMode = (AGCMode)comboAGC.SelectedIndex;

            // set whether custom controls are active
            switch ((AGCMode)comboAGC.SelectedIndex)
            {
                case AGCMode.LONG:
                    SetupForm.CustomRXAGCEnabled = false;
                    /*SetupForm.RXAGCAttack = 2;
                    SetupForm.RXAGCHang = 750;
                    SetupForm.RXAGCDecay = 2000;*/
                    //comboAGC.BackColor = SystemColors.Window;
                    // SetupForm.AGCHangThreshold = 0;
                    //DttSP.SetRXAGCHangLevel(0, 0, 0.0);
                    SetupForm.tbDSPAGCHangThreshold.Enabled = true;
                    SetupForm.SetAGCHangThres = SetupForm.tbDSPAGCHangThreshold.Value;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Long (Attack 2ms, Hang 2000ms, Decay 2000ms)");
                    break;
                case AGCMode.SLOW:
                    SetupForm.CustomRXAGCEnabled = false;
                    /*SetupForm.RXAGCAttack = 2;
                    SetupForm.RXAGCHang = 500;
                    SetupForm.RXAGCDecay = 500;*/
                    //SetupForm.AGCHangThreshold = 0;
                    //DttSP.SetRXAGCHangLevel(0, 0, 0.0);
                    SetupForm.tbDSPAGCHangThreshold.Enabled = true;
                    SetupForm.SetAGCHangThres = SetupForm.tbDSPAGCHangThreshold.Value;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Slow (Attack 2ms, Hang 1000ms, Decay 500ms)");
                    //comboAGC.BackColor = SystemColors.Window;
                    break;
                case AGCMode.MED:
                    SetupForm.CustomRXAGCEnabled = false;
                    /*SetupForm.RXAGCAttack = 2;
                    SetupForm.RXAGCHang = 250;
                    SetupForm.RXAGCDecay = 250;*/
                    // SetupForm.AGCHangThreshold = 100;
                    //DttSP.SetRXAGCHangLevel(0, 0, 100.0);
                    DttSP.SetRXAGCHangThreshold(0, 0, 100);
                    //SetupForm.SetAGCHangThres();
                    SetupForm.tbDSPAGCHangThreshold.Enabled = false;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Medium (Attack 2ms, Hang OFF, Decay 250ms)");
                    //comboAGC.BackColor = SystemColors.Window;
                    break;
                case AGCMode.FAST:
                    SetupForm.CustomRXAGCEnabled = false;
                    /*SetupForm.RXAGCAttack = 2;
                    SetupForm.RXAGCHang = 100;
                    SetupForm.RXAGCDecay = 100;*/
                    //SetupForm.AGCHangThreshold = 100;
                    // DttSP.SetRXAGCHangLevel(0, 0, 100.0);
                    DttSP.SetRXAGCHangThreshold(0, 0, 100);
                    SetupForm.tbDSPAGCHangThreshold.Enabled = false;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Fast (Attack 2ms, Hang OFF, Decay 50ms)");
                    //comboAGC.BackColor = SystemColors.Window;
                    break;
                case AGCMode.CUSTOM:
                    SetupForm.CustomRXAGCEnabled = true;
                    // SetupForm.AGCHangThreshold = 0;
                    // DttSP.SetRXAGCHangLevel(0, 0, 0.0);
                    SetupForm.tbDSPAGCHangThreshold.Enabled = true;
                    SetupForm.SetAGCHangThres = SetupForm.tbDSPAGCHangThreshold.Value;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Custom - Set specifics in Setup Form -> DSP -> AGC/ALC");
                    //comboAGC.BackColor = SystemColors.Window;
                    break;
                case AGCMode.FIXD:
                    SetupForm.CustomRXAGCEnabled = false;
                    toolTip1.SetToolTip(comboAGC, "Automatic Gain Control Mode Setting:\n" +
                        "Fixed - Set gain with AGC-T control above");
                    //comboAGC.BackColor = Color.Orange;
                    break;
            }

            // set RF control to Max or Fixed gain depending on mode
            switch ((AGCMode)comboAGC.SelectedIndex)
            {
                case AGCMode.FIXD:
                    RF = SetupForm.AGCFixedGain;
                    ptbRF_Scroll(this, EventArgs.Empty);
                    break;
                default:
                    RF = SetupForm.AGCMaxGain;
                    ptbRF_Scroll(this, EventArgs.Empty);
                    break;
            }

            if (comboAGC.Focused)
                btnHidden.Focus();
        }

		private void Console_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
            //SetupForm.StopInputStuff();
            Thread.Sleep(10);
            Audio.callback_return = 2;

            if (DXClusterForm != null) DXClusterForm.Hide();
            if (WaveForm != null) WaveForm.Hide();
            if (MacroForm != null) MacroForm.Hide();
            if (K3Form != null) K3Form.Hide();
            if (SetupForm != null) SetupForm.Hide();
            if (EQForm != null) EQForm.Hide();
            //if (memoryForm != null) memoryForm.Hide();
            if (AboutForm != null) AboutForm.Hide();

            //MemoryList.Save();
            SaveSpan();                 // save the exit values for span

            this.consoleClosing = true;

            PowerOn = false;
            Thread.Sleep(100);
            this.Hide();
            SaveState();

            if (DXClusterForm != null) DXClusterForm.Close();
            if (SetupForm != null) SetupForm.Close();
            if (WaveForm != null) WaveForm.Close();
            if (MacroForm != null) MacroForm.Close();
            if (K3Form != null) K3Form.Close();
            if (EQForm != null) EQForm.Close();
            //if (memoryForm != null) memoryForm.Close();
            if (AboutForm != null) AboutForm.Close();
        }

		private void chkMUT_CheckedChanged(object sender, System.EventArgs e)
		{
            if (chkMUT.Checked)
                chkMUT.ForeColor = button_selected_color;
            else
                chkMUT.ForeColor = SystemColors.Control;
            if (chkMUT.Checked)
            {
                Audio.MainRXVolume = 0.0;
                Audio.SubRXVolume = 0.0;
            }
            else
            {
                ptbMainRXGain_Scroll(this, EventArgs.Empty);
                ptbSubRXGain_Scroll(this, EventArgs.Empty);
            }
        }

		private void ptbRF_Scroll(object sender, System.EventArgs e)
		{
			lblRF.Text = "AGC-T :  "+ptbRF.Value.ToString();

            switch (RX1AGCMode)
            {
                case AGCMode.FIXD:
                    if (SetupForm != null) SetupForm.AGCFixedGain = ptbRF.Value;
                    break;
                default:
                    if (SetupForm != null) SetupForm.AGCMaxGain = ptbRF.Value;
                    break;
            }

            rx1_agct_by_band[(int)rx1_band] = ptbRF.Value;

			if(ptbRF.Focused) btnHidden.Focus();
		}

        private void ptbSquelch_Scroll(object sender, System.EventArgs e)
        {
            chkSquelch.Text = "SQL:  " + ptbSquelch.Value.ToString();

            if (rx1_dsp_mode == DSPMode.FMN) //FM Squelch
            {
                radio.GetDSPRX(0, 0).FMSquelchThreshold = (float)Math.Pow(10.0, -2 * ((ptbSquelch.Value / 1.6) + 100) / 100.0);
                radio.GetDSPRX(0, 1).FMSquelchThreshold = (float)Math.Pow(10.0, -2 * ((ptbSquelch.Value / 1.6) + 100) / 100.0);
            }
            else //non-FM Squelch
            {
                radio.GetDSPRX(0, 0).RXSquelchThreshold = (float)(ptbSquelch.Value -
                    preamp_offset -
                    atten_offset -
                    card_level -
                    rx1_meter_cal_offset);
                radio.GetDSPRX(0, 1).RXSquelchThreshold = (float)(ptbSquelch.Value -
                    preamp_offset -
                    atten_offset -
                    card_level -
                    rx1_meter_cal_offset);
            }
            if (ptbSquelch.Focused) btnHidden.Focus();
        }

        private void picSquelch_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            int signal_x = (int)((sql_data + 160.0) * (picSquelch.Width - 1) / 160.0);
            int sql_x = (int)(((float)ptbSquelch.Value + 160.0) * (picSquelch.Width - 1) / 160.0);

            e.Graphics.FillRectangle(new SolidBrush(Color.LimeGreen), 0, 0, signal_x, picSquelch.Height);
            if (sql_x < signal_x)
                e.Graphics.FillRectangle(new SolidBrush(Color.Red), sql_x + 1, 0, signal_x - sql_x - 1, picSquelch.Height);
        }

		private void WheelTune_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if(e.Button == MouseButtons.Left)
                ChangeTuneStepUp();
        }

		private void comboMeterRXMode_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			if(comboMeterRXMode.Items.Count == 0 ||
				comboMeterRXMode.SelectedIndex < 0)
			{
				current_meter_rx_mode = MeterRXMode.FIRST;
			}
			else
			{
				MeterRXMode mode = MeterRXMode.FIRST;
				switch(comboMeterRXMode.Text)
				{
					case "Signal":
						mode = MeterRXMode.SIGNAL_STRENGTH;
						break;
					case "Sig Avg":
						multimeter_avg = Display.CLEAR_FLAG;
						mode = MeterRXMode.SIGNAL_AVERAGE;
						break;
					case "Off":
						mode = MeterRXMode.OFF;
						break;
				}
				current_meter_rx_mode = mode;

				switch(mode)
				{
					case MeterRXMode.SIGNAL_STRENGTH:
					case MeterRXMode.SIGNAL_AVERAGE:
                        lblMultiSMeter.Text = "  1   3   5   7   9  +20 +40 +60";
						break;
					case MeterRXMode.OFF:
						lblMultiSMeter.Text = "";
						break;
				}
				ResetMultiMeterPeak();
			}

			picMultiMeterDigital.Invalidate();

			if(comboMeterRXMode.Focused)
				btnHidden.Focus();
		}

        private void comboMeterDisplayMode_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (comboMeterDisplayMode.Text == "") return;
            switch (comboMeterDisplayMode.Text)
            {
                case "dBm":
                    CurrentMeterDisplayMode = MeterDisplayMode.dBm;
                    break;
                case "LED":
                    CurrentMeterDisplayMode = MeterDisplayMode.Original;
                    break;
                case "Edge":
                    CurrentMeterDisplayMode = MeterDisplayMode.Edge;
                    break;
            }

            if (comboMeterDisplayMode.Focused)
                btnHidden.Focus();
        }

        private void chkDisplayAVG_CheckedChanged(object sender, System.EventArgs e)
        {
            Display.AverageOn = chkDisplayAVG.Checked;
            if (chkDisplayAVG.Checked)
                chkDisplayAVG.ForeColor = button_selected_color;
            else
                chkDisplayAVG.ForeColor = SystemColors.Control;

            if (chkDisplayAVG.Checked)
            {
                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.HISTOGRAM:
                    case DisplayMode.SPECTRUM:
                    case DisplayMode.WATERFALL:
                    case DisplayMode.PANAFALL:
                    case DisplayMode.PANASCOPE:
                    case DisplayMode.SPECTRASCOPE:
                        btnZeroBeat.Enabled = true; // only allow zerobeat when avg is on 
                        break;
                    default:
                        btnZeroBeat.Enabled = false;
                        break;
                }
            }
            else btnZeroBeat.Enabled = false;
        }

		private void chkDisplayPeak_CheckedChanged(object sender, System.EventArgs e)
		{
			Display.PeakOn = chkDisplayPeak.Checked;
			if(chkDisplayPeak.Checked)
				chkDisplayPeak.ForeColor = button_selected_color;
			else
				chkDisplayPeak.ForeColor = SystemColors.Control;
		}

		private void chkSquelch_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkSquelch.Checked) chkSquelch.ForeColor = button_selected_color;
			else chkSquelch.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).RXSquelchOn = chkSquelch.Checked;
			radio.GetDSPRX(0, 1).RXSquelchOn = chkSquelch.Checked;
		}

		private void HideFocus(object sender, EventArgs e)
		{
			btnHidden.Focus();
		}

        private void btnTuneStepChangeSmaller_Click(object sender, EventArgs e)
        {
            ChangeTuneStepDown();
        }

        private void btnTuneStepChangeLarger_Click(object sender, EventArgs e)
        {
            ChangeTuneStepUp();
        }

        private void ChangeTuneStepUp()
        {
            tune_step_index = (tune_step_index + 1) % tune_step_list.Count;
            txtWheelTune.Text = tune_step_list[tune_step_index].Name;
        }

        private void ChangeTuneStepDown()
        {
            tune_step_index = (tune_step_index - 1 + tune_step_list.Count) % tune_step_list.Count;
            txtWheelTune.Text = tune_step_list[tune_step_index].Name;
        }

        public int CurrentTuneStepHz
        {
            get { return tune_step_list[tune_step_index].StepHz; }
        }

		private void chkRXEQ_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkRXEQ.Checked) chkRXEQ.ForeColor = button_selected_color;
			else chkRXEQ.ForeColor = SystemColors.Control;
			if(EQForm != null) EQForm.RXEQEnabled = chkRXEQ.Checked;
		}

        void comboMeterRXMode_LostFocus(object sender, EventArgs e)
        {
            comboMeterRXMode_SelectedIndexChanged(sender, e);
        }

        void comboMeterDisplayMode_LostFocus(object sender, EventArgs e)
        {
            comboMeterDisplayMode_SelectedIndexChanged(sender, e);
        }

        void comboDSPFFTBufSize_LostFocus(object sender, EventArgs e)
        {
            comboDSPFFTBufSize_SelectedIndexChanged(sender, e);
        }

        // F5VNB modified WA3OFF begin
        unsafe public void comboDSPFFTBufSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            int old_buffer = Display.BUFFER_SIZE;
            int new_buffer = Int32.Parse(comboDSPFFTBufSize.Text);

            if (new_buffer == old_buffer)
                return;

            // hold the existing WBIR state
            this.WBIRsuspend(true);

            //Display.DrawBackground();
            int offsetFFT = 0;  // adjust spectrum display for new floor

            StopThreads();

            Display.BUFFER_SIZE = new_buffer;
            DttSP.SetSpecSize(new_buffer);
            Display.Init();

            StartThreads();

            if (!initializing)
            {
                RadioDSP.SyncStatic();

                for (int j = 0; j < 2; j++)
                {
                    RadioDSPRX dsp_rx = radio.GetDSPRX(0, j);
                    dsp_rx.Update = false;
                    dsp_rx.Force = true;
                    dsp_rx.Update = true;
                    dsp_rx.Force = false;
                }
            }

            // restore WBIR state
            this.WBIRsuspend(false);

            Display.FFTSizeCalOffset = (float)(offsetFFT);

            switch (new_buffer) // F5VNB: set new grid, display levels
            {
                case 131072:
                    offsetFFT = -18;
                    break;
                case 65536:
                    offsetFFT = -12;
                    break;
                case 32768:
                    offsetFFT = -6;
                    break;
                case 16384:
                    offsetFFT = 0;
                    break;
                case 8192:
                    offsetFFT = 6;
                    break;
                case 4096:
                    offsetFFT = 12;
                    break;
            }
            Display.FFTSizeCalOffset = offsetFFT;

            if (comboDSPFFTBufSize.Focused)
                btnHidden.Focus();
        }
        // F5VNB modified WA3OFF end

        private void toolStripMenuItemVACon_Click(object sender, EventArgs e)
        {
            SetupForm.VACEnable = toolStripMenuItemVACon.Checked;
        }

        private void toolStripMenuItemWholeSpan_Click(object sender, EventArgs e)
        {
            toolStripMenuItemHalfSpan.Checked = !toolStripMenuItemWholeSpan.Checked;
            if (toolStripMenuItemWholeSpan.Checked)
                fullspan = true;
        }

        private void toolStripMenuItemHalfSpan_Click(object sender, EventArgs e)
        {
            toolStripMenuItemWholeSpan.Checked = !toolStripMenuItemHalfSpan.Checked;
            if (toolStripMenuItemHalfSpan.Checked)
                fullspan = false;
        }

        private void toolStripMenuItemShowTX_Click(object sender, EventArgs e)
        {
            toolStripMenuItemShowTX.Checked = !toolStripMenuItemShowTX.Checked;
            if (!toolStripMenuItemShowTX.Checked)
                ShowTX = false;
            else if (toolStripMenuItemShowTX.Checked && (chkVFOSplit.Checked || RITOn || XITOn))
                ShowTX = true;
        }

        private void toolStripMenuItemShowEQ_Click(object sender, EventArgs e)
        {
            if (toolStripMenuItemShowEQ.Checked)
            {
                if (EQForm == null || EQForm.IsDisposed)
                    EQForm = new EQForm(this);
                EQForm.Show();
                EQForm.Focus();
            }
            else
                if (EQForm != null) EQForm.Close();

        }

        // detect system mode for sleep condition
        private bool data_running = false;
        private bool nap3_on = false;
        void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend)
            {
                if (DXClusterForm != null && !DXClusterForm.IsDisposed)
                {
                    //DXClusterForm.ListSpots = false;
                    DXClusterForm.Close();
                }

                if (data_run)
                {
                    data_running = data_run;
                    menuDataText_Click(this, EventArgs.Empty); // turn data text off
                }
                nap3_on = PowerOn;
                PowerOn = false;
                //this.hw.DisconnectRig();
            }
            else if (e.Mode == PowerModes.Resume)
            {
                //this.hw.ConnectRig();

                if (data_running)
                {
                    data_running = !data_running;
                    menuDataText_Click(this, EventArgs.Empty); // turn data text on
                }
                PowerOn = nap3_on;
            }
        }

		#endregion

		#region VFO Event Handlers

		private enum TuneLocation
		{
			VFOA = 0,
			VFOB,
			ClusterSpot,
			Display,
            PanThreshold,
            WfallThreshold,
            PanWfallRatio,
            SpanSlider,
            SpanUp,
            SpanDown,
			Other,
		}

        private bool on_label = false;                      // cursor on spot flag

        private TuneLocation TuneHitTest(int x, int y)
        {
            List<Spot> spots = Display.display_spots;
            int left, right, top, bottom = 0;

            Controls.Find("picDisplay", true);
            for (int s = 0; s < spots.Count; s++)
            {
                left = picDisplay.Left + spots[s].LabelLocation.X;
                right = left + spots[s].LabelSize.Width;
                top = picDisplay.Top + spots[s].LabelLocation.Y;
                bottom = top + spots[s].LabelSize.Height;
                if (x > left && x < right && y > top && y < bottom)
                    return TuneLocation.ClusterSpot;
            }

            Controls.Find("grpVFOA", true);
            left = grpVFOA.Left + txtVFOAFreq.Left;
            right = left + txtVFOAFreq.Width;
            top = grpVFOA.Top + txtVFOAFreq.Top;
            bottom = top + txtVFOAFreq.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.VFOA;

            Controls.Find("grpVFOB", true);
            left = grpVFOB.Left + txtVFOBFreq.Left;
            right = left + txtVFOBFreq.Width;
            top = grpVFOB.Top + txtVFOBFreq.Top;
            bottom = top + txtVFOBFreq.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.VFOB;

            Controls.Find("panelDisplay", true);
            left = panelDisplay.Left + panelDisplay.Width / 2 - comboDisplayMode.Width / 2 - 2 - chkDisplayAVG.Width;
            right = left + chkDisplayAVG.Width;
            top = panelDisplay.Bottom + 4;
            bottom = top + chkDisplayAVG.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.PanThreshold;

            Controls.Find("panelDisplay", true);
            left = panelDisplay.Left + panelDisplay.Width / 2 + comboDisplayMode.Width / 2 + 2;
            right = left + chkDisplayPeak.Width;
            top = panelDisplay.Bottom + 4;
            bottom = top + chkDisplayPeak.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.WfallThreshold;

            Controls.Find("panelDisplay", true);
            left = panelDisplay.Right - (6 + btnDisplayPanCenter.Width + 6 + ptbSpan.Width + 5 + chkDisplayFixed.Width);
            right = left + chkDisplayFixed.Width;
            top = panelDisplay.Bottom + 4;
            bottom = top + chkDisplayFixed.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.PanWfallRatio;

            Controls.Find("panelDisplay", true);
            left = panelDisplay.Right - (6 + btnDisplayPanCenter.Width + 6 + ptbSpan.Width);
            right = left + ptbSpan.Width;
            top = panelDisplay.Bottom + 5;
            bottom = top + ptbSpan.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.SpanSlider;

            Controls.Find("picDisplay", true);
            left = picDisplay.Right - btnDisplayPanCenter.Width/4;
            right = picDisplay.Right;
            top = picDisplay.Top;
            bottom = picDisplay.Bottom;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.SpanUp;

            Controls.Find("picDisplay", true);
            left = picDisplay.Left;
            right = left + btnDisplayPanCenter.Width / 4;
            top = picDisplay.Top;
            bottom = picDisplay.Bottom;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.SpanDown;

            Controls.Find("panelDisplay", true);
            left = panelDisplay.Left;
            right = left + panelDisplay.Width;
            top = panelDisplay.Top;
            bottom = top + picDisplay.Height;
            if (x > left && x < right && y > top && y < bottom)
                return TuneLocation.Display;

            return TuneLocation.Other;
        }

		private void Console_MouseWheel(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			//			if(this.ActiveControl is TextBoxTS && this.ActiveControl != txtVFOAFreq
			//				&& this.ActiveControl != txtVFOBFreq) return;
			//			if(this.ActiveControl is NumericUpDownTS) return;
			if(this.ActiveControl is TextBoxTS ||
				this.ActiveControl is NumericUpDownTS ||
				this.ActiveControl is TrackBarTS)
			{
				Console_KeyPress(this, new KeyPressEventArgs((char)Keys.Enter));
				return;
			}

            if(e.Delta == 0) return;

			int num_steps = e.Delta / 120;	// 1 per click
			
			if(vfo_char_width == 0)
				GetVFOCharWidth();
			
			if (num_steps == 0) return;
            int step = CurrentTuneStepHz;

			switch(TuneHitTest(e.X, e.Y))
			{
				case TuneLocation.VFOA:
					double freq = double.Parse(txtVFOAFreq.Text);
					double mult = 1000.0;
					int right = grpVFOA.Left+txtVFOAFreq.Left+txtVFOAFreq.Width;
					if(vfoa_hover_digit < 0)
					{
						int x = right + 2 - (vfo_pixel_offset - 5);
						while(x < e.X && mult > 0.0000011)
						{
							mult /= 10.0;
							x += vfo_char_width;
							if(mult == 1.0)
								x += vfo_decimal_space;
							else x += vfo_char_space;
						}
					}
					else
					{
						mult = Math.Pow(10, -vfoa_hover_digit)*1000.0;
					}

					if(mult <= 1.0)
					{
						freq += mult*num_steps;
						VFOAFreq = freq;
					}
					break;

				case TuneLocation.VFOB:
					freq = double.Parse(txtVFOBFreq.Text);
					mult = 1000.0;
					right = grpVFOB.Left+txtVFOBFreq.Left+txtVFOBFreq.Width;
					if(vfob_hover_digit < 0)
					{
						int x = right + 2 - (vfo_pixel_offset - 5);
						while(x < e.X && mult > 0.0000011)
						{
							mult /= 10;
							x += vfo_char_width;
							if(mult == 1.0)
								x += vfo_decimal_space;
							else x += vfo_char_space;
						}
					}
					else
					{
						mult = Math.Pow(10, -vfob_hover_digit)*1000.0;
					}

					if(mult <= 1.0)
					{
						freq += mult*num_steps;
						VFOBFreq = freq;
					}
					break;
			
				case TuneLocation.Display:

                    if (this.current_click_tune_mode == ClickTuneMode.Off && spectrum_level_set)
                    {
                        card_level += (float)num_steps/5; // 0.2dB
                        UpdateDisplayOffsets();
                        return;
                    }
                    else if (this.current_click_tune_mode == ClickTuneMode.Off && meter_level_set)
                    {
                        s_meter_offset += (float)num_steps/2; // 0.5dB
                        return;
                    }
                    else if (this.current_click_tune_mode == ClickTuneMode.VFOB && wheel_tunes_vfob)
                        VFOBFreq = SnapTune(VFOBFreq, step, num_steps);
                    else
                        VFOAFreq = SnapTune(VFOAFreq, step, num_steps);
                    break;

                case TuneLocation.PanThreshold:
                    if ((Display.CurrentDisplayMode == DisplayMode.PANADAPTER ||
                        Display.CurrentDisplayMode == DisplayMode.PANAFALL ||
                        Display.CurrentDisplayMode == DisplayMode.PANASCOPE ||
                        Display.CurrentDisplayMode == DisplayMode.WATERFALL))
                    {
                        if (!control_down) // change spectrum 'gain'
                        {
                            int gmin = Display.SpectrumGridMin;
                            int gmax = Display.SpectrumGridMax;
                            int grange = gmax - gmin;

                            gmin += e.Delta / 24;       // 4dB per wheel step
                            gmax += e.Delta / 24;       // 5dB per wheel step

                            // limit the range
                            if (gmin > 200 - grange)
                                gmin = 200 - grange;
                            else if (gmin < -200)
                                gmin = -200;
                            if (gmax < -200 + grange)
                                gmax = -200 + grange;
                            else if (gmax > 200)
                                gmax = 200;

                            display_levels_table[(int)RX1Band][0] = Display.SpectrumGridMin = gmin;
                            display_levels_table[(int)RX1Band][1] = Display.SpectrumGridMax = gmax;
                            SetupForm.UpdateLevels();

                            if (combined_displays)
                            {
                                int wlow = (int)Display.WaterfallLowThreshold;
                                int whigh = (int)Display.WaterfallHighThreshold;
                                int wrange = whigh - wlow;

                                wlow += e.Delta / 60;       // 2dB per wheel step
                                whigh += e.Delta / 60;       // 2dB per wheel step

                                if (wlow > 200 - wrange)
                                    wlow = 200 - wrange;
                                else if (wlow < -200)
                                    wlow = -200;
                                if (whigh < -200 + wrange)
                                    whigh = -200 + wrange;
                                else if (whigh > 200)
                                    whigh = 200;

                                Display.WaterfallLowThreshold = (float)wlow;
                                Display.WaterfallHighThreshold = (float)whigh;
                                display_levels_table[(int)RX1Band][2] = wlow;
                                display_levels_table[(int)RX1Band][3] = whigh;
                            }
                        }
                        else // change spectrum range
                        {
                            int gmin = Display.SpectrumGridMin;
                            int gmax = Display.SpectrumGridMax;
                            int grange = gmax - gmin;

                            //gmin += e.Delta / 24;       // 5dB per wheel step
                            gmax += e.Delta / 24;       // 5dB per wheel step

                            // limit the range
                            if (gmin > 200 - grange)
                                gmin = 200 - grange;
                            else if (gmin < -200)
                                gmin = -200;
                            if (gmax < -200 + grange)
                                gmax = -200 + grange;
                            else if (gmax > 200)
                                gmax = 200;

                            display_levels_table[(int)RX1Band][0] = Display.SpectrumGridMin = gmin;
                            display_levels_table[(int)RX1Band][1] = Display.SpectrumGridMax = gmax;
                            control_down = false;
                        }
                        SetupForm.UpdateLevels();
                    }
                    break;

                case TuneLocation.WfallThreshold:
                    if ((Display.CurrentDisplayMode == DisplayMode.PANADAPTER ||
                        Display.CurrentDisplayMode == DisplayMode.PANAFALL ||
                        Display.CurrentDisplayMode == DisplayMode.PANASCOPE ||
                        Display.CurrentDisplayMode == DisplayMode.WATERFALL))
                    {
                        if (!control_down)
                        {
                            int wlow = (int)Display.WaterfallLowThreshold;
                            int whigh = (int)Display.WaterfallHighThreshold;
                            int wrange = whigh - wlow;

                            wlow += e.Delta / 60;       // 2dB per wheel step
                            whigh += e.Delta / 60;       // 2dB per wheel step

                            if (wlow > 200 - wrange)
                                wlow = 200 - wrange;
                            else if (wlow < -200)
                                wlow = -200;
                            if (whigh < -200 + wrange)
                                whigh = -200 + wrange;
                            else if (whigh > 200)
                                whigh = 200;

                            Display.WaterfallLowThreshold = (float)wlow;
                            Display.WaterfallHighThreshold = (float)whigh;
                            display_levels_table[(int)RX1Band][2] = wlow;
                            display_levels_table[(int)RX1Band][3] = whigh;
                        }
                        else
                        {
                            int wlow = (int)Display.WaterfallLowThreshold;
                            int whigh = (int)Display.WaterfallHighThreshold;
                            int wrange = whigh - wlow;

                            //wlow += e.Delta / 24;
                            whigh += e.Delta / 24;

                            if (wlow > 200 - wrange)
                                wlow = 200 - wrange;
                            else if (wlow < -200)
                                wlow = -200;
                            if (whigh < -200 + wrange)
                                whigh = -200 + wrange;
                            else if (whigh > 200)
                                whigh = 200;

                            Display.WaterfallLowThreshold = (float)wlow;
                            Display.WaterfallHighThreshold = (float)whigh;
                            display_levels_table[(int)RX1Band][2] = wlow;
                            display_levels_table[(int)RX1Band][3] = whigh;
                            control_down = false;
                        }
                        SetupForm.UpdateLevels();
                    }
                    break;

				case TuneLocation.PanWfallRatio:
                    // F5VNB: set spectrum/waterfall display proportions
                    // Panafall split H/2+panwater
                    // 
                    if (Display.CurrentDisplayMode == DisplayMode.PANAFALL)
                        Display.PanWater += e.Delta / 24;
                    //else
                    //    Display.PanWater = 0;
                    break;

                case TuneLocation.SpanSlider:
                    // F5VNB: mousewheel better than those sliders!
                    //
                    ptbSpan.Value += (e.Delta * 2) / 192; // increment by 1 per step
                    ptbSpan_Scroll(this, e);

                    break;

				case TuneLocation.Other:
					break;					
			}
		}

        /// <summary>
        /// Calculates a "Snapped" frequency that lies on an integer multiple of the Tune Step.
        /// </summary>
        /// <param name="freq_mhz">The starting frequency in MHz</param>
        /// <param name="step_size_hz">The selected step size in Hz</param>
        /// <param name="num_steps">Indicates both the number and direction of steps.  Negative
        /// numbers indicate steps down while positive numbers indicate steps up.</param>
        /// <returns>The adjusted frequency in MHz</returns>
        public double SnapTune(double freq_mhz, int step_size_hz, int num_steps)
        {
            long freq_hz = (long)Math.Round(freq_mhz * 1e6); // convert frequency to Hz -- use long to support >4GHz
            long temp = freq_hz / step_size_hz; // do integer division to end up on a step size boundary

            // handle when starting frequency was already on a step size boundary and tuning down
            if (num_steps < 0 && freq_hz % step_size_hz != 0)
                num_steps++; // off boundary -- add one as the divide takes care of one step

            temp += num_steps; // increment by the number of steps (positive or negative

            freq_hz = temp * step_size_hz; // multiply back up to get hz
            return Math.Round(freq_hz * 1e-6, 6); // return freq in MHz
        }

        private bool offscale = false;                      // flags when sub rx freq is outside the span limits
        public bool OffScale
        {
            get{ return offscale; }
            set
            {
                if (value)
                {
                    // mute the NaP3 subrx
                    Audio.SubRXVolume = 0;
                    txtVFOBFreq.ForeColor = vfo_text_dark_color;
                    txtVFOBMSD.ForeColor = vfo_text_dark_color;
                    txtVFOBLSD.ForeColor = vfo_text_dark_color;
                    lblAFSub.ForeColor = Color.Red;
                }
                else
                {
                    ptbSubRXGain_Scroll(this, EventArgs.Empty);
                    txtVFOBFreq.ForeColor = vfo_text_light_color;
                    txtVFOBMSD.ForeColor = vfo_text_light_color;
                    txtVFOBLSD.ForeColor = small_vfo_color;
                    lblAFSub.ForeColor = Color.White;
                }
            }
        }

        public void txtVFOAFreq_LostFocus(object sender, System.EventArgs e)
		{
            if (vfo_lock)
                return;

            double freq = double.Parse(txtVFOAFreq.Text);
			UpdateVFOAFreq(freq.ToString("f6"));
			Display.VFOA = (long)(freq*1e6);

            Band b = BandByFreq(freq);
			SetRX1Band(b);

			if(freq < min_freq)
			{
				freq = min_freq;
				UpdateVFOAFreq(freq.ToString("f6"));
			}
			else if(freq > max_freq)
			{
				freq = max_freq;
				UpdateVFOAFreq(freq.ToString("f6"));
			}

			if(freq < min_freq) freq = min_freq;
			else if(freq > max_freq) freq = max_freq;

			if(rx1_dsp_mode == DSPMode.CWL)
				freq += (double)cw_pitch * 0.0000010;
			else if(rx1_dsp_mode == DSPMode.CWU)
				freq -= (double)cw_pitch * 0.0000010;

			if(freq < min_freq) freq = min_freq;
			else if(freq > max_freq) freq = max_freq;

            if (PowerOn)
            {
                if (Audio.wave_playback)
                {
                    double f = (wave_freq - (VFOAFreq * 1e6) % sample_rate);
                    if (f > sample_rate / 2) f -= sample_rate;
                    if (f < -sample_rate / 2) f += sample_rate;
                    radio.GetDSPRX(0, 0).RXOsc = f;
                }
                else
                {

                    DDSFreq = freq;

                    // WU2X: Swap I/Q Channels if necessary
                    // if ((swap_iq) && (this.VFOAFreq >= this.SwapIQFreq) && (!swap_iq_cache))   
                    // WA3OFF begin ?? +20 for his transverters ?
                    if ((swap_iq) && (this.VFOAFreq >= this.SwapIQFreq && this.VFOAFreq <= this.SwapIQFreq + 20) && (!swap_iq_cache))
                    // WA3OFF end
                    {
                        DttSP.SwapIQChannels(1); // Swap True
                        swap_iq_cache = true;
                    }
                    //if ((swap_iq) && (this.VFOAFreq < this.SwapIQFreq) && (swap_iq_cache))
                    // WA3OFF begin
                    if ((swap_iq) && (this.VFOAFreq < this.SwapIQFreq || this.VFOAFreq > this.SwapIQFreq + 20) && (swap_iq_cache))
                    // WA3OFF end
                    {
                        DttSP.SwapIQChannels(0); // Swap False
                        swap_iq_cache = false;
                    }

                    // W1CEG: Update Frequency on Rig
                    if (!(e is RigCATEventArgs))
                    {
                        double unPitchedFreq = freq;

                        if (rx1_dsp_mode == DSPMode.CWL)
                            unPitchedFreq -= (double)cw_pitch * 0.0000010;
                        else if (rx1_dsp_mode == DSPMode.CWU)
                            unPitchedFreq += (double)cw_pitch * 0.0000010;

                        this.hw.setVFOAFreq(unPitchedFreq);
                    }

                    if (chkEnableSubRX.Checked)
                    {
                        int diff = (int)((VFOBFreq - VFOAFreq) * 1e6);
                        int rx2_osc = (int)(radio.GetDSPRX(0, 0).RXOsc - diff);

                        if (rx2_osc > -sample_rate / 2 && rx2_osc < sample_rate / 2)
                        {
                            //OffScale = false;
                            radio.GetDSPRX(0, 1).RXOsc = rx2_osc;
                        }
                        else if (rx2_osc > -sample_rate / 2)
                        {
                            //OffScale = true;
                            rx2_osc = -sample_rate/2;
                            radio.GetDSPRX(0, 1).RXOsc = rx2_osc;
                        }
                        else if (rx2_osc < sample_rate / 2)
                        {
                            //OffScale = true;
                            rx2_osc = sample_rate / 2;
                            radio.GetDSPRX(0, 1).RXOsc = rx2_osc;
                        }
                    }
                }
            }

			if(small_lsd)
			{
				txtVFOAMSD.Visible = true;
				txtVFOALSD.Visible = true;
			}

			//if(Display.PeakOn) Display.ResetRX1DisplayPeak();
		}

		private void txtVFOAFreq_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
		{
			string separator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			int KeyCode = (int)e.KeyChar;  
			if((KeyCode < 48 || KeyCode > 57) &&			// numeric keys
				KeyCode != 8 &&								// backspace
				!e.KeyChar.ToString().Equals(separator) &&	// decimal
				KeyCode != 27)								// escape
			{
				e.Handled=true;
			}
			else
			{
				if(e.KeyChar.ToString().Equals(separator))
				{
					e.Handled = (((TextBoxTS)sender).Text.IndexOf(separator) >= 0);
				}
				else if(KeyCode == 27)
				{
					VFOAFreq = saved_vfoa_freq;
					btnHidden.Focus();
				}
			}
			if(e.KeyChar == (char)Keys.Enter)
			{
				txtVFOAFreq_LostFocus(txtVFOAFreq, new System.EventArgs());
				btnHidden.Focus();
			}
		}

		private void txtVFOAFreq_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if(this.ContainsFocus)
			{
				int old_digit = vfoa_hover_digit;
				int digit_index = 0;
				if(vfo_char_width == 0)
					GetVFOCharWidth();

				int x = txtVFOAFreq.Width - (vfo_pixel_offset - 5);
				while(x < e.X)
				{
					digit_index++;
					
					if(small_lsd && txtVFOALSD.Visible)
					{
						if(digit_index < 6)
							x += (vfo_char_width+vfo_char_space);
						else 
							x += (vfo_small_char_width+vfo_small_char_space);

						if(digit_index == 3)
							x += (vfo_decimal_space-vfo_char_space);
						if(digit_index == 6)
							x += vfo_small_char_width;
					}
					else
					{
						x += vfo_char_width;
						if(digit_index == 3)
							x += vfo_decimal_space;
						else
							x += vfo_char_space;
					}
				}

				if(digit_index < 3) digit_index = -1;
				if(digit_index > 9) digit_index = 9;
				vfoa_hover_digit = digit_index;
				if(vfoa_hover_digit != old_digit)
					panelVFOAHover.Invalidate();
			}
		}

		private void txtVFOAFreq_MouseLeave(object sender, System.EventArgs e)
		{
			vfoa_hover_digit = -1;
			panelVFOAHover.Invalidate();
		}

		// txtVFOBFreq
        public void txtVFOBFreq_LostFocus(object sender, System.EventArgs e)
		{
			if(txtVFOBFreq.Text == "" || txtVFOBFreq.Text == ".")
			{
				VFOBFreq = saved_vfob_freq;
				return;
			}

            double freq = double.Parse(txtVFOBFreq.Text);
			
            // W1CEG: Update Frequency on Rig
            if (!(e is RigCATEventArgs))
                this.hw.setVFOBFreq(freq);

			//txtVFOBFreq.Text = freq.ToString("f6"); 
			UpdateVFOBFreq(freq.ToString("f6"));
			Display.VFOB = (long)(freq * 1e6);

			if(chkEnableSubRX.Checked)
			{
                if (vfo_lock)
                    VFOAFreq = lock_freq;
                int diff = (int)((VFOBFreq - VFOAFreq) * 1e6);
                int rx2_osc = (int)radio.GetDSPRX(0, 0).RXOsc - diff;

                if (rx2_osc > -sample_rate / 2 && rx2_osc < sample_rate / 2)
                {
                    radio.GetDSPRX(0, 1).RXOsc = rx2_osc;
                    //OffScale = false;
                }
				else if(rx2_osc < -sample_rate/2)
				{
					rx2_osc = -sample_rate/2;
                    //OffScale = true;
					return;
				}
				else if(rx2_osc > sample_rate/2)
				{
					rx2_osc = sample_rate/2;
                    //OffScale = true;
					return;
				}
            }

            if(small_lsd)
			{
				txtVFOBMSD.Visible = true;
				txtVFOBLSD.Visible = true;
			}
		}

		private void txtVFOBFreq_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
		{
			string separator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			int KeyCode = (int)e.KeyChar;
			if((KeyCode < 48 || KeyCode > 57) &&			// numeric keys
				KeyCode != 8 &&								// backspace
				!e.KeyChar.ToString().Equals(separator) &&	// decimal
				KeyCode != 27)								// escape
			{
				e.Handled=true;
			}
			else
			{
				if(e.KeyChar.ToString().Equals(separator))
				{
					e.Handled = (((TextBoxTS)sender).Text.IndexOf(separator) >= 0);
				}
				else if(KeyCode == 27)
				{
					VFOBFreq = saved_vfob_freq;
					btnHidden.Focus();
				}
			}
			if(e.KeyChar == (char)Keys.Enter)
			{
				txtVFOAFreq_LostFocus(txtVFOAFreq, new System.EventArgs());
				btnHidden.Focus();
			}
		}

		private void txtVFOBFreq_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if(this.ContainsFocus)
			{
				int old_digit = vfob_hover_digit;
				int digit_index = 0;
				if(vfo_char_width == 0)
					GetVFOCharWidth();

				int x = txtVFOBFreq.Width - (vfo_pixel_offset - 5);
				while(x < e.X)
				{
					digit_index++;

					if(small_lsd && txtVFOBLSD.Visible)
					{
						if(digit_index < 6)
							x += (vfo_char_width+vfo_char_space);
						else 
							x += (vfo_small_char_width+vfo_small_char_space);

						if(digit_index == 3)
							x += (vfo_decimal_space-vfo_char_space);
						if(digit_index == 6)
							x += vfo_small_char_width;
					}
					else
					{
						x += vfo_char_width;
						if(digit_index == 3)
							x += vfo_decimal_space;
						else
							x += vfo_char_space;
					}
				}

				if(digit_index < 3) digit_index = -1;
				if(digit_index > 9) digit_index = 9;
				vfob_hover_digit = digit_index;
				if(vfob_hover_digit != old_digit)
					panelVFOBHover.Invalidate();
			}
		}

		private void txtVFOBFreq_MouseLeave(object sender, System.EventArgs e)
		{
			vfob_hover_digit = -1;
			panelVFOBHover.Invalidate();
		}

		private void panelVFOAHover_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			Control c1 = (Control)sender;
			Control c2 = txtVFOAFreq;
			int client_width = (c1.Size.Width - c1.ClientSize.Width)+(c2.Size.Width-c2.ClientSize.Width);
			int client_height = (c1.Size.Height - c1.ClientSize.Height)+(c2.Size.Height-c2.ClientSize.Height);
			int x_offset = c1.Left-c2.Left - client_width/2;
			int y_offset = c1.Top-c2.Top - client_height/2;
			txtVFOAFreq_MouseMove(sender, new MouseEventArgs(e.Button, e.Clicks, e.X+x_offset, e.Y+y_offset, e.Delta));
			
			/*txtVFOAFreq_MouseMove(sender, new MouseEventArgs(MouseButtons.None, 0,
				e.X+panelVFOAHover.Left-10, e.Y+panelVFOAHover.Top, 0));*/
		}

		private void panelVFOBHover_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			Control c1 = (Control)sender;
			Control c2 = txtVFOBFreq;
			int client_width = (c1.Size.Width - c1.ClientSize.Width)+(c2.Size.Width-c2.ClientSize.Width);
			int client_height = (c1.Size.Height - c1.ClientSize.Height)+(c2.Size.Height-c2.ClientSize.Height);
			int x_offset = c1.Left-c2.Left - client_width/2;
			int y_offset = c1.Top-c2.Top - client_height/2;
			txtVFOBFreq_MouseMove(sender, new MouseEventArgs(e.Button, e.Clicks, e.X+x_offset, e.Y+y_offset, e.Delta));

			/*txtVFOBFreq_MouseMove(sender, new MouseEventArgs(MouseButtons.None, 0,
				e.X+panelVFOBHover.Left-10, e.Y+panelVFOBHover.Top, 0));*/
		}

		private void txtVFOALSD_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOAMSD.Visible = false;
			txtVFOALSD.Visible = false;
			txtVFOAFreq.Focus();
			txtVFOAFreq.SelectAll();
		}

		private void txtVFOALSD_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			Control c1 = (Control)sender;
			Control c2 = txtVFOAFreq;
			int client_width = (c1.Size.Width - c1.ClientSize.Width)+(c2.Size.Width-c2.ClientSize.Width);
			int client_height = (c1.Size.Height - c1.ClientSize.Height)+(c2.Size.Height-c2.ClientSize.Height);
			int x_offset = c1.Left-c2.Left - client_width/2;
			int y_offset = c1.Top-c2.Top - client_height/2;
			txtVFOAFreq_MouseMove(sender, new MouseEventArgs(e.Button, e.Clicks, e.X+x_offset, e.Y+y_offset, e.Delta));
			
			/*txtVFOAFreq_MouseMove(txtVFOALSD,
				new MouseEventArgs(e.Button, e.Clicks, e.X+165, e.Y+25, e.Delta));*/
		}

		private void txtVFOAMSD_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOAMSD.Visible = false;
			txtVFOALSD.Visible = false;
			txtVFOAFreq.Focus();
			txtVFOAFreq.SelectAll();
		}

		private void txtVFOAMSD_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOAFreq_MouseMove(txtVFOAMSD,
				new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
		}

		private void txtVFOAMSD_MouseLeave(object sender, System.EventArgs e)
		{
			txtVFOAFreq_MouseLeave(txtVFOAMSD, e);
		}

		private void txtVFOBMSD_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOBMSD.Visible = false;
			txtVFOBLSD.Visible = false;
			txtVFOBFreq.Focus();
			txtVFOBFreq.SelectAll();
		}

		private void txtVFOBMSD_MouseLeave(object sender, System.EventArgs e)
		{
			txtVFOBFreq_MouseLeave(txtVFOBMSD, e);
		}

		private void txtVFOBMSD_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOBFreq_MouseMove(txtVFOBMSD,
				new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
		}

		private void txtVFOBLSD_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			txtVFOBMSD.Visible = false;
			txtVFOBLSD.Visible = false;
			txtVFOBFreq.Focus();
			txtVFOBFreq.SelectAll();
		}

		private void txtVFOBLSD_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			Control c1 = (Control)sender;
			Control c2 = txtVFOBFreq;
			int client_width = (c1.Size.Width - c1.ClientSize.Width)+(c2.Size.Width-c2.ClientSize.Width);
			int client_height = (c1.Size.Height - c1.ClientSize.Height)+(c2.Size.Height-c2.ClientSize.Height);
			int x_offset = c1.Left-c2.Left - client_width/2;
			int y_offset = c1.Top-c2.Top - client_height/2;
			txtVFOBFreq_MouseMove(sender, new MouseEventArgs(e.Button, e.Clicks, e.X+x_offset, e.Y+y_offset, e.Delta));

			/*txtVFOBFreq_MouseMove(txtVFOBLSD,
				new MouseEventArgs(e.Button, e.Clicks, e.X+165, e.Y+25, e.Delta));*/
		}

		#endregion

		#region Display Event Handlers

		private bool rx1_low_filter_drag = false;
		private bool rx1_high_filter_drag = false;
		private bool rx1_whole_filter_drag = false;
		private bool rx1_sub_drag = false;
		private bool rx1_spectrum_drag = false;

		private int whole_filter_start_x = 0;
		private int whole_filter_start_low = 0;
		private int whole_filter_start_high = 0;
		private int sub_drag_last_x = 0;
		private int spectrum_drag_last_x = 0;
		private double sub_drag_start_freq = 0.0;

        private void picDisplay_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor next_cursor = null;
            try
            {
                // get filter location information
                int filt_low_x = 0;
                int filt_high_x = 0;
                filt_low_x = HzToPixel(radio.GetDSPRX(0, 0).RXFilterLow);
                filt_high_x = HzToPixel(radio.GetDSPRX(0, 0).RXFilterHigh);

                // get VFO A Sub + Filter location information
                int vfoa_sub_x = 0;
                int vfoa_sub_low_x = 0;
                int vfoa_sub_high_x = 0;
                if (chkEnableSubRX.Checked)
                {
                    vfoa_sub_x = HzToPixel((float)((VFOBFreq - VFOAFreq) * 1e6));
                    vfoa_sub_low_x = vfoa_sub_x + (HzToPixel(radio.GetDSPRX(0, 0).RXFilterLow) - HzToPixel(0.0f));
                    vfoa_sub_high_x = vfoa_sub_x + (HzToPixel(radio.GetDSPRX(0, 0).RXFilterHigh) - HzToPixel(0.0f));
                }

                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.HISTOGRAM:
                    case DisplayMode.SPECTRUM:
                        DisplayCursorX = e.X;
                        DisplayCursorY = e.Y;
                        float x = RawPixelToHz(e.X);
                        float y = PixelToDb(e.Y);
                        double rf_freq;
                        rf_freq = VFOAFreq + (double)x * 0.0000010;

                        if (rx1_dsp_mode == DSPMode.CWL)
                            rf_freq += (double)cw_pitch * 0.0000010;
                        else if (rx1_dsp_mode == DSPMode.CWU)
                            rf_freq -= (double)cw_pitch * 0.0000010;
                        txtDisplayCursorOffset.Text = x.ToString("f1") + "Hz";
                        txtDisplayCursorPower.Text = y.ToString("f1") + "dBm";

                        string temp_text = rf_freq.ToString("f6") + " MHz";
                        int jper = temp_text.IndexOf(separator) + 4;
                        txtDisplayCursorFreq.Text = String.Copy(temp_text.Insert(jper, " "));
                        break;
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.WATERFALL:
                    case DisplayMode.PANAFALL:
                    case DisplayMode.PANASCOPE:
                        DisplayCursorX = e.X; // update display cursor position
                        DisplayCursorY = e.Y;
                        x = PixelToHz(e.X);
                        int H = Display.Target.Height;
                        switch (Display.CurrentDisplayMode)
                        {
                            case DisplayMode.PANADAPTER:
                                y = PixelToDb(e.Y);
                                txtDisplayCursorPower.Text = y.ToString("f1") + "dBm";
                                switch(TuneHitTest(e.X, e.Y))
                                {
                                    case TuneLocation.ClusterSpot:
                                        on_label = true;
                                        break;
                                    default:
                                        on_label = false;
                                        break;
                                }
                                break;
                            case DisplayMode.WATERFALL:
                                y = WaterfallPixelToTime(e.Y);
                                txtDisplayCursorPower.Text = (y / 1000.0f).ToString("f1") + "sec";
                                break;
                            case DisplayMode.PANAFALL:
                                if (e.Y < (H / 2 + Display.PanWater))  // has it passed the new border
                                {
                                    y = PixelToDb(e.Y);
                                    txtDisplayCursorPower.Text = y.ToString("f1") + "dBm";
                                    switch(TuneHitTest(e.X, e.Y))
                                    {
                                        case TuneLocation.ClusterSpot:
                                            on_label = true;
                                            break;
                                        default:
                                            on_label = false;
                                            break;
                                    }
                                    break;
                                }
                                else
                                {
                                    y = WaterfallPixelToTime(e.Y);
                                    txtDisplayCursorPower.Text = (y / 1000.0f).ToString("f1") + "sec";
                                }
                                break;
                            case DisplayMode.PANASCOPE:
                                if (e.Y < picDisplay.Height / 2)
                                {
                                    y = PixelToDb(e.Y);
                                    txtDisplayCursorPower.Text = y.ToString("f1") + "dBm";
                                }
                                else
                                {
                                    txtDisplayCursorPower.Text = "";
                                }
                                break;
                        }

                        x = PixelToHz(e.X, 1);
                        rf_freq = VFOAFreq + (double)x * 0.0000010;
                        /*if (rx1_dsp_mode == DSPMode.CWL)
                            rf_freq += (double)cw_pitch * 0.0000010;
                        else if (rx1_dsp_mode == DSPMode.CWU)
                            rf_freq -= (double)cw_pitch * 0.0000010;*/
                        Display.FREQ = x; // PixelToHz(e.X); //for cross hair filter

                        txtDisplayCursorOffset.Text = x.ToString("f1") + "Hz";

                        temp_text = rf_freq.ToString("f6") + " MHz";
                        jper = temp_text.IndexOf(separator) + 4;
                        txtDisplayCursorFreq.Text = String.Copy(temp_text.Insert(jper, " "));

                        // display appropriate cursor
                        if (Cursor != Cursors.Arrow)
                        {
                            if (!rx1_low_filter_drag && !rx1_high_filter_drag && !rx1_whole_filter_drag &&
                                !rx1_sub_drag)
                            {
                                rf_freq = VFOAFreq;

                                switch (rx1_dsp_mode)
                                {
                                    case (DSPMode.CWL):
                                        rf_freq += cw_pitch * 1e-6; ;
                                        break;
                                    case (DSPMode.CWU):
                                        rf_freq -= cw_pitch * 1e-6; ;
                                        break;
                                }

                                //Debug.WriteLine("x: " + e.X);
                                int low = (int)PixelToHz(e.X - 3);
                                int high = (int)PixelToHz(e.X + 3);

                                next_cursor = Cursors.Cross;
                            }
                        }

                        if (current_click_tune_mode == ClickTuneMode.Off)
                        {
                            if (Math.Abs(e.X - filt_low_x) < 3 || // RX low filter edge
                                Math.Abs(e.X - filt_high_x) < 3 || // RX high filter edge
                                rx1_high_filter_drag || rx1_low_filter_drag || // already dragging a filter edge
                                (chkEnableSubRX.Checked && // RX1 Sub
                                    (e.X > vfoa_sub_low_x - 3 && e.X < vfoa_sub_high_x + 3)))
                            {
                                next_cursor = Cursors.SizeWE;
                            }
                            else if (e.X > filt_low_x && e.X < filt_high_x)
                            {
                                next_cursor = Cursors.NoMoveHoriz;
                            }
                            else if (on_label)
                            {
                                next_cursor = Cursors.Arrow;
                            }
                            else
                            {
                                next_cursor = Cursors.Cross;
                            }
                        }

                        if (rx1_high_filter_drag)
                        {
                            SelectRX1VarFilter();
                            int new_high = (int)Math.Max(PixelToHz(e.X), radio.GetDSPRX(0, 0).RXFilterLow + 10);
                            UpdateRX1Filters(radio.GetDSPRX(0, 0).RXFilterLow, new_high);
                        }
                        else if (rx1_low_filter_drag)
                        {
                            SelectRX1VarFilter();
                            int new_low = (int)Math.Min(PixelToHz(e.X), radio.GetDSPRX(0, 0).RXFilterHigh - 10);
                            UpdateRX1Filters(new_low, radio.GetDSPRX(0, 0).RXFilterHigh);
                        }
                        else if (rx1_whole_filter_drag)
                        {
                            SelectRX1VarFilter();
                            int diff = (int)(PixelToHz(e.X) - PixelToHz(whole_filter_start_x));
                            UpdateRX1Filters(whole_filter_start_low + diff, whole_filter_start_high + diff);
                        }
                        else if (rx1_sub_drag)
                        {
                            int diff = (int)(PixelToHz(e.X) - PixelToHz(sub_drag_last_x));
                            VFOBFreq = sub_drag_start_freq + diff * 1e-6;
                        }
                        break;
                    default:
                        txtDisplayCursorOffset.Text = "";
                        txtDisplayCursorPower.Text = "";
                        txtDisplayCursorFreq.Text = "";
                        break;
                }

                if (rx1_spectrum_drag)
                {
                    float start_freq = PixelToHz(spectrum_drag_last_x);
                    float end_freq = PixelToHz(e.X);
                    spectrum_drag_last_x = e.X;
                    float delta = end_freq - start_freq;
                    VFOAFreq -= delta * 0.0000010;
                }
            }
            catch (Exception)
            {

            }

            if (next_cursor != null && picDisplay.Cursor != next_cursor)
                picDisplay.Cursor = next_cursor;
        }

        private void picDisplay_MouseLeave(object sender, System.EventArgs e)
        {
            txtDisplayCursorOffset.Text = "";
            txtDisplayCursorPower.Text = "";
            txtDisplayCursorFreq.Text = "";
            DisplayCursorX = -1;
            DisplayCursorY = -1;
            Cursor = Cursors.Default;
        }

        private int sum_jumps = 0;
        private void picDisplay_MouseDown(object sender, MouseEventArgs e)
        {
            int left, right, top, bottom;
            List<Spot> spots = Display.display_spots;

            switch (e.Button)
            {
                case MouseButtons.Left:

                    switch (Display.CurrentDisplayMode)
                    {
                        case DisplayMode.PANADAPTER:
                        case DisplayMode.PANAFALL:
                        case DisplayMode.PANASCOPE:
                            for (int s = 0; s < spots.Count; s++)
                            {
                                Controls.Find("picDisplay", true);
                                left = picDisplay.Left + spots[s].LabelLocation.X;
                                right = left + spots[s].LabelSize.Width;
                                top = picDisplay.Top + spots[s].LabelLocation.Y;
                                bottom = top + spots[s].LabelSize.Height;
                                if (e.X > left && e.X < right && e.Y > top && e.Y < bottom &&
                                    this.current_click_tune_mode == ClickTuneMode.Off)
                                {
                                    VFOAFreq = spots[s].Freq; // SnapTune(VFOAFreq, step, num_steps);
                                }
                            }

                            // span width:
                            int span = (int)Math.Round((double)(Display.RXDisplayHigh - Display.RXDisplayLow));
                            if (this.fixed_track && this.current_click_tune_mode == ClickTuneMode.Off && span < sample_rate/2)
                            {
                                
                                switch (TuneHitTest(e.X, e.Y))
                                {
                                    case TuneLocation.SpanUp:
                                        if (sum_jumps < sample_rate / 4)
                                        {
                                            Display.RXDisplayHigh += span;
                                            Display.RXDisplayLow += span;
                                            sum_jumps += span;
                                        }
                                        break;
                                    case TuneLocation.SpanDown:
                                        if (sum_jumps > -sample_rate / 4)
                                        {
                                            Display.RXDisplayHigh -= span;
                                            Display.RXDisplayLow -= span;
                                            sum_jumps -= span;
                                        }
                                        break;
                                }
                            }
                            break;
                    }

                    // clicktune crosshairs enabled:
                    if (current_click_tune_mode != ClickTuneMode.Off)
                    {
                        switch (Display.CurrentDisplayMode)
                        {
                            case DisplayMode.SPECTRUM:
                            case DisplayMode.WATERFALL:
                            case DisplayMode.HISTOGRAM:
                            case DisplayMode.PANADAPTER:
                            case DisplayMode.PANAFALL:
                            case DisplayMode.PANASCOPE:
                                float x = RawPixelToHz(e.X);
                                double freq;

                                freq = double.Parse(txtVFOAFreq.Text) + (double)x * 0.0000010;

                                if (snap_to_click_tuning &&
                                    rx1_dsp_mode != DSPMode.CWL &&
                                    rx1_dsp_mode != DSPMode.CWU &&
                                    rx1_dsp_mode != DSPMode.DIGL &&
                                    rx1_dsp_mode != DSPMode.DIGU &&
                                    Audio.wave_playback == false)
                                {
                                    // round freq to the nearest tuning step
                                    long f = (long)(freq * 1000000.0);
                                    int mult = CurrentTuneStepHz; //(int)(wheel_tune_list[wheel_tune_index] * 1000000.0);
                                    if (f % mult > mult / 2) f += (mult - f % mult);
                                    else f -= f % mult;
                                    freq = (double)f * 0.0000010;
                                }

                                if (current_click_tune_mode == ClickTuneMode.VFOA)
                                {
                                    VFOAFreq = Math.Round(freq, 6);
                                }
                                else
                                    VFOBFreq = Math.Round(freq, 6);

                                if (RITOn && current_click_tune_mode == ClickTuneMode.VFOA)// || current_click_tune_mode == ClickTuneMode.VFOAC))
                                    RITXITValue = 0;
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        switch (Display.CurrentDisplayMode)
                        {
                            case DisplayMode.PANADAPTER:
                            case DisplayMode.WATERFALL:
                            case DisplayMode.PANAFALL:
                            case DisplayMode.PANASCOPE:
                                int low_x = 0, high_x = 0;
                                int vfoa_sub_x = 0;
                                int vfoa_sub_low_x = 0;
                                int vfoa_sub_high_x = 0;

                                low_x = HzToPixel(radio.GetDSPRX(0, 0).RXFilterLow);
                                high_x = HzToPixel(radio.GetDSPRX(0, 0).RXFilterHigh);

                                if (chkEnableSubRX.Checked)
                                {
                                    vfoa_sub_x = HzToPixel((float)((VFOBFreq - VFOAFreq) * 1000000.0));
                                    vfoa_sub_low_x = vfoa_sub_x + (HzToPixel(rx1_filter_low) - HzToPixel(0.0f));
                                    vfoa_sub_high_x = vfoa_sub_x + (HzToPixel(rx1_filter_high) - HzToPixel(0.0f));
                                }

                                if (Math.Abs(e.X - low_x) < 3 && e.X < high_x)
                                {
                                    rx1_low_filter_drag = true;
                                }
                                else if (Math.Abs(e.X - high_x) < 3)
                                {
                                    rx1_high_filter_drag = true;
                                }
                                else if (e.X > low_x && e.X < high_x)
                                {
                                    whole_filter_start_x = e.X;

                                    rx1_whole_filter_drag = true;
                                    whole_filter_start_low = radio.GetDSPRX(0, 0).RXFilterLow;
                                    whole_filter_start_high = radio.GetDSPRX(0, 0).RXFilterHigh;
                                }
                                else if (chkEnableSubRX.Checked &&
                                    (e.X > vfoa_sub_low_x - 3 && e.X < vfoa_sub_high_x + 3))
                                {
                                    sub_drag_last_x = e.X;
                                    sub_drag_start_freq = VFOBFreq;
                                    rx1_sub_drag = true;
                                }
                                else
                                {
                                    spectrum_drag_last_x = e.X;
                                    rx1_spectrum_drag = true;
                                }
                                break;
                        }
                    }
                    break;
                case MouseButtons.Right:
                    switch (Display.CurrentDisplayMode)
                    {
                        case DisplayMode.PANADAPTER:
                        case DisplayMode.PANAFALL:
                        case DisplayMode.PANASCOPE:
                            for (int s = 0; s < spots.Count; s++)
                            {
                                Controls.Find("picDisplay", true);
                                left = picDisplay.Left + spots[s].LabelLocation.X;
                                right = left + spots[s].LabelSize.Width;
                                top = picDisplay.Top + spots[s].LabelLocation.Y;
                                bottom = top + spots[s].LabelSize.Height;
                                if (e.X > left && e.X < right && e.Y > top && e.Y < bottom &&
                                    this.current_click_tune_mode == ClickTuneMode.Off)
                                {
                                    for (int i = 0; i < SpotList.List.Count; i++)
                                    {
                                        if (spots[s] == SpotList.List[i])
                                            SpotList.List.RemoveAt(i);
                                    }
                                }
                            }
                            break;
                    }

                    if (!on_label)
                    {
                        switch (current_click_tune_mode)
                        {
                            case ClickTuneMode.Off:
                                CurrentClickTuneMode = ClickTuneMode.VFOA;
                                break;
                            case ClickTuneMode.VFOA:
                                if (chkVFOSplit.Checked || chkEnableSubRX.Checked)
                                    CurrentClickTuneMode = ClickTuneMode.VFOB;
                                else
                                    CurrentClickTuneMode = ClickTuneMode.Off;
                                break;
                            case ClickTuneMode.VFOB:
                                CurrentClickTuneMode = ClickTuneMode.Off;
                                break;
                        }
                    }
                    break;
            }
        }

        private void picDisplay_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.SPECTRUM:
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.WATERFALL:
                    case DisplayMode.PANAFALL:
                    case DisplayMode.PANASCOPE:
                    case DisplayMode.HISTOGRAM:
                        rx1_low_filter_drag = false;
                        rx1_high_filter_drag = false;
                        rx1_whole_filter_drag = false;
                        break;
                }

                if (rx1_sub_drag)
                {
                    rx1_sub_drag = false;
                    txtVFOBFreq_LostFocus(this, EventArgs.Empty);
                }

                if (rx1_spectrum_drag)
                {
                    rx1_spectrum_drag = false;
                    txtVFOAFreq_LostFocus(this, EventArgs.Empty);
                }
                //Cursor = Cursors.Default;
            }

            if (e.Button == MouseButtons.Right)
            {
                switch (Display.CurrentDisplayMode)
                {
                    case DisplayMode.PANADAPTER:
                    case DisplayMode.PANAFALL:
                    case DisplayMode.HISTOGRAM:
                    case DisplayMode.SPECTRUM:
                        break;
                }
            }

        }

		private void picDisplay_DoubleClick(object sender, System.EventArgs e)
		{
            int left, right, top, bottom;
            List<Spot> spots = Display.display_spots;

            switch (Display.CurrentDisplayMode)
            {
                case DisplayMode.PANADAPTER:
                case DisplayMode.PANAFALL:
                case DisplayMode.PANASCOPE:
                    for (int s = 0; s < spots.Count; s++)
                    {
                        Controls.Find("picDisplay", true);
                        left = picDisplay.Left + spots[s].LabelLocation.X;
                        right = left + spots[s].LabelSize.Width;
                        top = picDisplay.Top + spots[s].LabelLocation.Y;
                        bottom = top + spots[s].LabelSize.Height;
                        if (DisplayCursorX > left && DisplayCursorX < right && DisplayCursorY > top && DisplayCursorY < bottom &&
                            this.current_click_tune_mode == ClickTuneMode.Off)
                        {
                            VFOAFreq = spots[s].Freq; // SnapTune(VFOAFreq, step, num_steps);
                        }
                    }
                    break;
            }

			int new_val = (int)PixelToDb(display_cursor_y);

            if (new_val > ptbSquelch.Maximum) new_val = ptbSquelch.Maximum;
            if (new_val < ptbSquelch.Minimum) new_val = ptbSquelch.Minimum;
            ptbSquelch.Value = new_val;
            ptbSquelch_Scroll(this, e);
		}

		private void picDisplay_Resize(object sender, System.EventArgs e)
		{
			Display.Target = picDisplay;
			Display.Init(); // on resize
			Display.DrawBackground();
			UpdateDisplay();
		}

		private void btnDisplayPanCenter_Click(object sender, System.EventArgs e)
		{
            CalcDisplayFreq(true);
        }

        private void chkDisplayFixed_CheckedChanged(object sender, EventArgs e)
        {
            FixedTrack = chkDisplayFixed.Checked;
            if (chkDisplayFixed.Checked)
            {
                chkDisplayFixed.Text = "Fixed";
                chkDisplayFixed.ForeColor = button_selected_color;
            }
            else
            {
                CalcDisplayFreq(true); // centre it
                chkDisplayFixed.Text = "Free";
                chkDisplayFixed.ForeColor = SystemColors.Control;
            }
        }

        private void ptbSpan_Scroll(object sender, EventArgs e)
        {
            if (sample_rate == 192000)
                zoom_factor = 1.0 / ((ptbSpan.Maximum + ptbSpan.Minimum - ptbSpan.Value) * 0.0052083333333333);
            else if (sample_rate == 96000)
                zoom_factor = 1.0 / ((ptbSpan.Maximum + ptbSpan.Minimum - ptbSpan.Value) * 0.0104166666666667);
            else
                zoom_factor = 1.0 / ((ptbSpan.Maximum + ptbSpan.Minimum - ptbSpan.Value) * 0.0208333333333333);
            CalcDisplayFreq(false); // do not centre

            if (ptbSpan.Focused) btnHidden.Focus();
        }

        void ptbSpan_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                double quick_value = ((double)e.X/ (double)ptbSpan.Width) * (ptbSpan.Maximum - ptbSpan.Minimum);
                ptbSpan.Value = Convert.ToInt32(quick_value);
                ptbSpan_Scroll(this, EventArgs.Empty);
            }
        }

        void textBox1_Click(object sender, EventArgs e)
        {
            if (mark_waterfall && !Display.OneLine)
                Display.OneLine = true;
            btnHidden.Focus();
        }

		#endregion

        #region Band Button Events
        // ======================================================
        // Band Button Events
        // ======================================================

        private void IncBandStack()
        {
            string band =  rx1_band.ToString();
            if (band.StartsWith("B"))
                band = band.Substring(1, band.Length - 1);

            DataRow dr = DB.ds.Tables["BandStack"].NewRow();
            dr["BandName"] = band;
            dr["Mode"] = rig_mode;
            dr["Filter"] = rx1_filter.ToString();
            dr["Freq"] = VFOAFreq + 0.010;  // avoid auto bandstack of current freq

            int index =  0;
            int cnt = DB.ds.Tables["BandStack"].Rows.Count;
            // find last entry for current band
            for (int i = 0; i < cnt; i++)
            {
                if (DB.ds.Tables["BandStack"].Rows[i].ItemArray.Contains(band))
                    index = i;
            }
            // insert new entry in dataset bandstack
            DB.ds.Tables["BandStack"].Rows.InsertAt(dr, index + 1);

            // resize the bandstack array to larger dataset size
            cnt = DB.ds.Tables["BandStack"].Rows.Count;
            Array.Resize(ref DB.the_stack, cnt);

            for (int i = 0; i < cnt; i++)
            {
                DB.the_stack[i] = DB.ds.Tables["BandStack"].Rows[i];
            }

            // save the database with resized bandstack
            DB.Update();
            UpdateBandStackRegisters();
        }

        private void DecBandStack()
        {
            string band = rx1_band.ToString();
            if (band.StartsWith("B"))
                band = band.Substring(1, band.Length - 1);

            int index = 0;
            int cnt = DB.ds.Tables["BandStack"].Rows.Count;
            DataRow dr = DB.ds.Tables["BandStack"].NewRow();
            // find last entry for current band
            for (int i = 0; i < cnt; i++)
            {
                if (DB.ds.Tables["BandStack"].Rows[i].ItemArray.Contains(band))
                    index = i;
            }
            dr = DB.ds.Tables["BandStack"].Rows[index];
            DB.ds.Tables["BandStack"].Rows.Remove(dr);

            // resize the bandstack array to smaller dataset size
            cnt = DB.ds.Tables["BandStack"].Rows.Count;
            Array.Resize(ref DB.the_stack, cnt);

            for (int i = 0; i < cnt; i++)
            {
                DB.the_stack[i] = DB.ds.Tables["BandStack"].Rows[i];
            }

            // save the database with resized bandstack
            DB.Update();
            UpdateBandStackRegisters();
        }

        void radBand_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && ((RadioButtonTS)sender).Checked && control_down)
            {
                control_down = false;
                ((RadioButtonTS)sender).ContextMenuStrip = contextMenuStrip8k;
                if (kx3)
                    toolStripMenuItemOffsetBand.Checked = kx3_offset[(int)rx1_band];
            }
            else
                ((RadioButtonTS)sender).ContextMenuStrip = null;
        }

        private void toolStripMenuItemOffsetBand_Click(object sender, EventArgs e)
        {
            kx3_offset[(int)rx1_band] = !kx3_offset[(int)rx1_band];
            toolStripMenuItemOffsetBand.Checked = kx3_offset[(int)rx1_band];
            kx3_offset_band = kx3_offset[(int)rx1_band];

        }

        private void toolStripMenuItemIncBandstack_Click(object sender, EventArgs e)
        {
            IncBandStack();
        }

        private void toolStripMenuItemDecBandstack_Click(object sender, EventArgs e)
        {
            DecBandStack();
        }

        private void btnBand160_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("160M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_160m_index = (band_160m_index - 1 + band_160m_register) % band_160m_register;
                else
                    band_160m_index = (band_160m_index + 1) % band_160m_register;
            }
            last_band = "160M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_160m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand160_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("160M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_160m_index = (band_160m_index - 1 + band_160m_register) % band_160m_register;
                else
                    band_160m_index = (band_160m_index + 1) % band_160m_register;
            }
            last_band = "160M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_160m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand80_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("80M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_80m_index = (band_80m_index - 1 + band_80m_register) % band_80m_register;
                else
                    band_80m_index = (band_80m_index + 1) % band_80m_register;
            }
            last_band = "80M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_80m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand80_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("80M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_80m_index = (band_80m_index - 1 + band_80m_register) % band_80m_register;
                else
                    band_80m_index = (band_80m_index + 1) % band_80m_register;
            }
            last_band = "80M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_80m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand60_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("60M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_60m_index = (band_60m_index - 1 + band_60m_register) % band_60m_register;
                else
                    band_60m_index = (band_60m_index + 1) % band_60m_register;
            }
            last_band = "60M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_60m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand60_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("60M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_60m_index = (band_60m_index - 1 + band_60m_register) % band_60m_register;
                else
                    band_60m_index = (band_60m_index + 1) % band_60m_register;
            }
            last_band = "60M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_60m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand40_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("40M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_40m_index = (band_40m_index - 1 + band_40m_register) % band_40m_register;
                else
                    band_40m_index = (band_40m_index + 1) % band_40m_register;
            }
            last_band = "40M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_40m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand40_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("40M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_40m_index = (band_40m_index - 1 + band_40m_register) % band_40m_register;
                else
                    band_40m_index = (band_40m_index + 1) % band_40m_register;
            }
            last_band = "40M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_40m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand30_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("30M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_30m_index = (band_30m_index - 1 + band_30m_register) % band_30m_register;
                else
                    band_30m_index = (band_30m_index + 1) % band_30m_register;
            }
            last_band = "30M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_30m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand30_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("30M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_30m_index = (band_30m_index - 1 + band_30m_register) % band_30m_register;
                else
                    band_30m_index = (band_30m_index + 1) % band_30m_register;
            }
            last_band = "30M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_30m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand20_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("20M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_20m_index = (band_20m_index - 1 + band_20m_register) % band_20m_register;
                else
                    band_20m_index = (band_20m_index + 1) % band_20m_register;
            }
            last_band = "20M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_20m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand20_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("20M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_20m_index = (band_20m_index - 1 + band_20m_register) % band_20m_register;
                else
                    band_20m_index = (band_20m_index + 1) % band_20m_register;
            }
            last_band = "20M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_20m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand17_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("17M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_17m_index = (band_17m_index - 1 + band_17m_register) % band_17m_register;
                else
                    band_17m_index = (band_17m_index + 1) % band_17m_register;
            }
            last_band = "17M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_17m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand17_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("17M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_17m_index = (band_17m_index - 1 + band_17m_register) % band_17m_register;
                else
                    band_17m_index = (band_17m_index + 1) % band_17m_register;
            }
            last_band = "17M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_17m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand15_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("15M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_15m_index = (band_15m_index - 1 + band_15m_register) % band_15m_register;
                else
                    band_15m_index = (band_15m_index + 1) % band_15m_register;
            }
            last_band = "15M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_15m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand15_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("15M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_15m_index = (band_15m_index - 1 + band_15m_register) % band_15m_register;
                else
                    band_15m_index = (band_15m_index + 1) % band_15m_register;
            }
            last_band = "15M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_15m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand12_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("12M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_12m_index = (band_12m_index - 1 + band_12m_register) % band_12m_register;
                else
                    band_12m_index = (band_12m_index + 1) % band_12m_register;
            }
            last_band = "12M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_12m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand12_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("12M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_12m_index = (band_12m_index - 1 + band_12m_register) % band_12m_register;
                else
                    band_12m_index = (band_12m_index + 1) % band_12m_register;
            }
            last_band = "12M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_12m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand10_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("10M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_10m_index = (band_10m_index - 1 + band_10m_register) % band_10m_register;
                else
                    band_10m_index = (band_10m_index + 1) % band_10m_register;
            }
            last_band = "10M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_10m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand10_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("10M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_10m_index = (band_10m_index - 1 + band_10m_register) % band_10m_register;
                else
                    band_10m_index = (band_10m_index + 1) % band_10m_register;
            }
            last_band = "10M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_10m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand6_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("6M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_6m_index = (band_6m_index - 1 + band_6m_register) % band_6m_register;
                else
                    band_6m_index = (band_6m_index + 1) % band_6m_register;
            }
            last_band = "6M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_6m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand6_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("6M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_6m_index = (band_6m_index - 1 + band_6m_register) % band_6m_register;
                else
                    band_6m_index = (band_6m_index + 1) % band_6m_register;
            }
            last_band = "6M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_6m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBand2_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("2M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_2m_index = (band_2m_index - 1 + band_2m_register) % band_2m_register;
                else
                    band_2m_index = (band_2m_index + 1) % band_2m_register;
            }
            last_band = "2M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_2m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBand2_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band.Equals("2M"))
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_2m_index = (band_2m_index - 1 + band_2m_register) % band_2m_register;
                else
                    band_2m_index = (band_2m_index + 1) % band_2m_register;
            }
            last_band = "2M";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_2m_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBandGEN_Click(object sender, System.EventArgs e)
        {
            SaveBand();
            if (last_band == "GEN")
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_gen_index = (band_gen_index - 1 + band_gen_register) % band_gen_register;
                else
                    band_gen_index = (band_gen_index + 1) % band_gen_register;
            }
            last_band = "GEN";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_gen_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void radBandGEN_Click(object sender, EventArgs e)
        {
            SaveBand();
            if (last_band == "GEN")
            {
                if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
                    band_gen_index = (band_gen_index - 1 + band_gen_register) % band_gen_register;
                else
                    band_gen_index = (band_gen_index + 1) % band_gen_register;
            }
            last_band = "GEN";

            string filter, mode;
            double freq;
            if (DB.GetBandStack(last_band, band_gen_index, out mode, out filter, out freq))
            {
                SetBand(mode, filter, freq);
            }
        }

        private void btnBandVHF0_Click(object sender, System.EventArgs e)
        {
        }

        private void radBandVHF_Click(object sender, EventArgs e)
        {
        }

        #endregion

		#region Mode Button Events
		// ======================================================
		// Mode Button Events
		// ======================================================

        private void SetRX1Mode(DSPMode new_mode)
        {
            if (new_mode == DSPMode.FIRST || new_mode == DSPMode.LAST) return;
            kx3_offset_mode = (new_mode != DSPMode.AM && new_mode != DSPMode.FMN && new_mode != DSPMode.SAM);
            if (data_run && (new_mode != DSPMode.CWL || new_mode != DSPMode.CWU || new_mode != DSPMode.DIGL || new_mode != DSPMode.DIGU))
                DataIn(false);

            DSPMode old_mode = rx1_dsp_mode;

            SaveSpan();

            radio.GetDSPRX(0, 0).DSPMode = new_mode;				// set new DSP mode
            radio.GetDSPRX(0, 1).DSPMode = new_mode;
            Display.RX1DSPMode = new_mode;
            double rx1_freq = VFOAFreq;

            switch (old_mode)
            {
                case DSPMode.LSB:
                    radModeLSB.ForeColor = radModeK3SSB.ForeColor = radModeYLSB.ForeColor = radModeOLSB.ForeColor =
                        SystemColors.Control;
                    break;
                case DSPMode.USB:
                    radModeUSB.ForeColor = radModeK3SSB.ForeColor = radModeYUSB.ForeColor = radModeOUSB.ForeColor =
                        SystemColors.Control;
                    break;
                case DSPMode.CWL:
                    radModeCWL.ForeColor = radModeK3CW.ForeColor = radModeYCW.ForeColor = radModeOLCW.ForeColor =
                        SystemColors.Control;
                    switch (new_mode)
                    {
                        case DSPMode.USB:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq -= (cw_pitch * 0.0000010);
                            break;
                        case DSPMode.CWU:
                            break;
                        default:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq += (cw_pitch * 0.0000010);
                            break;
                    }
                    txtVFOAFreq.Text = rx1_freq.ToString("f6");
                    break;
                case DSPMode.CWU:
                    radModeCWU.ForeColor = radModeK3CW.ForeColor = radModeYCW.ForeColor = radModeOUCW.ForeColor =
                        SystemColors.Control;
                    switch (new_mode)
                    {
                        case DSPMode.LSB:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq += (cw_pitch * 0.0000010);
                            break;
                        case DSPMode.CWL:
                            break;
                        default:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq -= (cw_pitch * 0.0000010);
                            break;
                    }
                    txtVFOAFreq.Text = rx1_freq.ToString("f6");
                    break;
                case DSPMode.FMN:
                    radModeFMN.ForeColor = radModeK3FM.ForeColor = radModeYAMFM.ForeColor = radModePKT.ForeColor =
                        radModeOFM.ForeColor = SystemColors.Control;

                    if (!initializing)
                        rx1_fm_squelch_threshold_scroll = ptbSquelch.Value;

                    ptbSquelch.Value = rx1_squelch_threshold_scroll;
                    break;
                case DSPMode.AM:
                    radModeAM.ForeColor = radModeK3AM.ForeColor = radModeYAMFM.ForeColor = radModePKT.ForeColor =
                        radModeOAM.ForeColor = SystemColors.Control;
                    break;
                case DSPMode.SAM:
                    radModeSAM.ForeColor = radModeK3AM.ForeColor = radModeYAMFM.ForeColor = radModePKT.ForeColor =
                        radModeOAM.ForeColor = SystemColors.Control;
                    break;
                case DSPMode.DIGL:
                    radModeDIGL.ForeColor = radModeK3DATA.ForeColor = radModeRTTY.ForeColor = radModePKT.ForeColor =
                        radModeOFSK.ForeColor = SystemColors.Control;
                    break;
                case DSPMode.DIGU:
                    radModeDIGU.ForeColor = radModeK3DATA.ForeColor = radModeRTTY.ForeColor = radModePKT.ForeColor =
                        SystemColors.Control;
                    break;
            }

            switch (new_mode)
            {
                case DSPMode.LSB:
                    radModeLSB.ForeColor = radModeK3SSB.ForeColor = radModeYLSB.ForeColor = radModeOLSB.ForeColor =
                        button_selected_color;
                    break;
                case DSPMode.USB:
                    radModeUSB.ForeColor = radModeK3SSB.ForeColor = radModeYUSB.ForeColor = radModeOUSB.ForeColor =
                        button_selected_color;
                    break;
                case DSPMode.CWL:
                    radModeCWL.ForeColor = radModeK3CW.ForeColor = radModeYCW.ForeColor = radModeOLCW.ForeColor =
                        button_selected_color;
                    switch (old_mode)
                    {
                        case DSPMode.USB:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq += (cw_pitch * 0.0000010);
                            break;
                        case DSPMode.CWU:
                            break;
                        default:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq -= (cw_pitch * 0.0000010);
                            break;
                    }
                    txtVFOAFreq.Text = rx1_freq.ToString("f6");
                    break;
                case DSPMode.CWU:
                    radModeCWU.ForeColor = radModeK3CW.ForeColor = radModeYCW.ForeColor = radModeOUCW.ForeColor =
                        button_selected_color;
                    switch (old_mode)
                    {
                        case DSPMode.LSB:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq -= (cw_pitch * 0.0000010);
                            break;
                        case DSPMode.CWL:
                            break;
                        default:
                            if (this.SetupForm.chkAutoCWVFOOffset.Checked)
                                rx1_freq += (cw_pitch * 0.0000010);
                            break;
                    }
                    txtVFOAFreq.Text = rx1_freq.ToString("f6");
                    break;
                case DSPMode.FMN:
                    radModeFMN.ForeColor = radModeK3FM.ForeColor = radModeOFM.ForeColor = button_selected_color;
                    if (yaesu_mode == "A")
                        radModePKT.ForeColor = button_selected_color;
                    else if (radModeYAMFM.Checked == true)
                        radModeYAMFM.ForeColor = button_selected_color;

                    if (!initializing)
                        rx1_squelch_threshold_scroll = ptbSquelch.Value;

                    ptbSquelch.Value = rx1_fm_squelch_threshold_scroll;

                    rx1_squelch_on = chkSquelch.Checked;    //save state of non-FM squelch
                    chkSquelch.Checked = true;
                    break;
                case DSPMode.AM:
                    radModeAM.ForeColor = radModeK3AM.ForeColor = radModeYAMFM.ForeColor = radModeOAM.ForeColor =
                        button_selected_color;
                    break;
                case DSPMode.SAM:
                    radModeSAM.ForeColor = radModeK3AM.ForeColor = radModeYAMFM.ForeColor = radModeOAM.ForeColor =
                        button_selected_color;
                    break;
                case DSPMode.DIGL:
                    radModeDIGL.ForeColor = radModeOFSK.ForeColor = button_selected_color;
                    // handle K3 data modes
                    if (radModeK3DATA.Checked && (digimode == 0 || digimode == 3))    // K3 in data rev but sideband reversed
                        radModeK3DATA.ForeColor = Color.IndianRed;
                    else if (radModeK3DATA.Checked && (digimode == 1 || digimode == 2))
                        radModeK3DATA.ForeColor = button_selected_color;
                    // handle yaesu data modes
                    if (yaesu_mode == "6")
                        radModeRTTY.ForeColor = button_selected_color;
                    else if (yaesu_mode == "8")
                        radModePKT.ForeColor = button_selected_color;
                    break;
                case DSPMode.DIGU:
                    radModeDIGU.ForeColor = button_selected_color;
                    // handle K3 data modes
                    if (radModeK3DATA.Checked && (digimode == 1 || digimode == 2))    // K3 in data rev but sideband reversed
                        radModeK3DATA.ForeColor = Color.IndianRed;
                    else if (radModeK3DATA.Checked && (digimode == 0 || digimode == 3))
                        radModeK3DATA.ForeColor = button_selected_color;
                    // handle yaesu data modes
                    if (yaesu_mode == "9")
                        radModeRTTY.ForeColor = button_selected_color;
                    else if (yaesu_mode == "C")
                        radModePKT.ForeColor = button_selected_color;
                    break;
            }

            radFilter1.Text = rx1_filters[(int)new_mode].GetName(Filter.F1);
            radFilter2.Text = rx1_filters[(int)new_mode].GetName(Filter.F2);
            radFilter3.Text = rx1_filters[(int)new_mode].GetName(Filter.F3);
            radFilter4.Text = rx1_filters[(int)new_mode].GetName(Filter.F4);
            radFilter5.Text = rx1_filters[(int)new_mode].GetName(Filter.F5);
            radFilter6.Text = rx1_filters[(int)new_mode].GetName(Filter.F6);
            radFilter7.Text = rx1_filters[(int)new_mode].GetName(Filter.F7);
            radFilterVAR.Text = rx1_filters[(int)new_mode].GetName(Filter.VAR);

            rx1_dsp_mode = new_mode;

            // Concatenate K3 digimode with the mode string so we can
            // restore them both from the bandstack
            string rigmode = new_mode.ToString();          // plain vanilla first
            if ((k3 || kx3) && (rigmode == "DIGL" || rigmode == "DIGU"))   // K3 data modes
                RigMode = rigmode + digimode.ToString();
            else if (yaesu)                                 // Yaesu all modes
                RigMode = yaesu_mode;
            else
                RigMode = rigmode;

            if (old_mode == DSPMode.FMN)
                chkSquelch.Checked = rx1_squelch_on;

            if (old_mode == DSPMode.FMN || new_mode == DSPMode.FMN)
                ptbSquelch_Scroll(this, EventArgs.Empty);

            SetSpan();
            txtVFOAFreq_LostFocus(this, EventArgs.Empty);

            DoWidthShift(); // mode change
        }

        private void radModeLSB_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeLSB.Checked)
            {
                radModeK3SSB.Text = "LSB";
                radModeK3SSB.Checked = true;
                radModeOLSB.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.LSB);
                if_freq = if_lsb + global_if_offset;
                SetRX1Mode(DSPMode.LSB);
            }
        }

        private void radModeUSB_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeUSB.Checked)
            {
                radModeK3SSB.Text = "USB";
                radModeK3SSB.Checked = true;
                radModeOUSB.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.USB);
                if_freq = if_usb + global_if_offset;
                SetRX1Mode(DSPMode.USB);
            }
        }

        private void radModeCWL_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeCWL.Checked)
            {
                radModeK3CW.Text = "CW";
                radModeK3CW.Checked = true;
                radModeOLCW.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.CWL);
                if_freq = if_cwl + global_if_offset;
                SetRX1Mode(DSPMode.CWL);
            }

        }

        private void radModeCWU_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeCWU.Checked)
            {
                radModeK3CW.Text = "CW-R";
                radModeK3CW.Checked = true;
                radModeOUCW.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.CWU);
                if_freq = if_cwu + global_if_offset;
                SetRX1Mode(DSPMode.CWU);
            }
        }

        private void radModeFMN_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeFMN.Checked)
            {
                radModeK3FM.Checked = true;
                radModeOFM.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.FMN);
                if_freq = if_fm + global_if_offset;
                SetRX1Mode(DSPMode.FMN);
            }
        }

        private void radModeAM_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeAM.Checked)
            {
                radModeK3AM.Checked = true;
                radModeOAM.Checked = true;
                if (yaesu_mode == "5" || yaesu_mode == "D")
                    radModeYAMFM.Checked = true;

                // W1CEG: Update Mode on Rig
                // WU2X: Set IF Freq
                this.hw.setMode(DSPMode.AM);    // set rig to am
                if_freq = if_am + global_if_offset;
                SetRX1Mode(DSPMode.AM);
                radModeSAM.Checked = k3_ams;
            }
        }

        private void radModeSAM_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeSAM.Checked) // rig already in AM
            {
                SetRX1Mode(DSPMode.SAM);
            }
        }

        private void radModeDIGL_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeDIGL.Checked)  // K3 data norm proxy
            {
                radModeK3DATA.Checked = true;
                radModeOFSK.Checked = true;
                radModeK3DATA.ForeColor = button_selected_color;

                // W1CEG: Update Mode on Rig
                this.hw.setMode(DSPMode.DIGL);

                if (digimode == 0 || digimode == 3) // K3 usb digimodes
                {
                    SetRX1Mode(DSPMode.DIGU);
                }
                else    // non-K3 lsb default, K3 lsb digimodes
                {
                    // WU2X: Set IF Freq
                    if (yaesu && (yaesu_mode == "8"))
                        if_freq = if_pktl + global_if_offset;
                    else
                        if_freq = if_fskl + global_if_offset;
                    SetRX1Mode(DSPMode.DIGL);
                }
            }
        }

        private void radModeDIGU_CheckedChanged(object sender, System.EventArgs e)
        {
            if (radModeDIGU.Checked)  // K3 data reverse proxy
            {
                radModeK3DATA.Checked = true;
                radModeK3DATA.ForeColor = Color.IndianRed;

                // W1CEG: Update Mode on Rig
                this.hw.setMode(DSPMode.DIGU);

                if (digimode == 0 || digimode == 3) // inverted K3 'usb' modes
                {
                    SetRX1Mode(DSPMode.DIGL);
                }
                else    // non-K3 usb default, K3 inverted 'lsb' digimodes
                {
                    // WU2X: Set IF Freq
                    if (yaesu && (yaesu_mode == "C"))
                        if_freq = if_pktu + global_if_offset;
                    else
                        if_freq = if_fsku + global_if_offset;
                    SetRX1Mode(DSPMode.DIGU);
                }
            }
        }

        #endregion

        #region K3 Mode Button Events

        void radModeK3SSB_Click(object sender, EventArgs e)
        {
            if (radModeLSB.Checked || radModeUSB.Checked)
            {
                if (radModeK3SSB.Text == "LSB")
                    radModeK3SSB.Text = "USB";
                else
                    radModeK3SSB.Text = "LSB";
                if (k3)
                    this.hw.setSWH("17"); // ALT changes AM/AM-S and vv
                else if (kx3)
                    this.hw.setSWH("14");
            }
            else if (radModeK3SSB.ForeColor == SystemColors.Control && !radModeLSB.Checked && !radModeUSB.Checked)
            {
                if (radModeK3SSB.Text == "LSB")
                    radModeLSB.Checked = true;
                else
                    radModeUSB.Checked = true;
            }
        }

        private void radModeK3CW_Click(object sender, EventArgs e)
        {
            if (radModeCWL.Checked || radModeCWU.Checked)
            {
                if (radModeK3CW.Text == "CW-R")
                    radModeK3CW.Text = "CW";
                else
                    radModeK3CW.Text = "CW-R";
                if (k3)
                    this.hw.setSWH("17"); // ALT changes AM/AM-S and vv
                else if (kx3)
                    this.hw.setSWH("14");
            }
            else if (radModeK3CW.ForeColor == SystemColors.Control && !radModeCWL.Checked && !radModeCWU.Checked)
            {
                if (radModeK3CW.Text == "CW")
                    radModeCWL.Checked = true;
                else
                    radModeCWU.Checked = true;
            }
            K3Form.ClearText();
        }

        private void radModeK3AM_Click(object sender, EventArgs e)
        {
            if (radModeAM.Checked || radModeSAM.Checked)
            {
                if (radModeK3AM.Text == "AM")
                    radModeK3AM.Text = "AM-S";
                else
                    radModeK3AM.Text = "AM";
                if (k3)
                    this.hw.setSWH("17"); // ALT changes AM/AM-S and vv
                else if (kx3)
                    this.hw.setSWH("14");
            }
            else if (radModeK3AM.ForeColor == SystemColors.Control && !radModeAM.Checked && !radModeSAM.Checked)
            {
                if (radModeK3AM.Text == "AM")
                    radModeAM.Checked = true;
                else if (radModeK3AM.Text == "AM-S")
                {
                    radModeAM.Checked = true;
                    radModeSAM.Checked = true;
                }
            }
        }

        private void radModeK3AM_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && (k3 || kx3) && k3_ams)
            {
                radModeK3AM.ContextMenuStrip = contextMenuStripAMS;
            }
            else
            {
                radModeK3AM.ContextMenuStrip = null;
            }
        }

        bool AMSContextMenuStripDisabled = false;
        private void contextMenuStripAMS_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(AMSContextMenuStripDisabled)
            {
                e.Cancel = true;
            }
            return;
        }

        private void toolStripMenuItemAMSusb_Click(object sender, EventArgs e)
        {
            this.hw.setRX1FilterShift(1600);
            toolStripMenuItemAMSlsb.Checked = false;
        }

        private void toolStripMenuItemAMSlsb_Click(object sender, EventArgs e)
        {
            this.hw.setRX1FilterShift(1400);
            toolStripMenuItemAMSusb.Checked = false;
        }

        private void radModeK3FM_Click(object sender, EventArgs e)
        {
            if (radModeFMN.Checked )
            {
                if (radModeK3FM.Text == "FM")
                    radModeK3FM.Text = "FM—";
                else if (radModeK3FM.Text == "FM—")
                    radModeK3FM.Text = "FM+";
                else if (radModeK3FM.Text == "FM+")
                    radModeK3FM.Text = "FM";
                if (k3)
                    this.hw.setSWH("17"); // K3 ALT
                else if (kx3)
                    this.hw.setSWH("14"); // KX3 ALT
                    //radModeFMN.Checked = true;
                    //Thread.Sleep(20);
            }
            else if (radModeK3FM.ForeColor == SystemColors.Control && !radModeFMN.Checked)
            {
                /*if (radModeK3FM.Text == "FM")
                    K3fm = 0;
                else if (radModeK3FM.Text == "FM—")
                    K3fm = 1;
                else if (radModeK3FM.Text == "FM+")
                    K3fm = 2;*/
                radModeFMN.Checked = true;
            }
        }

        private void radModeK3DATA_Click(object sender, EventArgs e)
        {
            if (data_run)
                K3Form.ClearText();
            if (radModeDIGL.Checked && this.control_down) // in data norm
            {
                this.control_down = false;
                radModeDIGU.Checked = true; // set to rev
                this.DigiMode = digimode;
                //this.RX1Filter = rx1_filter;
                //this.hw.getDigiMode();
            }
            else if (radModeDIGU.Checked && this.control_down) // in data rev
            {
                this.control_down = false;
                radModeDIGL.Checked = true; // set to norm
                this.DigiMode = digimode;
                //this.RX1Filter = rx1_filter;
                //this.hw.getDigiMode();
            }
            else if (radModeK3DATA.ForeColor == SystemColors.Control && !radModeDIGL.Checked && !radModeDIGU.Checked) // unset
            {
                radModeDIGL.Checked = true; // set to norm
                this.DigiMode = digimode;
                //this.RX1Filter = rx1_filter;
                //this.hw.getDigiMode();
            }

            else if (radModeK3DATA.Checked)
            {
                if (radModeK3DATA.Text == "DATA  A")
                {
                    this.hw.setDigiMode(1);
                    this.DigiMode = 1;
                    //this.RX1Filter = Filter.F4;
                }
                else if (radModeK3DATA.Text == "AFSK  A")
                {
                    this.hw.setDigiMode(2);
                    this.DigiMode = 2;
                    //this.RX1Filter = Filter.F5;
                }
                else if (radModeK3DATA.Text == "FSK  D")
                {
                    this.hw.setDigiMode(3);
                    this.DigiMode = 3;
                    //this.RX1Filter = Filter.F7;
                }
                else if (radModeK3DATA.Text == "PSK  D")
                {
                    this.hw.setDigiMode(0);
                    this.DigiMode = 0;
                    //this.RX1Filter = Filter.F1;
                }
            }
        }

		#endregion K3 Mode Button Events

        #region Yaesu Mode Buttons

        private void radModeYLSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeYLSB.Checked)
            {
                radModeLSB.Checked = true;
                yaesu_mode = "1";
            }
        }

        private void radModeYUSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeYUSB.Checked)
            {
                radModeUSB.Checked = true;
                yaesu_mode = "2";
            }
        }

        private void radModeYCW_Click(object sender, EventArgs e)
        {
            if (radModeCWL.Checked)
            {
                YaesuMode = "3";
            }
            else if (radModeCWU.Checked)
            {
                YaesuMode = "7";
            }
            else if (radModeYCW.Text == "CWU")
                YaesuMode = "3";
            else if (radModeYCW.Text == "CWL")
                YaesuMode = "7";

        }

        private void radModeYAMFM_Click(object sender, EventArgs e)
        {
            if (radModeAM.Checked)
            {
                YaesuMode = "4";
            }
            else if (radModeFMN.Checked && yaesu_mode != "A")
            {
                YaesuMode = "5";
            }
            else if (radModeYAMFM.Text == "AM" || radModeYAMFM.Text == "SAM")
            {
                if (control_down)
                {
                    YaesuMode = "X"; // use sync AM in NaP3
                    control_down = false;
                }
                else
                    YaesuMode = "5";
            }
            else if (radModeYAMFM.Text == "FM")
            {
                if (yaesu_mode == "A")
                    radModeFMN.Checked = false; // reset 
                YaesuMode = "4";
            }
            else if (radModeYAMFM.Text == "AM-N")
            {
                YaesuMode = "D";
            }
            else if (radModeYAMFM.Text == "FM-N")
            {
                if (yaesu_mode == "A")
                    radModeFMN.Checked = false; // reset 
                YaesuMode = "B";
            }
        }

        private void radModeRTTY_Click(object sender, EventArgs e)
        {
            if (radModeDIGL.Checked && yaesu_mode == "6")
            {
                YaesuMode = "9";
            }
            else if (radModeDIGU.Checked && yaesu_mode == "9")
            {
                YaesuMode = "6";
            }
            else if (radModeRTTY.Text == "RTTY-L")
            {
                YaesuMode = "6";
            }
            else if (radModeRTTY.Text == "RTTY-U")
            {
                YaesuMode = "9";
            }
        }

        private void radModePKT_Click(object sender, EventArgs e)
        {
            if (radModeDIGL.Checked && yaesu_mode == "8")
            {
                YaesuMode = "C";
            }
            else if (radModeDIGU.Checked && yaesu_mode == "C")
            {
                YaesuMode = "A";
            }
            else if (radModeFMN.Checked && yaesu_mode == "A")
            {
                YaesuMode = "8";
            }
            else if (radModePKT.Text == "PKT-L")
            {
                YaesuMode = "8";
            }
            else if (radModePKT.Text == "PKT-U")
            {
                YaesuMode = "C";
            }
            else if (radModePKT.Text == "PKT-FM")
            {
                if (yaesu_mode == "4")
                    radModeFMN.Checked = false;
                YaesuMode = "A";
            }
        }

        #endregion

        #region Orion Mode Button Events

        private void radModeOLSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOLSB.Checked)
                radModeLSB.Checked = true;
        }

        private void radModeOUSB_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOUSB.Checked)
                radModeUSB.Checked = true;
        }

        private void radModeOUCW_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOUCW.Checked)
                radModeCWU.Checked = true;
        }

        private void radModeOLCW_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOLCW.Checked)
                radModeCWL.Checked = true;
        }

        private void radModeOAM_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOAM.Checked)
                radModeAM.Checked = true;
        }

        private void radModeOFM_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOFM.Checked)
                radModeFMN.Checked = true;
        }

        private void radModeOFSK_CheckedChanged(object sender, EventArgs e)
        {
            if (radModeOFSK.Checked)
                radModeDIGL.Checked = true;
        }

        #endregion Orion Mode Button Events

        #region Filter Button Events

        public void SetRX1Filter(Filter new_filter)
		{
			if(rx1_dsp_mode == DSPMode.FIRST || rx1_dsp_mode == DSPMode.LAST) return;

			int low = 0, high = 0;

            switch(rx1_filter)
			{
				case Filter.F1:
					radFilter1.ForeColor = SystemColors.Control;
					break;
				case Filter.F2:
					radFilter2.ForeColor = SystemColors.Control;
					break;
				case Filter.F3:
					radFilter3.ForeColor = SystemColors.Control;
					break;
				case Filter.F4:
					radFilter4.ForeColor = SystemColors.Control;
					break;
				case Filter.F5:
					radFilter5.ForeColor = SystemColors.Control;
					break;
				case Filter.F6:
					radFilter6.ForeColor = SystemColors.Control;
					break;
				case Filter.F7:
					radFilter7.ForeColor = SystemColors.Control;
					break;
				case Filter.VAR:
					radFilterVAR.ForeColor = SystemColors.Control;
                    foreach (Control c in panelFilter.Controls)
                    {
                        if (c.GetType() == typeof(RadioButtonTS))
                        {
                            ((RadioButtonTS)c).ForeColor = SystemColors.Control;
                        }
                    }
                    break;
			}

			rx1_filter = new_filter;
			
			low = rx1_filters[(int)rx1_dsp_mode].GetLow(new_filter);
			high = rx1_filters[(int)rx1_dsp_mode].GetHigh(new_filter);

			switch(new_filter)
			{
                case Filter.F1:
                    radFilter1.ForeColor = button_selected_color;
                    K2Filter = 1;
                    break;
                case Filter.F2:
                    radFilter2.ForeColor = button_selected_color;
                    K2Filter = 2;
                    break;
                case Filter.F3:
                    radFilter3.ForeColor = button_selected_color;
                    K2Filter = 3;
                    break;
                case Filter.F4:
                    radFilter4.ForeColor = button_selected_color;
                    K2Filter = 4;
                    break;
                case Filter.F5:
					radFilter5.ForeColor = button_selected_color;
					break;
				case Filter.F6:
					radFilter6.ForeColor = button_selected_color;
					break;
				case Filter.F7:
					radFilter7.ForeColor = button_selected_color;
					break;
				case Filter.VAR:
					radFilterVAR.ForeColor = button_selected_color;
                    break;
				case Filter.NONE:
                    foreach (Control c in panelFilter.Controls)
					{
						if(c.GetType() == typeof(RadioButtonTS))
						{
							((RadioButtonTS)c).Checked = false;

                            if (c.ForeColor != SystemColors.Control)
                                ((RadioButtonTS)c).ForeColor = Color.Red;
						}
					}
					return;
			}

            int width = Math.Abs(high - low);

            // K3 actual AF/RF bandwidth relationship:
            // WIDTH <= 3 kHz:  RF_BW = 2 * WIDTH
            // WIDTH > 3 kHz:   RF_BW = WIDTH + 3000 Hz

            // keep the K3 below 5kHz max AF bandwidth but
            // allow NaP3 to go wider if user wants to listen to wideband am
            if ((k3 || kx3) && (RX1DSPMode == DSPMode.AM || RX1DSPMode == DSPMode.SAM))
                width = Math.Min(width, 10000) / 2;

            if (!rx1_low_filter_drag && !rx1_high_filter_drag && !rx1_whole_filter_drag)
                this.hw.setRX1FilterWidth(width);   // Use width that does not uncross zero!

            int shift = (high + low) / 2;
            if (k3 || kx3)
            {
                if (rx1_dsp_mode == DSPMode.AM || rx1_dsp_mode == DSPMode.SAM)
                    shift = 1500; // Needs offset!
                else
                    shift = Math.Abs(shift);
            }
            else
                shift = 0; // other filters have zero shift

            if (!rx1_low_filter_drag && !rx1_high_filter_drag && !rx1_whole_filter_drag)
                this.hw.setRX1FilterShift(shift);
 
            // Update the displayed passband
            UpdateRX1Filters(low, high); // setRX1Filter
       }

		private void radFilter1_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter1.Checked)
				SetRX1Filter(Filter.F1);
		}

		private void radFilter2_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter2.Checked)
				SetRX1Filter(Filter.F2);
		}

		private void radFilter3_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter3.Checked)
				SetRX1Filter(Filter.F3);
		}

		private void radFilter4_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter4.Checked)
				SetRX1Filter(Filter.F4);
		}

		private void radFilter5_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter5.Checked)
				SetRX1Filter(Filter.F5);
		}

		private void radFilter6_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter6.Checked)
				SetRX1Filter(Filter.F6);
		}

		private void radFilter7_CheckedChanged(object sender, System.EventArgs e)
		{
			if(radFilter7.Checked)
				SetRX1Filter(Filter.F7);
		}

		private void radFilterVAR_CheckedChanged(object sender, System.EventArgs e)
		{
            if (radFilterVAR.Checked)
            SetRX1Filter(Filter.VAR);
		}

        void radFilter_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && power_on && ((RadioButtonTS)sender).Checked)
                ((RadioButtonTS)sender).ContextMenuStrip = contextMenuStripFilterRX1;
            else
                ((RadioButtonTS)sender).ContextMenuStrip = null;
        }

        private void toolStripMenuItemRX1FilterConfigure_Click(object sender, EventArgs e)
        {
            if (filterRX1Form == null || filterRX1Form.IsDisposed)
                filterRX1Form = new FilterForm(this, rx1_filters);

            filterRX1Form.DSPMode = rx1_dsp_mode;
            filterRX1Form.CurrentFilter = rx1_filter;
            filterRX1Form.Show();
            filterRX1Form.Focus();
        }

        private void toolStripMenuItemRX1FilterReset_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Are you sure you want to reset all RX1 custom filter settings to the default?",
                "Reset Filters?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.No) return;

            InitFilterPresets(rx1_filters);

            radFilter1.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F1);
            radFilter2.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F2);
            radFilter3.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F3);
            radFilter4.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F4);
            radFilter5.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F5);
            radFilter6.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F6);
            radFilter7.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.F7);
            radFilterVAR.Text = rx1_filters[(int)rx1_dsp_mode].GetName(Filter.VAR);
            //RX1Filter = rx1_filter;

            if (filterRX1Form != null && !filterRX1Form.IsDisposed)
            {
                filterRX1Form.DSPMode = rx1_dsp_mode;
            }
        }

        private void toolStripMenuItemChangeGroup_Click(object sender, EventArgs e)
        {
            if (k3)
            {
                K3FilterII = !K3FilterII;
                this.hw.setSWH("59");
            }
            else if (kx3)
            {
                K3FilterII = !K3FilterII;
                this.hw.setSWT("33");
            }
            else if (yaesu)
            {
                YaesuNAR = !yaesu_narrow;
                this.hw.setFilterGroup(YaesuNAR);
            }
        }
	
		#endregion

        #region VFO Button Events
        // ======================================================
		// VFO Button Events
		// ======================================================

        private void chkVFOSplit_CheckedChanged(object sender, System.EventArgs e)
        {
            Display.SplitEnabled = chkVFOSplit.Checked;

            if (chkVFOSplit.Checked)
            {
                chkVFOSplit.ForeColor = button_selected_color;
                grpVFOB.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
                grpVFOB.ForeColor = Color.Red;
                grpVFOA.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
                grpVFOA.ForeColor = SystemColors.ControlLightLight;
                if (PowerOn)
                {
                    txtVFOBFreq.ForeColor = Color.Red;
                    txtVFOBMSD.ForeColor = Color.Red;
                    txtVFOBLSD.ForeColor = small_vfo_color;
                    ShowTX = true;

                    // W1CEG: Set Split on Rig
                    if (!(e is RigCATEventArgs))
                        this.hw.setSplit(true);
                }
            }
            else
            {
                chkVFOSplit.ForeColor = SystemColors.Control;
                grpVFOB.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
                grpVFOB.ForeColor = SystemColors.ControlLightLight;
                grpVFOA.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold);
                grpVFOA.ForeColor = Color.Red;
                if (PowerOn)
                {
                    if (chkEnableSubRX.Checked)
                    {
                        txtVFOBFreq.ForeColor = vfo_text_light_color;
                        txtVFOBMSD.ForeColor = vfo_text_light_color;
                        txtVFOBLSD.ForeColor = small_vfo_color;
                    }
                    else
                    {
                        txtVFOBFreq.ForeColor = vfo_text_dark_color;
                        txtVFOBMSD.ForeColor = vfo_text_dark_color;
                        txtVFOBLSD.ForeColor = vfo_text_dark_color;
                    }
                    ShowTX = false;

                    // W1CEG: Set Split on Rig
                    if (!(e is RigCATEventArgs))
                        this.hw.setSplit(false);
                }
                if (current_click_tune_mode == ClickTuneMode.VFOB && !chkEnableSubRX.Checked)
                    CurrentClickTuneMode = ClickTuneMode.VFOA;
            }
        }

		private void btnVFOSwap_Click(object sender, System.EventArgs e)
		{
			string temp = txtVFOAFreq.Text;
        
			txtVFOAFreq.Text = txtVFOBFreq.Text;
			txtVFOBFreq.Text = temp;
			txtVFOAFreq_LostFocus(this, EventArgs.Empty);
			txtVFOBFreq_LostFocus(this, EventArgs.Empty);
            //state = WBIR_State.RestartAdapt;
        }

		private void btnVFOAtoB_Click(object sender, System.EventArgs e)
		{
			txtVFOBFreq.Text = txtVFOAFreq.Text;
			txtVFOBFreq_LostFocus(this, EventArgs.Empty);
		}

        private void btnZeroBeat_Click(object sender, System.EventArgs e)
        {
            int peak_hz = FindPeakFreqInPassband();
            if (peak_hz == -1)
            {
                return; // find peak croaked - bail
            }
            // Debug.WriteLine("peak: " + peak_hz);
            int delta_hz = 0;
            int center_hz = 0;
            // if we're in CW mode, zero beat to CWPitch, provided it is in the passband
            switch (rx1_dsp_mode)
            {
                case DSPMode.CWL:
                case DSPMode.CWU:
                case DSPMode.USB:
                case DSPMode.LSB:
                    int local_pitch = CWPitch;
                    if (rx1_dsp_mode == DSPMode.CWL || rx1_dsp_mode == DSPMode.LSB)
                    {
                        local_pitch = -local_pitch;
                    }
                    // is cwoffset in passband?
                    if (local_pitch >= rx1_filter_low &&
                        local_pitch <= rx1_filter_high)
                    {
                        delta_hz = peak_hz - local_pitch;
                        // Debug.WriteLine("delta(cw): " + delta_hz);
                    }
                    else
                    {
                        // if we get here and delta_hz is still 0, the current
                        // CW pitch is not within the passband.
                        // Put strongest peak @ center of passband
                        center_hz = (rx1_filter_high + rx1_filter_low) / 2;
                        delta_hz = peak_hz - center_hz;
                    }
                    break;
                case DSPMode.DIGL:
                    local_pitch = -digl_click_tune_offset;
                    if (local_pitch >= rx1_filter_low &&
                        local_pitch <= rx1_filter_high)
                    {
                        delta_hz = peak_hz - local_pitch;
                    }
                    else
                    {
                        // if we get here and delta_hz is still 0, the current
                        // pitch is not within the passband.
                        // Put strongest peak @ center of passband
                        if (digimode == 1 || digimode == 2)
                            center_hz = (rx1_filter_high + rx1_filter_low) / 2 + 85;
                        else
                            center_hz = (rx1_filter_high + rx1_filter_low) / 2;
                        delta_hz = peak_hz - center_hz;
                    }
                    break;
                case DSPMode.DIGU:
                    local_pitch = digu_click_tune_offset;
                    if (local_pitch >= rx1_filter_low &&
                        local_pitch <= rx1_filter_high)
                    {
                        delta_hz = peak_hz - local_pitch;
                    }
                    else
                    {
                        // if we get here and delta_hz is still 0, the current
                        // pitch is not within the passband.
                        // Put strongest peak @ center of passband
                        if (digimode == 1 || digimode == 2)
                            center_hz = (rx1_filter_high + rx1_filter_low) / 2 - 85;
                        else
                            center_hz = (rx1_filter_high + rx1_filter_low) / 2;
                        delta_hz = peak_hz - center_hz;
                    }
                    break;
                case DSPMode.AM:
                case DSPMode.SAM:
                case DSPMode.FMN:
                    delta_hz = peak_hz;
                    break;
            }

            VFOAFreq += delta_hz * 1e-6;
        }

        unsafe private int FindPeakFreqInPassband()
        {
            // convert hz to buckets in the averaging data
            int lo_cut_hz = rx1_filter_low;
            int hi_cut_hz = rx1_filter_high;
            double hz_per_bucket = sample_rate / (double)Display.BUFFER_SIZE;
            int zero_hz_bucket = Display.BUFFER_SIZE / 2;
            int lo_bucket = (int)(lo_cut_hz / hz_per_bucket) + zero_hz_bucket;
            int hi_bucket = (int)(hi_cut_hz / hz_per_bucket) + zero_hz_bucket;

            //~~~~ 
            float max_val = float.MinValue;
            int max_bucket = 0;

            float[] spectrum_data;

            // reuse the existing display data if there is any
            switch (Display.CurrentDisplayMode)
            {
                case DisplayMode.PANADAPTER:
                case DisplayMode.HISTOGRAM:
                case DisplayMode.SPECTRUM:
                case DisplayMode.WATERFALL:
                case DisplayMode.PANAFALL:
                case DisplayMode.PANASCOPE:
                    if (chkDisplayAVG.Checked)
                    {
                        spectrum_data = Display.rx1_average_buffer;
                    }
                    else
                    {
                        spectrum_data = Display.current_display_data;
                    }
                    break;

                // no specturm data - go get some 
                default:
                    spectrum_data = new float[Display.BUFFER_SIZE];
                    if (spectrum_data == null)
                    {
                        return -1; // bail out - not buffer 
                    }
                    fixed (float* ptr = &(spectrum_data[0]))
                        DttSP.GetSpectrum(0, ptr);
                    break;
            }

            for (int i = lo_bucket; i <= hi_bucket; i++)
            {
                if (spectrum_data[i] > max_val)
                {
                    max_bucket = i;
                    max_val = spectrum_data[i];
                }
            }
            int peak_hz = (int)((max_bucket - zero_hz_bucket) * hz_per_bucket);
            return peak_hz;
        }

		#endregion

		#region DSP Button Events

		private void chkANF_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkANF.Checked) 
                chkANF.ForeColor = button_selected_color;
			else chkANF.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).AutoNotchFilter = chkANF.Checked;
			radio.GetDSPRX(0, 1).AutoNotchFilter = chkANF.Checked;
		}

		private void chkNR_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkNR.Checked) chkNR.ForeColor = button_selected_color;
			else chkNR.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).NoiseReduction = chkNR.Checked;
			radio.GetDSPRX(0, 1).NoiseReduction = chkNR.Checked;
		}

		private void chkNB_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkNB.Checked) chkNB.ForeColor = button_selected_color;
			else chkNB.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).NBOn = chkNB.Checked;
			radio.GetDSPRX(0, 1).NBOn = chkNB.Checked;
		}

		private void chkDSPNB2_CheckedChanged(object sender, System.EventArgs e)
		{
			if(chkDSPNB2.Checked) chkDSPNB2.ForeColor = button_selected_color;
			else chkDSPNB2.ForeColor = SystemColors.Control;
			radio.GetDSPRX(0, 0).SDROM = chkDSPNB2.Checked;
			radio.GetDSPRX(0, 1).SDROM = chkDSPNB2.Checked;
		}

		#endregion

		#region Memory Events
		// ======================================================
		// Memory Events
		// ======================================================

        /*public void RecallMemory(MemoryRecord record)
        {
            VFOAFreq = record.RXFreq;
            TXFreq = record.TXFreq;
            ModeTranslate = record.RigMode;
            RX1Filter = record.RXFilter;
            if (record.RXFilter == Filter.VAR)
                UpdateRX1Filters(record.RXFilterLow, record.RXFilterHigh);
            TuneStepIndex = TuneStepLookup(record.TuneStep);
            VFOSplit = record.Split;
            RX1AGCMode = record.AGCMode;
            RF = record.AGCT;
        }*/

		#endregion

        #region DataText

        public bool data_run = false;
        private void menuDataText_Click(object sender, EventArgs e)
        {
            if (!(rx1_dsp_mode == DSPMode.DIGL || rx1_dsp_mode == DSPMode.DIGU || rx1_dsp_mode == DSPMode.CWL ||
                rx1_dsp_mode == DSPMode.CWU))
                return;
            data_run = !data_run;
            DataIn(data_run);
            if (data_run)
            {
                K3Form = new K3Form(this);
                K3Form.Show();
                K3Form.Focus();
            }
        }

        public void DataIn(bool run)
        {
            if (!run)
            {
                data_run = false;
                if (K3Form != null)		// make sure Setup form is deallocated
                    K3Form.Dispose();
                this.Focus();
            }
        }

        public void RX_Text(char[] data)
        {
            this.K3Form.RX_Text = data;
        }

        public void TXdata(string tx_text)
        {
            this.hw.SendText(tx_text);
        }

        #endregion DataText

        #region Sub RX Events

		private void chkEnableSubRX_CheckedChanged(object sender, System.EventArgs e)
		{
			radio.GetDSPRX(0, 1).Active = chkEnableSubRX.Checked;
            // enable KX3 dual watch, KRX3 handled from K3
            if (kx3 || k3)
                this.hw.setSubOn(chkEnableSubRX.Checked);

            if (chkEnableSubRX.Checked)
			{
				chkEnableSubRX.ForeColor = button_selected_color;
				if(PowerOn)
				{
					txtVFOBFreq_LostFocus(this, EventArgs.Empty);
					txtVFOBFreq.ForeColor = vfo_text_light_color;
					txtVFOBMSD.ForeColor = vfo_text_light_color;
					txtVFOBLSD.ForeColor = small_vfo_color;
				}
				radio.GetDSPRX(0, 1).SetRXFilter(
					radio.GetDSPRX(0, 0).RXFilterLow,
					radio.GetDSPRX(0, 0).RXFilterHigh);

                radio.GetDSPRX(0, 0).Pan = 0.0f;
                radio.GetDSPRX(0, 1).Pan = 1.0f;
                ptbSubRXGain_Scroll(this, EventArgs.Empty);
            }
			else
			{
				radio.GetDSPRX(0, 0).Pan = 0.5f;
                Audio.SubRXVolume = Audio.MainRXVolume;
				chkEnableSubRX.ForeColor = SystemColors.Control;

                if (chkVFOSplit.Checked) chkVFOSplit_CheckedChanged(this, EventArgs.Empty);
				else
				{
					txtVFOBFreq.ForeColor = vfo_text_dark_color;
					txtVFOBMSD.ForeColor = vfo_text_dark_color;
					txtVFOBLSD.ForeColor = vfo_text_dark_color;
				}

                if(current_click_tune_mode == ClickTuneMode.VFOB && !VFOSplit)
					CurrentClickTuneMode = ClickTuneMode.VFOA;
			}
			Display.SubRX1Enabled = chkEnableSubRX.Checked;
		}

        private void ptbMainRXGain_Scroll(object sender, System.EventArgs e)
        {
            lblAFMain.Text = "RX A:  " + ptbMainRXGain.Value.ToString();

            if (chkMUT.Checked)
            {
                Audio.MainRXVolume = 0.0;
                goto end;
            }
            if (!chkEnableSubRX.Checked)
            {
                Audio.SubRXVolume = ptbMainRXGain.Value / 100.0;
                Audio.MainRXVolume = ptbMainRXGain.Value / 100.0;
            }
            else
                Audio.MainRXVolume = ptbMainRXGain.Value / 100.0;
        end:
            if (ptbMainRXGain.Focused) btnHidden.Focus();
        }

        private void ptbSubRXGain_Scroll(object sender, System.EventArgs e)
        {
            lblAFSub.Text = "RX B:  " + ptbSubRXGain.Value.ToString();

            if (chkMUT.Checked)
            {
                Audio.SubRXVolume = 0.0;
                goto end;
            }
            if (!chkEnableSubRX.Checked)
                Audio.SubRXVolume = ptbMainRXGain.Value / 100.0;
            else
                Audio.SubRXVolume = ptbSubRXGain.Value / 100.0;
        end:
            if (ptbSubRXGain.Focused) btnHidden.Focus();
        }

		#endregion

        #region Console Handling

		protected override void WndProc(ref Message m) 
		{ 
			const int WM_QUERYENDSESSION = 0x0011; 
			// Listen for operating system messages. 

			if(m.Msg == WM_QUERYENDSESSION) 
			{
				PowerOn = false;
				this.Close();
			}
			else base.WndProc(ref m); 
		}

		private static Console theConsole = null;
		public static Console getConsole()
		{
			return theConsole;
		}

		public void GrabConsoleSizeBasis()
		{
			console_basis_size = this.Size;

            gr_display_size_basis = this.panelDisplay.Size;
			pic_display_size_basis = this.picDisplay.Size;

			gr_VFOA_basis_location = this.grpVFOA.Location;
			gr_VFOB_basis_location = this.grpVFOB.Location;
			gr_Multimeter_basis_location = this.grpMultimeter.Location;

            gr_Span_basis_location = this.panelSpan.Location;
            gr_BandHF_basis_location = this.panelBandHF.Location;
			gr_Mode_basis_location = this.panelMode.Location;
            gr_Filter_basis_location = this.panelFilter.Location;               // f5vnb
			gr_SDR_basis_location = this.panelSDR.Location;

            chk_enable_subrx_basis = this.chkEnableSubRX.Location;
            chk_vfo_split_basis = this.chkVFOSplit.Location;
            btn_vfo_swap_basis = this.btnVFOSwap.Location;
            btn_vfoatob_basis = this.btnVFOAtoB.Location;
            btn_zero_beat_basis = btnZeroBeat.Location;

            chk_display_avg_basis = this.chkDisplayAVG.Location;                // f5vnb
            combo_display_mode_basis = this.comboDisplayMode.Location;          // f5vnb
            chk_display_peak_basis = this.chkDisplayPeak.Location;              // f5vnb
            chk_display_fixed_basis = this.chkDisplayFixed.Location;            // f5vnb
			ptb_span_basis = this.ptbSpan.Location;                             // f5vnb
			ptb_span_size_basis = this.ptbSpan.Size;
			btn_display_pan_center_basis = this.btnDisplayPanCenter.Location;
			txt_display_peak_freq_basis = this.txtDisplayPeakFreq.Location;
			txt_display_peak_power_basis =this.txtDisplayPeakPower.Location;
			txt_display_peak_offset_basis = this.txtDisplayPeakOffset.Location;

			txt_display_peak_freq_basis = this.txtDisplayPeakFreq.Location;     // f5vnb
			txt_display_peak_power_basis =this.txtDisplayPeakPower.Location;    // f5vnb
			txt_display_peak_offset_basis = this.txtDisplayPeakOffset.Location; // f5vnb
			textbox1_size_basis = this.textBox1.Size;
			textbox1_basis = this.textBox1.Location;
			txt_display_cursor_freq_basis = this.txtDisplayCursorFreq.Location;
			txt_display_cursor_power_basis = this.txtDisplayCursorPower.Location;
			txt_display_cursor_offset_basis = this.txtDisplayCursorOffset.Location;

			// :W1CEG:
			gr_multi_meter_size_basis = this.grpMultimeter.Size;
			pic_multi_meter_digital_basis = this.picMultiMeterDigital.Location;
			gr_display_basis = this.panelDisplay.Location;
			pic_display_basis = this.picDisplay.Location;
            gr_Span_basis_size = panelSpan.Size;
			gr_BandHF_basis_size = panelBandHF.Size;
			gr_Mode_basis_size = panelMode.Size;
            gr_Filter_basis_size = panelFilter.Size;
            
			rad_bandgen_basis = radBandGEN.Location;
			rad_band160_basis = radBand160.Location;
			rad_band80_basis = radBand80.Location;
			rad_band60_basis = radBand60.Location;
			rad_band40_basis = radBand40.Location;
			rad_band30_basis = radBand30.Location;
			rad_band20_basis = radBand20.Location;
			rad_band17_basis = radBand17.Location;
			rad_band15_basis = radBand15.Location;
			rad_band12_basis = radBand12.Location;
			rad_band10_basis = radBand10.Location;
			rad_band6_basis = radBand6.Location;
			rad_band2_basis = radBand2.Location;
			rad_mode_lsb_basis = radModeLSB.Location;
			rad_mode_usb_basis = radModeUSB.Location;
			rad_mode_cwl_basis = radModeCWL.Location;
			rad_mode_cwu_basis = radModeCWU.Location;
			rad_mode_fmn_basis = radModeFMN.Location;
			rad_mode_am_basis = radModeAM.Location;
			rad_mode_sam_basis = radModeSAM.Location;
			rad_mode_digl_basis = radModeDIGL.Location;
			rad_mode_digu_basis = radModeDIGU.Location;
            rad_filter1_basis = radFilter1.Location;        // f5vnb
            rad_filter2_basis = radFilter2.Location;        // f5vnb
            rad_filter3_basis = radFilter3.Location;        // f5vnb
            rad_filter4_basis = radFilter4.Location;        // f5vnb
            rad_filter5_basis = radFilter5.Location;        // f5vnb
            rad_filter6_basis = radFilter6.Location;        // f5vnb
            rad_filter7_basis = radFilter7.Location;        // f5vnb
            rad_filterVAR_basis = radFilterVAR.Location;  // f5vnb
		}

        int dpi = 0;
        SizeF base_size = new SizeF(0, 0);
        bool dpi_resize_done = false;
        //bool set_min_size = false;
        private void Console_Resize(object sender, System.EventArgs e)
        {
            // When window state changes
            if (this.WindowState == FormWindowState.Minimized)
                return;

            if (dpi == 0)
                dpi = (int)picDisplay.CreateGraphics().DpiX;
            if (dpi > 96 && !dpi_resize_done)
            {
                if (base_size.Width == 0)
                    base_size = this.AutoScaleDimensions;

                if (this.AutoScaleDimensions != base_size)
                    dpi_resize_done = true;
                else return;
            }

            int h_delta = this.Width - console_basis_size.Width;
            int v_delta = Math.Max(this.Height - console_basis_size.Height, 0);
            ResizeConsole(h_delta, v_delta);
        }

        private void ResizeConsole(int h_delta, int v_delta)		//k6jca 1/15/08
		{
			// This routine captures the size and location parameters *after* windows
			// has resized the image, (if the video is set for "120 dpi" in lieu of the
			// normal 96 dpi).  These will be used as the "basis" for all new size calcs.
		
			if ((h_delta == 0) && (v_delta == 0) && (previous_delta == 0)) 
			{
				// do nothing - this only occurs for my first call to Resize with both deltas zero during init
				// and at that time windows hasn't resized the display if in 120 dpi mode.
				// Use the "previous_delta" variable to ensure that if we *reduce* size back
				// to original, we do the calcs for that, too (previous_delta won't be 0 in that case);
			}
			else
			{
                //this.Size = new Size (console_basis_size.Width + h_delta,console_basis_size.Height + v_delta);
				//this.Width = console_basis_size.Width + h_delta;
				//this.Height = console_basis_size.Height + v_delta;


				panelDisplay.Size = new Size(gr_display_size_basis.Width + h_delta, gr_display_size_basis.Height + v_delta);
				picDisplay.Size = new Size(pic_display_size_basis.Width + h_delta, pic_display_size_basis.Height + v_delta);
				grpVFOA.Location = new Point(gr_VFOA_basis_location.X + h_delta/2, gr_VFOA_basis_location.Y);
                grpVFOB.Location = new Point(gr_VFOB_basis_location.X + h_delta/2, gr_VFOB_basis_location.Y);
                grpMultimeter.Location = new Point(gr_Multimeter_basis_location.X + h_delta/2, gr_Multimeter_basis_location.Y);

                panelSpan.Location = new Point(gr_Span_basis_location.X, gr_Span_basis_location.Y + v_delta);
                panelSpan.Size = new Size(gr_Span_basis_size.Width + h_delta, gr_Span_basis_size.Height);

                chkEnableSubRX.Location = new Point(chk_enable_subrx_basis.X + h_delta / 2, chk_enable_subrx_basis.Y);
                chkVFOSplit.Location = new Point(chk_vfo_split_basis.X + h_delta / 2, chk_vfo_split_basis.Y);
                btnVFOSwap.Location = new Point(btn_vfo_swap_basis.X + h_delta / 2, btn_vfo_swap_basis.Y);
                btnVFOAtoB.Location = new Point(btn_vfoatob_basis.X + h_delta / 2, btn_vfoatob_basis.Y);
                btnZeroBeat.Location = new Point(btn_zero_beat_basis.X + h_delta / 2, btn_zero_beat_basis.Y);

                chkDisplayAVG.Location = new Point(chk_display_avg_basis.X + h_delta / 2, chk_display_avg_basis.Y);
                comboDisplayMode.Location = new Point(combo_display_mode_basis.X + h_delta / 2, combo_display_mode_basis.Y);
                chkDisplayPeak.Location = new Point(chk_display_peak_basis.X + h_delta / 2, chk_display_peak_basis.Y);
                chkDisplayFixed.Location = new Point(chk_display_fixed_basis.X + h_delta / 2, chk_display_fixed_basis.Y);
                ptbSpan.Size = new Size(ptb_span_size_basis.Width + h_delta/2, ptb_span_size_basis.Height);
                ptbSpan.Location = new Point(ptb_span_basis.X + h_delta/2, ptb_span_basis.Y);
                btnDisplayPanCenter.Location = new Point(btn_display_pan_center_basis.X + h_delta, btn_display_pan_center_basis.Y);

                panelBandHF.Location = new Point(gr_BandHF_basis_location.X + h_delta / 2, gr_BandHF_basis_location.Y + v_delta);
                panelMode.Location = panelModeK3.Location = panelModeY.Location = panelModeOrion.Location =
                    new Point(gr_Mode_basis_location.X + h_delta / 2, gr_Mode_basis_location.Y + v_delta);
                panelFilter.Location = new Point(gr_Filter_basis_location.X + h_delta / 2, gr_Filter_basis_location.Y + v_delta);
                panelSDR.Location = new Point(gr_SDR_basis_location.X + h_delta / 2, gr_SDR_basis_location.Y + v_delta);
                // :NOTE: Force update on span control
                ptbSpan.Value = ptbSpan.Value;
                ptbSpan_Scroll(this, EventArgs.Empty);
               
            }
			previous_delta = h_delta+v_delta; //we'll check this next time through...
            this.PositionControls();
		}

		public int HDelta
		{
			get { return h_delta; }
			set	
			{ 
				h_delta = value;
				ResizeConsole(h_delta,v_delta);
			}
		}

		public int VDelta
		{
			get { return v_delta; }
			set	
			{ 
				v_delta = value; 
				ResizeConsole(h_delta,v_delta);
			}
		}

        public void updateConsoleTitle()
        {
            // W1CEG: Add Rig Name to Title.
            if (this.hw == null)
                return;

            string rigName = this.hw.getRigName();

            if (rigName == null || rigName.Length <= 0)
                return;

            int index = this.Text.IndexOf(" - ");

            if (index < 0)
                return;

            index += 2;
            int index2 = this.Text.IndexOf("- v", index);

            if (index2 < index)
                this.Text = this.Text.Insert(index, ' ' + rigName + " -");
            else
                this.Text = this.Text.Substring(0, index + 1) + rigName + ' ' +
                    this.Text.Substring(index2, this.Text.Length - index2);
        }

        private bool consoleClosing = false;
        public bool ConsoleClosing
        {
            get { return this.consoleClosing; }
        }

        private void Console_LocationChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                this.collapsedTop = this.Top;
                Common.ForceFormOnScreen(this);
            }
        }

        #endregion Console Handling

        #region WU2X:
        /////////////////////////////////////////////////////////
        // Intermediate Frequency by mode - from setup if menu //
        /////////////////////////////////////////////////////////

        private double global_if_offset = 0.0;
        public double globalIFOffset
        {
            get { return global_if_offset; }
            set
            {
                global_if_offset = value;
                switch (rx1_dsp_mode)
                {
                    case DSPMode.LSB:
                        radModeLSB_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.USB:
                        radModeUSB_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.DIGL:
                        radModeDIGL_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.CWL:
                        radModeCWL_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.DIGU:
                        radModeDIGU_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.CWU:
                        radModeCWU_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.AM:
                        radModeAM_CheckedChanged(this, EventArgs.Empty);
                        break;                      
                    case DSPMode.SAM:
                        radModeSAM_CheckedChanged(this, EventArgs.Empty);
                        break;
                    case DSPMode.FMN:
                        radModeFMN_CheckedChanged(this, EventArgs.Empty);
                        break;
                }
            }
        }
		
		private double if_lsb = 0.0;
        public double IFLSB
        {
            get { return if_lsb; }
            set
            {
                if_lsb = value;
                radModeLSB_CheckedChanged(this, EventArgs.Empty); 
            }
        }

        private double if_usb = 0.0;
        public double IFUSB
        {
            get { return if_usb; }
            set
            {
                if_usb = value;
                radModeUSB_CheckedChanged(this, EventArgs.Empty); 
            }
        }

        private double if_cwl = 0.0;
        public double IFCWL
        {
            get { return if_cwl; }
            set
            {
                if_cwl = value;
                radModeCWL_CheckedChanged(this, EventArgs.Empty); 
            }
        }

		private double if_cwu = 0.0;
		public double IFCWU
		{
			get { return if_cwu; }
			set
			{
				if_cwu = value;
				radModeCWU_CheckedChanged(this, EventArgs.Empty);
			}
		}

		private double if_am = 0.0;
        public double IFAM
        {
            get { return if_am; }
            set
            {
                if_am = value;
                radModeAM_CheckedChanged(this, EventArgs.Empty); 
            }
        }

		private double if_fm = 0.0;
        public double IFFM
        {
            get { return if_fm; }
            set
            {
                if_fm = value;
                radModeFMN_CheckedChanged(this, EventArgs.Empty);
            }
        }

		private double if_fskl = 0.0;
		public double IFFSKL
		{
			get { return if_fskl; }
			set
			{
				if_fskl = value;
				radModeDIGL_CheckedChanged(this, EventArgs.Empty);
			}
		}

		private double if_fsku = 0.0;
		public double IFFSKU
		{
			get { return if_fsku; }
			set
			{
				if_fsku = value;
				radModeDIGU_CheckedChanged(this, EventArgs.Empty);
			}
		}

		private double if_pktl = 0.0;
		public double IFPKTL
		{
			get { return if_pktl; }
			set
			{
				if_pktl = value;
				radModeDIGL_CheckedChanged(this, EventArgs.Empty);
			}
		}

		private double if_pktu = 0.0;
		public double IFPKTU
		{
			get { return if_pktu; }
			set
			{
				if_pktu = value;
				radModeDIGU_CheckedChanged(this, EventArgs.Empty);
			}
		}

		private bool swap_iq = false;
        public bool SWAPIQ  // K3 flag for local oscillator side change
        {
            get { return swap_iq; }
            set
            {
                swap_iq = value;
                if (!swap_iq)
                {
                    DttSP.SwapIQChannels(0); // Turn Off Swap I/Q
                    swap_iq_cache = false;
                }
                else
                {
                    txtVFOAFreq_LostFocus(this, EventArgs.Empty);
                }
            }
        }

        private double swap_iq_freq = 0.0;
        public double SwapIQFreq
        {
            get { return swap_iq_freq; }
            set
            {
                swap_iq_freq = value;
                txtVFOAFreq_LostFocus(this, EventArgs.Empty);
            }
        }

        #endregion WU2X:

        #region W1CEG:
        /////////////////////////////////////////////////////////
		// Rig Connection                                      //
		/////////////////////////////////////////////////////////

		public string RigType
		{
			get { return this.hw.RigType; }
			set { this.hw.RigType = value; }
		}

		public int RigCOMPort
		{
			get { return this.hw.COMPort; }
			set { this.hw.COMPort = value; }
		}

		public StopBits RigCOMStopBits
		{
			get { return this.hw.COMStopBits; }
			set { this.hw.COMStopBits = value; }
		}

		public int RigCOMBaudRate
		{
			get { return this.hw.COMBaudRate; }
			set { this.hw.COMBaudRate = value; }
		}

		/////////////////////////////////////////////////////////
		// Rig Poll Timing                                     //
		/////////////////////////////////////////////////////////

		public int RigPollingInterval
		{
			get { return this.hw.RigPollingInterval; }
			set { this.hw.RigPollingInterval = value; }
		}

		public int RigTuningPollingInterval
		{
			get { return this.hw.RigTuningPollingInterval; }
			set { this.hw.RigTuningPollingInterval = value; }
		}

		public int RigTuningCATInterval
		{
			get { return this.hw.RigTuningCATInterval; }
			set { this.hw.RigTuningCATInterval = value; }
		}

		public int RigPollingLockoutTime
		{
			get { return this.hw.RigPollingLockoutTime; }
			set { this.hw.RigPollingLockoutTime = value; }
		}

		/////////////////////////////////////////////////////////
		// Optional Rig Poll Information                       //
		/////////////////////////////////////////////////////////

		public bool RigPollVFOB
		{
			get { return this.hw.RigPollVFOB; }
			set { this.hw.RigPollVFOB = value; }
		}

		public bool RigPollIFFreq
		{
			get { return this.hw.RigPollIFFreq; }
			set { this.hw.RigPollIFFreq = value; }
		}

		public bool RigPollFilterWidth
		{
			get { return this.hw.RigPollFilterWidth; }
			set { this.hw.RigPollFilterWidth = value; }
        }

		public bool RigPollFilterShift
		{
			get { return this.hw.RigPollFilterShift; }
			set { this.hw.RigPollFilterShift = value; }
        }

        #endregion W1CEG:

        #region Collapsible Display

        // W1CEG:  Start
///////////////////////////////////////////////////////////////////////////////
// Collapsible Display                                                        //
///////////////////////////////////////////////////////////////////////////////

        private int collapsedTop = 0;
        private int collapsedWidth = 0;
        private int collapsedHeight = 0;

		private bool collapsedDisplay = false;
		public bool CollapsedDisplay
		{
			get { return this.collapsedDisplay;  }
            set { this.collapsedDisplay = value; }
		}

		private bool showTopControls = false;
		public bool ShowTopControls
		{
			set {
                    save_top = this.showTopControls = value;
                    this.mnuShowTopControls.Checked = value;
                }
		}

		private bool showSpanControls = false;
		public bool ShowSpanControls
		{
			set
            {
                save_span = this.showSpanControls = value;
                this.mnuShowSpanControls.Checked = value;
            }
		}

		private bool showBandControls = false;
		public bool ShowBandControls
		{
			get { return this.showBandControls; }
            set
            {
                save_band = this.showBandControls = value;
                this.mnuShowBandControls.Checked = value;
            }
		}

		private bool showModeControls = false;
		public bool ShowModeControls
		{
			set {
                    save_mode = this.showModeControls = value;
                    this.mnuShowModeControls.Checked = value;
                }
		}

		private bool showFilterControls = false;
		public bool ShowFilterControls
		{
			set
            {
                save_filter = this.showFilterControls = value;
                this.mnuShowFilterControls.Checked = value;
            }
		}

		private bool showSDRControls = false;
		public bool ShowSDRControls
		{
			set
            {
                save_sdr = this.showSDRControls = value;
                this.mnuShowSDRControls.Checked = value;
            }
		}

		public void ConfigureDisplay()
		{
            //if (this.WindowState == FormWindowState.Maximized)
            //    return;

            this.Top = this.collapsedTop;
            this.Width = this.collapsedWidth;

            int minWidth = 800;
			int minHeight = 200;
            //int minWidth = 896;
			//int minHeight = 246;

            if (this.showTopControls)
            {
                minWidth = Math.Max(minWidth, console_basis_size.Width);
                minHeight += grpVFOA.Height + 5;
            }
            
            if (this.showSpanControls)
            {
                minWidth = Math.Max(minWidth, console_basis_size.Width);
                minHeight += 5 + panelSpan.Height;
            }

            if (this.showBandControls)
            {
                minWidth = Math.Max(minWidth, panelBandHF.Width + this.Width - this.ClientSize.Width);
                minHeight += 5 + panelBandHF.Height;
            }

            if (this.showModeControls)
            {
                minWidth = Math.Max(minWidth, panelMode.Width + this.Width - this.ClientSize.Width);
                minHeight += 5 + panelMode.Height;
            }

            if (this.showFilterControls)
            {
                minWidth = Math.Max(minWidth, panelFilter.Width + this.Width - this.ClientSize.Width);
                minHeight += 5 + panelFilter.Height;
            }

            if (this.showSDRControls)
            {
                minWidth = Math.Max(minWidth, panelSDR.Width + this.Width - this.ClientSize.Width);
                minHeight += 5 + panelSDR.Height;
            }

			this.MinimumSize = new Size(minWidth, minHeight);

			this.PositionControls();

            this.Size = new Size(collapsedWidth,
				collapsedHeight);

            this.Focus();   // F5VNB: because first collapse loses it
        }

		private void PositionControls()
		{
			int top = 0;
			int h_delta = this.Width - console_basis_size.Width;
			int v_delta = Math.Max(this.Height - console_basis_size.Height,0);
            Rectangle screen = Screen.GetBounds(this);

			if (this.showTopControls)
			{
                grpVFOA.Show();
                grpVFOB.Show();
				grpMultimeter.Show();
                top = gr_VFOA_basis_location.Y + grpVFOA.Size.Height + 5;
                grpVFOA.Location = new Point(gr_VFOA_basis_location.X + h_delta/2, gr_VFOA_basis_location.Y);
                grpMultimeter.Location = new Point(gr_Multimeter_basis_location.X + h_delta/2, gr_Multimeter_basis_location.Y);
                grpVFOB.Location = new Point(gr_VFOB_basis_location.X + h_delta/2, gr_VFOB_basis_location.Y);
			}
			else
			{
                grpVFOA.Hide();
                grpVFOB.Hide();
				grpMultimeter.Hide();
			}

			panelDisplay.Location = new Point(0, top);
			int height = this.ClientSize.Height - top;

            if (this.showSpanControls)
                height -= panelSpan.Height;
 
			if (this.showBandControls)
				height -= panelBandHF.Height;

			if (this.showModeControls)
				height -= panelMode.Height;

			if (this.showFilterControls)
                height -= panelFilter.Height;

			if (this.showSDRControls)
                height -= panelSDR.Height;

			panelDisplay.Size = new Size(this.ClientSize.Width, height);
			
			picDisplay.Location = new Point(0, 0);
            picDisplay.Size = new Size(panelDisplay.Size.Width, panelDisplay.Size.Height - textbox1_size_basis.Height);

            top = picDisplay.Location.Y + picDisplay.Height;
            txtDisplayCursorOffset.Location = new Point(picDisplay.Location.X, top);
			txtDisplayCursorPower.Location = new Point(txtDisplayCursorOffset.Location.X + txtDisplayCursorOffset.Width, top);
			txtDisplayCursorFreq.Location = new Point(txtDisplayCursorPower.Location.X + txtDisplayCursorPower.Width, top);
			textBox1.Location = new Point(txtDisplayCursorFreq.Location.X + txtDisplayCursorFreq.Width, top);
			textBox1.Size = new Size(picDisplay.Width - (txtDisplayPeakOffset.Width + txtDisplayPeakPower.Width + txtDisplayPeakFreq.Width + txtDisplayCursorOffset.Width + txtDisplayCursorPower.Width + txtDisplayCursorFreq.Width), textbox1_size_basis.Height);
			txtDisplayPeakOffset.Location = new Point(textBox1.Location.X + textBox1.Width, top);
			txtDisplayPeakPower.Location = new Point(txtDisplayPeakOffset.Location.X + txtDisplayPeakOffset.Width, top);
			txtDisplayPeakFreq.Location = new Point(txtDisplayPeakPower.Location.X + txtDisplayPeakPower.Width, top);

			top = panelDisplay.Location.Y + panelDisplay.Height;

            if (this.showSpanControls)
            {
                panelSpan.Show();
                panelSpan.Location = new Point(panelSpan.Location.X, top);
                panelSpan.Size = new Size(panelSpan.Width + h_delta, panelSpan.Height);
                top = panelSpan.Location.Y + panelSpan.Height;
            }
            else
                panelSpan.Hide();

            // :NOTE: Force update on zoom control
            ptbSpan.Value = ptbSpan.Value;
            ptbSpan_Scroll(this, EventArgs.Empty);
            
 			if (this.showBandControls)
			{
                panelBandHF.Show();
                if (max_freq > 144)
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 13/2, top);
                else if (max_freq > 30)
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 6, top);
                else
                    panelBandHF.Location = new Point(this.ClientSize.Width / 2 - radBand160.Width * 11/2, top);
				top = panelBandHF.Location.Y + panelBandHF.Height;
			}
            else
            {
                panelBandHF.Hide();
            }

			if (this.showModeControls)
			{
                if (k3 || kx3)
                    panelModeK3.Show();
                else if (yaesu)
                    panelModeY.Show();
                else
                    panelMode.Show();

                    panelMode.Location = panelModeK3.Location = panelModeY.Location = panelModeOrion.Location =
                    new Point(this.ClientSize.Width / 2 - panelMode.Width/2, top);
                panelMode.Size = panelModeK3.Size = panelModeY.Size = panelModeOrion.Size = new Size(panelMode.Width, radModeLSB.Height);

                top = panelMode.Location.Y + panelMode.Height;
			}
            else
            {
                if (k3 || kx3)
                    panelModeK3.Hide();
                else if (yaesu)
                    panelModeY.Hide();
                else
                    panelMode.Hide();
            }

			if (this.showFilterControls)
			{
                panelFilter.Show();
                panelFilter.Location = new Point(this.ClientSize.Width / 2 - panelFilter.Width / 2, top);
                panelFilter.Size = new Size(panelFilter.Width, panelFilter.Height);

                top = panelFilter.Location.Y + panelFilter.Height;
			}
            else
                panelFilter.Hide();

			if (this.showSDRControls)
			{
                panelSDR.Show();
                panelSDR.Location = new Point(this.ClientSize.Width / 2 - panelSDR.Width / 2, top);
                panelSDR.Size = new Size(panelSDR.Width, panelSDR.Height);
			}
            else
                panelSDR.Hide();

            if (WindowState != FormWindowState.Maximized)
            {
                this.collapsedWidth = this.Width;
                this.collapsedHeight = this.Height;
                this.collapsedTop = this.Top;
                Common.ForceFormOnScreen(this);
            }

            if (WindowState != FormWindowState.Maximized)
            {
                //this.collapsedTop = this.Top;
            }
        }

        // W1CEG:  End
		#endregion Collapsible Display

        private void txtRigAnsInjection_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                this.hw.triggerRigAnsInjection();
        }

    }
}