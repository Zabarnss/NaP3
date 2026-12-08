//=================================================================
// FilterForm.cs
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
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace NaP3
{
	/// <summary>
	/// Summary description for FilterForm.
	/// </summary>
	public class FilterForm : System.Windows.Forms.Form
	{
		#region Variable Declaration 

		private Console console;
		private FilterPreset[] preset;

        private System.Windows.Forms.ComboBox comboDSPMode;
		private System.Windows.Forms.RadioButtonTS radFilter1;
		private System.Windows.Forms.RadioButtonTS radFilter2;
		private System.Windows.Forms.RadioButtonTS radFilter3;
		private System.Windows.Forms.RadioButtonTS radFilter4;
		private System.Windows.Forms.RadioButtonTS radFilter5;
		private System.Windows.Forms.RadioButtonTS radFilter6;
        private System.Windows.Forms.RadioButtonTS radFilter7;
        private System.Windows.Forms.RadioButtonTS radFilterVAR;
		private System.Windows.Forms.TextBox txtName;
		private System.Windows.Forms.Label lblMode;
		private System.Windows.Forms.Label lblName;
		private System.Windows.Forms.NumericUpDown udLow;
		private System.Windows.Forms.NumericUpDown udHigh;
		private System.Windows.Forms.Label lblLow;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.Label lblWidth;
		private System.Windows.Forms.NumericUpDown udWidth;
        private System.Windows.Forms.TextBoxTS textBoxTS1;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		#endregion

		#region Constructor and Destructor

		public FilterForm(Console c, FilterPreset[] fp)
		{
			//
			// Required for Windows Form Designer support
			//
			console = c;
			preset = fp;
			InitializeComponent();
			comboDSPMode.SelectedIndex = 0;	
			radFilter1.Checked = true;
            textBoxTS1.Visible = console.K3;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FilterForm));
            this.comboDSPMode = new System.Windows.Forms.ComboBox();
            this.lblMode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.udLow = new System.Windows.Forms.NumericUpDown();
            this.udHigh = new System.Windows.Forms.NumericUpDown();
            this.lblLow = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.udWidth = new System.Windows.Forms.NumericUpDown();
            this.lblWidth = new System.Windows.Forms.Label();
            this.textBoxTS1 = new System.Windows.Forms.TextBoxTS();
            this.radFilterVAR = new System.Windows.Forms.RadioButtonTS();
            this.radFilter2 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter1 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter3 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter4 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter5 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter6 = new System.Windows.Forms.RadioButtonTS();
            this.radFilter7 = new System.Windows.Forms.RadioButtonTS();
            ((System.ComponentModel.ISupportInitialize)(this.udLow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udHigh)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // comboDSPMode
            // 
            this.comboDSPMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDSPMode.Items.AddRange(new object[] {
            "LSB",
            "USB",
            "CWL",
            "CWU",
            "FMN",
            "AM",
            "SAM",
            "DIGL",
            "DIGU"});
            this.comboDSPMode.Location = new System.Drawing.Point(85, 20);
            this.comboDSPMode.Margin = new System.Windows.Forms.Padding(4);
            this.comboDSPMode.Name = "comboDSPMode";
            this.comboDSPMode.Size = new System.Drawing.Size(84, 21);
            this.comboDSPMode.TabIndex = 0;
            this.comboDSPMode.SelectedIndexChanged += new System.EventHandler(this.comboDSPMode_SelectedIndexChanged);
            // 
            // lblMode
            // 
            this.lblMode.Location = new System.Drawing.Point(32, 20);
            this.lblMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(53, 28);
            this.lblMode.TabIndex = 49;
            this.lblMode.Text = "Mode:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(96, 20);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.MaxLength = 6;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(73, 20);
            this.txtName.TabIndex = 50;
            this.txtName.LostFocus += new System.EventHandler(this.txtName_LostFocus);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(11, 20);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(64, 28);
            this.lblName.TabIndex = 51;
            this.lblName.Text = "Name:";
            // 
            // udLow
            // 
            this.udLow.Location = new System.Drawing.Point(96, 79);
            this.udLow.Margin = new System.Windows.Forms.Padding(4);
            this.udLow.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udLow.Minimum = new decimal(new int[] {
            9999,
            0,
            0,
            -2147483648});
            this.udLow.Name = "udLow";
            this.udLow.Size = new System.Drawing.Size(85, 20);
            this.udLow.TabIndex = 52;
            this.udLow.ValueChanged += new System.EventHandler(this.udLow_ValueChanged);
            this.udLow.LostFocus += new System.EventHandler(this.udLow_LostFocus);
            // 
            // udHigh
            // 
            this.udHigh.Location = new System.Drawing.Point(96, 49);
            this.udHigh.Margin = new System.Windows.Forms.Padding(4);
            this.udHigh.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.udHigh.Minimum = new decimal(new int[] {
            9999,
            0,
            0,
            -2147483648});
            this.udHigh.Name = "udHigh";
            this.udHigh.Size = new System.Drawing.Size(85, 20);
            this.udHigh.TabIndex = 53;
            this.udHigh.ValueChanged += new System.EventHandler(this.udHigh_ValueChanged);
            this.udHigh.LostFocus += new System.EventHandler(this.udHigh_LostFocus);
            // 
            // lblLow
            // 
            this.lblLow.Location = new System.Drawing.Point(11, 79);
            this.lblLow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLow.Name = "lblLow";
            this.lblLow.Size = new System.Drawing.Size(64, 28);
            this.lblLow.TabIndex = 54;
            this.lblLow.Text = "Low:";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(11, 49);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 28);
            this.label1.TabIndex = 55;
            this.label1.Text = "High:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radFilterVAR);
            this.groupBox1.Controls.Add(this.radFilter2);
            this.groupBox1.Controls.Add(this.comboDSPMode);
            this.groupBox1.Controls.Add(this.radFilter1);
            this.groupBox1.Controls.Add(this.lblMode);
            this.groupBox1.Controls.Add(this.radFilter3);
            this.groupBox1.Controls.Add(this.radFilter4);
            this.groupBox1.Controls.Add(this.radFilter5);
            this.groupBox1.Controls.Add(this.radFilter6);
            this.groupBox1.Controls.Add(this.radFilter7);
            this.groupBox1.Location = new System.Drawing.Point(11, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(213, 146);
            this.groupBox1.TabIndex = 56;
            this.groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.udWidth);
            this.groupBox2.Controls.Add(this.lblWidth);
            this.groupBox2.Controls.Add(this.udHigh);
            this.groupBox2.Controls.Add(this.lblLow);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtName);
            this.groupBox2.Controls.Add(this.lblName);
            this.groupBox2.Controls.Add(this.udLow);
            this.groupBox2.Location = new System.Drawing.Point(235, 10);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(213, 146);
            this.groupBox2.TabIndex = 57;
            this.groupBox2.TabStop = false;
            // 
            // udWidth
            // 
            this.udWidth.Location = new System.Drawing.Point(96, 108);
            this.udWidth.Margin = new System.Windows.Forms.Padding(4);
            this.udWidth.Maximum = new decimal(new int[] {
            19998,
            0,
            0,
            0});
            this.udWidth.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udWidth.Name = "udWidth";
            this.udWidth.Size = new System.Drawing.Size(85, 20);
            this.udWidth.TabIndex = 56;
            this.udWidth.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.udWidth.ValueChanged += new System.EventHandler(this.udWidth_ValueChanged);
            // 
            // lblWidth
            // 
            this.lblWidth.Location = new System.Drawing.Point(11, 108);
            this.lblWidth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(85, 28);
            this.lblWidth.TabIndex = 57;
            this.lblWidth.Text = "Width:";
            // 
            // textBoxTS1
            // 
            this.textBoxTS1.Location = new System.Drawing.Point(54, 163);
            this.textBoxTS1.Multiline = true;
            this.textBoxTS1.Name = "textBoxTS1";
            this.textBoxTS1.Size = new System.Drawing.Size(325, 79);
            this.textBoxTS1.TabIndex = 58;
            this.textBoxTS1.Text = resources.GetString("textBoxTS1.Text");
            this.textBoxTS1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radFilterVAR
            // 
            this.radFilterVAR.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilterVAR.Image = null;
            this.radFilterVAR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilterVAR.Location = new System.Drawing.Point(107, 108);
            this.radFilterVAR.Margin = new System.Windows.Forms.Padding(4);
            this.radFilterVAR.Name = "radFilterVAR";
            this.radFilterVAR.Size = new System.Drawing.Size(64, 22);
            this.radFilterVAR.TabIndex = 50;
            this.radFilterVAR.Text = "VAR";
            this.radFilterVAR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilterVAR.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter2
            // 
            this.radFilter2.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter2.Image = null;
            this.radFilter2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter2.Location = new System.Drawing.Point(73, 64);
            this.radFilter2.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter2.Name = "radFilter2";
            this.radFilter2.Size = new System.Drawing.Size(64, 22);
            this.radFilter2.TabIndex = 39;
            this.radFilter2.Text = "4.0k";
            this.radFilter2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter2.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter1
            // 
            this.radFilter1.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter1.Image = null;
            this.radFilter1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter1.Location = new System.Drawing.Point(9, 64);
            this.radFilter1.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter1.Name = "radFilter1";
            this.radFilter1.Size = new System.Drawing.Size(64, 22);
            this.radFilter1.TabIndex = 37;
            this.radFilter1.Text = "6.0k";
            this.radFilter1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter1.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter3
            // 
            this.radFilter3.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter3.Image = null;
            this.radFilter3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter3.Location = new System.Drawing.Point(137, 64);
            this.radFilter3.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter3.Name = "radFilter3";
            this.radFilter3.Size = new System.Drawing.Size(64, 22);
            this.radFilter3.TabIndex = 38;
            this.radFilter3.Text = "2.6k";
            this.radFilter3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter3.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter4
            // 
            this.radFilter4.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter4.Image = null;
            this.radFilter4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter4.Location = new System.Drawing.Point(9, 86);
            this.radFilter4.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter4.Name = "radFilter4";
            this.radFilter4.Size = new System.Drawing.Size(64, 22);
            this.radFilter4.TabIndex = 40;
            this.radFilter4.Text = "2.1k";
            this.radFilter4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter4.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter5
            // 
            this.radFilter5.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter5.Image = null;
            this.radFilter5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter5.Location = new System.Drawing.Point(73, 86);
            this.radFilter5.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter5.Name = "radFilter5";
            this.radFilter5.Size = new System.Drawing.Size(64, 22);
            this.radFilter5.TabIndex = 41;
            this.radFilter5.Text = "1.0k";
            this.radFilter5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter5.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter6
            // 
            this.radFilter6.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter6.Image = null;
            this.radFilter6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter6.Location = new System.Drawing.Point(137, 86);
            this.radFilter6.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter6.Name = "radFilter6";
            this.radFilter6.Size = new System.Drawing.Size(64, 22);
            this.radFilter6.TabIndex = 42;
            this.radFilter6.Text = "500";
            this.radFilter6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter6.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // radFilter7
            // 
            this.radFilter7.Appearance = System.Windows.Forms.Appearance.Button;
            this.radFilter7.Image = null;
            this.radFilter7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radFilter7.Location = new System.Drawing.Point(43, 108);
            this.radFilter7.Margin = new System.Windows.Forms.Padding(4);
            this.radFilter7.Name = "radFilter7";
            this.radFilter7.Size = new System.Drawing.Size(64, 22);
            this.radFilter7.TabIndex = 43;
            this.radFilter7.Text = "250";
            this.radFilter7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radFilter7.CheckedChanged += new System.EventHandler(this.radFilter_CheckedChanged);
            // 
            // FilterForm
            // 
            this.ClientSize = new System.Drawing.Size(459, 254);
            this.Controls.Add(this.textBoxTS1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FilterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Filter Setup";
            ((System.ComponentModel.ISupportInitialize)(this.udLow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udHigh)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion

		#region Properties

		private Filter current_filter = Filter.F1;
		public Filter CurrentFilter
		{
			get { return current_filter; }
			set
			{
				current_filter = value;

				switch(current_filter)
				{
					case Filter.F1:
						radFilter1.Checked = true;
						break;
					case Filter.F2:
						radFilter2.Checked = true;
						break;
					case Filter.F3:
						radFilter3.Checked = true;
						break;
					case Filter.F4:
						radFilter4.Checked = true;
						break;
					case Filter.F5:
						radFilter5.Checked = true;
						break;
					case Filter.F6:
						radFilter6.Checked = true;
						break;
					case Filter.F7:
						radFilter7.Checked = true;
						break;
					case Filter.VAR:
						radFilterVAR.Checked = true;
						break;
				}

				GetFilterInfo();
			}
		}

		private DSPMode dsp_mode = DSPMode.FIRST;
		public DSPMode DSPMode
		{
			get { return dsp_mode; }
			set
			{
				dsp_mode = value;

				switch(dsp_mode)
				{
					case DSPMode.LSB:
						comboDSPMode.Text = "LSB";
						break;
					case DSPMode.USB:
						comboDSPMode.Text = "USB";
						break;
					case DSPMode.CWL:
						comboDSPMode.Text = "CWL";
						break;
					case DSPMode.CWU:
						comboDSPMode.Text = "CWU";
						break;
					case DSPMode.FMN:
						comboDSPMode.Text = "FMN";
						break;
					case DSPMode.AM:
						comboDSPMode.Text = "AM";
						break;
					case DSPMode.SAM:
						comboDSPMode.Text = "SAM";
						break;
					case DSPMode.DIGL:
                        comboDSPMode.Text = "DIGL";
						break;
					case DSPMode.DIGU:
                        comboDSPMode.Text = "DIGU";
						break;
				}

				radFilter1.Text = preset[(int)value].GetName(Filter.F1);
				radFilter2.Text = preset[(int)value].GetName(Filter.F2);
				radFilter3.Text = preset[(int)value].GetName(Filter.F3);
				radFilter4.Text = preset[(int)value].GetName(Filter.F4);
				radFilter5.Text = preset[(int)value].GetName(Filter.F5);
				radFilter6.Text = preset[(int)value].GetName(Filter.F6);
				radFilter7.Text = preset[(int)value].GetName(Filter.F7);
				GetFilterInfo();
			}
		}

		#endregion

		#region Misc Routines

		private void GetFilterInfo()
		{
			DSPMode m = DSPMode.FIRST;
			Filter f = Filter.FIRST;

			m = (DSPMode)Enum.Parse(typeof(DSPMode), comboDSPMode.Text);
			f = current_filter;

			txtName.Text = preset[(int)m].GetName(f);
			UpdateFilter(preset[(int)m].GetLow(f), preset[(int)m].GetHigh(f));
		}

		private bool filter_updating = false;
		private void UpdateFilter(int low, int high)
		{
			filter_updating = true;
			if(low < udLow.Minimum) low = (int)udLow.Minimum;
			if(low > udLow.Maximum) low = (int)udLow.Maximum;
			if(high < udHigh.Minimum) high = (int)udHigh.Minimum;
			if(high > udHigh.Maximum) high = (int)udHigh.Maximum;
			
			udLow.Value = low;
			udHigh.Value = high;

            if (udWidth.Value < udWidth.Minimum)
                udWidth.Value = udWidth.Minimum;
            else
			    udWidth.Value = high - low;
			filter_updating = false;
		}

		#endregion

		#region Event Handlers

		private void radFilter_CheckedChanged(object sender, System.EventArgs e)
		{
			RadioButtonTS r = (RadioButtonTS)sender;
			if(((RadioButtonTS)sender).Checked)
			{
				string filter = r.Name.Substring(r.Name.IndexOf("Filter")+6);
				if(!filter.StartsWith("V")) filter = "F"+filter;
				else filter = filter.ToUpper();
				CurrentFilter = (Filter)Enum.Parse(typeof(Filter), filter);
				r.BackColor = console.ButtonSelectedColor;
			}
			else
			{
				r.BackColor = SystemColors.Control;
			}
		}

		private void comboDSPMode_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			DSPMode = (DSPMode)Enum.Parse(typeof(DSPMode), comboDSPMode.Text);
		}

		private void txtName_LostFocus(object sender, System.EventArgs e)
		{
			preset[(int)dsp_mode].SetName(current_filter, txtName.Text);
			GetFilterInfo();
			if(console.RX1DSPMode == dsp_mode)
				console.UpdateRX1FilterNames(current_filter);

                switch(current_filter)
			{
				case Filter.F1:
					radFilter1.Text = preset[(int)dsp_mode].GetName(Filter.F1);
					break;
				case Filter.F2:
					radFilter2.Text = preset[(int)dsp_mode].GetName(Filter.F2);
					break;
				case Filter.F3:
					radFilter3.Text = preset[(int)dsp_mode].GetName(Filter.F3);
					break;
				case Filter.F4:
					radFilter4.Text = preset[(int)dsp_mode].GetName(Filter.F4);
					break;
				case Filter.F5:
					radFilter5.Text = preset[(int)dsp_mode].GetName(Filter.F5);
					break;
				case Filter.F6:
					radFilter6.Text = preset[(int)dsp_mode].GetName(Filter.F6);
					break;
				case Filter.F7:
					radFilter7.Text = preset[(int)dsp_mode].GetName(Filter.F7);
					break;
				case Filter.VAR:
					radFilterVAR.Text = preset[(int)dsp_mode].GetName(Filter.VAR);
					break;
			}
		}

		private void udLow_ValueChanged(object sender, System.EventArgs e)
		{
			if(udLow.Value + 10 > udHigh.Value && !filter_updating) udLow.Value = udHigh.Value - 10;
			preset[(int)dsp_mode].SetLow(current_filter, (int)udLow.Value);
			if(console.RX1DSPMode == dsp_mode &&
				console.RX1Filter == current_filter)
				console.UpdateRX1FilterPresetLow((int)udLow.Value);
			if(!filter_updating) UpdateFilter((int)udLow.Value, (int)udHigh.Value);
		}

		private void udHigh_ValueChanged(object sender, System.EventArgs e)
		{
			if(udHigh.Value - 10 < udLow.Value && !filter_updating) udHigh.Value = udLow.Value + 10;
			preset[(int)dsp_mode].SetHigh(current_filter, (int)udHigh.Value);
			if(console.RX1DSPMode == dsp_mode &&
				console.RX1Filter == current_filter)
				console.UpdateRX1FilterPresetHigh((int)udHigh.Value);
			if(!filter_updating) UpdateFilter((int)udLow.Value, (int)udHigh.Value);
		}	

		private void udLow_LostFocus(object sender, EventArgs e)
		{
			udLow_ValueChanged(sender, e);
		}

		private void udHigh_LostFocus(object sender, EventArgs e)
		{
			udHigh_ValueChanged(sender, e);
		}

		private void udWidth_ValueChanged(object sender, System.EventArgs e)
		{
			/*iif(udWidth.Focused)
			{
				nt low = 0, high = 0;
				switch(comboDSPMode.Text)
				{
					case "CWL":
						low = (int)(-console.DefaultShift - udWidth.Value/2);
						high = (int)(-console.DefaultShift + udWidth.Value/2);
						break;
					case "CWU":
						low = (int)(console.DefaultShift - udWidth.Value/2);
						high = (int)(console.DefaultShift + udWidth.Value/2);
						break;
					case "LSB":
						high = -console.DefaultLowCut;
						low = high - (int)udWidth.Value;						
						break;
					case "USB":
						low = console.DefaultLowCut;
						high = low + (int)udWidth.Value;
						break;
					case "DIGL":
                        low = (int)(-console.DefaultShift - udWidth.Value / 2);
                        high = (int)(-console.DefaultShift + udWidth.Value / 2);
                        break;
					case "DIGU":
                        low = (int)(console.DefaultShift - udWidth.Value / 2);
                        high = (int)(console.DefaultShift + udWidth.Value / 2);
                        break;
					case "AM":
					case "SAM":
					case "FMN":
						low = -(int)udWidth.Value/2;
						high = (int)udWidth.Value/2;
						break;
				}

				if(!filter_updating) UpdateFilter(low, high);
			}*/
			
		}
		
		#endregion		
	}
}
