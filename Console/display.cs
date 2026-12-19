//=================================================================
// display.cs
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
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

//using Microsoft.DirectX;
//using Microsoft.DirectX.Direct3D;


namespace NaP3
{ 		
	class Display
	{
		#region Variable Declaration

		public const float CLEAR_FLAG = -999.999F;				// for resetting buffers
// WA3OFF begin
//		public const int BUFFER_SIZE = 4096;
        public static int BUFFER_SIZE = 4096;
// WA3OFF end

		public static Console console;
        public static ClusterForm cluster;

		//private static Mutex background_image_mutex;			// used to lock the base display image
		//private static Bitmap background_bmp;					// saved background picture for display
		//private static Bitmap display_bmp;					// Bitmap for use when drawing
		private static int[] histogram_data;					// histogram display buffer
		private static int[] histogram_history;					// histogram counter

		private static Bitmap waterfall_bmp;					// saved waterfall picture for display
		//private static Graphics display_graphics;				// GDI graphics object
		public static float[] new_display_data;					// Buffer used to store the new data from the DSP for the display
		public static float[] current_display_data;				// Buffer used to store the current data for the display
        /*
        public static float[] new_waterfall_data;
        public static float[] current_waterfall_data;
        public static float[] waterfall_display_data;
        public static float[] average_waterfall_buffer;

        public static float[] new_scope_data;
        public static float[] current_scope_data;
        */
		private static int waterfall_counter;
		
		public static float[] rx1_average_buffer;					// Averaged display data buffer
		public static float[] rx1_peak_buffer;                      // Peak hold display data buffer
                                                                    // Diagnostic rendering history
        private static readonly object diagnosticHistoryLock = new object();
        private static readonly string[] diagnosticHistory = new string[100];
        private static int diagnosticHistoryIndex = 0;
        private static int diagnosticHistoryCount = 0;
        private static int[] band_edge_list;                    // holds band edges
        public static List<Spot> display_spots;

        private System.Threading.Timer SequenceTimer;
        private System.DateTime SequenceStop;
        
        #endregion

        #region Properties

        private static FRSRegion current_region = FRSRegion.Region2; 
        public static FRSRegion CurrentRegion
        {
            get { return current_region; }
            set
            {
                current_region = value;

                switch (value)
                {
                    case FRSRegion.Region1:
                        band_edge_list = new int[] { 135700, 137800, 472000, 479000, 1810000, 2000000, 3500000, 3800000,
				5300000, 5500000, 7000000, 7200000, 10100000, 10150000, 14000000, 14350000, 18068000, 18168000,
				21000000, 21450000, 24890000, 24990000, 28000000, 29700000, 50000000, 52000000, 144000000, 146000000 };
                        break;
                    case FRSRegion.Region2:
                        band_edge_list = new int[] { 135700, 137800, 472000, 479000, 1800000, 2000000, 3500000, 4000000,
				5300000, 5500000, 7000000, 7300000, 10100000, 10150000, 14000000, 14350000, 18068000, 18168000,
                21000000, 21450000, 24890000, 24990000, 28000000, 29700000, 50000000, 54000000, 144000000, 148000000 };
                        break;
                    case FRSRegion.Region3:
                        band_edge_list = new int[] { 135700, 137800, 472000, 479000, 1800000, 1875000, 
				 3500000, 3900000, 7000000, 7300000, 10100000, 10150000, 14000000, 14350000, 18068000, 
				 18168000, 21000000, 21450000, 28000000, 29700000, 50000000, 54000000, 144000000, 148000000 };
                        break;
                    case FRSRegion.SWB:
                        band_edge_list = new int[] { 153000, 279000, 530000, 1710000, 2300000, 2495000, 3200000, 3400000,
                4750000, 5060000, 5900000, 6200000, 7300000, 7350000, 9400000, 9900000, 11600000, 12100000, 13570000, 13870000, 15100000, 15800000,
				17480000, 17900000, 18900000, 19020000, 21450000, 21850000, 25600000, 26100000 };
                        break;
                    default:
                        band_edge_list = new int[] { 135700, 137800, 472000, 479000, 1800000, 2000000, 3500000, 4000000, 5100000, 5500000,
                7000000, 7300000, 10100000, 10150000, 14000000, 14350000, 18068000, 18168000, 21000000, 21450000,
				24890000, 24990000, 28000000, 29700000, 50000000, 54000000, 144000000, 148000000 };
                        break;
                }

            }
        }

        private static bool spots_active = false;
        public static bool SpotsActive
        {
            get { return spots_active; }
            set { spots_active = value; }
        }

        private static int stack_depth = 0;
        public static int StackDepth
        {
            get { return stack_depth; }
            set { stack_depth = value; }
        }

        private static ColorScheme color_scheme = ColorScheme.Enhanced;
        public static ColorScheme ColorScheme
        {
            get { return color_scheme; }

            set { color_scheme = value; }
        }

        private static bool reverse_waterfall = false;
        public static bool ReverseWaterfall
        {
            get { return reverse_waterfall; }
            set { reverse_waterfall = value; }
        }

        private static bool pan_fill = true;
        public static bool PanFill
        {
            get { return pan_fill; }
            set { pan_fill = value; }
        }

        private static Color pan_fill_color = Color.Gray;
        private static Pen data_line_fpen = new Pen(pan_fill_color);
        public static Color PanFillColor
        {
            get { return pan_fill_color; }
            set
            {
                pan_fill_color = value;
                data_line_fpen.Color = pan_fill_color;
                if (current_display_mode == DisplayMode.PANADAPTER || current_display_mode == DisplayMode.PANAFALL || current_display_mode == DisplayMode.PANASCOPE)
                    DrawBackground();
            }
        }

		private static bool split_display = false;
		public static bool SplitDisplay
		{
			get { return split_display; }
			set
			{
				split_display = value;
				DrawBackground();
			}
		}

		private static DisplayMode current_display_mode_bottom = DisplayMode.PANADAPTER;
		public static DisplayMode CurrentDisplayModeBottom
		{
			get { return current_display_mode_bottom; }
			set
			{
				current_display_mode_bottom = value; 
				if(split_display) DrawBackground();
			}
		}

		private static int rx1_filter_low;
		public static int RX1FilterLow
		{
			get { return rx1_filter_low; }
			set { rx1_filter_low = value; }
		}

		private static int rx1_filter_high;
		public static int RX1FilterHigh
		{
			get { return rx1_filter_high; }
			set	{ rx1_filter_high = value; }
		}

		private static int tx_filter_low;
		public static int TXFilterLow
		{
			get { return tx_filter_low; }
			set { tx_filter_low = value; }
		}

		private static int tx_filter_high;
		public static int TXFilterHigh
		{
			get { return tx_filter_high; }
			set	{ tx_filter_high = value; }
		}

		private static bool sub_rx1_enabled = false;
		public static bool SubRX1Enabled
		{
			get { return sub_rx1_enabled; }
			set
			{
				sub_rx1_enabled = value;
				if(current_display_mode == DisplayMode.PANADAPTER)
					DrawBackground();
			}
		}

		private static bool split_enabled = false;
		public static bool SplitEnabled
		{
			get { return split_enabled; }
			set
			{
				split_enabled = value;
                if (current_display_mode == DisplayMode.PANADAPTER && draw_tx_signal)
					DrawBackground();
			}
		}

		private static bool show_freq_offset = false;
		public static bool ShowFreqOffset
		{
			get { return show_freq_offset; }
			set
			{
				show_freq_offset = value;
				if(current_display_mode == DisplayMode.PANADAPTER)
					DrawBackground();
			}
		}

        private static double freq;
        public static double FREQ
        {
            get { return freq; }
            set
            {
                freq = value;
            }
        }

        private static long vfoa_hz;
        public static long VFOA
        {
            get
            {
                return vfoa_hz;
            }
            set
            {
                if (console.PowerOn && console.FixedTrack)
                {
                    SpanMove(vfoa_hz - value);
                }
                vfoa_hz = value;
            }
        }

		private static long vfob_hz;
		public static long VFOB
		{
			get { return vfob_hz; }
			set 
			{
				vfob_hz = value;
				if(current_display_mode == DisplayMode.PANADAPTER)
					DrawBackground();
			}
		}

        private static int rit_hz;
        public static int RIT
        {
            get { return rit_hz; }
            set
            {
                rit_hz = value;
                if (current_display_mode == DisplayMode.PANADAPTER)
                    DrawBackground();
            }
        }

        private static int xit_hz;
        public static int XIT
        {
            get { return xit_hz; }
            set
            {
                xit_hz = value;
                if (current_display_mode == DisplayMode.PANADAPTER && draw_tx_signal)
                    DrawBackground();
            }
        }

		private static int cw_pitch = 600;
		public static int CWPitch
		{
			get { return cw_pitch; }
			set { cw_pitch = value; }
		}

		private static int H = 0;	// target height
		private static int W = 0;	// target width
		private static Control target = null;
		public static Control Target
		{
			get { return target; }
			set
			{
				target = value;
				H = target.Height;
				W = target.Width;
				Audio.ScopeDisplayWidth = W;
			}
		}

		private static int rx_display_low = -4000;
		public static int RXDisplayLow
		{
			get { return rx_display_low; }
			set { rx_display_low = value; }
		}

		private static int rx_display_high = 4000;
		public static int RXDisplayHigh
		{
			get { return rx_display_high; }
			set { rx_display_high = value; }
		}

		private static float rx1_display_cal_offset;					// display calibration offset in dB
		public static float RX1DisplayCalOffset
		{
			get { return rx1_display_cal_offset; }
			set { rx1_display_cal_offset = value; }
		}

// WA3OFF begin
        private static float fft_size_cal_offset;
        public static float FFTSizeCalOffset
        {
            get { return fft_size_cal_offset; }
            set
            {
                fft_size_cal_offset = value;
            }
        }
// WA3OFF end

		private static int display_cursor_x;						// x-coord of the cursor when over the display
		public static int DisplayCursorX
		{
			get { return display_cursor_x; }
			set { display_cursor_x = value; }
		}

		private static int display_cursor_y;						// y-coord of the cursor when over the display
		public static int DisplayCursorY
		{
			get { return display_cursor_y; }
			set { display_cursor_y = value; }
		}

        private static bool grid_control = true;
        public static bool GridControl
        {
            get { return grid_control; }
            set { grid_control = value; }
        }

		private static ClickTuneMode current_click_tune_mode = ClickTuneMode.Off;
		public static ClickTuneMode CurrentClickTuneMode
		{
			get { return current_click_tune_mode; }
			set { current_click_tune_mode = value; }
		}

		private static int scope_time = 50;
		public static int ScopeTime
		{
			get { return scope_time; }
			set { scope_time = value; }
		}

		private static int sample_rate = 48000;
		public static int SampleRate
		{
			get { return sample_rate; }
			set { sample_rate = value; }
		}

		private static DisplayEngine current_display_engine = DisplayEngine.GDI_PLUS;
		public static DisplayEngine CurrentDisplayEngine
		{
			get { return current_display_engine; }
			set	{ current_display_engine = value; }
		}

		private static DSPMode rx1_dsp_mode = DSPMode.USB;
		public static DSPMode RX1DSPMode
		{
			get { return rx1_dsp_mode; }
			set { rx1_dsp_mode = value; }
		}

		private static DisplayMode current_display_mode = DisplayMode.PANADAPTER;
		public static DisplayMode CurrentDisplayMode
		{
			get { return current_display_mode; }
			set 
			{
				//PrepareDisplayVars(value);

				current_display_mode = value;

				/*switch(current_display_mode)
				{
					case DisplayMode.PANADAPTER:
					case DisplayMode.WATERFALL:
						DttSP.SetPWSmode(0, 0, 1);
						DttSP.NotPan = false;
						break;
					default:
						DttSP.SetPWSmode(0, 0, 0);
						DttSP.NotPan = true;
						break;
				}*/

				if(average_on) ResetRX1DisplayAverage();
				if(peak_on) ResetRX1DisplayPeak();

				DrawBackground();
			}
		}

		private static float max_x;								// x-coord of maxmimum over one display pass
		public static float MaxX
		{
			get { return max_x; }
			set { max_x = value; }
		}

		private static float max_y;								// y-coord of maxmimum over one display pass
		public static float MaxY
		{
			get { return max_y; }
			set { max_y = value; }
		}

		private static bool average_on;							// True if the Average button is pressed
		public static bool AverageOn
		{
			get { return average_on; }
			set 
			{
				average_on = value;
				if(!average_on) ResetRX1DisplayAverage();
			}
		}

		private static bool peak_on;							// True if the Peak button is pressed
		public static bool PeakOn
		{
			get { return peak_on; }
			set
			{
				peak_on = value;
				if(!peak_on) ResetRX1DisplayPeak();
			}
		}

		private static bool data_ready;					// True when there is new display data ready from the DSP
		public static bool DataReady
		{
			get { return data_ready; }
			set { data_ready = value; }
		}

        private static bool waterfall_data_ready;
        public static bool WaterfallDataReady
        {
            get { return waterfall_data_ready; }
            set { waterfall_data_ready = value; }
        }

		public static float display_avg_mult_old = 1 - (float)1/5;
		public static float display_avg_mult_new = (float)1/5;
		private static int display_avg_num_blocks = 5;
		public static int DisplayAvgBlocks
		{
			get { return display_avg_num_blocks; }
			set
			{
				display_avg_num_blocks = value;
				display_avg_mult_old = 1 - (float)1/display_avg_num_blocks;
				display_avg_mult_new = (float)1/display_avg_num_blocks;
			}
		}

		public static float waterfall_avg_mult_old = 1 - (float)1/18;
		public static float waterfall_avg_mult_new = (float)1/18;
		private static int waterfall_avg_num_blocks = 18;
		public static int WaterfallAvgBlocks
		{
			get { return waterfall_avg_num_blocks; }
			set
			{
				waterfall_avg_num_blocks = value;
				waterfall_avg_mult_old = 1 - (float)1/waterfall_avg_num_blocks;
				waterfall_avg_mult_new = (float)1/waterfall_avg_num_blocks;
			}
		}

		private static int spectrum_grid_max = -40;
		public static int SpectrumGridMax
		{
			get{ return spectrum_grid_max;}
			set
			{	
				spectrum_grid_max = value;
				DrawBackground();
			}
		}

		private static int spectrum_grid_min = -135;
		public static int SpectrumGridMin
		{
			get{ return spectrum_grid_min;}
			set
			{
				spectrum_grid_min = value;
				DrawBackground();
			}
		}

		private static Color band_edge_color = Color.Red;
        private static Pen band_edge_pen = new Pen(band_edge_color);
        private static SolidBrush band_edge_brush = new SolidBrush(band_edge_color);
        public static Color BandEdgeColor
		{
			get{ return band_edge_color;}
			set
			{
				band_edge_color = value;
				if(current_display_mode == DisplayMode.PANADAPTER)
					DrawBackground();
			}
		}

		private static Color sub_rx_zero_line_color = Color.LightSkyBlue;
		public static Color SubRXZeroLine
		{
			get { return sub_rx_zero_line_color; }
			set
			{
				sub_rx_zero_line_color = value;
				if(current_display_mode == DisplayMode.PANADAPTER && sub_rx1_enabled)
					DrawBackground();
			}
		}

		private static Color sub_rx_filter_color = Color.Blue;
        private static SolidBrush sub_rx_filter_brush = new SolidBrush(sub_rx_filter_color);
		public static Color SubRXFilterColor
		{
			get { return sub_rx_filter_color; }
			set
			{
				sub_rx_filter_color = value;
				if(current_display_mode == DisplayMode.PANADAPTER && sub_rx1_enabled)
					DrawBackground();
			}
		}

        private static Color grid_text_color = Color.Yellow;
        private static SolidBrush grid_text_brush = new SolidBrush(grid_text_color);
        private static Pen grid_text_pen = new Pen(grid_text_color);
        public static Color GridTextColor
        {
            get { return grid_text_color; }
            set
            {
                grid_text_color = value;
                grid_text_brush.Color = grid_text_color;
                grid_text_pen.Color = grid_text_color;
                DrawBackground();
            }
        }

        private static Color grid_zero_color = Color.Red;
        private static SolidBrush grid_zero_brush = new SolidBrush(grid_zero_color);
        private static Pen grid_zero_pen = new Pen(grid_zero_color);
        public static Color GridZeroColor
        {
            get { return grid_zero_color; }
            set
            {
                grid_zero_color = value;
                grid_zero_pen.Color = grid_zero_color;
                DrawBackground();
            }
        }

        private static Color grid_color = Color.FromArgb(65, 255, 255, 255);
        private static Pen grid_pen = new Pen(grid_color);
        public static Color GridColor
        {
            get { return grid_color; }
            set
            {
                grid_color = value;
                grid_pen.Color = grid_color;
                DrawBackground();
            }
        }

        private static Color hgrid_color = Color.White;
        private static Pen hgrid_pen = new Pen(hgrid_color);
        public static Color HGridColor
        {
            get { return hgrid_color; }
            set
            {
                hgrid_color = value;
                hgrid_pen = new Pen(hgrid_color);
                DrawBackground();
            }
        }

        private static Color data_line_color = Color.White;
        private static Pen data_line_pen = new Pen(new SolidBrush(data_line_color), display_line_width);
        public static Color DataLineColor
        {
            get { return data_line_color; }
            set
            {
                data_line_color = value;
                data_line_pen.Color = data_line_color;
                DrawBackground();
            }
        }

        private static Color grid_pen_dark = Color.FromArgb(65, 255, 255, 255);
        private static Pen grid_pen_inb = new Pen(grid_pen_dark);
        public static Color GridPenDark
        {
            get { return grid_pen_dark; }
            set
            {
                grid_pen_dark = value;
                grid_pen_inb.Color = grid_pen_dark;
                DrawBackground();
            }
        }

		private static Color display_filter_color = Color.FromArgb(96, 255, 255, 255);
        private static SolidBrush display_filter_brush = new SolidBrush(display_filter_color);
        public static Color DisplayFilterColor
		{
			get { return display_filter_color; }
			set
			{
				display_filter_color = value;
				DrawBackground();
			}
		}

		private static Color display_filter_tx_color = Color.Yellow;
        private static Pen tx_filter_pen = new Pen(display_filter_tx_color);
        public static Color DisplayFilterTXColor
		{
			get { return display_filter_tx_color; }
			set
			{
				display_filter_tx_color = value;
				DrawBackground();
			}
		}

        private static Pen display_spot_pen = new Pen(Color.Orange);
        private static Color spot_label_color = Color.YellowGreen;
        private static SolidBrush display_spot_brush = new SolidBrush(spot_label_color);
        public static Color SpotLabelColor
		{
			get { return spot_label_color; }
			set
			{
				spot_label_color = value;
                display_spot_brush.Color = spot_label_color;
				DrawBackground();
			}
		}

        private static Color display_background_color = Color.Black;
        private static SolidBrush display_background_brush = new SolidBrush(display_background_color);
        public static Color DisplayBackgroundColor
        {
            get { return display_background_color; }
            set
            {
                display_background_color = value;
                display_background_brush.Color = display_background_color;
                DrawBackground();
            }
        }

        private static bool draw_tx_signal = false;
        public static bool DrawTXSignal
        {
            get { return draw_tx_signal; }
            set
            {
                draw_tx_signal = value;
                DrawBackground();
            }
        }

        private static bool show_cwzero_line = false;
        public static bool ShowCWZeroLine
        {
            get { return show_cwzero_line; }
            set
            {
                show_cwzero_line = value;
            }
        }

		private static Color waterfall_low_color = Color.Black;
		public static Color WaterfallLowColor
		{
			get { return waterfall_low_color; }
			set { waterfall_low_color = value; }
		}

		private static Color waterfall_mid_color = Color.Red;
		public static Color WaterfallMidColor
		{
			get { return waterfall_mid_color; }
			set { waterfall_mid_color = value; }
		}

		private static Color waterfall_high_color = Color.Yellow;
		public static Color WaterfallHighColor
		{
			get { return waterfall_high_color; }
			set { waterfall_high_color = value; }
		}

		private static float waterfall_high_threshold = -80.0F;
		public static float WaterfallHighThreshold
		{
			get { return waterfall_high_threshold; }
			set { waterfall_high_threshold = value; }
		}

		private static float waterfall_low_threshold = -135.0F;
		public static float WaterfallLowThreshold
		{
			get { return waterfall_low_threshold; }
			set { waterfall_low_threshold = value; }
		}

		private static float display_line_width = 1.0F;
		public static float DisplayLineWidth
		{
			get { return display_line_width; }
			set
			{
				display_line_width = value;
                data_line_pen.Width = display_line_width;
			}
		}

		private static DisplayLabelAlignment display_label_align = DisplayLabelAlignment.LEFT;
		public static DisplayLabelAlignment DisplayLabelAlign
		{
			get { return display_label_align; }
			set
			{
				display_label_align = value;
				DrawBackground();
			}
		}

        private static bool click_tune_filter = true;
        public static bool ClickTuneFilter
        {
            get { return click_tune_filter; }
            set { click_tune_filter = value; }
        }

        private static bool show_cth_line = false;
        public static bool ShowCTHLine
        {
            get { return show_cth_line; }
            set { show_cth_line = value; }
        }

        private static int _lin_corr = 2;
        public static int LinCor
        {
            get
            {
                return _lin_corr;
            }
            set
            {
                _lin_corr = value;
            }
        }

        private static int _linlog_corr = -14;
        public static int LinLogCor
        {
            get
            {
                return _linlog_corr;
            }
            set
            {
                _linlog_corr = value;
            }
        }

        private static SolidBrush pana_text_brush = new SolidBrush(Color.Khaki);
        private static System.Drawing.Font pana_font = new System.Drawing.Font("Tahoma", 7F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

        private static Pen dhp = new Pen(Color.FromArgb(0, 255, 0)),
                           dhp1 = new Pen(Color.FromArgb(150, 0, 0, 255)),
                           dhp2 = new Pen(Color.FromArgb(150, 255, 0, 0));

        private static System.Drawing.Font font14 = new System.Drawing.Font("Arial", 14, FontStyle.Bold),
                            font9 = new System.Drawing.Font("Arial", 9);

        private static bool one_line = false;
        public static bool OneLine
        {
            get { return one_line; }
            set { one_line = value; }
        }

        static System.Timers.Timer t;
        private static bool end_sequence = false;
        public static bool EndSequence
        {
            get { return end_sequence; }
            set
            {
                if (value)
                {
                    t = new System.Timers.Timer();
                    t.AutoReset = false;
                    t.Elapsed += new System.Timers.ElapsedEventHandler(t_Elapsed);
                    t.Interval = GetInterval();
                    t.Start();
                }
                else
                    t.Stop();
                end_sequence = value;
            }
        }

        static double GetInterval()
        {
            DateTime now = DateTime.Now;
            return ((60 - now.Second) * 1000 - now.Millisecond);
        }

        static void t_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            one_line = true;
            t.Interval = GetInterval();
            t.Start();
        }

        private static int digimode;
        public static int Digimode
        {
            get { return digimode; }
            set { digimode = value; }
        }

        private static int panwater = 0;
        public static int PanWater
        {
            get { return panwater; }
            set
            {
                panwater = Math.Min(value, H * 3 / 8);
                panwater = Math.Max(panwater, -H * 3 / 8);
            }
        }

		private static int digimode_offset = 1010;
		public static int DigiModeOffset
		{
			get { return digimode_offset; }
			set
            {
                //digimode_offset = value;
                /*if (console.DigiMode == 1 || console.DigiMode == 2)
                {
                    if (rx1_dsp_mode == DSPMode.DIGL)
                        digimode_offset = value + 85;
                    else if (rx1_dsp_mode == DSPMode.DIGU)
                        digimode_offset = value - 85;
                }
                else*/
                    digimode_offset = value;

            }
		}

		private static int spectrum_grid_step = 10;
		public static int SpectrumGridStep
		{
			get{ return spectrum_grid_step;}
			set
			{
				spectrum_grid_step = value;
				DrawBackground();
			}
		}

        private static int span_offset = 0;
        public static int SpanOffset
        {
            get { return span_offset; }
            set { span_offset = value; }
        }

        #endregion

        #region General Routines
    //    public static void RecordPanadapterState(
    //        int width,
    //        int height,
    //        int low,
    //        int high)
    //    {
    //        try
    //        {
    //            int currentDataLength =
    //                current_display_data == null ? -1 : current_display_data.Length;

    //            int newDataLength =
    //                new_display_data == null ? -1 : new_display_data.Length;

    //            int pointsLength =
    //                points == null ? -1 : points.Length;

    //            string entry = String.Format(
    //                "{0:yyyy-MM-dd HH:mm:ss.fff} | " +
    //                "Thread={1} | W={2} | H={3} | " +
    //                "Low={4} | High={5} | " +
    //                "BUFFER_SIZE={6} | SampleRate={7} | " +
    //                "DSPMode={8} | VFOA={9} | " +
    //                "CurrentDataLength={10} | NewDataLength={11} | " +
    //                "PointsLength={12} | PanFill={13}",
    //                DateTime.Now,
    //                System.Threading.Thread.CurrentThread.ManagedThreadId,
    //                width,
    //                height,
    //                low,
    //                high,
    //                BUFFER_SIZE,
    //                sample_rate,
    //                rx1_dsp_mode,
    //                vfoa_hz,
    //                currentDataLength,
    //                newDataLength,
    //                pointsLength,
    //                pan_fill);

    //            lock (diagnosticHistoryLock)
    //            {
    //                diagnosticHistory[diagnosticHistoryIndex] = entry;

    //                diagnosticHistoryIndex =
    //                    (diagnosticHistoryIndex + 1) % diagnosticHistory.Length;

    //                if (diagnosticHistoryCount < diagnosticHistory.Length)
    //                    diagnosticHistoryCount++;
    //            }
    //        }
    //        catch
    //        {
    //            // Diagnostic recording must never interfere with rendering.
    //        }
    //    }
    //    private static void CheckPanadapterIndex(
    //string arrayName,
    //int index,
    //int arrayLength,
    //int width,
    //int height,
    //int low,
    //int high,
    //int startIndex,
    //int numSamples)
    //    {
    //        if (index >= 0 && index < arrayLength)
    //            return;

    //        try
    //        {
    //            string message = String.Format(
    //                "{0:yyyy-MM-dd HH:mm:ss.fff} INVALID ARRAY INDEX\r\n" +
    //                "Array: {1}\r\n" +
    //                "Requested index: {2}\r\n" +
    //                "Array length: {3}\r\n" +
    //                "W: {4}, H: {5}\r\n" +
    //                "Low: {6}, High: {7}\r\n" +
    //                "Start index: {8}, Num samples: {9}\r\n" +
    //                "BUFFER_SIZE: {10}\r\n" +
    //                "Thread ID: {11}\r\n\r\n",
    //                DateTime.Now,
    //                arrayName,
    //                index,
    //                arrayLength,
    //                width,
    //                height,
    //                low,
    //                high,
    //                startIndex,
    //                numSamples,
    //                BUFFER_SIZE,
    //                System.Threading.Thread.CurrentThread.ManagedThreadId);

    //            string directory = System.IO.Path.Combine(
    //                Environment.GetFolderPath(
    //                    Environment.SpecialFolder.LocalApplicationData),
    //                "NaP3");

    //            System.IO.Directory.CreateDirectory(directory);

    //            System.IO.File.AppendAllText(
    //                System.IO.Path.Combine(
    //                    directory,
    //                    "NaP3_Panadapter_Diagnostic.log"),
    //                message);
    //        }
    //        catch
    //        {
    //            // Never interfere with the original rendering operation.
    //        }
    //    }
    //    public static string GetPanadapterHistory()
    //    {
    //        System.Text.StringBuilder result =
    //            new System.Text.StringBuilder();

    //        lock (diagnosticHistoryLock)
    //        {
    //            result.AppendLine("PANADAPTER RENDERING HISTORY");
    //            result.AppendLine("Entries: " + diagnosticHistoryCount);

    //            int start =
    //                (diagnosticHistoryIndex - diagnosticHistoryCount +
    //                 diagnosticHistory.Length) % diagnosticHistory.Length;

    //            for (int i = 0; i < diagnosticHistoryCount; i++)
    //            {
    //                int index =
    //                    (start + i) % diagnosticHistory.Length;

    //                result.AppendLine(diagnosticHistory[index]);
    //            }
    //        }

    //        return result.ToString();
    //    }
        public static void Init()
		{
            histogram_data = new int[W];
			histogram_history = new int[W];
			for(int i=0; i<W; i++)
			{
				histogram_data[i] = Int32.MaxValue;
				histogram_history[i] = 0;
			}

			//display_bmp = new Bitmap(W, H);
			//display_graphics = Graphics.FromImage(display_bmp);
			waterfall_bmp = new Bitmap(W, H-16, PixelFormat.Format24bppRgb);	// initialize waterfall display

			rx1_average_buffer = new float[BUFFER_SIZE];	// initialize averaging buffer array
			rx1_average_buffer[0] = CLEAR_FLAG;		// set the clear flag

			rx1_peak_buffer = new float[BUFFER_SIZE];
			rx1_peak_buffer[0] = CLEAR_FLAG;

			//background_image_mutex = new Mutex(false);

			new_display_data = new float[BUFFER_SIZE];
			current_display_data = new float[BUFFER_SIZE];

			for(int i=0; i<BUFFER_SIZE; i++)
			{
				new_display_data[i] = -200.0f;
				current_display_data[i] = -200.0f;
			}

			/*if(!DirectXInit()) console.SetupForm.DirectX = false;
			if(current_display_engine != DisplayEngine.DIRECT_X)
				DirectXRelease();*/
		}

		public static void DrawBackground()
		{
			// draws the background image for the display based
			// on the current selected display mode.

			if(current_display_engine == DisplayEngine.GDI_PLUS)
			{
				/*switch(current_display_mode)
				{
					case DisplayMode.SPECTRUM:
						DrawSpectrumGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.PANADAPTER:
						DrawPanadapterGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.SCOPE:
						DrawScopeGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.PHASE:
						DrawPhaseGrid(ref background_bmp, W, H);
						break;	
					case DisplayMode.PHASE2:
						DrawPhaseGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.WATERFALL:
						DrawWaterfallGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.HISTOGRAM:
						DrawSpectrumGrid(ref background_bmp, W, H);
						break;
					case DisplayMode.OFF:
						DrawOffBackground(ref background_bmp, W, H);
						break;
					default:
						break;
				}
*/
				target.Invalidate();
			}
			/*else if(current_display_engine == DisplayEngine.DIRECT_X)
			{
				switch(current_display_mode)
				{
					case DisplayMode.SPECTRUM:
						current_background = SetupSpectrum();
						break;
					case DisplayMode.PANADAPTER:
						break;
					case DisplayMode.SCOPE:
						current_background = SetupScope();
						break;
					case DisplayMode.PHASE:
						break;	
					case DisplayMode.PHASE2:
						break;
					case DisplayMode.WATERFALL:
						break;
					case DisplayMode.HISTOGRAM:
						break;
					case DisplayMode.OFF:
						break;
					default:
						break;
				}				
				
				// redraw screen now if not starting up and if in standby
				//if(console.SetupForm != null && !console.PowerOn) RenderDirectX();
			}*/
		}

        public static void SpanMove(long qsy)  // F5VNB this positions the display edges and passbands for different modes
        {

            // add a whole bunch of stuff to position
            // the mode passband when in fixed mode
            
            // this is the red x fix line below
            if (qsy != 0 && qsy > -console.SampleRate && qsy < console.SampleRate)
            
                // this is the original line that perputates the bug
            //if (qsy != 0 && qsy < console.SampleRate)
            {
                int span = rx_display_high - rx_display_low;

                RXDisplayLow += (int)qsy;
                RXDisplayHigh += (int)qsy;

                if (Math.Abs(qsy) > span)
                {
                    Thread.Sleep(10);
                    console.SampleRate = console.SampleRate;
                    return;
                }

                // find the span increment
                if (rx_display_low <= -span)
                {
                    span_offset = rx_display_low + span; // -ve
                    if (console.fullspan)
                    {
                        RXDisplayLow = 0 + span_offset;
                        RXDisplayHigh = span + span_offset;
                    }
                    else
                    {
                        RXDisplayLow = -span/2 + span_offset;
                        RXDisplayHigh = span/2 + span_offset;
                    }
                }
                else if (rx_display_high >= span)
                {
                    span_offset = rx_display_high - span; // +ve
                    if (console.fullspan)
                    {
                        RXDisplayLow = -span + span_offset;
                        RXDisplayHigh = 0 + span_offset;
                    }
                    else
                    {
                        RXDisplayLow = -span/2 + span_offset;
                        RXDisplayHigh = span/2 + span_offset;
                    }
                }
            }
        }

		#endregion

		#region GDI+

		unsafe public static void RenderGDIPlus(ref PaintEventArgs e)
		{
			/*BitmapData display_bmpData = display_bmp.LockBits(
				new Rectangle(0, 0, W, H),
				ImageLockMode.WriteOnly,
				display_bmp.PixelFormat);

			background_image_mutex.WaitOne();			// get background image

			BitmapData background_bmpData = background_bmp.LockBits(
				new Rectangle(0, 0, background_bmp.Width, background_bmp.Height),
				ImageLockMode.ReadOnly,
				background_bmp.PixelFormat);
				
			int total_size = background_bmpData.Stride * background_bmpData.Height;		// find buffer size

			byte *srcptr = (byte *)background_bmpData.Scan0.ToPointer();
			byte *destptr = (byte *)display_bmpData.Scan0.ToPointer();

			Win32.memcpy(destptr, srcptr, total_size);

			background_bmp.UnlockBits(background_bmpData);
			background_image_mutex.ReleaseMutex();

			display_bmp.UnlockBits(display_bmpData);*/

			//Graphics g = Graphics.FromImage(display_bitmap);
			//g.SmoothingMode = SmoothingMode.AntiAlias;
			bool update = true;
			
			switch(current_display_mode) 
			{
				case DisplayMode.SPECTRUM:
					update = DrawSpectrum(e.Graphics, W, H, false);
					break;
				case DisplayMode.PANADAPTER:
					update = DrawPanadapter(e.Graphics, W, H, 1, false);
					break;
				case DisplayMode.SCOPE:
					update = DrawScope(e.Graphics, W, H, false);
					break;
				case DisplayMode.WATERFALL:
					update = DrawWaterfall(e.Graphics, W, H, 1, false);
					break;
				case DisplayMode.HISTOGRAM:
					update = DrawHistogram(e.Graphics, W, H);
					break;
                case DisplayMode.PANAFALL:
                    split_display = true;
                    update = DrawPanadapter(e.Graphics, W, (H / 2) + panwater, 1, false);
                    update = DrawWaterfall(e.Graphics, W, (H / 2) + panwater, 1, true);
                    split_display = false;
                    break;
                case DisplayMode.PANASCOPE:
                    split_display = true;
                    update = DrawPanadapter(e.Graphics, W, H / 2, 1, false);
                    update = DrawScope(e.Graphics, W, H / 2, true);
                    split_display = false;
                    break;
                case DisplayMode.SPECTRASCOPE:
                    split_display = true;
                    update = DrawSpectrum(e.Graphics, W, H / 2, false);
                    update = DrawScope(e.Graphics, W, H / 2, true);
                    split_display = false;
                    break;
                case DisplayMode.OFF:
					//Thread.Sleep(1000);
					break;
				default:
					break;
			}

			if(update)
			{
				//e.Graphics.DrawImage(display_bmp, 0, 0);
			}
			else
			{
                console.PowerOn = false;
			}
		}

		private static void UpdateDisplayPeak(float[] buffer, float[] new_data) 
		{
			if(buffer[0] == CLEAR_FLAG)
			{
				//Debug.WriteLine("Clearing peak buf"); 
				for(int i=0; i<BUFFER_SIZE; i++)
					buffer[i] = new_data[i];
			}
			else
			{
				for(int i=0; i<BUFFER_SIZE; i++)
				{
					if(new_data[i] > buffer[i])
						buffer[i] = new_data[i];
					new_data[i] = buffer[i];
				}
			}
		}

		#region Drawing Routines
		// ======================================================
		// Drawing Routines
		// ======================================================

		unsafe static private bool DrawPanadapter(Graphics g, int W, int H, int rx, bool bottom)
		{
			DrawPanadapterGrid(ref g, W, H, rx, bottom);
            if (pan_fill)
            {
                if (points == null || points.Length < W + 2)
                    points = new Point[W + 2];
            }
            else
            {
                if (points == null || points.Length < W)
                    points = new Point[W];			// array of points to display
            }
			float slope = 0.0F;						// samples to process per pixel
			int num_samples = 0;					// number of samples to process
			int start_sample_index = 0;				// index to begin looking at samples
			int Low = 0;
			int High = 0;             // panadapter
			int yRange = spectrum_grid_max - spectrum_grid_min;
			float local_max_y = float.MinValue;
            int grid_max = spectrum_grid_max;
            int grid_min = spectrum_grid_min;

            int grid_step = spectrum_grid_step;
            int y_range = spectrum_grid_max - spectrum_grid_min;
            int top = (int)((double)grid_step * H / y_range + grid_step * 2);

            if (Low != rx_display_low || High != rx_display_high)
            {
                Low = rx_display_low;
                High = rx_display_high;
                Thread.Sleep(10);
            }

            if (data_ready)
            {
                // get new data
                // fixed (void* rptr = &new_display_data[0])
                // fixed (void* wptr = &current_display_data[0])
                //  Win32.memcpy(wptr, rptr, BUFFER_SIZE * sizeof(float));
                Array.Copy(new_display_data, current_display_data, current_display_data.Length); // Panadapter

                data_ready = false;
            }

            // F5VNB: reposition spectrum in grid
            switch (rx1_dsp_mode) // spectrum position
            {
                case DSPMode.CWL:
                    Low -= cw_pitch;
                    High -= cw_pitch;
                    break;
                case DSPMode.CWU:
                    Low += cw_pitch;
                    High += cw_pitch;
                    break;
                case DSPMode.DIGL:
                    if (digimode == 1 || digimode == 2)
                    {
                        Low -= digimode_offset - 85;
                        High -= digimode_offset - 85;
                    }
                    else if (digimode != 0)
                    {
                        Low -= digimode_offset;
                        High -= digimode_offset;
                    }
                    break;
                case DSPMode.DIGU:
                    if (digimode == 1 || digimode == 2)
                    {
                        Low += digimode_offset - 85;
                        High += digimode_offset - 85;
                    }
                    else if (digimode != 0)
                    {
                        Low += digimode_offset;
                        High += digimode_offset;
                    }
                    break;
            }
            //RecordPanadapterState(W, H, Low, High);

            if (average_on)
				console.UpdateRX1DisplayAverage(rx1_average_buffer, current_display_data);

			if(peak_on)
				UpdateDisplayPeak(rx1_peak_buffer, current_display_data);

			num_samples = (High - Low);

// WA3OFF begin
//			start_sample_index = (BUFFER_SIZE>>1) +(int)((Low * BUFFER_SIZE) / sample_rate);
//			num_samples = (int)((High - Low) * BUFFER_SIZE / sample_rate);
//			if (start_sample_index < 0) start_sample_index += 4096;
            start_sample_index = (BUFFER_SIZE >> 1) + (int)(((long)Low * BUFFER_SIZE) / sample_rate);
            num_samples = (int)((long)(High - Low) * BUFFER_SIZE / sample_rate);
            if (start_sample_index < 0) start_sample_index += BUFFER_SIZE;
// WA3OFF end
            if ((num_samples - start_sample_index) > (BUFFER_SIZE + 1))
				num_samples = BUFFER_SIZE-start_sample_index;

			//Debug.WriteLine("start_sample_index: "+start_sample_index);
			slope = (float)num_samples/(float)W;
			for(int i=0; i<W; i++)
			{
				float max = float.MinValue;
				float dval = i*slope + start_sample_index;
				int lindex = (int)Math.Floor(dval);
				int rindex = (int)Math.Floor(dval + slope);

				if (slope <= 1.0 || lindex == rindex) 
				{
                    // WA3OFF begin
                    //						max =  current_display_data[lindex%4096]*((float)lindex-dval+1) + current_display_data[(lindex+1)%4096]*(dval-(float)lindex);
                    //CheckPanadapterIndex(
                    //    "current_display_data[lindex]",
                    //    lindex % BUFFER_SIZE,
                    //    current_display_data.Length,
                    //    W, H, Low, High,
                    //    start_sample_index, num_samples);

                    //CheckPanadapterIndex(
                    //    "current_display_data[lindex + 1]",
                    //    (lindex + 1) % BUFFER_SIZE,
                    //    current_display_data.Length,
                    //    W, H, Low, High,
                    //    start_sample_index, num_samples);

                    max = current_display_data[lindex % BUFFER_SIZE] *
                          ((float)lindex - dval + 1) +
                          current_display_data[(lindex + 1) % BUFFER_SIZE] *
                          (dval - (float)lindex);

                    // WA3OFF end
                }
                else
                {
                    for (int j = lindex; j < rindex; j++)
                    {
                        //CheckPanadapterIndex(
                        //    "current_display_data[j]",
                        //    j % BUFFER_SIZE,
                        //    current_display_data.Length,
                        //    W, H, Low, High,
                        //    start_sample_index, num_samples);

                       if (current_display_data[j % BUFFER_SIZE] > max)
                            max = current_display_data[j % BUFFER_SIZE];
                    }
                }

                max += rx1_display_cal_offset;

// WA3OFF begin
                max += fft_size_cal_offset;
// WA3OFF end

				if(max > local_max_y)
				{
					local_max_y = max;
					max_x = i;
				}

                //CheckPanadapterIndex(
                //    "points[i]",
                //    i,
                //    points == null ? -1 : points.Length,
                //    W, H, Low, High,
                //    start_sample_index, num_samples);

                points[i].X = i;
				points[i].Y = (int)(Math.Floor((spectrum_grid_max - max)*H/yRange));
			} 
			
			max_y = local_max_y;

            if (pan_fill)
            {
                //CheckPanadapterIndex(
                //    "points[W]",
                //    W,
                //    points == null ? -1 : points.Length,
                //    W, H, Low, High,
                //    start_sample_index, num_samples);

                //CheckPanadapterIndex(
                //    "points[W + 1]",
                //    W + 1,
                //    points == null ? -1 : points.Length,
                //    W, H, Low, High,
                //    start_sample_index, num_samples);

                //CheckPanadapterIndex(
                //    "points[W - 1]",
                //    W - 1,
                //    points == null ? -1 : points.Length,
                //    W, H, Low, High,
                //    start_sample_index, num_samples);
                points[W].X = W; points[W].Y = H;
                points[W + 1].X = 0; points[W + 1].Y = H;

                // data_line_pen.Color = Color.FromArgb(100, 255, 255, 255);
                g.FillPolygon(data_line_fpen.Brush, points);
                points[W] = points[W - 1];
                points[W + 1] = points[W - 1];
                data_line_pen.Color = data_line_color;
                g.DrawLines(data_line_pen, points);
            }
            else
            {
                g.DrawLines(data_line_pen, points);
            }

            // draw spots
            display_spots = SpotList.SpotsInBW((double)vfoa_hz * 1e-6, Low, High);
            display_spots.Sort();
            int spot_y = 0;
            int m = 0;

            foreach (Spot s in display_spots)
            {
                long rf_freq = vfoa_hz;
                int rit = rit_hz;

                switch (rx1_dsp_mode)
                {
                    case (DSPMode.CWL):
                        rf_freq += cw_pitch;
                        break;
                    case (DSPMode.CWU):
                        rf_freq -= cw_pitch;
                        break;
                    case DSPMode.DIGL:
                        if (digimode == 1 || digimode == 2)
                        {
                            rf_freq += digimode_offset - 85;
                        }
                        else if (digimode != 0)
                        {
                            rf_freq += digimode_offset;
                        }
                        break;
                    case DSPMode.DIGU:
                        if (digimode == 1 || digimode == 2)
                        {
                            rf_freq -= digimode_offset - 85;
                        }
                        else if (digimode != 0)
                        {
                            rf_freq -= digimode_offset;
                        }
                        break;
                }

                int spot_x = (int)((float)(s.Freq * 1e6 - rf_freq - Low - rit) / (High - Low) * W);
                if (spot_x < W && spot_x > 0)
                {
                    //CheckPanadapterIndex(
                    //    "points[spot_x]",
                    //    spot_x,
                    //    points == null ? -1 : points.Length,
                    //    W, H, Low, High,
                    //    start_sample_index, num_samples);

                    spot_y = points[spot_x].Y;
                }

                if (spots_active)
                {
                    if (m == stack_depth)
                        m = 0;
                    Pen p = display_spot_pen;
                    p.DashStyle = DashStyle.Dash;
                    string label = s.CallSign;
                    Size labelSize = TextRenderer.MeasureText(label, font9);
                    int increment = 10 * m * 3 / 2;

                    g.DrawLine(p, spot_x, spot_y, spot_x, 36 + increment);
                    g.DrawString(label, font9, display_spot_brush, (float)spot_x - labelSize.Width/2, (float)36 - labelSize.Height + 5 + increment);

                    s.LabelLocation = new Point(spot_x - labelSize.Width / 2, 36 - labelSize.Height + 5 + increment);
                    s.LabelSize = labelSize;
                    m++;
                }
            }

            points = null;

			return true;
		}

        private static void DrawPanadapterGrid(ref Graphics g, int W, int H, int rx, bool bottom)
		{
			// draw background
			/* g.FillRectangle(new SolidBrush(display_background_color), 0, 0, W, H);*/

			int Low = rx_display_low;					// initialize variables
			int High = rx_display_high;                 // panadapter grid
			int mid_w = W/2;
			int[] step_list = {10, 20, 25, 50};
			int step_power = 1;
			int step_index = 0;
			int freq_step_size = 50;
            int inbetweenies = 5;
			int grid_step = spectrum_grid_step;
            Pen tx_filter_pen = new Pen(display_filter_tx_color);
            //if (split_display) grid_step *= 2;

            int y_range = spectrum_grid_max - spectrum_grid_min;
			int filter_low = 0;
            int filter_high = 0;

            filter_low = rx1_filter_low;
            filter_high = rx1_filter_high;

            // reposition the grid and passband for offset modes
            switch (rx1_dsp_mode) // panadapter grid and passband
            {
                case DSPMode.CWL:
                    filter_low += cw_pitch;
                    filter_high += cw_pitch;
                    break;
                case DSPMode.CWU:
                    filter_low -= cw_pitch;
                    filter_high -= cw_pitch;
                    break;
                case DSPMode.DIGL:
                    if (digimode == 1 || digimode == 2)
                    {
                        filter_low += digimode_offset - 85;
                        filter_high += digimode_offset - 85;
                    }
                    else if (digimode == 0)
                    {
                        //filter_low += digimode_offset;
                        //filter_high += digimode_offset;
                    }
                    else
                    {
                        filter_low += digimode_offset;
                        filter_high += digimode_offset;
                    }
                    break;
                case DSPMode.DIGU:
                    if (digimode == 1 || digimode == 2)
                    {
                        filter_low -= digimode_offset - 85;
                        filter_high -= digimode_offset - 85;
                    }
                    else if (digimode == 0)
                    {
                        //filter_low -= digimode_offset;
                        //filter_high -= digimode_offset;
                    }
                    else
                    {
                        filter_low -= digimode_offset;
                        filter_high -= digimode_offset;
                    }
                    break;
                default:
                    break;
            }

            int center_line_x = (int)(-(double)Low / (High - Low) * W);

			// Calculate horizontal step size
			int width = High-Low;
			while(width/freq_step_size > 10)
			{
                /*inbetweenies = step_list[step_index] / 10;
                if (inbetweenies == 1) inbetweenies = 10;*/
				freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
				step_index = (step_index+1)%4;
				if(step_index == 0) step_power++;
			}
			double w_pixel_step = (double)W*freq_step_size/width;
			int w_steps = width/freq_step_size;

			// calculate vertical step size
			int h_steps = (spectrum_grid_max - spectrum_grid_min)/grid_step;
			double h_pixel_step = (double)H/h_steps;
            int top = 20;
            //if (!split_display)
            //    top /= 2;

			int filter_left_x = 0;
			int filter_right_x = 0;

            // draw Main RX filter
			// get main rx filter screen coordinates
			filter_left_x = (int)((float)(filter_low-Low)/(High-Low)*W);
			filter_right_x = (int)((float)(filter_high-Low)/(High-Low)*W);

			// make the filter display at least one pixel wide.
			if(filter_left_x == filter_right_x) filter_right_x = filter_left_x+1;

			// draw rx filter
            g.FillRectangle(new SolidBrush(display_filter_color),	// draw filter overlay
					filter_left_x, top, filter_right_x-filter_left_x, H-top);

			if(sub_rx1_enabled)
			{
				// draw Sub RX filter
				// get filter screen coordinates
				filter_left_x = (int)((float)(filter_low-Low+vfob_hz-vfoa_hz-rit_hz)/(High-Low)*W);
				filter_right_x = (int)((float)(filter_high-Low+vfob_hz-vfoa_hz-rit_hz)/(High-Low)*W);

				// make the filter display at least one pixel wide.
				if(filter_left_x == filter_right_x) filter_right_x = filter_left_x+1;

				// draw rx filter
                g.FillRectangle(new SolidBrush(sub_rx_filter_color),	// draw filter overlay
					filter_left_x, top, filter_right_x-filter_left_x, H-top);

				// draw Sub RX 0Hz line
				int x = (int)((float)(vfob_hz-vfoa_hz-Low-rit_hz)/(High-Low)*W);    // stopped the VFOB display moving with rit
				g.DrawLine(new Pen(sub_rx_zero_line_color), x, top, x, H);
				g.DrawLine(new Pen(sub_rx_zero_line_color), x-1, top, x-1, H);
			}

            if (console.FixedTrack)
            {
                int temp_width = High - Low;

                if (High > sample_rate / 2)  // off the top edge of the world
                {
                    int diff_high = High - sample_rate / 2;
                    int grey_high = W - (int)((float)(diff_high * W) / temp_width);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(128, Color.SlateGray)),	// draw here be dragons
                        grey_high, top, W, H - top);
                    if (filter_left_x > grey_high)
                        console.OffScale = true;
                    else
                        console.OffScale = false;
                }
                if (Low < -sample_rate / 2)  // off the bottom edge of the world
                {
                    int diff_low = Math.Abs(Low + sample_rate / 2);
                    int grey_low = (int)((float)(diff_low * W) / temp_width);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(128, Color.SlateGray)),	// draw here be dragons
                        0, top, grey_low, H - top);
                    if (filter_left_x < grey_low)
                        console.OffScale = true;
                    else
                        console.OffScale = false;
                }
            }

            if (draw_tx_signal &&
				(rx1_dsp_mode != DSPMode.CWL && rx1_dsp_mode != DSPMode.CWU))
			{
				// get tx filter limits
				if(!split_enabled)  // N/A in K3 fsk modes
				{
					filter_left_x = (int)((float)(tx_filter_low - Low + xit_hz - rit_hz) / (High - Low) * W);
					filter_right_x = (int)((float)(tx_filter_high - Low + xit_hz - rit_hz) / (High - Low) * W);
				}
				else
				{
					filter_left_x = (int)((float)(tx_filter_low - Low + xit_hz - rit_hz + (vfob_hz - vfoa_hz)) / (High - Low) * W);
					filter_right_x = (int)((float)(tx_filter_high - Low + xit_hz - rit_hz + (vfob_hz - vfoa_hz)) / (High - Low) * W);
				}
				
				g.DrawLine(tx_filter_pen, filter_left_x, top, filter_left_x, H);		// draw tx filter overlay
				g.DrawLine(tx_filter_pen, filter_right_x, top, filter_right_x, H);	// draw tx filter overlay
                // for a thicker line add these:
				//g.DrawLine(tx_filter_pen, filter_left_x+1, top, filter_left_x+1, H);	// draw tx filter overlay
				//g.DrawLine(tx_filter_pen, filter_right_x+1, top, filter_right_x+1, H);// draw tx filter overlay
			}

            if (draw_tx_signal &&
				(rx1_dsp_mode == DSPMode.CWL || rx1_dsp_mode == DSPMode.CWU))
			{
				int cw_line_x;
				if(!split_enabled)
					cw_line_x = (int)((float)(- Low + xit_hz - rit_hz)/(High - Low) * W);
				else
					cw_line_x = (int)((float)(- Low + xit_hz - rit_hz + (vfob_hz - vfoa_hz)) / (High - Low) * W);

				g.DrawLine(tx_filter_pen, cw_line_x, top, cw_line_x, H);
                // add this for thicker line:
				//g.DrawLine(tx_filter_pen, cw_line_x+1, top, cw_line_x+1, H);
			}

            // Draw 0Hz vertical line if visible
            if (center_line_x >= 0 && center_line_x <= W)
            {
                g.DrawLine(new Pen(grid_zero_color), center_line_x, top, center_line_x, H);
                //g.DrawLine(new Pen(grid_zero_color), center_line_x-1, top, center_line_x-1, H);
            }

            if (show_freq_offset)
            {
                g.DrawString("0", font9, grid_zero_brush, center_line_x - 5, 2);
            }

			double vfo;
			
			vfo = vfoa_hz + rit_hz;

			long vfo_round = ((long)(vfo/freq_step_size))*freq_step_size;
			long vfo_delta = (long)(vfo - vfo_round);

			int f_steps = (width/freq_step_size)+1;

			// Draw vertical lines
			for(int i=-1; i<f_steps+1; i++)
			{
				string label;
				int offsetL;
				int offsetR;

				int fgrid = i*freq_step_size + (Low/freq_step_size)*freq_step_size;
				double actual_fgrid = ((double)(vfo_round+fgrid))/1000000;
				int vgrid = (int)((double)(fgrid-vfo_delta-Low)/(High-Low)*W);

                // This for writing band edge freq in red
                if (!show_freq_offset)
				{
                    double not_this_edge = 0;

                    for (int k = 0; k < band_edge_list.Length; k++)
                    {
                        double region_edge = (double)band_edge_list[k] / 1000000;
                        if (actual_fgrid == region_edge)
                        {
                            not_this_edge = region_edge;
                            //g.DrawLine(new Pen(band_edge_color), vgrid, top, vgrid, H); // BandText overrrides?

                            label = actual_fgrid.ToString("f3");
                            if (actual_fgrid < 10) offsetL = (int)((label.Length + 1) * 4.1) - 14;
                            else if (actual_fgrid < 100.0) offsetL = (int)((label.Length + 1) * 4.1) - 11;
                            else offsetL = (int)((label.Length + 1) * 4.1) - 8;

                            // Writes band edge frequency in band_edge_color
                            g.DrawString(label, font9, band_edge_brush, vgrid - offsetL, 2);

                            if (k == 1)
                            {
                                int fgrid_2 = ((i + 1) * freq_step_size) + (int)((Low / freq_step_size) * freq_step_size);
                                int x_2 = (int)(((float)(fgrid_2 - vfo_delta - Low) / width * W));
                                float scale = (float)(x_2 - vgrid) / inbetweenies;

                                for (int j = 1; j < inbetweenies; j++)
                                {
                                    float x3 = (float)vgrid + (j * scale);
                                    g.DrawLine(grid_pen, x3, top, x3, H);
                                }
                            }
                        }
                    }

                    if(grid_control)
                    {
                        g.DrawLine(grid_pen, vgrid, top, vgrid, H);			//wa6ahl

                        int fgrid_2 = ((i + 1) * freq_step_size) + (int)((Low / freq_step_size) * freq_step_size);
                        int x_2 = (int)(((float)(fgrid_2 - vfo_delta - Low) / width * W));
                        float scale = (float)(x_2 - vgrid) / inbetweenies;

                        for (int j = 1; j < inbetweenies; j++)
                        {
                            float x3 = (float)vgrid + (j * scale);
                            g.DrawLine(grid_pen_inb, x3, top, x3, H);
                        }
                    }

                    if (((double)((int)(actual_fgrid * 1000))) == actual_fgrid * 1000)
                    {
                        label = actual_fgrid.ToString("f3"); //wa6ahl

                        //if(actual_fgrid > 1300.0)
                        //	label = label.Substring(label.Length-4);

                        if (actual_fgrid < 10) offsetL = (int)((label.Length + 1) * 4.1) - 14;
                        else if (actual_fgrid < 100.0) offsetL = (int)((label.Length + 1) * 4.1) - 11;
                        else offsetL = (int)((label.Length + 1) * 4.1) - 8;
                    }
                    else
                    {
                        string temp_string;
                        int jper;
                        label = actual_fgrid.ToString("f4");
                        temp_string = label;
                        jper = label.IndexOf('.') + 4;
                        label = label.Insert(jper, " ");

                        //if(actual_fgrid > 1300.0)
                        //	label = label.Substring(label.Length-4);

                        if (actual_fgrid < 10) offsetL = (int)((label.Length) * 4.1) - 14;
                        else if (actual_fgrid < 100.0) offsetL = (int)((label.Length) * 4.1) - 11;
                        else offsetL = (int)((label.Length) * 4.1) - 8;
                    }

                    // This writes the non-band_edge frequencies
                    if (actual_fgrid != not_this_edge)
                        g.DrawString(label, font9, grid_text_brush, vgrid - offsetL, 2);

                }
				else
				{
					vgrid = Convert.ToInt32((double)-(fgrid-Low)/(Low-High)*W);	//wa6ahl
					g.DrawLine(grid_pen, vgrid, top, vgrid, H);			//wa6ahl

					double new_fgrid = (vfoa_hz + fgrid) / 1000000;

					label = fgrid.ToString(); 
					offsetL = (int)((label.Length+1)*4.1);
					offsetR = (int)(label.Length*4.1);
					if ((vgrid-offsetL >=0) && (vgrid+offsetR < W) && (fgrid != 0))
					{
						g.DrawString(label, font9, grid_text_brush, vgrid-offsetL, 2);
					}
				}
			}

            // This draws our band_edge marker lines
            for (int i = 0; i < band_edge_list.Length; i++)
            {
                double band_edge_offset = band_edge_list[i] - vfo;
                if (band_edge_offset >= Low && band_edge_offset <= High)
                {
                    int temp_vline = (int)((double)(band_edge_offset - Low) / width * W);//wa6ahl
                    g.DrawLine(band_edge_pen, temp_vline, top, temp_vline, H);//wa6ahl
                }
                //if(i == 1 && !show_freq_offset) break;
            }

            if (grid_control)
            {
                // Draw horizontal lines for dBm
                for (int i = 0; i < h_steps; i++)
                {
                    int xOffset = 0;
                    int y = 0;
                    int num = 0;

                    // Draw horizontal lines and labels
                    if (i != 0) // avoid intersecting vertical and horizontal labels
                    {
                        string label = "";

                        num = spectrum_grid_max - i * grid_step;

                        label = num.ToString();
                        y = (int)((double)(spectrum_grid_max - num) * H / y_range);
                        g.DrawLine(hgrid_pen, 0, y, W, y);

                        // position all numbers neatly:
                        if (label.Length == 3 && !label.Contains("-"))
                            xOffset = (int)g.MeasureString("-", font9).Width - 4;
                        else if (label.Length == 2 && !label.Contains("-"))
                            xOffset = (int)g.MeasureString("", font9).Width + 10;
                        else if (label.Length == 3)
                            xOffset = (int)g.MeasureString("-", font9).Width - 2;
                        else if (label.Length == 2)
                            xOffset = (int)g.MeasureString("-", font9).Width + 4;
                        else if (label.Length == 1 && !label.Contains("-"))
                            xOffset = (int)g.MeasureString("-", font9).Width + 8;
                        else if (label.Length == 1)
                            xOffset = (int)g.MeasureString("", font9).Width + 12;
                        int offset = (int)(label.Length * 4.1);
                        SizeF size = g.MeasureString(label, font9);

                        int x = 0;
                        switch (display_label_align)
                        {
                            case DisplayLabelAlignment.LEFT:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.CENTER:
                                x = center_line_x + xOffset;
                                break;
                            case DisplayLabelAlignment.RIGHT:
                                x = (int)(W - size.Width - 3);
                                break;
                            case DisplayLabelAlignment.AUTO:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.OFF:
                                x = W;
                                break;
                        }

                        y -= 8;
                        if (y > 12) // slides dB labels out of the way on resize
                            g.DrawString(label, font9, grid_text_brush, x, y);
                    }
                }
            }

            // draw long cursor & filter overlay
            if (current_click_tune_mode != ClickTuneMode.Off)
            {
                Pen p;
                if (current_click_tune_mode == ClickTuneMode.VFOA)
                    p = grid_text_pen;
                else p = new Pen(Color.Red);

                if (ClickTuneFilter)
                {
                    double freq_low = freq + filter_low;
                    double freq_high = freq + filter_high;
                    int x1 = (int)((freq_low - Low) / (High - Low) * W);
                    int x2 = (int)((freq_high - Low) / (High - Low) * W);
                    //g.FillRectangle(display_filter_brush, x1, top, x2 - x1, H - top);

                    if (display_cursor_y < H+H && display_cursor_y > 0)
                    {
                        if (rx1_dsp_mode == DSPMode.CWL || rx1_dsp_mode == DSPMode.CWU)
                        {
                            g.FillRectangle(display_filter_brush, display_cursor_x -
                                ((x2 - x1) / 2), top, x2 - x1, H - top);
                        }
                        else
                        {
                            g.FillRectangle(display_filter_brush, x1, top, x2 - x1, H - top);
                        }
                    }
                }
                // draw long cursor

                g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H);
                if (ShowCTHLine) g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
            }
		}

		private static void DrawScopeGrid(ref Graphics g, int W, int H, bool bottom)
		{
			// draw background
			//if(bottom) g.FillRectangle(new SolidBrush(display_background_color), 0, H, W, H);
			//else g.FillRectangle(new SolidBrush(display_background_color), 0, 0, W, H);

			if(bottom)
			{
				g.DrawLine(new Pen(grid_color), 0, H+H/2, W, H+H/2);	// draw horizontal line
				g.DrawLine(new Pen(grid_color), W/2, H, W/2, H+H);	// draw vertical line
			}
			else
			{
				g.DrawLine(new Pen(grid_color), 0, H/2, W, H/2);	// draw horizontal line
				g.DrawLine(new Pen(grid_color), W/2, 0, W/2, H);	// draw vertical line
			}
		}

		private static void DrawSpectrumGrid(ref Graphics g, int W, int H, bool bottom)
		{
			// draw background
			g.FillRectangle(new SolidBrush(display_background_color), 0, 0, W, H);

			int low = 0;								// init limit variables
			int high = 0;

			int center_line_x = (int)(-(double)low/(high-low)*W);

			low = rx_display_low;				// get RX display limits
			high = rx_display_high;             // spectrum grid

			int mid_w = W/2;
			int[] step_list = {10, 20, 25, 50};
			int step_power = 1;
			int step_index = 0;
			int freq_step_size = 50;
			int y_range = spectrum_grid_max - spectrum_grid_min;
			int grid_step = spectrum_grid_step;
			//if(split_display) grid_step *= 2;

			if(high == 0)
			{
				int f = -low;
				// Calculate horizontal step size
				while(f/freq_step_size > 7)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				float pixel_step_size = (float)(W*freq_step_size/f);

				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int x = W-(int)Math.Floor(i*pixel_step_size);	// for negative numbers
					
					g.DrawLine(grid_pen, x, 0, x, H);				// draw right line
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offset = (int)((label.Length+1)*4.1);
					if(x-offset >= 0)
					{
						g.DrawString("-"+label, font9, grid_text_brush, x-offset, 2);
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				num_steps = V/grid_step;
				pixel_step_size = H/num_steps;

				for(int i=1; i<num_steps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);

					g.DrawLine(grid_pen, 0, y, W, y);

					// Draw horizontal line labels
                    string label = num.ToString();
                    if (label.Length == 3)
                        xOffset = (int)g.MeasureString("-", font9).Width - 2;
                    int offset = (int)(label.Length * 4.1);
                    SizeF size = g.MeasureString(label, font9);

                    int x = 0;
                    switch (display_label_align)
                    {
                        case DisplayLabelAlignment.LEFT:
                            x = xOffset + 3;
                            break;
                        case DisplayLabelAlignment.CENTER:
                            x = center_line_x + xOffset;
                            break;
                        case DisplayLabelAlignment.RIGHT:
                            x = (int)(W - size.Width - 3);
                            break;
                        case DisplayLabelAlignment.AUTO:
                            x = xOffset + 3;
                            break;
                        case DisplayLabelAlignment.OFF:
                            x = W;
                            break;
                    }

                    y -= 8;
                    if (y + 9 < H)
                    {
                        g.DrawString(label, font9, grid_text_brush, x, y);
                    }
				}

				// Draw middle vertical line
				g.DrawLine(new Pen(grid_zero_color), W-1, 0, W-1, H);
				g.DrawLine(new Pen(grid_zero_color), W-2, 0, W-2, H);
			}
			else if(low == 0)
			{
				int f = high;
				// Calculate horizontal step size
				while(f/freq_step_size > 7)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				float pixel_step_size = (float)(W*freq_step_size/f);
				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int x = (int)Math.Floor(i*pixel_step_size);// for positive numbers
					
					g.DrawLine(grid_pen, x, 0, x, H);				// draw right line
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offset = (int)(label.Length*4.1);
					if(x-offset+label.Length*7 < W)
					{
						g.DrawString(label, font9, grid_text_brush, x-offset, 2);
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				int numSteps = V/grid_step;
				pixel_step_size = H/numSteps;
				for(int i=0; i<numSteps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);

					g.DrawLine(grid_pen, 0, y, W, y);

					// Draw horizontal line labels
                    if (i != 0) // avoid intersecting vertical and horizontal labels
                    {
                        string label = num.ToString();
                        if (label.Length == 3)
                            xOffset = (int)g.MeasureString("-", font9).Width - 2;
                        int offset = (int)(label.Length * 4.1);
                        SizeF size = g.MeasureString(label, font9);

                        int x = 0;
                        switch (display_label_align)
                        {
                            case DisplayLabelAlignment.LEFT:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.CENTER:
                                x = center_line_x + xOffset;
                                break;
                            case DisplayLabelAlignment.RIGHT:
                                x = (int)(W - size.Width - 3);
                                break;
                            case DisplayLabelAlignment.AUTO:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.OFF:
                                x = W;
                                break;
                        }

                        y -= 8;
                        if (y > 12)
                        {
                            g.DrawString(label, font9, grid_text_brush, x, y);
                        }
                    }
				}

				// Draw middle vertical line
				g.DrawLine(new Pen(grid_zero_color), 0, 0, 0, H);
				g.DrawLine(new Pen(grid_zero_color), 1, 0, 1, H);
			}
			else if(low < 0 && high > 0)
			{
				int f = high;

				// Calculate horizontal step size
				while(f/freq_step_size > 4)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				int pixel_step_size = W/2*freq_step_size/f;
				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int xLeft = mid_w-(i*pixel_step_size);			// for negative numbers
					int xRight = mid_w+(i*pixel_step_size);		// for positive numbers
					g.DrawLine(grid_pen, xLeft, 0, xLeft, H);		// draw left line
					g.DrawLine(grid_pen, xRight, 0, xRight, H);		// draw right line
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offsetL = (int)((label.Length+1)*4.1);
					int offsetR = (int)(label.Length*4.1);
					if(xLeft-offsetL >= 0)
					{
						g.DrawString("-"+label, font9, grid_text_brush, xLeft-offsetL, 2);
						g.DrawString(label, font9, grid_text_brush, xRight-offsetR, 2);
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				int numSteps = V/grid_step;
				pixel_step_size = H/numSteps;
				for(int i=0; i<numSteps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);
					g.DrawLine(grid_pen, 0, y, W, y);

					// Draw horizontal line labels
                    if (i != 0) // avoid intersecting vertical and horizontal labels
                    {
                        string label = num.ToString();
                        if (label.Length == 3)
                            xOffset = (int)g.MeasureString("-", font9).Width - 2;
                        int offset = (int)(label.Length * 4.1);
                        SizeF size = g.MeasureString(label, font9);

                        int x = 0;
                        switch (display_label_align)
                        {
                            case DisplayLabelAlignment.LEFT:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.CENTER:
                                x = center_line_x + xOffset;
                                break;
                            case DisplayLabelAlignment.RIGHT:
                                x = (int)(W - size.Width - 3);
                                break;
                            case DisplayLabelAlignment.AUTO:
                                x = xOffset + 3;
                                break;
                            case DisplayLabelAlignment.OFF:
                                x = W;
                                break;
                        }

                        y -= 8;
                        if (y > 12)
                        {
                            g.DrawString(label, font9, grid_text_brush, x, y);
                        }
                    }
				}

				// Draw middle vertical line
				g.DrawLine(new Pen(grid_zero_color), mid_w, 0, mid_w, H);
				g.DrawLine(new Pen(grid_zero_color), mid_w-1, 0, mid_w-1, H);
			}
		}

        private static void DrawWaterfallGrid(ref Graphics g, int W, int H, int rx, bool bottom)
        {
            // draw background
            if (bottom) g.FillRectangle(new SolidBrush(Color.Black), 0, H, W, H);
            else g.FillRectangle(new SolidBrush(Color.Black), 0, 0, W, H);

            int low = rx_display_low;					// initialize variables
            int high = rx_display_high;                 // waterfall grid
            int mid_w = W / 2;
            int[] step_list = { 10, 20, 25, 50 };
            int step_power = 1;
            int step_index = 0;
            int freq_step_size = 50;

            int y_range = spectrum_grid_max - spectrum_grid_min;
            int filter_low = 0;
            int filter_high = 0;

            int center_line_x = (int)(-(double)low / (high - low) * W);

            filter_low = rx1_filter_low;
            filter_high = rx1_filter_high;

            // F5VNB: reposition grid and passband for offset modes
            switch (rx1_dsp_mode) // waterfall grid and passband
            {
                case DSPMode.CWL:
                    filter_low += cw_pitch;
                    filter_high += cw_pitch;
                    break;
                case DSPMode.CWU:
                    filter_low -= cw_pitch;
                    filter_high -= cw_pitch;
                    break;
                case DSPMode.DIGL:
                    filter_low += digimode_offset;
                    filter_high += digimode_offset;
                    break;
                case DSPMode.DIGU:
                    filter_low -= digimode_offset;
                    filter_high -= digimode_offset;
                    break;
                default:
                    break;
            }

            // Calculate horizontal step size
            int width = high - low;
            while (width / freq_step_size > 10)
            {
                freq_step_size = step_list[step_index] * (int)Math.Pow(10.0, step_power);
                step_index = (step_index + 1) % 4;
                if (step_index == 0) step_power++;
            }
            double w_pixel_step = (double)W * freq_step_size / width;
            int w_steps = width / freq_step_size;

            int top = (int)((double)spectrum_grid_step * H / y_range);
            if (bottom) top *= 2;

            double vfo;

            vfo = vfoa_hz + rit_hz;

            long vfo_round = ((long)(vfo / freq_step_size)) * freq_step_size;
            long vfo_delta = (long)(vfo - vfo_round);

            int f_steps = (width / freq_step_size) + 1;
            // Draw vertical lines
            for (int i = -1; i < f_steps + 1; i++)
            {
                string label;
                int offsetL;
                int offsetR;

                int fgrid = i * freq_step_size + (low / freq_step_size) * freq_step_size;
                double actual_fgrid = ((double)(vfo_round + fgrid)) / 1000000;
                int vgrid = (int)((double)(fgrid - vfo_delta - low) / (high - low) * W);

                if (!show_freq_offset)
                {
                    double not_this_edge = 0;
                    for (int k = 0; k < band_edge_list.Length; k++)
                    {
                        double region_edge = (double)band_edge_list[k] / 1000000;
                        if (actual_fgrid == region_edge)
                        {
                            not_this_edge = region_edge;

                            label = actual_fgrid.ToString("f3");
                            if (actual_fgrid < 10) offsetL = (int)((label.Length + 1) * 4.1) - 14;
                            else if (actual_fgrid < 100.0) offsetL = (int)((label.Length + 1) * 4.1) - 11;
                            else offsetL = (int)((label.Length + 1) * 4.1) - 8;

                            if (bottom) g.DrawString(label, font9, band_edge_brush, vgrid - offsetL, H + 2);
                            else g.DrawString(label, font9, band_edge_brush, vgrid - offsetL, 2);
                        }
                    }

                    if (((double)((int)(actual_fgrid * 1000))) == actual_fgrid * 1000)
                    {
                        label = actual_fgrid.ToString("f3"); //wa6ahl

                        //if(actual_fgrid > 1300.0)
                        //	label = label.Substring(label.Length-4);

                        if (actual_fgrid < 10) offsetL = (int)((label.Length + 1) * 4.1) - 14;
                        else if (actual_fgrid < 100.0) offsetL = (int)((label.Length + 1) * 4.1) - 11;
                        else offsetL = (int)((label.Length + 1) * 4.1) - 8;
                    }
                    else
                    {
                        string temp_string;
                        int jper;
                        label = actual_fgrid.ToString("f4");
                        temp_string = label;
                        jper = label.IndexOf('.') + 4;
                        label = label.Insert(jper, " ");

                        //if(actual_fgrid > 1300.0)
                        //	label = label.Substring(label.Length-4);

                        if (actual_fgrid < 10) offsetL = (int)((label.Length) * 4.1) - 14;
                        else if (actual_fgrid < 100.0) offsetL = (int)((label.Length) * 4.1) - 11;
                        else offsetL = (int)((label.Length) * 4.1) - 8;

                    }
                    // This writes the non-band_edge frequencies
                    if (actual_fgrid != not_this_edge)
                    {
                        if (bottom) g.DrawString(label, font9, grid_text_brush, vgrid - offsetL, H + 2);
                        else g.DrawString(label, font9, grid_text_brush, vgrid - offsetL, 2);
                    }
                }
                else
                {
                    vgrid = Convert.ToInt32((double)-(fgrid - low) / (low - high) * W);	//wa6ahl

                    double new_fgrid = (vfoa_hz + fgrid) / 1000000;

                    label = fgrid.ToString();
                    offsetL = (int)((label.Length + 1) * 4.1);
                    offsetR = (int)(label.Length * 4.1);
                    if ((vgrid - offsetL >= 0) && (vgrid + offsetR < W) && (fgrid != 0))
                    {
                        if (bottom) g.DrawString(label, font9, grid_text_brush, vgrid - offsetL, H + 2);
                        else g.DrawString(label, font9, grid_text_brush, vgrid - offsetL, 2);
                    }
                }
            }

            // shows centre line with 0 at each end in offset
            if (show_freq_offset)
            {
                if (bottom) g.DrawString("0", font9, grid_zero_brush, center_line_x - 5, H + 2);
                else g.DrawString("0", font9, grid_zero_brush, center_line_x - 5, 2);
            }
        }

		private static void DrawOffBackground(Graphics g, int W, int H, bool bottom)
		{
			// draw background
			if(bottom) g.FillRectangle(display_background_brush, 0, H, W, H);
			else g.FillRectangle(display_background_brush, 0, 0, W, H);
		}

		private static float[] scope_min = new float[W];
		public static float[] ScopeMin
		{
			get { return scope_min; }
			set { scope_min = value; }
		}

		private static float[] scope_max = new float[W];
		public static float[] ScopeMax
		{
			get { return scope_max; }
			set { scope_max = value; }
		}

		unsafe private static bool DrawScope(Graphics g, int W, int H, bool bottom)
		{
			if(scope_min.Length < W) 
			{
				scope_min = new float[W];
				Audio.ScopeMin = scope_min;
			}
			if(scope_max.Length < W)
			{
				scope_max = new float[W];
				Audio.ScopeMax = scope_max;
			}

			DrawScopeGrid(ref g, W, H, bottom);

			Point[] points = new Point[W*2];			// create Point array
			for(int i=0; i<W; i++)						// fill point array
			{	
				int pixel = 0;
				if(bottom) pixel = (int)(H/2 * scope_max[i]);
				else pixel = (int)(H/2 * scope_max[i]);
				int y = H/2 - pixel;
				points[i].X = i;
				points[i].Y = y;
				if(bottom) points[i].Y += H;

				if(bottom) pixel = (int)(H/2 * scope_min[i]);
				else pixel = (int)(H/2 * scope_min[i]);
				y = H/2 - pixel;
				points[W*2-1-i].X = i;
				points[W*2-1-i].Y = y;
				if(bottom)points[W*2-1-i].Y += H;
				//if(points[W*2-1-i].Y == points[i].Y)
				//	points[W*2-1-i].Y += 1;
			}

			// draw the connected points
			g.DrawLines(data_line_pen, points);
			g.FillPolygon(new SolidBrush(data_line_pen.Color), points);

			// draw long cursor
			if(current_click_tune_mode != ClickTuneMode.Off)
			{
				Pen p;
				if(current_click_tune_mode == ClickTuneMode.VFOA)
					p = new Pen(grid_text_color);
				else p = new Pen(Color.Red);
				if(bottom) g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H+H);
				else g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H);
				g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
			}

			return true;
		}

		private static Point[] points;
		unsafe static private bool DrawSpectrum(Graphics g, int W, int H, bool bottom)
		{
			if (grid_control) DrawSpectrumGrid(ref g, W, H, bottom);
			if(points == null || points.Length < W) 
				points = new Point[W];			// array of points to display
			float slope = 0.0f;						// samples to process per pixel
			int num_samples = 0;					// number of samples to process
			int start_sample_index = 0;				// index to begin looking at samples
			int low = 0;
			int high = 0;
			float local_max_y = float.MinValue;

			low = rx_display_low;
			high = rx_display_high;             //spectrum

			int yRange = spectrum_grid_max - spectrum_grid_min;

			if(!bottom && data_ready)
			{
				fixed(void *rptr = &new_display_data[0])
					fixed(void *wptr = &current_display_data[0])
						Win32.memcpy(wptr, rptr, BUFFER_SIZE*sizeof(float));

				data_ready = false;
			}

			if(!bottom && average_on)
				console.UpdateRX1DisplayAverage(rx1_average_buffer, current_display_data);

			if(!bottom && peak_on)
				UpdateDisplayPeak(rx1_peak_buffer, current_display_data);

			start_sample_index = (BUFFER_SIZE>>1) + (int)((low * BUFFER_SIZE) / sample_rate);
			num_samples = (int)((high - low) * BUFFER_SIZE / sample_rate);

			if (start_sample_index < 0) start_sample_index = 0;
			if ((num_samples - start_sample_index) > (BUFFER_SIZE+1))
				num_samples = BUFFER_SIZE - start_sample_index;

			slope = (float)num_samples/(float)W;
			for(int i=0; i<W; i++)
			{
				float max = float.MinValue;
				float dval = i*slope + start_sample_index;
				int lindex = (int)Math.Floor(dval);
				if(!bottom)
				{
					if (slope <= 1) 
						max =  current_display_data[lindex]*((float)lindex-dval+1) + current_display_data[lindex+1]*(dval-(float)lindex);
					else 
					{
						int rindex = (int)Math.Floor(dval + slope);
						if (rindex > BUFFER_SIZE) rindex = BUFFER_SIZE;
						for(int j=lindex;j<rindex;j++)
							if (current_display_data[j] > max) max=current_display_data[j];
					}
				}

				if(!bottom) max += rx1_display_cal_offset;

				if(max > local_max_y)
				{
					local_max_y = max;
					max_x = i;
				}

				points[i].X = i;
                points[i].Y = (int)Math.Min((Math.Floor((spectrum_grid_max - max) * H / yRange)), H);
				if(bottom) points[i].Y += H;
			}

			max_y = local_max_y;

			g.DrawLines(data_line_pen, points);

			// draw long cursor
			if(current_click_tune_mode != ClickTuneMode.Off)
			{
				Pen p;
				if(current_click_tune_mode == ClickTuneMode.VFOA)
					p = grid_text_pen;
				else p = new Pen(Color.Red);
				if(bottom)
				{
					g.DrawLine(p, display_cursor_x, H, display_cursor_x, H+H);
					g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
				}
				else
				{
					g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H);
					g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
				}
			}

			return true;
		}

		private static int waterfall_update_period = 100; // in ms
		public static int WaterfallUpdatePeriod
		{
			get { return waterfall_update_period; }
			set { waterfall_update_period = value; }
		}

        private static HiPerfTimer timer_waterfall = new HiPerfTimer();
        private static float[] waterfall_data;
        unsafe static private bool DrawWaterfall(Graphics g, int W, int H, int rx, bool bottom)
        {
            DrawWaterfallGrid(ref g, W, H, rx, bottom);
            if (waterfall_data == null || waterfall_data.Length < W)
                waterfall_data = new float[W];		// array of points to display
            float slope = 0.0F;						// samples to process per pixel
            int num_samples = 0;					// number of samples to process
            int start_sample_index = 0;				// index to begin looking at samples
            int Low = rx_display_low;
            int High = rx_display_high;
            int yRange = spectrum_grid_max - spectrum_grid_min;
            float local_max_y = float.MinValue;
            float local_min_y_w3sz = float.MaxValue;  //added by w3sz
            float display_min_w3sz = float.MaxValue; //added by w3sz
            float display_max_w3sz = float.MinValue; //added by w3sz
            float min_y_w3sz = float.MaxValue;  //w3sz
            int R = 0, G = 0, B = 0;
            
            // F5VNB: reposition waterfall in grid
            switch (rx1_dsp_mode) // waterfall position
            {
                case DSPMode.CWL:
                    Low -= cw_pitch;
                    High -= cw_pitch;
                    break;
                case DSPMode.CWU:
                    Low += cw_pitch;
                    High += cw_pitch;
                    break;
                case DSPMode.DIGL:
                    if (digimode == 1 || digimode == 2)
                    {
                        Low -= digimode_offset - 85;
                        High -= digimode_offset - 85;
                    }
                    else if (digimode != 0)
                    {
                        Low -= digimode_offset;
                        High -= digimode_offset;
                    }
                    break;
                case DSPMode.DIGU:
                    if (digimode == 1 || digimode == 2)
                    {
                        Low += digimode_offset - 85;
                        High += digimode_offset - 85;
                    }
                    else if (digimode != 0)
                    {
                        Low += digimode_offset;
                        High += digimode_offset;
                    }
                    break;
            }

            if (data_ready)
            {
                // get new data
                // fixed (void* rptr = &new_display_data[0])
                // fixed (void* wptr = &current_display_data[0])
                //  Win32.memcpy(wptr, rptr, BUFFER_SIZE * sizeof(float));
                Array.Copy(new_display_data, current_display_data, current_display_data.Length); // Waterfall

                data_ready = false;
            }

            console.UpdateRX1DisplayAverage(rx1_average_buffer, current_display_data);

            if (peak_on)
                UpdateDisplayPeak(rx1_peak_buffer, current_display_data);

            int duration = 0;

            timer_waterfall.Stop();
            duration = (int)timer_waterfall.DurationMsec;

            if (duration > waterfall_update_period)
            {
                timer_waterfall.Start();
                num_samples = (High - Low);

                // WA3OFF begin
                //				start_sample_index = (BUFFER_SIZE>>1) +(int)((Low * BUFFER_SIZE) / sample_rate);
                //				num_samples = (int)((High - Low) * BUFFER_SIZE / sample_rate);
                //				if (start_sample_index < 0) start_sample_index += 4096;
                start_sample_index = (BUFFER_SIZE >> 1) + (int)(((long)Low * BUFFER_SIZE) / sample_rate);
                num_samples = (int)((long)(High - Low) * BUFFER_SIZE / sample_rate);
                if (start_sample_index < 0) start_sample_index += BUFFER_SIZE;
                // WA3OFF end
                if ((num_samples - start_sample_index) > (BUFFER_SIZE + 1))
                    num_samples = BUFFER_SIZE - start_sample_index;

                slope = (float)num_samples / (float)W;
                for (int i = 0; i < W; i++)
                {
                    float max = float.MinValue;
                    float dval = i * slope + start_sample_index;
                    int lindex = (int)Math.Floor(dval);
                    int rindex = (int)Math.Floor(dval + slope);

                    if (slope <= 1.0 || lindex == rindex)
                    {
                        // WA3OFF begin
                        //							max =  current_display_data[lindex%4096]*((float)lindex-dval+1) + current_display_data[(lindex+1)%4096]*(dval-(float)lindex);
                        max = current_display_data[lindex % BUFFER_SIZE] * ((float)lindex - dval + 1) + current_display_data[(lindex + 1) % BUFFER_SIZE] * (dval - (float)lindex);
                        // WA3OFF end
                    }
                    else
                    {
                        for (int j = lindex; j < rindex; j++)
                            // WA3OFF begin
                            //								if (current_display_data[j%4096] > max) max=current_display_data[j%4096];
                            if (current_display_data[j % BUFFER_SIZE] > max) max = current_display_data[j % BUFFER_SIZE];
                        // WA3OFF end
                    }

                    max += rx1_display_cal_offset;

                    // WA3OFF begin
                    max += fft_size_cal_offset;
                    // WA3OFF end

                    if (max > local_max_y)
                    {
                        local_max_y = max;
                        max_x = i;
                    }

                    //below added by w3sz
                    if (max < local_min_y_w3sz)
                    {
                        local_min_y_w3sz = max;
                    }
                    //end of addition by w3sz

                    waterfall_data[i] = max;
                }

                max_y = local_max_y;
                min_y_w3sz = local_min_y_w3sz;

                BitmapData bitmapData;

                bitmapData = waterfall_bmp.LockBits(
                    new Rectangle(0, 0, waterfall_bmp.Width, waterfall_bmp.Height),
                    ImageLockMode.ReadWrite,
                    waterfall_bmp.PixelFormat);

                int pixel_size = 3;
                byte* row = null;

                // first scroll image
                int total_size = bitmapData.Stride * bitmapData.Height;		// find buffer size
                Win32.memcpy(new IntPtr((int)bitmapData.Scan0 + bitmapData.Stride).ToPointer(),
                    bitmapData.Scan0.ToPointer(),
                    total_size - bitmapData.Stride);

                row = (byte*)bitmapData.Scan0;

                #region Waterfall Palettes

                switch (color_scheme)
                {
                    #region Original

                    case (ColorScheme.Original):

                        {
                            // draw new data
                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)		// if less than low threshold, just use low color
                                {
                                    R = waterfall_low_color.R;
                                    G = waterfall_low_color.G;
                                    B = waterfall_low_color.B;
                                }
                                else if (waterfall_data[i] >= waterfall_high_threshold)// if more than high threshold, just use high color
                                {
                                    R = waterfall_high_color.R;
                                    G = waterfall_high_color.G;
                                    B = waterfall_high_color.B;
                                }
                                else // use a color between high and low
                                {
                                    float percent = (waterfall_data[i] - waterfall_low_threshold) / (waterfall_high_threshold - waterfall_low_threshold);
                                    if (percent <= 0.5)	// use a gradient between low and mid colors
                                    {
                                        percent *= 2;

                                        R = (int)((1 - percent) * waterfall_low_color.R + percent * waterfall_mid_color.R);
                                        G = (int)((1 - percent) * waterfall_low_color.G + percent * waterfall_mid_color.G);
                                        B = (int)((1 - percent) * waterfall_low_color.B + percent * waterfall_mid_color.B);
                                    }
                                    else				// use a gradient between mid and high colors
                                    {
                                        percent = (float)(percent - 0.5) * 2;

                                        R = (int)((1 - percent) * waterfall_mid_color.R + percent * waterfall_high_color.R);
                                        G = (int)((1 - percent) * waterfall_mid_color.G + percent * waterfall_high_color.G);
                                        B = (int)((1 - percent) * waterfall_mid_color.B + percent * waterfall_high_color.B);
                                    }
                                }
                            end:
                                // set pixel color
                                row[i * pixel_size + 0] = (byte)B;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)R;
                            }

                        }
                        //waterfall_data[i] = (float)i/W*(waterfall_high_threshold - waterfall_low_threshold) + waterfall_low_threshold;
                        break;

                    #endregion

                    #region Enhanced

                    case (ColorScheme.Enhanced):
                        {

                            // draw new data
                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)
                                {
                                    R = waterfall_low_color.R;
                                    G = waterfall_low_color.G;
                                    B = waterfall_low_color.B;
                                }
                                else if (waterfall_data[i] >= waterfall_high_threshold)
                                {
                                    R = 192;
                                    G = 124;
                                    B = 255;
                                }
                                else // value is between low and high
                                {
                                    float range = waterfall_high_threshold - waterfall_low_threshold;
                                    float offset = waterfall_data[i] - waterfall_low_threshold;
                                    float overall_percent = offset / range; // value from 0.0 to 1.0 where 1.0 is high and 0.0 is low.

                                    if (overall_percent < (float)2 / 9) // background to blue
                                    {
                                        float local_percent = overall_percent / ((float)2 / 9);
                                        R = (int)((1.0 - local_percent) * waterfall_low_color.R);
                                        G = (int)((1.0 - local_percent) * waterfall_low_color.G);
                                        B = (int)(waterfall_low_color.B + local_percent * (255 - waterfall_low_color.B));
                                    }
                                    else if (overall_percent < (float)3 / 9) // blue to blue-green
                                    {
                                        float local_percent = (overall_percent - (float)2 / 9) / ((float)1 / 9);
                                        R = 0;
                                        G = (int)(local_percent * 255);
                                        B = 255;
                                    }
                                    else if (overall_percent < (float)4 / 9) // blue-green to green
                                    {
                                        float local_percent = (overall_percent - (float)3 / 9) / ((float)1 / 9);
                                        R = 0;
                                        G = 255;
                                        B = (int)((1.0 - local_percent) * 255);
                                    }
                                    else if (overall_percent < (float)5 / 9) // green to red-green
                                    {
                                        float local_percent = (overall_percent - (float)4 / 9) / ((float)1 / 9);
                                        R = (int)(local_percent * 255);
                                        G = 255;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)7 / 9) // red-green to red
                                    {
                                        float local_percent = (overall_percent - (float)5 / 9) / ((float)2 / 9);
                                        R = 255;
                                        G = (int)((1.0 - local_percent) * 255);
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)8 / 9) // red to red-blue
                                    {
                                        float local_percent = (overall_percent - (float)7 / 9) / ((float)1 / 9);
                                        R = 255;
                                        G = 0;
                                        B = (int)(local_percent * 255);
                                    }
                                    else // red-blue to purple end
                                    {
                                        float local_percent = (overall_percent - (float)8 / 9) / ((float)1 / 9);
                                        R = (int)((0.75 + 0.25 * (1.0 - local_percent)) * 255);
                                        G = (int)(local_percent * 255 * 0.5);
                                        B = 255;
                                    }
                                }
                            end:
                                // set pixel color
                                row[i * pixel_size + 0] = (byte)B;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)R;
                            }

                        }
                        break;

                    #endregion

                    #region Spectran

                    case (ColorScheme.SPECTRAN):
                        {

                            // draw new data
                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)
                                {
                                    R = 0;
                                    G = 0;
                                    B = 0;
                                }
                                else if (waterfall_data[i] >= WaterfallHighThreshold) // white
                                {
                                    R = 240;
                                    G = 240;
                                    B = 240;
                                }
                                else // value is between low and high
                                {
                                    float range = WaterfallHighThreshold - waterfall_low_threshold;
                                    float offset = waterfall_data[i] - waterfall_low_threshold;
                                    float local_percent = ((100.0f * offset) / range);

                                    if (local_percent < 5.0f)
                                    {
                                        R = G = 0;
                                        B = (int)local_percent * 5;
                                    }
                                    else if (local_percent < 11.0f)
                                    {
                                        R = G = 0;
                                        B = (int)local_percent * 5;
                                    }
                                    else if (local_percent < 22.0f)
                                    {
                                        R = G = 0;
                                        B = (int)local_percent * 5;
                                    }
                                    else if (local_percent < 44.0f)
                                    {
                                        R = G = 0;
                                        B = (int)local_percent * 5;
                                    }
                                    else if (local_percent < 51.0f)
                                    {
                                        R = G = 0;
                                        B = (int)local_percent * 5;
                                    }
                                    else if (local_percent < 66.0f)
                                    {
                                        R = G = (int)(local_percent - 50) * 2;
                                        B = 255;
                                    }
                                    else if (local_percent < 77.0f)
                                    {
                                        R = G = (int)(local_percent - 50) * 3;
                                        B = 255;
                                    }
                                    else if (local_percent < 88.0f)
                                    {
                                        R = G = (int)(local_percent - 50) * 4;
                                        B = 255;
                                    }
                                    else if (local_percent < 99.0f)
                                    {
                                        R = G = (int)(local_percent - 50) * 5;
                                        B = 255;
                                    }
                                }
                            end:
                                // set pixel color
                                row[i * pixel_size + 0] = (byte)B;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)R;
                            }

                        }
                        break;

                    case (ColorScheme.BLACKWHITE):
                        {
                            // draw new data

                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)
                                {
                                    R = 0;
                                    G = 0;
                                    B = 0;
                                }
                                else if (waterfall_data[i] >= WaterfallHighThreshold) // white
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                }
                                else // value is between low and high
                                {
                                    float range = WaterfallHighThreshold - waterfall_low_threshold;
                                    float offset = waterfall_data[i] - waterfall_low_threshold;
                                    float overall_percent = offset / range; // value from 0.0 to 1.0 where 1.0 is high and 0.0 is low.
                                    float local_percent = ((100.0f * offset) / range);
                                    float contrast = (console.SetupForm.DisplayContrast / 100);
                                    R = (int)((local_percent / 100) * 255);
                                    G = R;
                                    B = R;
                                }
                            end:
                                // set pixel color
                                row[i * pixel_size + 0] = (byte)B;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)R;
                            }

                        }
                        break;

                    #endregion

                    #region LinLog

                    case (ColorScheme.LinLog):
                        {

                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)
                                {
                                    R = 0;
                                    G = 0;
                                    B = 0;
                                }
                                else if (waterfall_data[i] >= waterfall_high_threshold)
                                {
                                    R = 252;
                                    G = 252;
                                    B = 252;
                                }
                                else // value is between low and high
                                {
                                    float range = waterfall_high_threshold - waterfall_low_threshold;
                                    float offset = waterfall_data[i] - waterfall_low_threshold + LinLogCor;
                                    float spec_bits = 1024;
                                    float overall_percent = (float)(spec_bits * offset) / (float)range; // value from 0.0 to 1.0 where 1.0 is high and 0.0 is low.
                                    float log_fract = (float)(Math.Log10(spec_bits));
                                    if (overall_percent == 0)
                                    {
                                        overall_percent = (float)0.001;
                                    }
                                    overall_percent = (float)(Math.Log10(overall_percent));

                                    if (overall_percent < (float)log_fract / 23)
                                    {
                                        //			float local_percent = overall_percent / ((float)1/23);
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)2 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)1/23) / ((float)1/23);
                                        R = 32;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)3 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)2/23) / ((float)1/23);
                                        R = 64;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)4 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)3/23) / ((float)1/23);
                                        R = 96;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)5 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)4/23) / ((float)1/23);
                                        R = 104;
                                        G = 40;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)6 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)5/23) / ((float)1/23);
                                        R = 112;
                                        G = 60;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)7 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)6/23) / ((float)1/23);
                                        R = 116;
                                        G = 88;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)8 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)7/23) / ((float)1/23);
                                        R = 92;
                                        G = 112;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)9 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)8/23) / ((float)1/23);
                                        R = 80;
                                        G = 132;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)10 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)9/23) / ((float)1/23);
                                        R = 20;
                                        G = 140;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)11 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)10/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 40;
                                    }
                                    else if (overall_percent < (float)12 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)11/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 120;
                                    }
                                    else if (overall_percent < (float)13 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)12/23) / ((float)1/23);
                                        R = 0;
                                        G = 140;
                                        B = 148;
                                    }
                                    else if (overall_percent < (float)14 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)13/23) / ((float)1/23);
                                        R = 0;
                                        G = 132;
                                        B = 192;
                                    }
                                    else if (overall_percent < (float)15 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)14/23) / ((float)1/23);
                                        R = 0;
                                        G = 112;
                                        B = 200;
                                    }
                                    else if (overall_percent < (float)16 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)15/23) / ((float)1/23);
                                        R = 0;
                                        G = 88;
                                        B = 208;
                                    }
                                    else if (overall_percent < (float)17 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)16/23) / ((float)1/23);
                                        R = 0;
                                        G = 60;
                                        B = 232;
                                    }
                                    else if (overall_percent < (float)18 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)17/23) / ((float)1/23);
                                        R = 0;
                                        G = 40;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)19 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)18/23) / ((float)1/23);
                                        R = 80;
                                        G = 80;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)20 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)19/23) / ((float)1/23);
                                        R = 124;
                                        G = 124;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)21 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)20/23) / ((float)1/23);
                                        R = 172;
                                        G = 172;
                                        B = 252;
                                    }
                                    else if (overall_percent >= (float)21 * log_fract / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)22/23) / ((float)1/23);
                                        R = 252;
                                        G = 252;
                                        B = 252;
                                    }
                                    else
                                    {
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                }
                            end:
                                // set pixel color changed by w3sz
                                row[i * pixel_size + 0] = (byte)R;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)B;
                            }

                        }
                        break;

                #endregion

                    #region Linrad

                    //  now Linrad palette without log

                    case (ColorScheme.LinRad):
                        {
                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
    
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                if (waterfall_data[i] <= waterfall_low_threshold)
                                {
                                    R = 0;
                                    G = 0;
                                    B = 0;
                                }
                                else if (waterfall_data[i] >= waterfall_high_threshold)
                                {
                                    R = 252;
                                    G = 252;
                                    B = 252;
                                }
                                else // value is between low and high
                                {
                                    float range = waterfall_high_threshold - waterfall_low_threshold;
                                    float offset = waterfall_data[i] - waterfall_low_threshold + LinCor;
                                    float overall_percent = (float)(offset) / (float)range; // value from 0.0 to 1.0 where 1.0 is high and 0.0 is low.


                                    if (overall_percent < (float)1 / 23)
                                    {
                                        //			float local_percent = overall_percent / ((float)1/23);
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)2 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)1/23) / ((float)1/23);
                                        R = 32;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)3 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)2/23) / ((float)1/23);
                                        R = 64;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)4 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)3/23) / ((float)1/23);
                                        R = 96;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)5 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)4/23) / ((float)1/23);
                                        R = 104;
                                        G = 40;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)6 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)5/23) / ((float)1/23);
                                        R = 112;
                                        G = 60;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)7 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)6/23) / ((float)1/23);
                                        R = 116;
                                        G = 88;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)8 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)7/23) / ((float)1/23);
                                        R = 92;
                                        G = 112;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)9 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)8/23) / ((float)1/23);
                                        R = 80;
                                        G = 132;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)10 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)9/23) / ((float)1/23);
                                        R = 20;
                                        G = 140;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)11 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)10/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 40;
                                    }
                                    else if (overall_percent < (float)12 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)11/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 120;
                                    }

                                    else if (overall_percent < (float)13 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)12/23) / ((float)1/23);
                                        R = 0;
                                        G = 140;
                                        B = 148;
                                    }
                                    else if (overall_percent < (float)14 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)13/23) / ((float)1/23);
                                        R = 0;
                                        G = 132;
                                        B = 192;
                                    }
                                    else if (overall_percent < (float)15 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)14/23) / ((float)1/23);
                                        R = 0;
                                        G = 112;
                                        B = 200;
                                    }
                                    else if (overall_percent < (float)16 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)15/23) / ((float)1/23);
                                        R = 0;
                                        G = 88;
                                        B = 208;
                                    }
                                    else if (overall_percent < (float)17 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)16/23) / ((float)1/23);
                                        R = 0;
                                        G = 60;
                                        B = 232;
                                    }
                                    else if (overall_percent < (float)18 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)17/23) / ((float)1/23);
                                        R = 0;
                                        G = 40;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)19 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)18/23) / ((float)1/23);
                                        R = 80;
                                        G = 80;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)20 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)19/23) / ((float)1/23);
                                        R = 124;
                                        G = 124;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)21 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)20/23) / ((float)1/23);
                                        R = 172;
                                        G = 172;
                                        B = 252;
                                    }
                                    else if (overall_percent >= (float)21 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)22/23) / ((float)1/23);
                                        R = 252;
                                        G = 252;
                                        B = 252;
                                    }
                                    else
                                    {
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                }
                            end:
                                // set pixel color changed by w3sz
                                row[i * pixel_size + 0] = (byte)R;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)B;
                            }

                        }
                        break;

                    #endregion

                    # region LinAuto

                    //  now Linrad palette without log

                    case (ColorScheme.LinAuto):
                        {

                            for (int i = 0; i < W; i++)	// for each pixel in the new line
                            {
                                display_min_w3sz = min_y_w3sz - 5; //w3sz for histogram equilization
                                //int R, G, B;		// variables to save Red, Green and Blue component values
                                if (one_line)
                                {
                                    R = 255;
                                    G = 255;
                                    B = 255;
                                    goto end;
                                }

                                display_max_w3sz = max_y; //w3sz for histogram equalization
                                //	if (i == (W - 1))
                                //	{
                                //		System.Console.WriteLine("Low is" + waterfall_low_threshold + "   " + display_min_w3sz);
                                //	
                                //		System.Console.WriteLine("High is" + waterfall_high_threshold + "   " + max_y);
                                //}	

                                if (waterfall_data[i] <= display_min_w3sz)
                                {
                                    R = 0;
                                    G = 0;
                                    B = 0;
                                }
                                else if (waterfall_data[i] >= display_max_w3sz)
                                {
                                    R = 252;
                                    G = 252;
                                    B = 252;
                                }
                                else // value is between low and high
                                {
                                    float range = display_max_w3sz - display_min_w3sz;
                                    float offset = waterfall_data[i] - display_min_w3sz; // + GlobalClass.LinCor;
                                    float overall_percent = (float)(offset) / (float)range; // value from 0.0 to 1.0 where 1.0 is high and 0.0 is low.


                                    if (overall_percent < (float)1 / 23)
                                    {
                                        //			float local_percent = overall_percent / ((float)1/23);
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)2 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)1/23) / ((float)1/23);
                                        R = 32;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)3 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)2/23) / ((float)1/23);
                                        R = 64;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)4 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)3/23) / ((float)1/23);
                                        R = 96;
                                        G = 0;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)5 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)4/23) / ((float)1/23);
                                        R = 104;
                                        G = 40;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)6 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)5/23) / ((float)1/23);
                                        R = 112;
                                        G = 60;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)7 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)6/23) / ((float)1/23);
                                        R = 116;
                                        G = 88;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)8 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)7/23) / ((float)1/23);
                                        R = 92;
                                        G = 112;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)9 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)8/23) / ((float)1/23);
                                        R = 80;
                                        G = 132;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)10 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)9/23) / ((float)1/23);
                                        R = 20;
                                        G = 140;
                                        B = 0;
                                    }
                                    else if (overall_percent < (float)11 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)10/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 40;
                                    }
                                    else if (overall_percent < (float)12 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)11/23) / ((float)1/23);
                                        R = 0;
                                        G = 160;
                                        B = 120;
                                    }
                                    else if (overall_percent < (float)13 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)12/23) / ((float)1/23);
                                        R = 0;
                                        G = 140;
                                        B = 148;
                                    }
                                    else if (overall_percent < (float)14 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)13/23) / ((float)1/23);
                                        R = 0;
                                        G = 132;
                                        B = 192;
                                    }
                                    else if (overall_percent < (float)15 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)14/23) / ((float)1/23);
                                        R = 0;
                                        G = 112;
                                        B = 200;
                                    }
                                    else if (overall_percent < (float)16 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)15/23) / ((float)1/23);
                                        R = 0;
                                        G = 88;
                                        B = 208;
                                    }
                                    else if (overall_percent < (float)17 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)16/23) / ((float)1/23);
                                        R = 0;
                                        G = 60;
                                        B = 232;
                                    }
                                    else if (overall_percent < (float)18 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)17/23) / ((float)1/23);
                                        R = 0;
                                        G = 40;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)19 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)18/23) / ((float)1/23);
                                        R = 80;
                                        G = 80;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)20 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)19/23) / ((float)1/23);
                                        R = 124;
                                        G = 124;
                                        B = 252;
                                    }
                                    else if (overall_percent < (float)21 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)20/23) / ((float)1/23);
                                        R = 172;
                                        G = 172;
                                        B = 252;
                                    }
                                    else if (overall_percent >= (float)21 / 23)
                                    {
                                        //			float local_percent = (overall_percent - (float)22/23) / ((float)1/23);
                                        R = 252;
                                        G = 252;
                                        B = 252;
                                    }
                                    else
                                    {
                                        R = 0;
                                        G = 0;
                                        B = 0;
                                    }
                                }
                            end:
                                // set pixel color changed by w3sz
                                row[i * pixel_size + 0] = (byte)R;	// set color in memory
                                row[i * pixel_size + 1] = (byte)G;
                                row[i * pixel_size + 2] = (byte)B;
                            }
                        }

                        #endregion

                        break;
                }

                #endregion Waterfall Palettes

                OneLine = false;

                waterfall_bmp.UnlockBits(bitmapData);
            }

            if (bottom)
            {
                g.DrawImageUnscaled(waterfall_bmp, 0, H + 16);
            }
            else
            {
                g.DrawImageUnscaled(waterfall_bmp, 0, 16);	// draw the image on the background	

            }

            waterfall_counter++;

            // draw long cursor
            if (current_click_tune_mode != ClickTuneMode.Off)
            {
                Pen p;
                if (current_click_tune_mode == ClickTuneMode.VFOA)
                    p = new Pen(grid_text_color);
                else p = new Pen(Color.Red);
                if (bottom)
                {
                    if (display_cursor_y > H)
                    {
                        g.DrawLine(p, display_cursor_x, H, display_cursor_x, H + H);
                        if (ShowCTHLine) g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
                    }
                    else g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H + H);
                }
                else
                {
                    if (display_cursor_y <= H)
                    {
                        g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H);
                        if (ShowCTHLine) g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
                    }
                }
            }

            return true;
        }

		unsafe static private bool DrawHistogram(Graphics g, int W, int H)
		{
			DrawSpectrumGrid(ref g, W, H, false);
			if(points == null || points.Length < W) 
				points = new Point[W];			// array of points to display
			float slope = 0.0F;						// samples to process per pixel
			int num_samples = 0;					// number of samples to process
			int start_sample_index = 0;				// index to begin looking at samples
			int low = 0;
			int high = 0;
			float local_max_y = Int32.MinValue;

			low = rx_display_low;
			high = rx_display_high;

			int yRange = spectrum_grid_max - spectrum_grid_min;

			if(data_ready)
			{
                // get new data
                // fixed (void* rptr = &new_display_data[0])
                // fixed (void* wptr = &current_display_data[0])
                //  Win32.memcpy(wptr, rptr, BUFFER_SIZE * sizeof(float));
                Array.Copy(new_display_data, current_display_data, current_display_data.Length); // Histogram

                data_ready = false;
            }

			if(average_on)
			{
				//if(!bottom)
					console.UpdateRX1DisplayAverage(rx1_average_buffer, current_display_data);
				/*else
					console.UpdateRX2DisplayAverage(rx2_average_buffer, current_display_data_bottom);*/
			}
			if(peak_on)
			{
				//if(!bottom)
					UpdateDisplayPeak(rx1_peak_buffer, current_display_data);
				/*else
					UpdateDisplayPeak(rx2_peak_buffer, current_display_data_bottom);*/
			}

			num_samples = (high - low);

			start_sample_index = (BUFFER_SIZE>>1) +(int)((low * BUFFER_SIZE) / sample_rate);
			num_samples = (int)((high - low) * BUFFER_SIZE / sample_rate);
			if (start_sample_index < 0) start_sample_index = 0;
			if ((num_samples - start_sample_index) > (BUFFER_SIZE+1))
				num_samples = BUFFER_SIZE-start_sample_index;

			slope = (float)num_samples/(float)W;
			for(int i=0; i<W; i++)
			{
				float max = float.MinValue;
				float dval = i*slope + start_sample_index;
				int lindex = (int)Math.Floor(dval);
				if (slope <= 1) 
					max =  current_display_data[lindex]*((float)lindex-dval+1) + current_display_data[lindex+1]*(dval-(float)lindex);
				else 
				{
					int rindex = (int)Math.Floor(dval + slope);
					if (rindex > BUFFER_SIZE) rindex = BUFFER_SIZE;
					for(int j=lindex;j<rindex;j++)
						if (current_display_data[j] > max) max=current_display_data[j];

				}

				max += rx1_display_cal_offset;

                if(max > local_max_y)
				{
					local_max_y = max;
					max_x = i;
				}

				points[i].X = i;
                points[i].Y = (int)Math.Min((Math.Floor((spectrum_grid_max - max) * H / yRange)), H);
			} 

			max_y = local_max_y;

			// get the average
			float avg = 0.0F;
			int sum = 0;
			foreach(Point p in points)
				sum += p.Y;

			avg = (float)((float)sum/points.Length / 1.12);

			for(int i=0; i<W; i++)
			{
				if(points[i].Y < histogram_data[i])
				{
					histogram_history[i] = 0;
					histogram_data[i] = points[i].Y;
				}
				else
				{
					histogram_history[i]++;
					if(histogram_history[i] > 51)
					{
						histogram_history[i] = 0;
						histogram_data[i] = points[i].Y;
					}

					int alpha = (int)Math.Max(255-histogram_history[i]*5, 0);
					Color c = Color.FromArgb(alpha, 0, 255, 0);
					int height = points[i].Y-histogram_data[i];
					g.DrawRectangle(new Pen(c), i, histogram_data[i], 1, height);
				}

				if(points[i].Y >= avg)		// value is below the average
				{
					Color c = Color.FromArgb(150, 0, 0, 255);
					g.DrawRectangle(new Pen(c), points[i].X, points[i].Y, 1, H-points[i].Y);
				}
				else 
				{
					g.DrawRectangle(new Pen(Color.FromArgb(150, 0, 0, 255)), points[i].X, (int)Math.Floor(avg), 1, H-(int)Math.Floor(avg));
					g.DrawRectangle(new Pen(Color.FromArgb(150, 255, 0, 0)), points[i].X, points[i].Y, 1, (int)Math.Floor(avg)-points[i].Y);
				}
			}

			// draw long cursor
			if(current_click_tune_mode != ClickTuneMode.Off)
			{
				Pen p;
				if(current_click_tune_mode == ClickTuneMode.VFOA)
					p = grid_text_pen;
				else p = new Pen(Color.Red);
				g.DrawLine(p, display_cursor_x, 0, display_cursor_x, H);
				g.DrawLine(p, 0, display_cursor_y, W, display_cursor_y);
			}

			return true;
		}

		public static void ResetRX1DisplayAverage()
		{
			rx1_average_buffer[0] = CLEAR_FLAG;	// set reset flag
		}

		public static void ResetRX1DisplayPeak()
		{
			rx1_peak_buffer[0] = CLEAR_FLAG; // set reset flag
        }

        #endregion Drawing Routines

        #endregion GDI+

        #region DirectX
        /*
		#region Variable Declaration

		private static Device dx_device = null;
		private static VertexBuffer dx_data_vb = null;
		private static VertexBuffer dx_mouse_vb = null;

		private static Background current_background;
		private static Microsoft.DirectX.Direct3D.Font bg_string_font;

		private static float[] data = null;
		private static CustomVertex.TransformedColored[] verts = null;
		
		#endregion

		#region Properties

		private static RenderType directx_render_type = RenderType.NONE;
		public static RenderType DirectXRenderType
		{
			get { return directx_render_type; }
			set { directx_render_type = value; }
		}

		#endregion

		#region Routines

		public static bool DirectXInit()
		{
			// Now let's setup our D3D stuff
			PresentParameters presentParams = new PresentParameters();
			presentParams.Windowed = true;
			presentParams.SwapEffect = SwapEffect.Discard;
			try
			{
				dx_device = new Device(0,
					DeviceType.Hardware, 
					target, 
					CreateFlags.HardwareVertexProcessing | CreateFlags.FpuPreserve, 
					presentParams);
				directx_render_type = RenderType.HARDWARE;
			}
			catch(DirectXException)
			{
				try
				{
					dx_device = new Device(0, 
						DeviceType.Hardware, 
						target, 
						CreateFlags.SoftwareVertexProcessing | CreateFlags.FpuPreserve, 
						presentParams);
					directx_render_type = RenderType.SOFTWARE;
				}
				catch(DirectXException)
				{
					directx_render_type = RenderType.NONE;
					return false;
				}
			}
			OnCreateDirectXDevice(dx_device, null);
			dx_device.RenderState.Lighting = false;
			bg_string_font = new Microsoft.DirectX.Direct3D.Font(
				dx_device, new System.Drawing.Font("Arial", 9.0f));
			
			return true;
		}

		public static void DirectXRelease()
		{
			dx_device = null;
			dx_data_vb = null;
			dx_mouse_vb = null;

			current_background = null;
			bg_string_font = null;

			data = null;
			verts = null;
		}
		
		public static void PrepareDisplayVars(DisplayMode mode)
		{
			switch(console.CurrentDisplayEngine)
			{
				case DisplayEngine.DIRECT_X:
					int data_length = 0;
					int num_verts = 0;
					
					switch(mode)
					{
						case DisplayMode.PANADAPTER:
						case DisplayMode.SPECTRUM:
						case DisplayMode.SCOPE:
							data_length = W;
							num_verts = W;
							break;
					}

					verts = new CustomVertex.TransformedColored[num_verts];
					data = new float[data_length];
					break;
			}
		}

		public static void OnCreateDirectXDevice(object sender, EventArgs e)
		{
			Device dev = (Device)sender;

			dx_data_vb = new VertexBuffer(
				typeof(CustomVertex.TransformedColored),
				W,
				dev,
				Usage.WriteOnly,
				CustomVertex.TransformedColored.Format,
				Pool.Managed);

			dx_mouse_vb = new VertexBuffer(
				typeof(CustomVertex.TransformedColored),
				4,
				dev,
				Usage.WriteOnly,
				CustomVertex.TransformedColored.Format,
				Pool.Managed);
		}

		public static void UpdateDataVertexBuffer(object sender, float[] data)
		{
			VertexBuffer vb = (VertexBuffer)sender;
			//CustomVertex.TransformedColored[] verts = new CustomVertex.TransformedColored[W];

			int color = data_line_color.ToArgb();
			for(int i=0; i<W; i++)
			{
				verts[i].X = i;
				verts[i].Y = data[i];
				verts[i].Z = 0.0f;
				verts[i].Rhw = 1; 
				verts[i].Color = color;
			}

			//GraphicsStream stm = vb.Lock(0, 0, 0);
			//stm.Write(verts);
			//vb.Unlock();
			vb.SetData(verts, 0, LockFlags.None);
		}

		public static void UpdateDataVertexBuffer(object sender, Point[] data)
		{
			VertexBuffer vb = (VertexBuffer)sender;
			CustomVertex.TransformedColored[] verts = new CustomVertex.TransformedColored[data.Length];

			for(int i=0; i<data.Length; i++)
			{
				verts[i].X = data[i].X;
				verts[i].Y = data[i].Y;
				verts[i].Z = 0.0f;
				verts[i].Rhw = 1; 
				verts[i].Color = data_line_color.ToArgb();
			}

			//GraphicsStream stm = vb.Lock(0, 0, 0);
			//stm.Write(verts);
			//vb.Unlock();
			vb.SetData(verts, 0, LockFlags.None);
		}

		public static void UpdateMouseVertexBuffer(object sender, int x, int y)
		{
			VertexBuffer vb = (VertexBuffer)sender;
			CustomVertex.TransformedColored[] verts = new CustomVertex.TransformedColored[4];

			verts[0].X = 0.0f;
			verts[0].Y = (float)y;
			verts[0].Z = 0.0f;
			verts[0].Rhw = 1;
			verts[0].Color = grid_text_color.ToArgb();
				
			verts[1].X = (float)W;
			verts[1].Y = (float)y;
			verts[1].Z = 0.0f;
			verts[1].Rhw = 1;
			verts[1].Color = grid_text_color.ToArgb();

			verts[2].X = (float)x;
			verts[2].Y = 0.0f;
			verts[2].Z = 0.0f;
			verts[2].Rhw = 1;
			verts[2].Color = grid_text_color.ToArgb();
				
			verts[3].X = (float)x;
			verts[3].Y = (float)H;
			verts[3].Z = 0.0f;
			verts[3].Rhw = 1;
			verts[3].Color = grid_text_color.ToArgb();

			//GraphicsStream stm = vb.Lock(0, 0, 0);
			//stm.Write(verts);
			//vb.Unlock();
			vb.SetData(verts, 0, LockFlags.None);
		}

		public static void RenderDXBackground()
		{
			if(current_background != null)
			{		
				// draw grid lines
				foreach(DXLine l in current_background.lines)
				{
					l.Draw();
				}
	
				if(bg_string_font != null) // ensure the font has been instantiated
				{
					//verify background object string content
					Debug.Assert(current_background.str_loc.Count == current_background.strings.Count);

					// draw each string at the indicated points
					for(int i=0; i<current_background.strings.Count; i++)
					{
						bg_string_font.DrawText(
							null, 
							(string)current_background.strings[i], 
							((Point)current_background.str_loc[i]).X, 
							((Point)current_background.str_loc[i]).Y, 
							grid_text_color);
					}
				}				
			}
		}

		public static void RenderDirectX()
		{
			if(dx_device == null) return;

			// setup data
			switch(current_display_mode)
			{
				case DisplayMode.PANADAPTER:
					ConvertDataForPanadapter();
					break;
				case DisplayMode.SPECTRUM:
					ConvertDataForSpectrum();
					break;
				case DisplayMode.PHASE:
					ConvertDataForPhase();
					break;
				case DisplayMode.SCOPE:
					ConvertDataForScope();
					break;
			}
			if(console.LongCrosshair)
				UpdateMouseVertexBuffer(dx_mouse_vb, console.DisplayCursorX, console.DisplayCursorY);

			dx_device.Clear(ClearFlags.Target, display_background_color, 0.0f, 0);

			//Begin the scene
			dx_device.BeginScene();			

			//dx_device.SetTexture(0, dx_texture);
			//dx_device.SetStreamSource(0, dx_background_vb, 0);
			//dx_device.VertexFormat = CustomVertex.TransformedTextured.Format;
			//dx_device.DrawPrimitives(PrimitiveType.TriangleFan, 0, 2);
			//dx_device.SetTexture(0, null);

			RenderDXBackground();

			dx_device.SetStreamSource(0, dx_data_vb, 0);
			dx_device.VertexFormat = CustomVertex.TransformedColored.Format;
			
			switch(current_display_mode)
			{
				case DisplayMode.PANADAPTER:
				case DisplayMode.SPECTRUM:
				case DisplayMode.SCOPE:
					dx_device.DrawPrimitives(PrimitiveType.LineStrip, 0, W-1);
					break;
				case DisplayMode.PHASE:
					dx_device.DrawPrimitives(PrimitiveType.PointList, 0, phase_num_pts);
					break;
			}

			if(console.LongCrosshair)
			{
				dx_device.SetStreamSource(0, dx_mouse_vb, 0);
				dx_device.DrawPrimitives(PrimitiveType.LineStrip, 0, 1);
				dx_device.DrawPrimitives(PrimitiveType.LineStrip, 2, 1);
			}

			/*Microsoft.DirectX.Direct3D.Font font = new Microsoft.DirectX.Direct3D.Font(
				dx_device, 
				new System.Drawing.Font("Arial", 14.0f, FontStyle.Bold));
			font.DrawText(null, string.Format("Testing"), new Rectangle(256, 20, 0, 0), DrawTextFormat.NoClip, Color.Red);

			//if(console.HighSWR)
			//{
			//	if(directx_render_type == RenderType.HARDWARE)
			//	{
			//		Microsoft.DirectX.Direct3D.Font high_swr_font = new Microsoft.DirectX.Direct3D.Font(dx_device, new System.Drawing.Font("Arial", 14.0f, FontStyle.Bold));
			//		high_swr_font.DrawText(null, string.Format("High SWR"), new Rectangle(245, 20, 0, 0), DrawTextFormat.NoClip, Color.Red);
			//	}
			//}

			//End the scene
			dx_device.EndScene();
			dx_device.Present();
		}

		unsafe private static void ConvertDataForPanadapter()
		{
			//float[] data = new float[W];			// array of points to display
			float slope = 0.0f;						// samples to process per pixel
			int num_samples = 0;					// number of samples to process
			int start_sample_index = 0;				// index to begin looking at samples
			int Low = -10000;
			int High = 10000;
			int yRange = spectrum_grid_max - spectrum_grid_min;

			if(console.CurrentDSPMode == DSPMode.DRM)
			{
				Low = 2000;
				High = 22000;
			}

			max_y = Int32.MinValue;

			if(data_ready)
			{
				// get new data
				fixed(void *rptr = &new_display_data[0])
					fixed(void *wptr = &current_display_data[0])
						Win32.memcpy(wptr, rptr, BUFFER_SIZE*sizeof(float));
						
				// kb9yig sr mod starts 
				if ( console.CurrentModel == Model.SOFTROCK40 ) 
					console.AdjustDisplayDataForBandEdge(ref current_display_data);
				// end kb9yig sr mods 

				data_ready = false;
			}

			if(average_on)
				console.UpdateDisplayAverage();
			if(peak_on)
				UpdateDisplayPeak();

			num_samples = (High - Low);

			start_sample_index = (BUFFER_SIZE>>1) +(int)((Low * BUFFER_SIZE) / sample_rate);
			num_samples = (int)((High - Low) * BUFFER_SIZE / sample_rate);
			if (start_sample_index < 0) start_sample_index = 0;
			if ((num_samples - start_sample_index) > (BUFFER_SIZE+1))
				num_samples = BUFFER_SIZE-start_sample_index;

			slope = (float)num_samples/(float)W;
			for(int i=0; i<W; i++)
			{
				float max = float.MinValue;
				float dval = i*slope + start_sample_index;
				int lindex = (int)Math.Floor(dval);
				int rindex = (int)Math.Floor(dval + slope);
				if (rindex > BUFFER_SIZE) rindex = BUFFER_SIZE;
				
				for(int j=lindex;j<rindex;j++)
					if (current_display_data[j] > max) max=current_display_data[j];

				max = max +
					console.DisplayCalOffset + 
					console.PreampOffset;

				if(max > max_y)
				{
					max_y = max;
					max_x = i;
				}

				data[i] = (int)(Math.Floor((spectrum_grid_max - max)*H/yRange));
			} 

			UpdateDataVertexBuffer(dx_data_vb, data);
		}

		unsafe static private void ConvertDataForSpectrum()
		{
			//float[] data = new float[W];			// array of points to display
			float slope = 0.0f;						// samples to process per pixel
			int num_samples = 0;					// number of samples to process
			int start_sample_index = 0;				// index to begin looking at samples
			int low = 0;
			int high = 0;

			max_y = Int32.MinValue;

			if(!console.CacheTX)
			{
				low = rx_display_low;
				high = rx_display_high;
			}
			else
			{
				low = tx_display_low;
				high = tx_display_high;
			}

			if(console.CurrentDSPMode == DSPMode.DRM)
			{
				low = 2000;
				high = 22000;
			}

			int yRange = spectrum_grid_max - spectrum_grid_min;

			if(data_ready)
			{
				// get new data
				fixed(void *rptr = &new_display_data[0])
					fixed(void *wptr = &current_display_data[0])
						Win32.memcpy(wptr, rptr, BUFFER_SIZE*sizeof(float));
						
				// kb9yig sr mod starts 
				if ( console.CurrentModel == Model.SOFTROCK40 ) 
					console.AdjustDisplayDataForBandEdge(ref current_display_data);
				// end kb9yig sr mods 

				data_ready = false;
			}

			if(average_on)
				console.UpdateDisplayAverage();
			if(peak_on)
				UpdateDisplayPeak();

			start_sample_index = (BUFFER_SIZE>>1) + (int)((low * BUFFER_SIZE) / sample_rate);
			num_samples = (int)((high - low) * BUFFER_SIZE / sample_rate);

			if (start_sample_index < 0) start_sample_index = 0;
			if ((num_samples - start_sample_index) > (BUFFER_SIZE+1))
				num_samples = BUFFER_SIZE - start_sample_index;

			slope = (float)num_samples/(float)W;
			for(int i=0; i<W; i++)
			{
				float max = float.MinValue;
				float dval = i*slope + start_sample_index;
				int lindex = (int)Math.Floor(dval);
				int rindex;

				if (slope <= 1) 
					max =  current_display_data[lindex]*((float)lindex-dval+1) + current_display_data[lindex+1]*(dval-(float)lindex);
				else 
				{
					rindex = (int)Math.Floor(dval + slope);
					if (rindex > BUFFER_SIZE) rindex = BUFFER_SIZE;
					for(int j=lindex; j<rindex; j++)
						if (current_display_data[j] > max) max=current_display_data[j];

				}

				max = max + 
					console.DisplayCalOffset + 
					console.PreampOffset;

				if(max > max_y)
				{
					max_y = max;
					max_x = i;
				}

				data[i] = (int)(Math.Floor((spectrum_grid_max - max)*H/yRange));
			}

			UpdateDataVertexBuffer(dx_data_vb, data);
		}

		unsafe private static void ConvertDataForPhase()
		{
			int num_points = phase_num_pts;

			if(data_ready)
			{
				// get new data
				fixed(void *rptr = &new_display_data[0])
					fixed(void *wptr = &current_display_data[0])
						Win32.memcpy(wptr, rptr, BUFFER_SIZE*sizeof(float));
						
				data_ready = false;
			}

			Point[] points = new Point[num_points];		// declare Point array
			for(int i=0,j=0; i<num_points; i++,j+=8)	// fill point array
			{
				int x = (int)(current_display_data[i*2]*H/2);
				int y = (int)(current_display_data[i*2+1]*H/2);
				points[i].X = W/2+x;
				points[i].Y = H/2+y;
			}
			
			// draw each point
			UpdateDataVertexBuffer(dx_data_vb, points);

			points = null;
		}

		unsafe private static void ConvertDataForScope()
		{
			if(data_ready)
			{
				// get new data
				fixed(void *rptr = &new_display_data[0])
					fixed(void *wptr = &current_display_data[0])
						Win32.memcpy(wptr, rptr, BUFFER_SIZE*sizeof(float));
						
				data_ready = false;
			}

			double num_samples = console.ScopeTime/1000.0*console.SampleRate1;
			double slope = num_samples/(double)W;

			//float[] data = new float[W];				// create Point array
			for(int i=0; i<W; i++)						// fill point array
			{	
				int pixels = (int)(H/2 * current_display_data[(int)Math.Floor(i*slope)]);
				int y = H/2 - pixels;
				if(y < max_y)
				{
					max_y = y;
					max_x = i;
				}
				
				data[i] = y;
			}

			// draw the connected points
			UpdateDataVertexBuffer(dx_data_vb, data);
		}

		private static Background SetupScope()
		{			
			Background bg = new Background();
			
			// Add horizontal line
			bg.lines.Add(new DXLine(new Point(0, H/2), new Point(W, H/2), 1, grid_color, dx_device));
			
			// Add vertical line
			bg.lines.Add(new DXLine(new Point(W/2, 0), new Point(W/2, H), 1, grid_color, dx_device));

			return bg;
		}

		private static Background SetupSpectrum()
		{
			Background bg = new Background();
			Graphics g = console.CreateGraphics();
			System.Drawing.Font font = new System.Drawing.Font("Arial", 9);

			int low = 0;								// init limit variables
			int high = 0;

			if(!console.CacheTX)
			{
				low = rx_display_low;				// get RX display limits
				high = rx_display_high;
			}
			else
			{
				low = tx_display_low;				// get TX display limits
				high = tx_display_high;
			}

			int mid_w = W/2;
			int[] step_list = {10, 20, 25, 50};
			int step_power = 1;
			int step_index = 0;
			int freq_step_size = 50;

			int y_range = spectrum_grid_max - spectrum_grid_min;

			if(high == 0)
			{
				int f = -low;
				// Calculate horizontal step size
				while(f/freq_step_size > 7)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				float pixel_step_size = (float)(W*freq_step_size/f);

				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int x = W-(int)Math.Floor(i*pixel_step_size);	// for negative numbers
					
					bg.lines.Add(new DXLine(new Point(x, 0), new Point(x, H), 1, grid_color, dx_device));
					//g.DrawLine(grid_pen, x, 0, x, H);				// draw right line
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offset = (int)((label.Length+1)*4.1);
					if(x-offset >= 0)
					{
						//g.DrawString("-"+label, font, grid_text_brush, x-offset, (float)Math.Floor(H*.01));
						bg.strings.Add("-"+label);
						bg.str_loc.Add(new Point(x-offset, (int)Math.Floor(H*.01)));
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				num_steps = V/spectrum_grid_step;
				pixel_step_size = H/num_steps;

				for(int i=1; i<num_steps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*spectrum_grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);

					//g.DrawLine(grid_pen, 0, y, W, y);
					bg.lines.Add(new DXLine(new Point(0, y), new Point(W, y), 1, grid_color, dx_device));

					// Draw horizontal line labels
					string label = num.ToString();
					int offset = (int)(label.Length*4.1);
					if(label.Length == 3)
						xOffset = (int)g.MeasureString("-", font).Width - 2;
					SizeF size = g.MeasureString(label, font);

					y -= 8;
					int x = 0;
					switch(display_label_align)
					{
						case DisplayLabelAlignment.LEFT:
							x = xOffset + 3;
							break;
						case DisplayLabelAlignment.CENTER:
							x = W/2+xOffset;
							break;
						case DisplayLabelAlignment.RIGHT:
						case DisplayLabelAlignment.AUTO:
							x = (int)(W-size.Width);
							break;						
						case DisplayLabelAlignment.OFF:
							x = W;
							break;
					}

					if(y+9 < H)
					{
						//g.DrawString(label, font, grid_text_brush, x, y);
						bg.strings.Add(label);
						bg.str_loc.Add(new Point(x, y));
					}
				}

				// Draw middle vertical line
				//g.DrawLine(new Pen(grid_zero_color), W-1, 0, W-1, H);
				//g.DrawLine(new Pen(grid_zero_color), W-2, 0, W-2, H);
				bg.lines.Add(new DXLine(new Point(W-1, 0), new Point(W-1, H), 1, grid_zero_color, dx_device));
				bg.lines.Add(new DXLine(new Point(W-2, 0), new Point(W-2, H), 1, grid_zero_color, dx_device));
			}
			else if(low == 0)
			{
				int f = high;
				// Calculate horizontal step size
				while(f/freq_step_size > 7)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				float pixel_step_size = (float)(W*freq_step_size/f);
				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int x = (int)Math.Floor(i*pixel_step_size);// for positive numbers
					
					//g.DrawLine(grid_pen, x, 0, x, H);			// draw right line
					bg.lines.Add(new DXLine(new Point(x, 0), new Point(x, H), 1, grid_color, dx_device));
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offset = (int)(label.Length*4.1);
					if(x-offset+label.Length*7 < W)
					{
						//g.DrawString(label, font, grid_text_brush, x-offset, (float)Math.Floor(H*.01));
						bg.strings.Add(label);
						bg.str_loc.Add(new Point(x-offset, (int)Math.Floor(H*.01)));
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				int numSteps = V/spectrum_grid_step;
				pixel_step_size = H/numSteps;
				for(int i=1; i<numSteps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*spectrum_grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);

					//g.DrawLine(grid_pen, 0, y, W, y);
					bg.lines.Add(new DXLine(new Point(0, y), new Point(W, y), 1, grid_color, dx_device));

					// Draw horizontal line labels
					string label = num.ToString();
					if(label.Length == 3)
						xOffset = (int)g.MeasureString("-", font).Width - 2;
					int offset = (int)(label.Length*4.1);
					SizeF size = g.MeasureString(label, font);

					int x = 0;
					switch(display_label_align)
					{
						case DisplayLabelAlignment.LEFT:
						case DisplayLabelAlignment.AUTO:
							x = xOffset + 3;
							break;
						case DisplayLabelAlignment.CENTER:
							x = W/2+xOffset;
							break;
						case DisplayLabelAlignment.RIGHT:
							x = (int)(W-size.Width);
							break;
						case DisplayLabelAlignment.OFF:
							x = W;
							break;
					}

					y -= 8;
					if(y+9 < H)
					{
						//g.DrawString(label, font, grid_text_brush, x, y);
						bg.strings.Add(label);
						bg.str_loc.Add(new Point(x, y));
					}
				}

				// Draw middle vertical line
				//g.DrawLine(new Pen(grid_zero_color), 0, 0, 0, H);
				//g.DrawLine(new Pen(grid_zero_color), 1, 0, 1, H);
				bg.lines.Add(new DXLine(new Point(0, 0), new Point(0, H), 1, grid_zero_color, dx_device));
				bg.lines.Add(new DXLine(new Point(1, 0), new Point(1, H), 1, grid_zero_color, dx_device));
			}
			if(low < 0 && high > 0)
			{
				int f = high;

				// Calculate horizontal step size
				while(f/freq_step_size > 4)
				{
					freq_step_size = step_list[step_index]*(int)Math.Pow(10.0, step_power);
					step_index = (step_index+1)%4;
					if(step_index == 0) step_power++;
				}
				int pixel_step_size = W/2*freq_step_size/f;
				int num_steps = f/freq_step_size;

				// Draw vertical lines
				for(int i=1; i<=num_steps; i++)
				{
					int xLeft = mid_w-(i*pixel_step_size);			// for negative numbers
					int xRight = mid_w+(i*pixel_step_size);		// for positive numbers
					//g.DrawLine(grid_pen, xLeft, 0, xLeft, H);		// draw left line
					//g.DrawLine(grid_pen, xRight, 0, xRight, H);		// draw right line
					bg.lines.Add(new DXLine(new Point(xLeft, 0), new Point(xLeft, H), 1, grid_color, dx_device));
					bg.lines.Add(new DXLine(new Point(xRight, 0), new Point(xRight, H), 1, grid_color, dx_device));
				
					// Draw vertical line labels
					int num = i*freq_step_size;
					string label = num.ToString();
					int offsetL = (int)((label.Length+1)*4.1);
					int offsetR = (int)(label.Length*4.1);
					if(xLeft-offsetL >= 0)
					{
						//g.DrawString("-"+label, font, grid_text_brush, xLeft-offsetL, (float)Math.Floor(H*.01));
						bg.strings.Add("-"+label);
						bg.str_loc.Add(new Point(xLeft-offsetL, (int)Math.Floor(H*.01)));
						//g.DrawString(label, font, grid_text_brush, xRight-offsetR, (float)Math.Floor(H*.01));
						bg.strings.Add(label);
						bg.str_loc.Add(new Point(xRight-offsetR, (int)Math.Floor(H*.01)));
					}
				}

				// Draw horizontal lines
				int V = (int)(spectrum_grid_max - spectrum_grid_min);
				int numSteps = V/spectrum_grid_step;
				pixel_step_size = H/numSteps;
				for(int i=1; i<numSteps; i++)
				{
					int xOffset = 0;
					int num = spectrum_grid_max - i*spectrum_grid_step;
					int y = (int)Math.Floor((double)(spectrum_grid_max - num)*H/y_range);
					//g.DrawLine(grid_pen, 0, y, W, y);
					bg.lines.Add(new DXLine(new Point(0, y), new Point(W, y), 1, grid_color, dx_device));

					// Draw horizontal line labels
					string label = num.ToString();
					if(label.Length == 3) xOffset = 7;
					int offset = (int)(label.Length*4.1);
					SizeF size = g.MeasureString(label, font);

					int x = 0;
					switch(display_label_align)
					{
						case DisplayLabelAlignment.LEFT:
							x = xOffset + 3;
							break;
						case DisplayLabelAlignment.CENTER:
						case DisplayLabelAlignment.AUTO:
							x = W/2+xOffset;
							break;
						case DisplayLabelAlignment.RIGHT:
							x = (int)(W-size.Width);
							break;
						case DisplayLabelAlignment.OFF:
							x = W;
							break;
					}

					y -= 8;
					if(y+9 < H)
					{
						//g.DrawString(label, font, grid_text_brush, x, y);
						bg.strings.Add(label);
						bg.str_loc.Add(new Point(x, y));
					}
				}

				// Draw middle vertical line
				//g.DrawLine(new Pen(grid_zero_color), mid_w, 0, mid_w, H);
				//g.DrawLine(new Pen(grid_zero_color), mid_w-1, 0, mid_w-1, H);
				bg.lines.Add(new DXLine(new Point(mid_w, 0), new Point(mid_w, H), 1, grid_zero_color, dx_device));
				bg.lines.Add(new DXLine(new Point(mid_w-1, 0), new Point(mid_w-1, H), 1, grid_zero_color, dx_device));
			}

			if(console.HighSWR)
			{
				//g.DrawString("High SWR", high_swr_font, red_brush, 245, 20);
				bg.strings.Add("High SWR");
				bg.str_loc.Add(new Point(245, 20));
			}

			g = null;
			font = null;

			return bg;
		}

		#endregion

		#endregion


		#region Background Class

		public class Background
		{
			public ArrayList strings;		// array of strings to be drawn on the background
			public ArrayList str_loc;		// array of top/left location of strings to be drawn
			public ArrayList lines;			// array of DXLines to be drawn
			public ArrayList overlay;		// array of points for overlay to be drawn

			public Background()
			{
				strings = new ArrayList();
				str_loc = new ArrayList();
				lines = new ArrayList();
				overlay = new ArrayList();
			}
		}

		#endregion

		#region DXLine Class

		public class DXLine
		{
			// Line object 
			private Microsoft.DirectX.Direct3D.Line mLine;
			private Vector2[] line_vectors;
            
			// Starting point for the line 
			private Point mStartPoint;
			public Point StartPoint
			{
				get { return mStartPoint; }
				set
				{
					mStartPoint = value;
					UpdateLineVectors();
				}
			}
            
			// Ending point for the line 
			private Point mEndPoint;
			public Point EndPoint
			{
				get { return mEndPoint; }
				set
				{
					mEndPoint = value;
					UpdateLineVectors();
				}
			}
			
			// Width of the line 
			private int mWidth;
			public int Width 
			{
				get { return mWidth; }
				set { mWidth = value; }
			}

			// Color for the line 
			private Color mColor;
			public Color Color
			{
				get { return mColor; }
				set { mColor = value; }
			}
			
			// Line class constructor 
			public DXLine(Point startPoint, Point endPoint, int width, Color color, Device device)
			{
				// Store the data passed into the class constructor 
				mStartPoint = startPoint;
				mEndPoint = endPoint;
				mWidth = width;
				mColor = color;

				// create line vectors
				line_vectors = new Vector2[2];
				UpdateLineVectors();

				// Create the line object 
				mLine = new Line(device);
			}

			// Draw the line using the current class values for starpoint, endpoint, width and color 
			public void Draw()
			{
				// Render the line 
				mLine.Begin();
				mLine.Draw(line_vectors, Color);
				mLine.End();
			} 

			// Construct the Line Vectors based on the Start and End Points 
			private void UpdateLineVectors()
			{
				// Set the starting point of the line 
				line_vectors[0].X = StartPoint.X;
				line_vectors[0].Y = StartPoint.Y; 

				// Set the end point of the line 
				line_vectors[1].X = EndPoint.X;
				line_vectors[1].Y = EndPoint.Y;
			}
		}
*/
		#endregion
	}
}