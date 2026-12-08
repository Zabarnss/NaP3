//=================================================================
// xvtr.cs
//=================================================================
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and addition to PowerSDR by Flexradio Systems.
// Copyright (C) 2011-2013 Pete Connors, F5VNB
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
using System.Diagnostics;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace NaP3
{
    public class XVTRForm : System.Windows.Forms.Form
    {
        #region Variable Declaration

        private Console console;
        private NumericUpDownTS[] begin;
        private NumericUpDownTS[] end;
        private CheckBoxTS[] enabled;
        private NumericUpDownTS[] lo_offset;
        private NumericUpDownTS[] lo_error;
        private NumericUpDownTS[] rx_gain;

        private System.Windows.Forms.TextBoxTS txtBandButton0;
        private System.Windows.Forms.TextBoxTS txtBandButton1;
        private System.Windows.Forms.TextBoxTS txtBandButton2;
        private System.Windows.Forms.TextBoxTS txtBandButton3;
        private System.Windows.Forms.TextBoxTS txtBandButton4;
        private System.Windows.Forms.TextBoxTS txtBandButton5;
        private System.Windows.Forms.TextBoxTS txtBandButton6;
        private System.Windows.Forms.TextBoxTS txtBandButton7;
        private System.Windows.Forms.TextBoxTS txtBandButton8;
        private System.Windows.Forms.TextBoxTS txtBandButton9;
        private System.Windows.Forms.TextBoxTS txtBandButton10;
        private System.Windows.Forms.CheckBoxTS chkEnable0;
        private System.Windows.Forms.CheckBoxTS chkEnable1;
        private System.Windows.Forms.CheckBoxTS chkEnable2;
        private System.Windows.Forms.CheckBoxTS chkEnable3;
        private System.Windows.Forms.CheckBoxTS chkEnable4;
        private System.Windows.Forms.CheckBoxTS chkEnable5;
        private System.Windows.Forms.CheckBoxTS chkEnable6;
        private System.Windows.Forms.CheckBoxTS chkEnable7;
        private System.Windows.Forms.CheckBoxTS chkEnable8;
        private System.Windows.Forms.CheckBoxTS chkEnable9;
        private System.Windows.Forms.CheckBoxTS chkEnable10;
        private System.Windows.Forms.LabelTS lblBandButton;
        private System.Windows.Forms.LabelTS lblButtonText;
        private System.Windows.Forms.LabelTS lblEnabled;
        private System.Windows.Forms.TextBoxTS txtButtonText10;
        private System.Windows.Forms.TextBoxTS txtButtonText9;
        private System.Windows.Forms.TextBoxTS txtButtonText8;
        private System.Windows.Forms.TextBoxTS txtButtonText7;
        private System.Windows.Forms.TextBoxTS txtButtonText6;
        private System.Windows.Forms.TextBoxTS txtButtonText5;
        private System.Windows.Forms.TextBoxTS txtButtonText4;
        private System.Windows.Forms.TextBoxTS txtButtonText3;
        private System.Windows.Forms.TextBoxTS txtButtonText2;
        private System.Windows.Forms.TextBoxTS txtButtonText1;
        private System.Windows.Forms.TextBoxTS txtButtonText0;
        private System.Windows.Forms.LabelTS lblLOOffset;
        private System.Windows.Forms.NumericUpDownTS udLOOffset10;
        private System.Windows.Forms.NumericUpDownTS udLOOffset9;
        private System.Windows.Forms.NumericUpDownTS udLOOffset8;
        private System.Windows.Forms.NumericUpDownTS udLOOffset7;
        private System.Windows.Forms.NumericUpDownTS udLOOffset6;
        private System.Windows.Forms.NumericUpDownTS udLOOffset5;
        private System.Windows.Forms.NumericUpDownTS udLOOffset4;
        private System.Windows.Forms.NumericUpDownTS udLOOffset3;
        private System.Windows.Forms.NumericUpDownTS udLOOffset2;
        private System.Windows.Forms.NumericUpDownTS udLOOffset1;
        private System.Windows.Forms.NumericUpDownTS udLOOffset0;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin10;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin9;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin8;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin7;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin6;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin5;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin4;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin3;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin2;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin1;
        private System.Windows.Forms.NumericUpDownTS udFreqBegin0;
        private System.Windows.Forms.LabelTS lblFreqBegin;
        private System.Windows.Forms.LabelTS lblFreqEnd;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd10;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd9;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd8;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd7;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd6;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd5;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd4;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd3;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd2;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd1;
        private System.Windows.Forms.NumericUpDownTS udFreqEnd0;
        private System.Windows.Forms.NumericUpDownTS udLOError10;
        private System.Windows.Forms.NumericUpDownTS udLOError9;
        private System.Windows.Forms.NumericUpDownTS udLOError8;
        private System.Windows.Forms.NumericUpDownTS udLOError7;
        private System.Windows.Forms.NumericUpDownTS udLOError6;
        private System.Windows.Forms.NumericUpDownTS udLOError5;
        private System.Windows.Forms.NumericUpDownTS udLOError4;
        private System.Windows.Forms.NumericUpDownTS udLOError3;
        private System.Windows.Forms.NumericUpDownTS udLOError2;
        private System.Windows.Forms.NumericUpDownTS udLOError1;
        private System.Windows.Forms.NumericUpDownTS udLOError0;
        private System.Windows.Forms.LabelTS lblLOError;
        private System.Windows.Forms.NumericUpDownTS udRXGain10;
        private System.Windows.Forms.NumericUpDownTS udRXGain9;
        private System.Windows.Forms.NumericUpDownTS udRXGain8;
        private System.Windows.Forms.NumericUpDownTS udRXGain7;
        private System.Windows.Forms.NumericUpDownTS udRXGain6;
        private System.Windows.Forms.NumericUpDownTS udRXGain5;
        private System.Windows.Forms.NumericUpDownTS udRXGain4;
        private System.Windows.Forms.NumericUpDownTS udRXGain3;
        private System.Windows.Forms.NumericUpDownTS udRXGain2;
        private System.Windows.Forms.NumericUpDownTS udRXGain1;
        private System.Windows.Forms.NumericUpDownTS udRXGain0;
        private System.Windows.Forms.LabelTS lblRXGain;
        private CheckBoxTS chkXVTRshow;
        private CheckBoxTS chkSwapIQ;
        private System.ComponentModel.Container components = null;

        #endregion

        #region Constructor and Destructor

        public XVTRForm(Console c)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            console = c;
            SetupControlArrays();
            Common.RestoreForm(this, "XVTR", false);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XVTRForm));
            this.udRXGain10 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain9 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain8 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain7 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain6 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain5 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain4 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain3 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain2 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain1 = new System.Windows.Forms.NumericUpDownTS();
            this.udRXGain0 = new System.Windows.Forms.NumericUpDownTS();
            this.lblRXGain = new System.Windows.Forms.LabelTS();
            this.udLOError10 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError9 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError8 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError7 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError6 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError5 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError4 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError3 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError2 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError1 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOError0 = new System.Windows.Forms.NumericUpDownTS();
            this.lblLOError = new System.Windows.Forms.LabelTS();
            this.udFreqEnd10 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd9 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd8 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd7 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd6 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd5 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd4 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd3 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd2 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd1 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqEnd0 = new System.Windows.Forms.NumericUpDownTS();
            this.lblFreqEnd = new System.Windows.Forms.LabelTS();
            this.udFreqBegin10 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin9 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin8 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin7 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin6 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin5 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin4 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin3 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin2 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin1 = new System.Windows.Forms.NumericUpDownTS();
            this.udFreqBegin0 = new System.Windows.Forms.NumericUpDownTS();
            this.lblFreqBegin = new System.Windows.Forms.LabelTS();
            this.udLOOffset10 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset9 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset8 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset7 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset6 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset5 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset4 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset3 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset2 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset1 = new System.Windows.Forms.NumericUpDownTS();
            this.udLOOffset0 = new System.Windows.Forms.NumericUpDownTS();
            this.lblLOOffset = new System.Windows.Forms.LabelTS();
            this.txtButtonText10 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText9 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText8 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText7 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText6 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText5 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText4 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText3 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText2 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText1 = new System.Windows.Forms.TextBoxTS();
            this.txtButtonText0 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton10 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton9 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton8 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton7 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton6 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton5 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton4 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton3 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton2 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton1 = new System.Windows.Forms.TextBoxTS();
            this.txtBandButton0 = new System.Windows.Forms.TextBoxTS();
            this.lblEnabled = new System.Windows.Forms.LabelTS();
            this.chkEnable10 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable9 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable8 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable7 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable6 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable5 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable4 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable3 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable2 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable1 = new System.Windows.Forms.CheckBoxTS();
            this.chkEnable0 = new System.Windows.Forms.CheckBoxTS();
            this.lblButtonText = new System.Windows.Forms.LabelTS();
            this.lblBandButton = new System.Windows.Forms.LabelTS();
            this.chkXVTRshow = new System.Windows.Forms.CheckBoxTS();
            this.chkSwapIQ = new System.Windows.Forms.CheckBoxTS();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset0)).BeginInit();
            this.SuspendLayout();
            // 
            // udRXGain10
            // 
            this.udRXGain10.DecimalPlaces = 1;
            this.udRXGain10.Enabled = false;
            this.udRXGain10.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain10.Location = new System.Drawing.Point(593, 320);
            this.udRXGain10.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain10.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain10.Name = "udRXGain10";
            this.udRXGain10.Size = new System.Drawing.Size(56, 20);
            this.udRXGain10.TabIndex = 128;
            this.udRXGain10.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain10.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain9
            // 
            this.udRXGain9.DecimalPlaces = 1;
            this.udRXGain9.Enabled = false;
            this.udRXGain9.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain9.Location = new System.Drawing.Point(593, 296);
            this.udRXGain9.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain9.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain9.Name = "udRXGain9";
            this.udRXGain9.Size = new System.Drawing.Size(56, 20);
            this.udRXGain9.TabIndex = 116;
            this.udRXGain9.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain9.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain8
            // 
            this.udRXGain8.DecimalPlaces = 1;
            this.udRXGain8.Enabled = false;
            this.udRXGain8.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain8.Location = new System.Drawing.Point(593, 272);
            this.udRXGain8.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain8.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain8.Name = "udRXGain8";
            this.udRXGain8.Size = new System.Drawing.Size(56, 20);
            this.udRXGain8.TabIndex = 104;
            this.udRXGain8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain8.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain7
            // 
            this.udRXGain7.DecimalPlaces = 1;
            this.udRXGain7.Enabled = false;
            this.udRXGain7.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain7.Location = new System.Drawing.Point(593, 248);
            this.udRXGain7.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain7.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain7.Name = "udRXGain7";
            this.udRXGain7.Size = new System.Drawing.Size(56, 20);
            this.udRXGain7.TabIndex = 92;
            this.udRXGain7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain7.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain6
            // 
            this.udRXGain6.DecimalPlaces = 1;
            this.udRXGain6.Enabled = false;
            this.udRXGain6.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain6.Location = new System.Drawing.Point(593, 224);
            this.udRXGain6.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain6.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain6.Name = "udRXGain6";
            this.udRXGain6.Size = new System.Drawing.Size(56, 20);
            this.udRXGain6.TabIndex = 80;
            this.udRXGain6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain6.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain5
            // 
            this.udRXGain5.DecimalPlaces = 1;
            this.udRXGain5.Enabled = false;
            this.udRXGain5.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain5.Location = new System.Drawing.Point(593, 200);
            this.udRXGain5.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain5.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain5.Name = "udRXGain5";
            this.udRXGain5.Size = new System.Drawing.Size(56, 20);
            this.udRXGain5.TabIndex = 68;
            this.udRXGain5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain5.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain4
            // 
            this.udRXGain4.DecimalPlaces = 1;
            this.udRXGain4.Enabled = false;
            this.udRXGain4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain4.Location = new System.Drawing.Point(593, 176);
            this.udRXGain4.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain4.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain4.Name = "udRXGain4";
            this.udRXGain4.Size = new System.Drawing.Size(56, 20);
            this.udRXGain4.TabIndex = 56;
            this.udRXGain4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain4.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain3
            // 
            this.udRXGain3.DecimalPlaces = 1;
            this.udRXGain3.Enabled = false;
            this.udRXGain3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain3.Location = new System.Drawing.Point(593, 152);
            this.udRXGain3.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain3.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain3.Name = "udRXGain3";
            this.udRXGain3.Size = new System.Drawing.Size(56, 20);
            this.udRXGain3.TabIndex = 44;
            this.udRXGain3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain3.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain2
            // 
            this.udRXGain2.DecimalPlaces = 1;
            this.udRXGain2.Enabled = false;
            this.udRXGain2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain2.Location = new System.Drawing.Point(593, 128);
            this.udRXGain2.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain2.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain2.Name = "udRXGain2";
            this.udRXGain2.Size = new System.Drawing.Size(56, 20);
            this.udRXGain2.TabIndex = 32;
            this.udRXGain2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain2.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain1
            // 
            this.udRXGain1.DecimalPlaces = 1;
            this.udRXGain1.Enabled = false;
            this.udRXGain1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain1.Location = new System.Drawing.Point(593, 104);
            this.udRXGain1.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain1.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain1.Name = "udRXGain1";
            this.udRXGain1.Size = new System.Drawing.Size(56, 20);
            this.udRXGain1.TabIndex = 20;
            this.udRXGain1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain1.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // udRXGain0
            // 
            this.udRXGain0.DecimalPlaces = 1;
            this.udRXGain0.Enabled = false;
            this.udRXGain0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udRXGain0.Location = new System.Drawing.Point(593, 80);
            this.udRXGain0.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.udRXGain0.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.udRXGain0.Name = "udRXGain0";
            this.udRXGain0.Size = new System.Drawing.Size(56, 20);
            this.udRXGain0.TabIndex = 8;
            this.udRXGain0.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udRXGain0.ValueChanged += new System.EventHandler(this.udRXGain_ValueChanged);
            // 
            // lblRXGain
            // 
            this.lblRXGain.Image = null;
            this.lblRXGain.Location = new System.Drawing.Point(593, 48);
            this.lblRXGain.Name = "lblRXGain";
            this.lblRXGain.Size = new System.Drawing.Size(56, 32);
            this.lblRXGain.TabIndex = 187;
            this.lblRXGain.Text = "RX Gain (dB)";
            // 
            // udLOError10
            // 
            this.udLOError10.DecimalPlaces = 3;
            this.udLOError10.Enabled = false;
            this.udLOError10.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError10.Location = new System.Drawing.Point(321, 320);
            this.udLOError10.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError10.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError10.Name = "udLOError10";
            this.udLOError10.Size = new System.Drawing.Size(56, 20);
            this.udLOError10.TabIndex = 125;
            this.udLOError10.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError9
            // 
            this.udLOError9.DecimalPlaces = 3;
            this.udLOError9.Enabled = false;
            this.udLOError9.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError9.Location = new System.Drawing.Point(321, 296);
            this.udLOError9.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError9.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError9.Name = "udLOError9";
            this.udLOError9.Size = new System.Drawing.Size(56, 20);
            this.udLOError9.TabIndex = 113;
            this.udLOError9.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError8
            // 
            this.udLOError8.DecimalPlaces = 3;
            this.udLOError8.Enabled = false;
            this.udLOError8.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError8.Location = new System.Drawing.Point(321, 272);
            this.udLOError8.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError8.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError8.Name = "udLOError8";
            this.udLOError8.Size = new System.Drawing.Size(56, 20);
            this.udLOError8.TabIndex = 101;
            this.udLOError8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError7
            // 
            this.udLOError7.DecimalPlaces = 3;
            this.udLOError7.Enabled = false;
            this.udLOError7.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError7.Location = new System.Drawing.Point(321, 248);
            this.udLOError7.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError7.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError7.Name = "udLOError7";
            this.udLOError7.Size = new System.Drawing.Size(56, 20);
            this.udLOError7.TabIndex = 89;
            this.udLOError7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError6
            // 
            this.udLOError6.DecimalPlaces = 3;
            this.udLOError6.Enabled = false;
            this.udLOError6.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError6.Location = new System.Drawing.Point(321, 224);
            this.udLOError6.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError6.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError6.Name = "udLOError6";
            this.udLOError6.Size = new System.Drawing.Size(56, 20);
            this.udLOError6.TabIndex = 77;
            this.udLOError6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError5
            // 
            this.udLOError5.DecimalPlaces = 3;
            this.udLOError5.Enabled = false;
            this.udLOError5.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError5.Location = new System.Drawing.Point(321, 200);
            this.udLOError5.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError5.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError5.Name = "udLOError5";
            this.udLOError5.Size = new System.Drawing.Size(56, 20);
            this.udLOError5.TabIndex = 65;
            this.udLOError5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError4
            // 
            this.udLOError4.DecimalPlaces = 3;
            this.udLOError4.Enabled = false;
            this.udLOError4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError4.Location = new System.Drawing.Point(321, 176);
            this.udLOError4.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError4.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError4.Name = "udLOError4";
            this.udLOError4.Size = new System.Drawing.Size(56, 20);
            this.udLOError4.TabIndex = 53;
            this.udLOError4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError3
            // 
            this.udLOError3.DecimalPlaces = 3;
            this.udLOError3.Enabled = false;
            this.udLOError3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError3.Location = new System.Drawing.Point(321, 152);
            this.udLOError3.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError3.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError3.Name = "udLOError3";
            this.udLOError3.Size = new System.Drawing.Size(56, 20);
            this.udLOError3.TabIndex = 41;
            this.udLOError3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError2
            // 
            this.udLOError2.DecimalPlaces = 3;
            this.udLOError2.Enabled = false;
            this.udLOError2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError2.Location = new System.Drawing.Point(321, 128);
            this.udLOError2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError2.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError2.Name = "udLOError2";
            this.udLOError2.Size = new System.Drawing.Size(56, 20);
            this.udLOError2.TabIndex = 29;
            this.udLOError2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError1
            // 
            this.udLOError1.DecimalPlaces = 3;
            this.udLOError1.Enabled = false;
            this.udLOError1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError1.Location = new System.Drawing.Point(321, 104);
            this.udLOError1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError1.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError1.Name = "udLOError1";
            this.udLOError1.Size = new System.Drawing.Size(56, 20);
            this.udLOError1.TabIndex = 17;
            this.udLOError1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOError0
            // 
            this.udLOError0.DecimalPlaces = 3;
            this.udLOError0.Enabled = false;
            this.udLOError0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOError0.Location = new System.Drawing.Point(321, 80);
            this.udLOError0.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.udLOError0.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            -2147483648});
            this.udLOError0.Name = "udLOError0";
            this.udLOError0.Size = new System.Drawing.Size(56, 20);
            this.udLOError0.TabIndex = 5;
            this.udLOError0.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblLOError
            // 
            this.lblLOError.Image = null;
            this.lblLOError.Location = new System.Drawing.Point(321, 48);
            this.lblLOError.Name = "lblLOError";
            this.lblLOError.Size = new System.Drawing.Size(56, 32);
            this.lblLOError.TabIndex = 136;
            this.lblLOError.Text = "LO Error (kHz)";
            // 
            // udFreqEnd10
            // 
            this.udFreqEnd10.DecimalPlaces = 6;
            this.udFreqEnd10.Enabled = false;
            this.udFreqEnd10.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd10.Location = new System.Drawing.Point(489, 320);
            this.udFreqEnd10.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd10.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd10.Name = "udFreqEnd10";
            this.udFreqEnd10.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd10.TabIndex = 127;
            this.udFreqEnd10.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd9
            // 
            this.udFreqEnd9.DecimalPlaces = 6;
            this.udFreqEnd9.Enabled = false;
            this.udFreqEnd9.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd9.Location = new System.Drawing.Point(489, 296);
            this.udFreqEnd9.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd9.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd9.Name = "udFreqEnd9";
            this.udFreqEnd9.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd9.TabIndex = 115;
            this.udFreqEnd9.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd8
            // 
            this.udFreqEnd8.DecimalPlaces = 6;
            this.udFreqEnd8.Enabled = false;
            this.udFreqEnd8.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd8.Location = new System.Drawing.Point(489, 272);
            this.udFreqEnd8.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd8.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd8.Name = "udFreqEnd8";
            this.udFreqEnd8.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd8.TabIndex = 103;
            this.udFreqEnd8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd7
            // 
            this.udFreqEnd7.DecimalPlaces = 6;
            this.udFreqEnd7.Enabled = false;
            this.udFreqEnd7.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd7.Location = new System.Drawing.Point(489, 248);
            this.udFreqEnd7.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd7.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd7.Name = "udFreqEnd7";
            this.udFreqEnd7.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd7.TabIndex = 91;
            this.udFreqEnd7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd6
            // 
            this.udFreqEnd6.DecimalPlaces = 6;
            this.udFreqEnd6.Enabled = false;
            this.udFreqEnd6.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd6.Location = new System.Drawing.Point(489, 224);
            this.udFreqEnd6.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd6.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd6.Name = "udFreqEnd6";
            this.udFreqEnd6.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd6.TabIndex = 79;
            this.udFreqEnd6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd5
            // 
            this.udFreqEnd5.DecimalPlaces = 6;
            this.udFreqEnd5.Enabled = false;
            this.udFreqEnd5.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd5.Location = new System.Drawing.Point(489, 200);
            this.udFreqEnd5.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd5.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd5.Name = "udFreqEnd5";
            this.udFreqEnd5.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd5.TabIndex = 67;
            this.udFreqEnd5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd4
            // 
            this.udFreqEnd4.DecimalPlaces = 6;
            this.udFreqEnd4.Enabled = false;
            this.udFreqEnd4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd4.Location = new System.Drawing.Point(489, 176);
            this.udFreqEnd4.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd4.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd4.Name = "udFreqEnd4";
            this.udFreqEnd4.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd4.TabIndex = 55;
            this.udFreqEnd4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd3
            // 
            this.udFreqEnd3.DecimalPlaces = 6;
            this.udFreqEnd3.Enabled = false;
            this.udFreqEnd3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd3.Location = new System.Drawing.Point(489, 152);
            this.udFreqEnd3.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd3.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd3.Name = "udFreqEnd3";
            this.udFreqEnd3.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd3.TabIndex = 43;
            this.udFreqEnd3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd2
            // 
            this.udFreqEnd2.DecimalPlaces = 6;
            this.udFreqEnd2.Enabled = false;
            this.udFreqEnd2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd2.Location = new System.Drawing.Point(489, 128);
            this.udFreqEnd2.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd2.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd2.Name = "udFreqEnd2";
            this.udFreqEnd2.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd2.TabIndex = 31;
            this.udFreqEnd2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd1
            // 
            this.udFreqEnd1.DecimalPlaces = 6;
            this.udFreqEnd1.Enabled = false;
            this.udFreqEnd1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd1.Location = new System.Drawing.Point(489, 104);
            this.udFreqEnd1.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd1.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd1.Name = "udFreqEnd1";
            this.udFreqEnd1.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd1.TabIndex = 19;
            this.udFreqEnd1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqEnd0
            // 
            this.udFreqEnd0.DecimalPlaces = 6;
            this.udFreqEnd0.Enabled = false;
            this.udFreqEnd0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqEnd0.Location = new System.Drawing.Point(489, 80);
            this.udFreqEnd0.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqEnd0.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqEnd0.Name = "udFreqEnd0";
            this.udFreqEnd0.Size = new System.Drawing.Size(96, 20);
            this.udFreqEnd0.TabIndex = 7;
            this.udFreqEnd0.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblFreqEnd
            // 
            this.lblFreqEnd.Image = null;
            this.lblFreqEnd.Location = new System.Drawing.Point(497, 56);
            this.lblFreqEnd.Name = "lblFreqEnd";
            this.lblFreqEnd.Size = new System.Drawing.Size(88, 16);
            this.lblFreqEnd.TabIndex = 102;
            this.lblFreqEnd.Text = "End Freq (MHz)";
            // 
            // udFreqBegin10
            // 
            this.udFreqBegin10.DecimalPlaces = 6;
            this.udFreqBegin10.Enabled = false;
            this.udFreqBegin10.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin10.Location = new System.Drawing.Point(385, 320);
            this.udFreqBegin10.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin10.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin10.Name = "udFreqBegin10";
            this.udFreqBegin10.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin10.TabIndex = 126;
            this.udFreqBegin10.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin9
            // 
            this.udFreqBegin9.DecimalPlaces = 6;
            this.udFreqBegin9.Enabled = false;
            this.udFreqBegin9.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin9.Location = new System.Drawing.Point(385, 296);
            this.udFreqBegin9.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin9.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin9.Name = "udFreqBegin9";
            this.udFreqBegin9.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin9.TabIndex = 114;
            this.udFreqBegin9.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin8
            // 
            this.udFreqBegin8.DecimalPlaces = 6;
            this.udFreqBegin8.Enabled = false;
            this.udFreqBegin8.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin8.Location = new System.Drawing.Point(385, 272);
            this.udFreqBegin8.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin8.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin8.Name = "udFreqBegin8";
            this.udFreqBegin8.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin8.TabIndex = 102;
            this.udFreqBegin8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin7
            // 
            this.udFreqBegin7.DecimalPlaces = 6;
            this.udFreqBegin7.Enabled = false;
            this.udFreqBegin7.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin7.Location = new System.Drawing.Point(385, 248);
            this.udFreqBegin7.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin7.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin7.Name = "udFreqBegin7";
            this.udFreqBegin7.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin7.TabIndex = 90;
            this.udFreqBegin7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin6
            // 
            this.udFreqBegin6.DecimalPlaces = 6;
            this.udFreqBegin6.Enabled = false;
            this.udFreqBegin6.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin6.Location = new System.Drawing.Point(385, 224);
            this.udFreqBegin6.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin6.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin6.Name = "udFreqBegin6";
            this.udFreqBegin6.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin6.TabIndex = 78;
            this.udFreqBegin6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin5
            // 
            this.udFreqBegin5.DecimalPlaces = 6;
            this.udFreqBegin5.Enabled = false;
            this.udFreqBegin5.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin5.Location = new System.Drawing.Point(385, 200);
            this.udFreqBegin5.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin5.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin5.Name = "udFreqBegin5";
            this.udFreqBegin5.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin5.TabIndex = 66;
            this.udFreqBegin5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin4
            // 
            this.udFreqBegin4.DecimalPlaces = 6;
            this.udFreqBegin4.Enabled = false;
            this.udFreqBegin4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin4.Location = new System.Drawing.Point(385, 176);
            this.udFreqBegin4.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin4.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin4.Name = "udFreqBegin4";
            this.udFreqBegin4.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin4.TabIndex = 54;
            this.udFreqBegin4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin3
            // 
            this.udFreqBegin3.DecimalPlaces = 6;
            this.udFreqBegin3.Enabled = false;
            this.udFreqBegin3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin3.Location = new System.Drawing.Point(385, 152);
            this.udFreqBegin3.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin3.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin3.Name = "udFreqBegin3";
            this.udFreqBegin3.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin3.TabIndex = 42;
            this.udFreqBegin3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin2
            // 
            this.udFreqBegin2.DecimalPlaces = 6;
            this.udFreqBegin2.Enabled = false;
            this.udFreqBegin2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin2.Location = new System.Drawing.Point(385, 128);
            this.udFreqBegin2.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin2.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin2.Name = "udFreqBegin2";
            this.udFreqBegin2.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin2.TabIndex = 30;
            this.udFreqBegin2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin1
            // 
            this.udFreqBegin1.DecimalPlaces = 6;
            this.udFreqBegin1.Enabled = false;
            this.udFreqBegin1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin1.Location = new System.Drawing.Point(385, 104);
            this.udFreqBegin1.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin1.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin1.Name = "udFreqBegin1";
            this.udFreqBegin1.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin1.TabIndex = 18;
            this.udFreqBegin1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udFreqBegin0
            // 
            this.udFreqBegin0.DecimalPlaces = 6;
            this.udFreqBegin0.Enabled = false;
            this.udFreqBegin0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udFreqBegin0.Location = new System.Drawing.Point(385, 80);
            this.udFreqBegin0.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udFreqBegin0.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.udFreqBegin0.Name = "udFreqBegin0";
            this.udFreqBegin0.Size = new System.Drawing.Size(96, 20);
            this.udFreqBegin0.TabIndex = 6;
            this.udFreqBegin0.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblFreqBegin
            // 
            this.lblFreqBegin.Image = null;
            this.lblFreqBegin.Location = new System.Drawing.Point(385, 56);
            this.lblFreqBegin.Name = "lblFreqBegin";
            this.lblFreqBegin.Size = new System.Drawing.Size(96, 16);
            this.lblFreqBegin.TabIndex = 85;
            this.lblFreqBegin.Text = "Begin Freq (MHz)";
            // 
            // udLOOffset10
            // 
            this.udLOOffset10.DecimalPlaces = 1;
            this.udLOOffset10.Enabled = false;
            this.udLOOffset10.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset10.Location = new System.Drawing.Point(233, 320);
            this.udLOOffset10.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset10.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset10.Name = "udLOOffset10";
            this.udLOOffset10.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset10.TabIndex = 124;
            this.udLOOffset10.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset9
            // 
            this.udLOOffset9.DecimalPlaces = 1;
            this.udLOOffset9.Enabled = false;
            this.udLOOffset9.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset9.Location = new System.Drawing.Point(233, 296);
            this.udLOOffset9.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset9.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset9.Name = "udLOOffset9";
            this.udLOOffset9.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset9.TabIndex = 112;
            this.udLOOffset9.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset8
            // 
            this.udLOOffset8.DecimalPlaces = 1;
            this.udLOOffset8.Enabled = false;
            this.udLOOffset8.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset8.Location = new System.Drawing.Point(233, 272);
            this.udLOOffset8.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset8.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset8.Name = "udLOOffset8";
            this.udLOOffset8.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset8.TabIndex = 100;
            this.udLOOffset8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset7
            // 
            this.udLOOffset7.DecimalPlaces = 1;
            this.udLOOffset7.Enabled = false;
            this.udLOOffset7.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset7.Location = new System.Drawing.Point(233, 248);
            this.udLOOffset7.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset7.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset7.Name = "udLOOffset7";
            this.udLOOffset7.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset7.TabIndex = 88;
            this.udLOOffset7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset6
            // 
            this.udLOOffset6.DecimalPlaces = 1;
            this.udLOOffset6.Enabled = false;
            this.udLOOffset6.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset6.Location = new System.Drawing.Point(233, 224);
            this.udLOOffset6.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset6.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset6.Name = "udLOOffset6";
            this.udLOOffset6.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset6.TabIndex = 76;
            this.udLOOffset6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset5
            // 
            this.udLOOffset5.DecimalPlaces = 1;
            this.udLOOffset5.Enabled = false;
            this.udLOOffset5.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset5.Location = new System.Drawing.Point(233, 200);
            this.udLOOffset5.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset5.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset5.Name = "udLOOffset5";
            this.udLOOffset5.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset5.TabIndex = 64;
            this.udLOOffset5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset4
            // 
            this.udLOOffset4.DecimalPlaces = 1;
            this.udLOOffset4.Enabled = false;
            this.udLOOffset4.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset4.Location = new System.Drawing.Point(233, 176);
            this.udLOOffset4.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset4.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset4.Name = "udLOOffset4";
            this.udLOOffset4.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset4.TabIndex = 52;
            this.udLOOffset4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset3
            // 
            this.udLOOffset3.DecimalPlaces = 1;
            this.udLOOffset3.Enabled = false;
            this.udLOOffset3.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset3.Location = new System.Drawing.Point(233, 152);
            this.udLOOffset3.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset3.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset3.Name = "udLOOffset3";
            this.udLOOffset3.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset3.TabIndex = 40;
            this.udLOOffset3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset2
            // 
            this.udLOOffset2.DecimalPlaces = 1;
            this.udLOOffset2.Enabled = false;
            this.udLOOffset2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset2.Location = new System.Drawing.Point(233, 128);
            this.udLOOffset2.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset2.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset2.Name = "udLOOffset2";
            this.udLOOffset2.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset2.TabIndex = 28;
            this.udLOOffset2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset1
            // 
            this.udLOOffset1.DecimalPlaces = 1;
            this.udLOOffset1.Enabled = false;
            this.udLOOffset1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset1.Location = new System.Drawing.Point(233, 104);
            this.udLOOffset1.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset1.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset1.Name = "udLOOffset1";
            this.udLOOffset1.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset1.TabIndex = 16;
            this.udLOOffset1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // udLOOffset0
            // 
            this.udLOOffset0.DecimalPlaces = 1;
            this.udLOOffset0.Enabled = false;
            this.udLOOffset0.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udLOOffset0.Location = new System.Drawing.Point(233, 80);
            this.udLOOffset0.Maximum = new decimal(new int[] {
            99000,
            0,
            0,
            0});
            this.udLOOffset0.Minimum = new decimal(new int[] {
            144,
            0,
            0,
            -2147483648});
            this.udLOOffset0.Name = "udLOOffset0";
            this.udLOOffset0.Size = new System.Drawing.Size(80, 20);
            this.udLOOffset0.TabIndex = 4;
            this.udLOOffset0.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblLOOffset
            // 
            this.lblLOOffset.Image = null;
            this.lblLOOffset.Location = new System.Drawing.Point(233, 48);
            this.lblLOOffset.Name = "lblLOOffset";
            this.lblLOOffset.Size = new System.Drawing.Size(72, 32);
            this.lblLOOffset.TabIndex = 68;
            this.lblLOOffset.Text = "LO Offset (MHz)";
            // 
            // txtButtonText10
            // 
            this.txtButtonText10.Enabled = false;
            this.txtButtonText10.Location = new System.Drawing.Point(153, 320);
            this.txtButtonText10.MaxLength = 5;
            this.txtButtonText10.Name = "txtButtonText10";
            this.txtButtonText10.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText10.TabIndex = 123;
            this.txtButtonText10.Text = "10";
            this.txtButtonText10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText10.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText9
            // 
            this.txtButtonText9.Enabled = false;
            this.txtButtonText9.Location = new System.Drawing.Point(153, 296);
            this.txtButtonText9.MaxLength = 5;
            this.txtButtonText9.Name = "txtButtonText9";
            this.txtButtonText9.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText9.TabIndex = 111;
            this.txtButtonText9.Text = "9";
            this.txtButtonText9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText9.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText8
            // 
            this.txtButtonText8.Enabled = false;
            this.txtButtonText8.Location = new System.Drawing.Point(153, 272);
            this.txtButtonText8.MaxLength = 5;
            this.txtButtonText8.Name = "txtButtonText8";
            this.txtButtonText8.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText8.TabIndex = 99;
            this.txtButtonText8.Text = "8";
            this.txtButtonText8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText8.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText7
            // 
            this.txtButtonText7.Enabled = false;
            this.txtButtonText7.Location = new System.Drawing.Point(153, 248);
            this.txtButtonText7.MaxLength = 5;
            this.txtButtonText7.Name = "txtButtonText7";
            this.txtButtonText7.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText7.TabIndex = 87;
            this.txtButtonText7.Text = "7";
            this.txtButtonText7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText7.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText6
            // 
            this.txtButtonText6.Enabled = false;
            this.txtButtonText6.Location = new System.Drawing.Point(153, 224);
            this.txtButtonText6.MaxLength = 5;
            this.txtButtonText6.Name = "txtButtonText6";
            this.txtButtonText6.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText6.TabIndex = 75;
            this.txtButtonText6.Text = "6";
            this.txtButtonText6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText6.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText5
            // 
            this.txtButtonText5.Enabled = false;
            this.txtButtonText5.Location = new System.Drawing.Point(153, 200);
            this.txtButtonText5.MaxLength = 5;
            this.txtButtonText5.Name = "txtButtonText5";
            this.txtButtonText5.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText5.TabIndex = 63;
            this.txtButtonText5.Text = "5";
            this.txtButtonText5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText5.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText4
            // 
            this.txtButtonText4.Enabled = false;
            this.txtButtonText4.Location = new System.Drawing.Point(153, 176);
            this.txtButtonText4.MaxLength = 5;
            this.txtButtonText4.Name = "txtButtonText4";
            this.txtButtonText4.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText4.TabIndex = 51;
            this.txtButtonText4.Text = "4";
            this.txtButtonText4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText4.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText3
            // 
            this.txtButtonText3.Enabled = false;
            this.txtButtonText3.Location = new System.Drawing.Point(153, 152);
            this.txtButtonText3.MaxLength = 5;
            this.txtButtonText3.Name = "txtButtonText3";
            this.txtButtonText3.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText3.TabIndex = 39;
            this.txtButtonText3.Text = "3";
            this.txtButtonText3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText3.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText2
            // 
            this.txtButtonText2.Enabled = false;
            this.txtButtonText2.Location = new System.Drawing.Point(153, 128);
            this.txtButtonText2.MaxLength = 5;
            this.txtButtonText2.Name = "txtButtonText2";
            this.txtButtonText2.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText2.TabIndex = 27;
            this.txtButtonText2.Text = "2";
            this.txtButtonText2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText2.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText1
            // 
            this.txtButtonText1.Enabled = false;
            this.txtButtonText1.Location = new System.Drawing.Point(153, 104);
            this.txtButtonText1.MaxLength = 5;
            this.txtButtonText1.Name = "txtButtonText1";
            this.txtButtonText1.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText1.TabIndex = 15;
            this.txtButtonText1.Text = "1";
            this.txtButtonText1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText1.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtButtonText0
            // 
            this.txtButtonText0.Enabled = false;
            this.txtButtonText0.Location = new System.Drawing.Point(153, 80);
            this.txtButtonText0.MaxLength = 5;
            this.txtButtonText0.Name = "txtButtonText0";
            this.txtButtonText0.Size = new System.Drawing.Size(64, 20);
            this.txtButtonText0.TabIndex = 3;
            this.txtButtonText0.Text = "0";
            this.txtButtonText0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtButtonText0.TextChanged += new System.EventHandler(this.txtButtonText_TextChanged);
            // 
            // txtBandButton10
            // 
            this.txtBandButton10.Location = new System.Drawing.Point(74, 320);
            this.txtBandButton10.Name = "txtBandButton10";
            this.txtBandButton10.ReadOnly = true;
            this.txtBandButton10.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton10.TabIndex = 121;
            this.txtBandButton10.Text = "10";
            this.txtBandButton10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton9
            // 
            this.txtBandButton9.Location = new System.Drawing.Point(74, 296);
            this.txtBandButton9.Name = "txtBandButton9";
            this.txtBandButton9.ReadOnly = true;
            this.txtBandButton9.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton9.TabIndex = 109;
            this.txtBandButton9.Text = "9";
            this.txtBandButton9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton8
            // 
            this.txtBandButton8.Location = new System.Drawing.Point(74, 272);
            this.txtBandButton8.Name = "txtBandButton8";
            this.txtBandButton8.ReadOnly = true;
            this.txtBandButton8.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton8.TabIndex = 97;
            this.txtBandButton8.Text = "8";
            this.txtBandButton8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton7
            // 
            this.txtBandButton7.Location = new System.Drawing.Point(74, 248);
            this.txtBandButton7.Name = "txtBandButton7";
            this.txtBandButton7.ReadOnly = true;
            this.txtBandButton7.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton7.TabIndex = 85;
            this.txtBandButton7.Text = "7";
            this.txtBandButton7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton6
            // 
            this.txtBandButton6.Location = new System.Drawing.Point(74, 224);
            this.txtBandButton6.Name = "txtBandButton6";
            this.txtBandButton6.ReadOnly = true;
            this.txtBandButton6.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton6.TabIndex = 73;
            this.txtBandButton6.Text = "6";
            this.txtBandButton6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton5
            // 
            this.txtBandButton5.Location = new System.Drawing.Point(74, 200);
            this.txtBandButton5.Name = "txtBandButton5";
            this.txtBandButton5.ReadOnly = true;
            this.txtBandButton5.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton5.TabIndex = 61;
            this.txtBandButton5.Text = "5";
            this.txtBandButton5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton4
            // 
            this.txtBandButton4.Location = new System.Drawing.Point(74, 176);
            this.txtBandButton4.Name = "txtBandButton4";
            this.txtBandButton4.ReadOnly = true;
            this.txtBandButton4.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton4.TabIndex = 49;
            this.txtBandButton4.Text = "4";
            this.txtBandButton4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton3
            // 
            this.txtBandButton3.Location = new System.Drawing.Point(74, 152);
            this.txtBandButton3.Name = "txtBandButton3";
            this.txtBandButton3.ReadOnly = true;
            this.txtBandButton3.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton3.TabIndex = 37;
            this.txtBandButton3.Text = "3";
            this.txtBandButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton2
            // 
            this.txtBandButton2.Location = new System.Drawing.Point(74, 128);
            this.txtBandButton2.Name = "txtBandButton2";
            this.txtBandButton2.ReadOnly = true;
            this.txtBandButton2.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton2.TabIndex = 25;
            this.txtBandButton2.Text = "2";
            this.txtBandButton2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton1
            // 
            this.txtBandButton1.Location = new System.Drawing.Point(74, 104);
            this.txtBandButton1.Name = "txtBandButton1";
            this.txtBandButton1.ReadOnly = true;
            this.txtBandButton1.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton1.TabIndex = 13;
            this.txtBandButton1.Text = "1";
            this.txtBandButton1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBandButton0
            // 
            this.txtBandButton0.Location = new System.Drawing.Point(74, 80);
            this.txtBandButton0.Name = "txtBandButton0";
            this.txtBandButton0.ReadOnly = true;
            this.txtBandButton0.Size = new System.Drawing.Size(64, 20);
            this.txtBandButton0.TabIndex = 1;
            this.txtBandButton0.Text = "0";
            this.txtBandButton0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblEnabled
            // 
            this.lblEnabled.Image = null;
            this.lblEnabled.Location = new System.Drawing.Point(18, 56);
            this.lblEnabled.Name = "lblEnabled";
            this.lblEnabled.Size = new System.Drawing.Size(48, 16);
            this.lblEnabled.TabIndex = 51;
            this.lblEnabled.Text = "Enabled";
            // 
            // chkEnable10
            // 
            this.chkEnable10.Image = null;
            this.chkEnable10.Location = new System.Drawing.Point(34, 320);
            this.chkEnable10.Name = "chkEnable10";
            this.chkEnable10.Size = new System.Drawing.Size(16, 16);
            this.chkEnable10.TabIndex = 120;
            this.chkEnable10.CheckedChanged += new System.EventHandler(this.chkEnable10_CheckedChanged);
            // 
            // chkEnable9
            // 
            this.chkEnable9.Image = null;
            this.chkEnable9.Location = new System.Drawing.Point(34, 296);
            this.chkEnable9.Name = "chkEnable9";
            this.chkEnable9.Size = new System.Drawing.Size(16, 16);
            this.chkEnable9.TabIndex = 108;
            this.chkEnable9.CheckedChanged += new System.EventHandler(this.chkEnable9_CheckedChanged);
            // 
            // chkEnable8
            // 
            this.chkEnable8.Image = null;
            this.chkEnable8.Location = new System.Drawing.Point(34, 272);
            this.chkEnable8.Name = "chkEnable8";
            this.chkEnable8.Size = new System.Drawing.Size(16, 16);
            this.chkEnable8.TabIndex = 96;
            this.chkEnable8.CheckedChanged += new System.EventHandler(this.chkEnable8_CheckedChanged);
            // 
            // chkEnable7
            // 
            this.chkEnable7.Image = null;
            this.chkEnable7.Location = new System.Drawing.Point(34, 248);
            this.chkEnable7.Name = "chkEnable7";
            this.chkEnable7.Size = new System.Drawing.Size(16, 16);
            this.chkEnable7.TabIndex = 84;
            this.chkEnable7.CheckedChanged += new System.EventHandler(this.chkEnable7_CheckedChanged);
            // 
            // chkEnable6
            // 
            this.chkEnable6.Image = null;
            this.chkEnable6.Location = new System.Drawing.Point(34, 224);
            this.chkEnable6.Name = "chkEnable6";
            this.chkEnable6.Size = new System.Drawing.Size(16, 16);
            this.chkEnable6.TabIndex = 72;
            this.chkEnable6.CheckedChanged += new System.EventHandler(this.chkEnable6_CheckedChanged);
            // 
            // chkEnable5
            // 
            this.chkEnable5.Image = null;
            this.chkEnable5.Location = new System.Drawing.Point(34, 200);
            this.chkEnable5.Name = "chkEnable5";
            this.chkEnable5.Size = new System.Drawing.Size(16, 16);
            this.chkEnable5.TabIndex = 60;
            this.chkEnable5.CheckedChanged += new System.EventHandler(this.chkEnable5_CheckedChanged);
            // 
            // chkEnable4
            // 
            this.chkEnable4.Image = null;
            this.chkEnable4.Location = new System.Drawing.Point(34, 176);
            this.chkEnable4.Name = "chkEnable4";
            this.chkEnable4.Size = new System.Drawing.Size(16, 16);
            this.chkEnable4.TabIndex = 48;
            this.chkEnable4.CheckedChanged += new System.EventHandler(this.chkEnable4_CheckedChanged);
            // 
            // chkEnable3
            // 
            this.chkEnable3.Image = null;
            this.chkEnable3.Location = new System.Drawing.Point(34, 152);
            this.chkEnable3.Name = "chkEnable3";
            this.chkEnable3.Size = new System.Drawing.Size(16, 16);
            this.chkEnable3.TabIndex = 36;
            this.chkEnable3.CheckedChanged += new System.EventHandler(this.chkEnable3_CheckedChanged);
            // 
            // chkEnable2
            // 
            this.chkEnable2.Image = null;
            this.chkEnable2.Location = new System.Drawing.Point(34, 128);
            this.chkEnable2.Name = "chkEnable2";
            this.chkEnable2.Size = new System.Drawing.Size(16, 16);
            this.chkEnable2.TabIndex = 24;
            this.chkEnable2.CheckedChanged += new System.EventHandler(this.chkEnable2_CheckedChanged);
            // 
            // chkEnable1
            // 
            this.chkEnable1.Image = null;
            this.chkEnable1.Location = new System.Drawing.Point(34, 104);
            this.chkEnable1.Name = "chkEnable1";
            this.chkEnable1.Size = new System.Drawing.Size(16, 16);
            this.chkEnable1.TabIndex = 12;
            this.chkEnable1.CheckedChanged += new System.EventHandler(this.chkEnable1_CheckedChanged);
            // 
            // chkEnable0
            // 
            this.chkEnable0.Image = null;
            this.chkEnable0.Location = new System.Drawing.Point(34, 80);
            this.chkEnable0.Name = "chkEnable0";
            this.chkEnable0.Size = new System.Drawing.Size(16, 16);
            this.chkEnable0.TabIndex = 0;
            this.chkEnable0.CheckedChanged += new System.EventHandler(this.chkEnable0_CheckedChanged);
            // 
            // lblButtonText
            // 
            this.lblButtonText.Image = null;
            this.lblButtonText.Location = new System.Drawing.Point(153, 56);
            this.lblButtonText.Name = "lblButtonText";
            this.lblButtonText.Size = new System.Drawing.Size(72, 16);
            this.lblButtonText.TabIndex = 2;
            this.lblButtonText.Text = "Button Text";
            // 
            // lblBandButton
            // 
            this.lblBandButton.Image = null;
            this.lblBandButton.Location = new System.Drawing.Point(74, 56);
            this.lblBandButton.Name = "lblBandButton";
            this.lblBandButton.Size = new System.Drawing.Size(72, 16);
            this.lblBandButton.TabIndex = 0;
            this.lblBandButton.Text = "Band Button";
            // 
            // chkXVTRshow
            // 
            this.chkXVTRshow.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkXVTRshow.Image = null;
            this.chkXVTRshow.Location = new System.Drawing.Point(299, 12);
            this.chkXVTRshow.Name = "chkXVTRshow";
            this.chkXVTRshow.Size = new System.Drawing.Size(100, 30);
            this.chkXVTRshow.TabIndex = 0;
            this.chkXVTRshow.Text = "Show buttons";
            this.chkXVTRshow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkXVTRshow.UseVisualStyleBackColor = true;
            this.chkXVTRshow.CheckedChanged += new System.EventHandler(this.chkXVTRshow_CheckedChanged);
            // 
            // chkSwapIQ
            // 
            this.chkSwapIQ.Image = null;
            this.chkSwapIQ.Location = new System.Drawing.Point(438, 20);
            this.chkSwapIQ.Name = "chkSwapIQ";
            this.chkSwapIQ.Size = new System.Drawing.Size(163, 17);
            this.chkSwapIQ.TabIndex = 188;
            this.chkSwapIQ.Text = "Swap I/Q Channels";
            this.chkSwapIQ.UseVisualStyleBackColor = true;
            this.chkSwapIQ.CheckedChanged += new System.EventHandler(this.chkSwapIQ_CheckedChanged);
            // 
            // XVTRForm
            // 
            this.ClientSize = new System.Drawing.Size(680, 360);
            this.Controls.Add(this.chkSwapIQ);
            this.Controls.Add(this.chkXVTRshow);
            this.Controls.Add(this.udRXGain10);
            this.Controls.Add(this.udRXGain9);
            this.Controls.Add(this.udRXGain8);
            this.Controls.Add(this.udRXGain7);
            this.Controls.Add(this.udRXGain6);
            this.Controls.Add(this.udRXGain5);
            this.Controls.Add(this.udRXGain4);
            this.Controls.Add(this.udRXGain3);
            this.Controls.Add(this.udRXGain2);
            this.Controls.Add(this.udRXGain1);
            this.Controls.Add(this.udRXGain0);
            this.Controls.Add(this.lblRXGain);
            this.Controls.Add(this.udLOError10);
            this.Controls.Add(this.udLOError9);
            this.Controls.Add(this.udLOError8);
            this.Controls.Add(this.udLOError7);
            this.Controls.Add(this.udLOError6);
            this.Controls.Add(this.udLOError5);
            this.Controls.Add(this.udLOError4);
            this.Controls.Add(this.udLOError3);
            this.Controls.Add(this.udLOError2);
            this.Controls.Add(this.udLOError1);
            this.Controls.Add(this.udLOError0);
            this.Controls.Add(this.lblLOError);
            this.Controls.Add(this.udFreqEnd10);
            this.Controls.Add(this.udFreqEnd9);
            this.Controls.Add(this.udFreqEnd8);
            this.Controls.Add(this.udFreqEnd7);
            this.Controls.Add(this.udFreqEnd6);
            this.Controls.Add(this.udFreqEnd5);
            this.Controls.Add(this.udFreqEnd4);
            this.Controls.Add(this.udFreqEnd3);
            this.Controls.Add(this.udFreqEnd2);
            this.Controls.Add(this.udFreqEnd1);
            this.Controls.Add(this.udFreqEnd0);
            this.Controls.Add(this.lblFreqEnd);
            this.Controls.Add(this.udFreqBegin10);
            this.Controls.Add(this.udFreqBegin9);
            this.Controls.Add(this.udFreqBegin8);
            this.Controls.Add(this.udFreqBegin7);
            this.Controls.Add(this.udFreqBegin6);
            this.Controls.Add(this.udFreqBegin5);
            this.Controls.Add(this.udFreqBegin4);
            this.Controls.Add(this.udFreqBegin3);
            this.Controls.Add(this.udFreqBegin2);
            this.Controls.Add(this.udFreqBegin1);
            this.Controls.Add(this.udFreqBegin0);
            this.Controls.Add(this.lblFreqBegin);
            this.Controls.Add(this.udLOOffset10);
            this.Controls.Add(this.udLOOffset9);
            this.Controls.Add(this.udLOOffset8);
            this.Controls.Add(this.udLOOffset7);
            this.Controls.Add(this.udLOOffset6);
            this.Controls.Add(this.udLOOffset5);
            this.Controls.Add(this.udLOOffset4);
            this.Controls.Add(this.udLOOffset3);
            this.Controls.Add(this.udLOOffset2);
            this.Controls.Add(this.udLOOffset1);
            this.Controls.Add(this.udLOOffset0);
            this.Controls.Add(this.lblLOOffset);
            this.Controls.Add(this.txtButtonText10);
            this.Controls.Add(this.txtButtonText9);
            this.Controls.Add(this.txtButtonText8);
            this.Controls.Add(this.txtButtonText7);
            this.Controls.Add(this.txtButtonText6);
            this.Controls.Add(this.txtButtonText5);
            this.Controls.Add(this.txtButtonText4);
            this.Controls.Add(this.txtButtonText3);
            this.Controls.Add(this.txtButtonText2);
            this.Controls.Add(this.txtButtonText1);
            this.Controls.Add(this.txtButtonText0);
            this.Controls.Add(this.txtBandButton10);
            this.Controls.Add(this.txtBandButton9);
            this.Controls.Add(this.txtBandButton8);
            this.Controls.Add(this.txtBandButton7);
            this.Controls.Add(this.txtBandButton6);
            this.Controls.Add(this.txtBandButton5);
            this.Controls.Add(this.txtBandButton4);
            this.Controls.Add(this.txtBandButton3);
            this.Controls.Add(this.txtBandButton2);
            this.Controls.Add(this.txtBandButton1);
            this.Controls.Add(this.txtBandButton0);
            this.Controls.Add(this.lblEnabled);
            this.Controls.Add(this.chkEnable10);
            this.Controls.Add(this.chkEnable9);
            this.Controls.Add(this.chkEnable8);
            this.Controls.Add(this.chkEnable7);
            this.Controls.Add(this.chkEnable6);
            this.Controls.Add(this.chkEnable5);
            this.Controls.Add(this.chkEnable4);
            this.Controls.Add(this.chkEnable3);
            this.Controls.Add(this.chkEnable2);
            this.Controls.Add(this.chkEnable1);
            this.Controls.Add(this.chkEnable0);
            this.Controls.Add(this.lblButtonText);
            this.Controls.Add(this.lblBandButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "XVTRForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "XVTR Setup";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.XVTRForm_Closing);
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udRXGain0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOError0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqEnd0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udFreqBegin0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udLOOffset0)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        #region Misc Routines

        /// <summary>
        /// Returns an index that indicates which band the frequency is in.
        /// </summary>
        /// <param name="freq">The frequency in MHz</param>
        /// <returns>The index of the band that contains the frequency or -1 if
        /// the frequency is not found.</returns>
        public int XVTRFreq(double freq)
        {
            for (int i = 0; i < 11; i++)
            {
                if (enabled[i].Checked)
                {
                    if (freq >= (double)begin[i].Value && freq <= (double)end[i].Value)
                        return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Returns a translated frequency based on the xvtr data.  Takes into
        /// account the LO Offset and correction.
        /// </summary>
        /// <param name="freq">Input Frequency in MHz</param>
        /// <returns>The translated frequency based on the xvtr data.  If the
        /// frequency is not within a defined xvtr setup, then just return the
        /// input freq.</returns>
        public double TranslateFreq(double freq)
        {
            for (int i = 0; i < 11; i++)
            {
                if (enabled[i].Checked)
                {
                    if (freq >= (double)begin[i].Value && freq <= (double)end[i].Value)
                    {
                        return (double)(freq -
                            (double)lo_offset[i].Value +
                            ((double)lo_error[i].Value / 1000.0));
                    }
                }
            }

            return freq;
        }

        private void SetupControlArrays()
        {

            begin = new NumericUpDownTS[11];
            begin[0] = udFreqBegin0;
            begin[1] = udFreqBegin1;
            begin[2] = udFreqBegin2;
            begin[3] = udFreqBegin3;
            begin[4] = udFreqBegin4;
            begin[5] = udFreqBegin5;
            begin[6] = udFreqBegin6;
            begin[7] = udFreqBegin7;
            begin[8] = udFreqBegin8;
            begin[9] = udFreqBegin9;
            begin[10] = udFreqBegin10;

            end = new NumericUpDownTS[11];
            end[0] = udFreqEnd0;
            end[1] = udFreqEnd1;
            end[2] = udFreqEnd2;
            end[3] = udFreqEnd3;
            end[4] = udFreqEnd4;
            end[5] = udFreqEnd5;
            end[6] = udFreqEnd6;
            end[7] = udFreqEnd7;
            end[8] = udFreqEnd8;
            end[9] = udFreqEnd9;
            end[10] = udFreqEnd10;

            enabled = new CheckBoxTS[11];
            enabled[0] = chkEnable0;
            enabled[1] = chkEnable1;
            enabled[2] = chkEnable2;
            enabled[3] = chkEnable3;
            enabled[4] = chkEnable4;
            enabled[5] = chkEnable5;
            enabled[6] = chkEnable6;
            enabled[7] = chkEnable7;
            enabled[8] = chkEnable8;
            enabled[9] = chkEnable9;
            enabled[10] = chkEnable10;

            lo_offset = new NumericUpDownTS[11];
            lo_offset[0] = udLOOffset0;
            lo_offset[1] = udLOOffset1;
            lo_offset[2] = udLOOffset2;
            lo_offset[3] = udLOOffset3;
            lo_offset[4] = udLOOffset4;
            lo_offset[5] = udLOOffset5;
            lo_offset[6] = udLOOffset6;
            lo_offset[7] = udLOOffset7;
            lo_offset[8] = udLOOffset8;
            lo_offset[9] = udLOOffset9;
            lo_offset[10] = udLOOffset10;

            lo_error = new NumericUpDownTS[11];
            lo_error[0] = udLOError0;
            lo_error[1] = udLOError1;
            lo_error[2] = udLOError2;
            lo_error[3] = udLOError3;
            lo_error[4] = udLOError4;
            lo_error[5] = udLOError5;
            lo_error[6] = udLOError6;
            lo_error[7] = udLOError7;
            lo_error[8] = udLOError8;
            lo_error[9] = udLOError9;
            lo_error[10] = udLOError10;

            rx_gain = new NumericUpDownTS[11];
            rx_gain[0] = udRXGain0;
            rx_gain[1] = udRXGain1;
            rx_gain[2] = udRXGain2;
            rx_gain[3] = udRXGain3;
            rx_gain[4] = udRXGain4;
            rx_gain[5] = udRXGain5;
            rx_gain[6] = udRXGain6;
            rx_gain[7] = udRXGain7;
            rx_gain[8] = udRXGain8;
            rx_gain[9] = udRXGain9;
            rx_gain[10] = udRXGain10;
        }

        public bool GetEnabled(int index)
        {
            return enabled[index].Checked;
        }

        public float GetBegin(int index)
        {
            return (float)begin[index].Value;
        }

        public float GetEnd(int index)
        {
            return (float)end[index].Value;
        }

        public float GetRXGain(int index)
        {
            return (float)rx_gain[index].Value;
        }

        #endregion

        #region Event Handlers

        private void XVTRForm_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "XVTR");
        }

        #region Enabled

        private void chkEnable0_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable0.Checked;

            txtButtonText0.Enabled = b;
            udLOOffset0.Enabled = b;
            udLOError0.Enabled = b;
            udFreqBegin0.Enabled = b;
            udFreqEnd0.Enabled = b;
            udRXGain0.Enabled = b;

            console.SetVHFEnabled(0, b);
        }

        private void chkEnable1_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable1.Checked;

            txtButtonText1.Enabled = b;
            udLOOffset1.Enabled = b;
            udLOError1.Enabled = b;
            udFreqBegin1.Enabled = b;
            udFreqEnd1.Enabled = b;
            udRXGain1.Enabled = b;

            console.SetVHFEnabled(1, b);
        }

        private void chkEnable2_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable2.Checked;

            txtButtonText2.Enabled = b;
            udLOOffset2.Enabled = b;
            udLOError2.Enabled = b;
            udFreqBegin2.Enabled = b;
            udFreqEnd2.Enabled = b;
            udRXGain2.Enabled = b;

            console.SetVHFEnabled(2, b);
        }

        private void chkEnable3_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable3.Checked;

            txtButtonText3.Enabled = b;
            udLOOffset3.Enabled = b;
            udLOError3.Enabled = b;
            udFreqBegin3.Enabled = b;
            udFreqEnd3.Enabled = b;
            udRXGain3.Enabled = b;

            console.SetVHFEnabled(3, b);
        }

        private void chkEnable4_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable4.Checked;

            txtButtonText4.Enabled = b;
            udLOOffset4.Enabled = b;
            udLOError4.Enabled = b;
            udFreqBegin4.Enabled = b;
            udFreqEnd4.Enabled = b;
            udRXGain4.Enabled = b;

            console.SetVHFEnabled(4, b);
        }

        private void chkEnable5_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable5.Checked;

            txtButtonText5.Enabled = b;
            udLOOffset5.Enabled = b;
            udLOError5.Enabled = b;
            udFreqBegin5.Enabled = b;
            udFreqEnd5.Enabled = b;
            udRXGain5.Enabled = b;

            console.SetVHFEnabled(5, b);
        }

        private void chkEnable6_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable6.Checked;

            txtButtonText6.Enabled = b;
            udLOOffset6.Enabled = b;
            udLOError6.Enabled = b;
            udFreqBegin6.Enabled = b;
            udFreqEnd6.Enabled = b;
            udRXGain6.Enabled = b;

            console.SetVHFEnabled(6, b);
        }

        private void chkEnable7_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable7.Checked;

            txtButtonText7.Enabled = b;
            udLOOffset7.Enabled = b;
            udLOError7.Enabled = b;
            udFreqBegin7.Enabled = b;
            udFreqEnd7.Enabled = b;
            udRXGain7.Enabled = b;

            console.SetVHFEnabled(7, b);
        }

        private void chkEnable8_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable8.Checked;

            txtButtonText8.Enabled = b;
            udLOOffset8.Enabled = b;
            udLOError8.Enabled = b;
            udFreqBegin8.Enabled = b;
            udFreqEnd8.Enabled = b;
            udRXGain8.Enabled = b;

            console.SetVHFEnabled(8, b);
        }

        private void chkEnable9_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable9.Checked;

            txtButtonText9.Enabled = b;
            udLOOffset9.Enabled = b;
            udLOError9.Enabled = b;
            udFreqBegin9.Enabled = b;
            udFreqEnd9.Enabled = b;
            udRXGain9.Enabled = b;

            console.SetVHFEnabled(9, b);
        }

        private void chkEnable10_CheckedChanged(object sender, System.EventArgs e)
        {
            bool b = chkEnable10.Checked;

            txtButtonText10.Enabled = b;
            udLOOffset10.Enabled = b;
            udLOError10.Enabled = b;
            udFreqBegin10.Enabled = b;
            udFreqEnd10.Enabled = b;
            udRXGain10.Enabled = b;

            console.SetVHFEnabled(10, b);
        }

        #endregion

        private void txtButtonText_TextChanged(object sender, System.EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(13));
            console.SetVHFText(val, ((TextBoxTS)sender).Text);
        }

        #endregion

        private void chkXVTRRF_CheckedChanged(object sender, System.EventArgs e)
        {
            int index = int.Parse(((Control)sender).Name.Substring(9));
            if (console.RX1XVTRIndex == index)
            {
                console.RX1XVTRIndex = -1; // force reset
                console.VFOAFreq = console.VFOAFreq;
            }
        }

        private void udRXGain_ValueChanged(object sender, System.EventArgs e)
        {
            int index = int.Parse(((Control)sender).Name.Substring(8));
            if (console.RX1XVTRIndex == index)
            {
                console.RX1XVTRIndex = -1; // force reset
                console.VFOAFreq = console.VFOAFreq;
            }
        }

        private void chkXVTRshow_CheckedChanged(object sender, EventArgs e)
        {
            console.XVTRButtonshow = chkXVTRshow.Checked;
        }

        private void chkSwapIQ_CheckedChanged(object sender, EventArgs e)
        {
            Audio.SwapChannels = chkSwapIQ.Checked;
        }
    }
}
