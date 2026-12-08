//=================================================================
// ClusterForm.cs
//=================================================================
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and extension to PowerSDR by Flexradio Systems
// and PowerSDR/IF by Scott McClements, WU2X, Chad Gatesman, W1CEG
// Class  based on work by YT7PWR 
// Copyright (C) 2011-2018 Pete Connors, G4PLZ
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
//=================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Linq;
using System.Media;

namespace NaP3
{
    public class ClusterForm : Form
    {
        #region Variables

        public HostSetup HostSetup;
        public ButtonSetup ButtonSetup;

        private Thread spot_thread;
        TelnetClient client;

        public string[] hostlist;
        private string separator;    // local culture number separator

        public string your_call = "";
        public string your_name = "";
        public string your_qth = "";
        public string your_qra = "";
        public string cmd_1 = "";
        public string cmd_2 = "";
        public string cmd_3 = "";
        public string cmd_4 = "";
        public string cmd_5 = "";
        public string cmd_6 = "";
        public string cmd_7 = "";
        public string cmd_8 = "";
        public string cmd_9 = "";
        public string cmd_10 = "";

        public bool closing = false;

        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ButtonTS btn1;
        private System.Windows.Forms.ButtonTS btn2;
        private System.Windows.Forms.ButtonTS btn3;
        private System.Windows.Forms.ButtonTS btn4;
        private System.Windows.Forms.ButtonTS btn5;
        private System.Windows.Forms.ButtonTS btn6;
        private System.Windows.Forms.ButtonTS btn7;
        private System.Windows.Forms.ButtonTS btn8;
        private System.Windows.Forms.ButtonTS btn9;
        private System.Windows.Forms.ButtonTS btn10;
        public System.Windows.Forms.ButtonTS btnConn;
        private System.Windows.Forms.ComboBoxTS comboDXCluster;
        public System.Windows.Forms.RichTextBox rtbDXClusterText;
        public System.Windows.Forms.TextBoxTS txtMessage;
        private System.Windows.Forms.LabelTS lblMessage;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripCluster;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemEditClusterList;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSetFont;
        private System.Windows.Forms.FontDialog fd;
        private ToolStripMenuItem toolStripMenuItemHideSpots;
        private LabelTS labelTS1;
        private ToolStripMenuItem toolStripMenuItemAutostart;
        private ToolStripMenuItem toolStripMenuItemStackDepth;
        private LabelTS labelTS2;
        private ToolStripMenuItem toolStripMenuItemSpotTimeout;

        #endregion

        #region Constructor/Destructor

        public ClusterForm()
        {
            InitializeComponent();
            float dpi = this.CreateGraphics().DpiX;
            float ratio = dpi / 96.0f;
            string font_name = this.Font.Name;
            float size = (float)(8.25 / ratio);
            System.Drawing.Font new_font = new System.Drawing.Font(font_name, size);
            this.Font = new_font;
            this.PerformAutoScale();
            this.PerformLayout();

            separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            Display.cluster = this;
            client = new TelnetClient(this);

            HostSetup = new HostSetup(this);
            UpdateHosts();

            ButtonSetup = new ButtonSetup(this);
            UpdateButtons();
            SpotList.List.Capacity = 4096;

            GetOptions();

            Display.SpotsActive = !toolStripMenuItemHideSpots.Checked;
            if (autostart)
                btnConn_Click(this, EventArgs.Empty);
        }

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

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClusterForm));
            this.rtbDXClusterText = new System.Windows.Forms.RichTextBox();
            this.contextMenuStripCluster = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemHideSpots = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAutostart = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSpotTimeout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemStackDepth = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemEditClusterList = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemSetFont = new System.Windows.Forms.ToolStripMenuItem();
            this.fd = new System.Windows.Forms.FontDialog();
            this.btn2 = new System.Windows.Forms.ButtonTS();
            this.btn6 = new System.Windows.Forms.ButtonTS();
            this.txtMessage = new System.Windows.Forms.TextBoxTS();
            this.lblMessage = new System.Windows.Forms.LabelTS();
            this.btn7 = new System.Windows.Forms.ButtonTS();
            this.btnConn = new System.Windows.Forms.ButtonTS();
            this.btn9 = new System.Windows.Forms.ButtonTS();
            this.btn10 = new System.Windows.Forms.ButtonTS();
            this.btn8 = new System.Windows.Forms.ButtonTS();
            this.comboDXCluster = new System.Windows.Forms.ComboBoxTS();
            this.btn5 = new System.Windows.Forms.ButtonTS();
            this.btn4 = new System.Windows.Forms.ButtonTS();
            this.btn3 = new System.Windows.Forms.ButtonTS();
            this.btn1 = new System.Windows.Forms.ButtonTS();
            this.labelTS1 = new System.Windows.Forms.LabelTS();
            this.labelTS2 = new System.Windows.Forms.LabelTS();
            this.contextMenuStripCluster.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtbDXClusterText
            // 
            this.rtbDXClusterText.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbDXClusterText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDXClusterText.ContextMenuStrip = this.contextMenuStripCluster;
            this.rtbDXClusterText.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.rtbDXClusterText.ForeColor = System.Drawing.Color.Black;
            this.rtbDXClusterText.Location = new System.Drawing.Point(1, 35);
            this.rtbDXClusterText.Margin = new System.Windows.Forms.Padding(4);
            this.rtbDXClusterText.MaxLength = 65536;
            this.rtbDXClusterText.Name = "rtbDXClusterText";
            this.rtbDXClusterText.Size = new System.Drawing.Size(749, 292);
            this.rtbDXClusterText.TabIndex = 3;
            this.rtbDXClusterText.TabStop = false;
            this.rtbDXClusterText.Text = "";
            this.rtbDXClusterText.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.rtbDXClusterText_LinkClicked);
            this.rtbDXClusterText.Enter += new System.EventHandler(this.rtbDXClusterText_Enter);
            this.rtbDXClusterText.Leave += new System.EventHandler(this.rtbDXClusterText_Leave);
            // 
            // contextMenuStripCluster
            // 
            this.contextMenuStripCluster.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemHideSpots,
            this.toolStripMenuItemAutostart,
            this.toolStripMenuItemSpotTimeout,
            this.toolStripMenuItemStackDepth,
            this.toolStripMenuItemEditClusterList,
            this.toolStripMenuItemSetFont});
            this.contextMenuStripCluster.Name = "contextMenuStripCluster";
            this.contextMenuStripCluster.Size = new System.Drawing.Size(156, 136);
            // 
            // toolStripMenuItemHideSpots
            // 
            this.toolStripMenuItemHideSpots.CheckOnClick = true;
            this.toolStripMenuItemHideSpots.Name = "toolStripMenuItemHideSpots";
            this.toolStripMenuItemHideSpots.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemHideSpots.Text = "Hide Spots";
            this.toolStripMenuItemHideSpots.Click += new System.EventHandler(this.toolStripMenuItemHideSpots_Click);
            // 
            // toolStripMenuItemAutostart
            // 
            this.toolStripMenuItemAutostart.CheckOnClick = true;
            this.toolStripMenuItemAutostart.Name = "toolStripMenuItemAutostart";
            this.toolStripMenuItemAutostart.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemAutostart.Text = "Autostart";
            this.toolStripMenuItemAutostart.Click += new System.EventHandler(this.toolStripMenuItemAutostart_Click);
            // 
            // toolStripMenuItemSpotTimeout
            // 
            this.toolStripMenuItemSpotTimeout.Name = "toolStripMenuItemSpotTimeout";
            this.toolStripMenuItemSpotTimeout.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemSpotTimeout.Text = "Spot Timeout";
            this.toolStripMenuItemSpotTimeout.Click += new System.EventHandler(this.toolStripMenuItemSpotTimeout_Click);
            // 
            // toolStripMenuItemStackDepth
            // 
            this.toolStripMenuItemStackDepth.Name = "toolStripMenuItemStackDepth";
            this.toolStripMenuItemStackDepth.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemStackDepth.Text = "Stack depth";
            this.toolStripMenuItemStackDepth.Click += new System.EventHandler(this.toolStripMenuItemStackDepth_Click);
            // 
            // toolStripMenuItemEditClusterList
            // 
            this.toolStripMenuItemEditClusterList.Name = "toolStripMenuItemEditClusterList";
            this.toolStripMenuItemEditClusterList.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemEditClusterList.Text = "Edit Cluster List";
            this.toolStripMenuItemEditClusterList.Click += new System.EventHandler(this.toolStripMenuItemEditClusterList_Click);
            // 
            // toolStripMenuItemSetFont
            // 
            this.toolStripMenuItemSetFont.Name = "toolStripMenuItemSetFont";
            this.toolStripMenuItemSetFont.Size = new System.Drawing.Size(155, 22);
            this.toolStripMenuItemSetFont.Text = "Set Font";
            this.toolStripMenuItemSetFont.Click += new System.EventHandler(this.toolStripMenuItemSetFont_Click);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.SystemColors.Control;
            this.btn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2.ForeColor = System.Drawing.Color.Black;
            this.btn2.Image = null;
            this.btn2.Location = new System.Drawing.Point(76, 328);
            this.btn2.Margin = new System.Windows.Forms.Padding(4);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(75, 29);
            this.btn2.TabIndex = 1;
            this.btn2.Text = "Btn2";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            this.btn2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.SystemColors.Control;
            this.btn6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6.ForeColor = System.Drawing.Color.Black;
            this.btn6.Image = null;
            this.btn6.Location = new System.Drawing.Point(376, 328);
            this.btn6.Margin = new System.Windows.Forms.Padding(4);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(75, 29);
            this.btn6.TabIndex = 13;
            this.btn6.Text = "Btn 6";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            this.btn6.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // txtMessage
            // 
            this.txtMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMessage.Location = new System.Drawing.Point(52, 5);
            this.txtMessage.Margin = new System.Windows.Forms.Padding(4);
            this.txtMessage.MaxLength = 64;
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(458, 23);
            this.txtMessage.TabIndex = 12;
            this.txtMessage.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyUP);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.ForeColor = System.Drawing.Color.Black;
            this.lblMessage.Image = null;
            this.lblMessage.Location = new System.Drawing.Point(4, 10);
            this.lblMessage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(34, 13);
            this.lblMessage.TabIndex = 11;
            this.lblMessage.Text = "Type:";
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.SystemColors.Control;
            this.btn7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7.ForeColor = System.Drawing.Color.Black;
            this.btn7.Image = null;
            this.btn7.Location = new System.Drawing.Point(451, 328);
            this.btn7.Margin = new System.Windows.Forms.Padding(4);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(75, 29);
            this.btn7.TabIndex = 9;
            this.btn7.Text = "Btn 7";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            this.btn7.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btnConn
            // 
            this.btnConn.BackColor = System.Drawing.SystemColors.Control;
            this.btnConn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConn.ForeColor = System.Drawing.Color.Black;
            this.btnConn.Image = null;
            this.btnConn.Location = new System.Drawing.Point(686, 2);
            this.btnConn.Margin = new System.Windows.Forms.Padding(4);
            this.btnConn.Name = "btnConn";
            this.btnConn.Size = new System.Drawing.Size(62, 28);
            this.btnConn.TabIndex = 8;
            this.btnConn.Text = "CONN";
            this.btnConn.UseVisualStyleBackColor = false;
            this.btnConn.Click += new System.EventHandler(this.btnConn_Click);
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.SystemColors.Control;
            this.btn9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn9.ForeColor = System.Drawing.Color.Blue;
            this.btn9.Image = null;
            this.btn9.Location = new System.Drawing.Point(601, 328);
            this.btn9.Margin = new System.Windows.Forms.Padding(4);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(75, 29);
            this.btn9.TabIndex = 8;
            this.btn9.Text = "Btn 9";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            this.btn9.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn10
            // 
            this.btn10.BackColor = System.Drawing.SystemColors.Control;
            this.btn10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn10.ForeColor = System.Drawing.Color.Blue;
            this.btn10.Image = null;
            this.btn10.Location = new System.Drawing.Point(676, 328);
            this.btn10.Margin = new System.Windows.Forms.Padding(4);
            this.btn10.Name = "btn10";
            this.btn10.Size = new System.Drawing.Size(75, 29);
            this.btn10.TabIndex = 8;
            this.btn10.Text = "Btn10";
            this.btn10.UseVisualStyleBackColor = false;
            this.btn10.Click += new System.EventHandler(this.btn10_Click);
            this.btn10.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.SystemColors.Control;
            this.btn8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8.ForeColor = System.Drawing.Color.Black;
            this.btn8.Image = null;
            this.btn8.Location = new System.Drawing.Point(526, 328);
            this.btn8.Margin = new System.Windows.Forms.Padding(4);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(75, 29);
            this.btn8.TabIndex = 8;
            this.btn8.Text = "Btn 8";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            this.btn8.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // comboDXCluster
            // 
            this.comboDXCluster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboDXCluster.FormattingEnabled = true;
            this.comboDXCluster.Location = new System.Drawing.Point(568, 5);
            this.comboDXCluster.Margin = new System.Windows.Forms.Padding(4);
            this.comboDXCluster.Name = "comboDXCluster";
            this.comboDXCluster.Size = new System.Drawing.Size(112, 23);
            this.comboDXCluster.TabIndex = 6;
            this.comboDXCluster.SelectedIndexChanged += new System.EventHandler(this.comboDXCluster_SelectedIndexChanged);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.SystemColors.Control;
            this.btn5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5.ForeColor = System.Drawing.Color.Black;
            this.btn5.Image = null;
            this.btn5.Location = new System.Drawing.Point(301, 328);
            this.btn5.Margin = new System.Windows.Forms.Padding(4);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(75, 29);
            this.btn5.TabIndex = 5;
            this.btn5.Text = "Btn 5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            this.btn5.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.SystemColors.Control;
            this.btn4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4.ForeColor = System.Drawing.Color.Black;
            this.btn4.Image = null;
            this.btn4.Location = new System.Drawing.Point(226, 328);
            this.btn4.Margin = new System.Windows.Forms.Padding(4);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(75, 29);
            this.btn4.TabIndex = 4;
            this.btn4.Text = "Btn 4";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            this.btn4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.SystemColors.Control;
            this.btn3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3.ForeColor = System.Drawing.Color.Black;
            this.btn3.Image = null;
            this.btn3.Location = new System.Drawing.Point(151, 328);
            this.btn3.Margin = new System.Windows.Forms.Padding(4);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(75, 29);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "Btn 3";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            this.btn3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.SystemColors.Control;
            this.btn1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1.ForeColor = System.Drawing.Color.Blue;
            this.btn1.Image = null;
            this.btn1.Location = new System.Drawing.Point(1, 328);
            this.btn1.Margin = new System.Windows.Forms.Padding(4);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(75, 29);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "Btn3";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            this.btn1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnCluster_MouseDown);
            // 
            // labelTS1
            // 
            this.labelTS1.AutoSize = true;
            this.labelTS1.Image = null;
            this.labelTS1.Location = new System.Drawing.Point(376, 164);
            this.labelTS1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTS1.Name = "labelTS1";
            this.labelTS1.Size = new System.Drawing.Size(49, 13);
            this.labelTS1.TabIndex = 14;
            this.labelTS1.Text = "labelTS1";
            // 
            // labelTS2
            // 
            this.labelTS2.AutoSize = true;
            this.labelTS2.BackColor = System.Drawing.Color.Transparent;
            this.labelTS2.ForeColor = System.Drawing.Color.Black;
            this.labelTS2.Image = null;
            this.labelTS2.Location = new System.Drawing.Point(523, 10);
            this.labelTS2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTS2.Name = "labelTS2";
            this.labelTS2.Size = new System.Drawing.Size(42, 13);
            this.labelTS2.TabIndex = 11;
            this.labelTS2.Text = "Cluster:";
            // 
            // ClusterForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(751, 356);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.labelTS2);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btnConn);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn10);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.comboDXCluster);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.rtbDXClusterText);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.labelTS1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1276, 949);
            this.MinimumSize = new System.Drawing.Size(767, 393);
            this.Name = "ClusterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Spot Telnet";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.DXClusterClosing);
            this.Resize += new System.EventHandler(this.DXClusterClient_Resize);
            this.contextMenuStripCluster.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Properties

        private bool autostart = false;
        public bool Autostart
        {
            get { return autostart; }
            set { autostart = value; }
        }

        private int spot_timeout = 30;
        public int SpotTimeout
        {
            get { return spot_timeout; }
            set { spot_timeout = value; }
        }

        private int stack_depth = 5;
        public int StackDepth
        {
            get { return stack_depth; }
            set { stack_depth = value; Display.StackDepth = value; }
        }

        #endregion

        #region Event Handlers

        private void DXClusterClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                int save_timeout = spot_timeout;
                SpotTimeout = 0;
                Thread.Sleep(100);
                ListSpots = false;
                closing = true;
                spot_timeout = save_timeout;
                SaveOptions();
                if (HostSetup != null)
                    HostSetup.Close();
                if (ButtonSetup != null)
                    ButtonSetup.Close();
                if (client.ClusterClient.Client.Connected)
                    client.SendMessage(1, "BYE");
                client.ClusterClient.Close();
             }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }
        
        private void rtbDXClusterText_Enter(object sender, EventArgs e)
        {
            labelTS1.Focus();
        }

        private void rtbDXClusterText_Leave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void rtbDXClusterText_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            try
            {
                Process.Start(e.LinkText);
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        private void txtMessage_KeyUP(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (client.ClusterClient != null && client.ClusterClient.Connected)
                        client.SendMessage(0, txtMessage.Text.ToString());
                    txtMessage.Text = "";
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        private void DXClusterClient_Resize(object sender, EventArgs e)
        {
            try
            {
                Point loc = new Point(1, 28);
                rtbDXClusterText.Location = loc;
                rtbDXClusterText.Width = this.Width - 17;
                rtbDXClusterText.Height = this.Height - 98;

                int stretch = (rtbDXClusterText.Width - btn2.Width * 10)/10;
                loc.Y = rtbDXClusterText.Location.Y + rtbDXClusterText.Height + 2;
                //loc.Y = this.Height - 61;
                btn1.Width += stretch;
                btn1.Location = loc;
                loc.X += btn1.Width;
                btn2.Width += stretch;
                btn2.Location = loc;
                loc.X += btn2.Width;
                btn3.Width += stretch;
                btn3.Location = loc;
                loc.X += btn3.Width;
                btn4.Width += stretch;
                btn4.Location = loc;
                loc.X += btn4.Width;
                btn5.Width += stretch;
                btn5.Location = loc;
                loc.X += btn5.Width;
                btn6.Width += stretch;
                btn6.Location = loc;
                loc.X += btn6.Width;
                btn7.Width += stretch;
                btn7.Location = loc;
                loc.X += btn7.Width;
                btn8.Width += stretch;
                btn8.Location = loc;
                loc.X += btn8.Width;
                btn9.Width += stretch;
                btn9.Location = loc;
                loc.X += btn9.Width;
                btn10.Width += stretch;
                btn10.Location = loc;

                stretch = (rtbDXClusterText.Width - (lblMessage.Width + comboDXCluster.Width + btnConn.Width))- txtMessage.Width - 15;
                loc.X = 3;
                loc.Y = rtbDXClusterText.Location.Y - 23;
                lblMessage.Location = loc;
                loc.Y -= 3;
                loc.X = lblMessage.Width + 5;
                txtMessage.Width += stretch;
                txtMessage.Location = loc;
                loc.X += txtMessage.Width + 5;
                comboDXCluster.Location = loc;
                loc.X += comboDXCluster.Width + 5;
                loc.Y -= 3;
                btnConn.Location = loc;
                //SendMessage(rtbDXClusterText.Handle, WM_VSCROLL, SB_BOTTOM, 0);
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        private void rtbDXClusterText_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                contextMenuStripCluster.Show();
        }

        private void btnCluster_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (ButtonSetup != null && !ButtonSetup.IsDisposed)
                    ButtonSetup.Show();
                else
                {
                    ButtonSetup = new ButtonSetup(this);
                    ButtonSetup.Show();
                }
                ButtonSetup.Focus();
            }
        }

        private void toolStripMenuItemEditClusterList_Click(object sender, EventArgs e)
        {
            if (HostSetup != null && !HostSetup.IsDisposed)
                HostSetup.Show();
            else
            {
                HostSetup = new HostSetup(this);
                HostSetup.Show();
            }
            HostSetup.Focus();
        }

        private void toolStripMenuItemStackDepth_Click(object sender, EventArgs e)
        {
            string current_depth = stack_depth.ToString();
            string depth = InputBox.Show("Spot Stack Depth above Spectrum", "Enter value between 1 and 10:",
                current_depth);

            if (depth == "" || depth == null)
                return;
            else if (int.Parse(depth) < 1)
                StackDepth = 1;
            else if (int.Parse(depth) > 10)
                StackDepth = 10;
            else
                StackDepth = int.Parse(depth);
        }

        private void toolStripMenuItemSetFont_Click(object sender, EventArgs e)
        {
            fd.Font = rtbDXClusterText.Font;

            if (fd.ShowDialog(this) == DialogResult.OK &&
            fd.Font != rtbDXClusterText.Font)
                rtbDXClusterText.Font = fd.Font;
            rtbDXClusterText.Font = fd.Font;
        }

        private void toolStripMenuItemHideSpots_Click(object sender, EventArgs e)
        {
            Display.SpotsActive = !toolStripMenuItemHideSpots.Checked;
        }

        private void toolStripMenuItemAutostart_Click(object sender, EventArgs e)
        {
            Autostart = toolStripMenuItemAutostart.Checked;
        }

        private void toolStripMenuItemSpotTimeout_Click(object sender, EventArgs e)
        {
            string current_duration = spot_timeout.ToString();
            string timeout = InputBox.Show("Spot Timeout", "Please enter a timeout in minutes:",
                current_duration);

            if (timeout == "" || timeout == null)
                return;
            else
                SpotTimeout = int.Parse(timeout);
        }

        private void comboDXCluster_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
            {
                client.SendMessage(1, "BYE\n");
                rtbDXClusterText.AppendText("\n\n");
            }
            else
            {
                comboDXCluster.Text = HostList.List[comboDXCluster.SelectedIndex].Cluster;
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected && your_call != "")
                client.SendMessage(1, btn1.Text);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_2);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_3);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_4);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_5);
        }

        private void btn6_Click(object sender, EventArgs e)      // button 4
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_6);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_7);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected)
                client.SendMessage(0, cmd_8);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            rtbDXClusterText.Clear();
            rtbDXClusterText.Refresh();
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient != null && client.ClusterClient.Connected && your_call != "")
                client.SendMessage(0, your_call);
        }

        private void btnConn_Click(object sender, EventArgs e)
        {
            if (client.ClusterClient == null)
            {
                //client.Start(comboDXCluster.Text.ToString());
                client.Start(hostlist[comboDXCluster.SelectedIndex]);
            }
            else if (client.ClusterClient != null && !client.ClusterClient.Connected)
                //client.Start(comboDXCluster.Text.ToString());
                client.Start(hostlist[comboDXCluster.SelectedIndex]);
            ListSpots = true;
        }

        #endregion

        #region Spot Thread

        private bool list_spots = false;
        public bool ListSpots
        {
            get { return list_spots; }
            set
            {
                list_spots = value;
                if (value)
                {
                    if (spot_thread == null || !spot_thread.IsAlive)
                    {
                        spot_thread = new Thread(new ThreadStart(ProcessSpots));
                        spot_thread.Name = "Process Spots";
                        spot_thread.Priority = ThreadPriority.Normal;
                        spot_thread.IsBackground = true;
                        spot_thread.Start();
                    }
                }
                else
                {
                    if (spot_thread != null)
                    {
                        if (!spot_thread.Join(100))
                            spot_thread.Abort();
                    }
                }
            }
        }

        private string new_call = "";
        public string NewCall
        {
            get { return new_call; }
            set { new_call = value;}
        }

        private double new_freq = 0.0;
        public double NewFreq
        {
            get { return new_freq; }
            set { new_freq = value; }
        }

        private void ProcessSpots()
        {
            while (list_spots)
            {
                int duration = 0;
                DateTime alinstant = DateTime.Now;

                for (int i = 0; i < SpotList.List.Count; i++)
                {
                    if (!(SpotList.List[i].StartTime >= alinstant))
                    {
                        duration = (alinstant - SpotList.List[i].StartTime).Minutes;
                        if (duration >= spot_timeout)
                            SpotList.List.RemoveAt(i);
                    }
                }
                Thread.Sleep(10);
            }
        }

        private void AddSpot(double freq, string call)
        {
            Size label_size = new Size(0, 0);
            Point label_location = new Point(0, 0);
            for (int i = 0; i < SpotList.List.Count; i++)
            {
                if (call == SpotList.List[i].CallSign)
                    SpotList.List.RemoveAt(i);
            }
            SpotList.List.Add(new Spot(call, freq, DateTime.Now, label_size, label_location));
        }

        #endregion

        #region Telnet Thread

        public void CrossThreadCommand(int command, byte[] data, int count)
        {
            try
            {
                switch (command)
                {
                    case 0:
                        {                                                   // regular text
                            ASCIIEncoding buffer = new ASCIIEncoding();
                            string text = buffer.GetString(data, 0, count);
                            text = text.Replace('\a', ' ');
                            text = text.Replace('\r', ' ');

                            string[] ss = text.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

                            if (ss[0] == "DX")
                            {
                                ss[3] = ss[3].Replace(".", separator);
                                double freq = double.Parse(ss[3]) * 10e-4;
                                AddSpot(freq, ss[4]);
                                RichTextBoxExtension.AppendText(rtbDXClusterText, text, Color.Blue);
                                //NewCall = call_string[0];
                                //NewFreq = double.Parse(text.Substring(14, 10));
                            }
                            else if (ss[0] == "WCY" || ss[0] == "WWV")
                            {
                                RichTextBoxExtension.AppendText(rtbDXClusterText, text, Color.Red);
                            }
                            else if (ss[0] == "TO")
                            {
                                RichTextBoxExtension.AppendText(rtbDXClusterText, text, Color.Green);
                            }
                            else
                            {
                                if (text.StartsWith("login:") || text.EndsWith("login: "))
                                {
                                    if (your_call != "")
                                        client.SendMessage(0, your_call);

                                    if (your_name != "")
                                        client.SendMessage(0, "set/name " + your_name);

                                    if (your_qth != "")
                                        client.SendMessage(0, "set/qth " + your_qth);

                                    if (your_qra != "")
                                        client.SendMessage(0, "set/qra " + your_qra);
                                }
                                else if (text.Contains("enter your call") || text.Contains("call:"))
                                {
                                    if (your_call != "")
                                        client.SendMessage(0, your_call);

                                    //   if (name != "")
                                    //       client.SendMessage(0, "set/station/name " + name);
                                }
                                else if (ss[0].Contains(".")) // might be sh/dx -  only output left to show?
                                {
                                    string[] dd = null;
                                    string[] dx = text.Split("\n".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                                    
                                    for (int p = 0; p < dx.Length; p++) // check if it is a lot of lines ending in \n
                                    {
                                        dd = dx[p].Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries); // get the chunks between whitespaces
                                        dd[0] = dd[0].Replace(".", separator);
                                        double freq = double.Parse(dd[0]) * 10e-4; // if this Parses then:
                                        AddSpot(freq, dd[1]);
                                    }
                                }
                                RichTextBoxExtension.AppendText(rtbDXClusterText, text, rtbDXClusterText.ForeColor);

                            }
                            rtbDXClusterText.ScrollToCaret();
                        }
                        break;

                    case 1:
                        {                                                   // screen caption
                            ASCIIEncoding buffer = new ASCIIEncoding();
                            string text = buffer.GetString(data, 0, count);
                            this.Text = text;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        #endregion

        #region Misc Functions

        public void GetOptions()
        {
            try
            {
                ArrayList a = DB.GetVars("DXClusterOptions");
                //a.Sort();

                foreach (string s in a)
                {
                    string[] vals = s.Split('/');
                    string val = vals[1];

                    if (s.StartsWith("last_server"))
                    {
                        comboDXCluster.Text = val;
                    }
                    else if (s.StartsWith("spot_timeout"))
                    {
                        SpotTimeout = Int32.Parse(val);
                    }
                    else if (s.StartsWith("stack_depth"))
                    {
                        StackDepth = Int32.Parse(val);
                    }
                    else if (s.StartsWith("telnet_top"))
                    {
                        int top = Int32.Parse(val);
                        this.Top = top;
                    }
                    else if (s.StartsWith("telnet_left"))
                    {
                        int left = Int32.Parse(val);
                        this.Left = left;
                    }
                    else if (s.StartsWith("telnet_width"))
                    {
                        int width = Int32.Parse(val);
                        this.Width = width;
                    }
                    else if (s.StartsWith("telnet_height"))
                    {
                        int height = Int32.Parse(val);
                        this.Height = height;
                    }
                    else if (s.StartsWith("autostart"))
                    {
                        toolStripMenuItemAutostart.Checked = Boolean.Parse(val);
                        Autostart = toolStripMenuItemAutostart.Checked;
                    }
                    else if (s.StartsWith("showspots"))
                    {
                        toolStripMenuItemHideSpots.Checked = Boolean.Parse(val);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        public void SaveOptions()
        {
            try
            {
                ArrayList a = new ArrayList();

                a.Add("autostart/" + toolStripMenuItemAutostart.Checked.ToString());
                a.Add("showspots/" + toolStripMenuItemHideSpots.Checked.ToString());
                a.Add("last_server/" + comboDXCluster.Text);
                a.Add("spot_timeout/" + spot_timeout.ToString());
                a.Add("stack_depth/" + stack_depth.ToString());

                if (this.WindowState != FormWindowState.Minimized)
                {
                    a.Add("telnet_top/" + this.Top.ToString());
                    a.Add("telnet_left/" + this.Left.ToString());
                }

                a.Add("telnet_width/" + this.Width.ToString());
                a.Add("telnet_height/" + this.Height.ToString());

                DB.SaveVars("DXClusterOptions", ref a);
                DB.Update();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in DXCluster SaveOptions function!\n" + ex.ToString());
            }
        }

        public void UpdateHosts()
        {
            try
            {
                comboDXCluster.Items.Clear();
                hostlist = new string[HostList.List.Count];
                for (int i = 0; i < HostList.List.Count; i++)
                {
                    comboDXCluster.Items.Add(HostList.List[i].Cluster);
                    hostlist[i] = HostList.List[i].Server;
                }
                comboDXCluster.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        public void UpdateButtons()
        {
            try
            {
                btn1.Text = ButtonSetup.txtButton1.Text;
                btn2.Text = ButtonSetup.txtButton2.Text;
                btn3.Text = ButtonSetup.txtButton3.Text;
                btn4.Text = ButtonSetup.txtButton4.Text;
                btn5.Text = ButtonSetup.txtButton5.Text;
                btn6.Text = ButtonSetup.txtButton6.Text;
                btn7.Text = ButtonSetup.txtButton7.Text;
                btn8.Text = ButtonSetup.txtButton8.Text;
                btn9.Text = ButtonSetup.txtButton9.Text;
                btn10.Text = ButtonSetup.txtButton10.Text;
                cmd_1 = ButtonSetup.btn1cmd.Text;
                cmd_2 = ButtonSetup.btn2cmd.Text;
                cmd_3 = ButtonSetup.btn3cmd.Text;
                cmd_4 = ButtonSetup.btn4cmd.Text;
                cmd_5 = ButtonSetup.btn5cmd.Text;
                cmd_6 = ButtonSetup.btn6cmd.Text;
                cmd_7 = ButtonSetup.btn7cmd.Text;
                cmd_8 = ButtonSetup.btn8cmd.Text;
                cmd_9 = ButtonSetup.btn9cmd.Text;
                your_call = btn10.Text;

            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        #endregion
    }

    #region Telnet Client

    class TelnetClient
    {
        #region Variables

        public TcpClient ClusterClient;
        Stream sr;
        Stream sw;
        delegate void CrossThreadCallback(int command, byte[] data, int count);
        ClusterForm ClusterForm;
        string remote_addr = "";
        string remote_port = "";

        #endregion

        #region Constructor/Destructor

        public TelnetClient(ClusterForm form)
        {
            try
            {
                ClusterForm = form;
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        ~TelnetClient()
        {
        }

        #endregion

        #region Misc Functions

        public bool SendMessage(int type, string message)
        {
            try
            {
                switch (type)
                {
                    case 0:
                        {                                               // regular message
                            if (ClusterClient.Connected)
                            {
                                ASCIIEncoding asen = new ASCIIEncoding();
                                byte[] ba = asen.GetBytes(message);
                                byte[] data = new byte[ba.Length + 2];

                                for (int i = 0; i < data.Length - 2; i++)
                                    data[i] = ba[i];

                                data[data.Length - 2] = 0x0d;
                                data[data.Length - 1] = 0x0a;
                                sw.Write(data, 0, data.Length);
                            }
                        }
                        break;

                    case 1:
                        {                                               // bye
                            if (ClusterClient.Client.Connected)
                            {
                                ASCIIEncoding asen = new ASCIIEncoding();
                                byte[] ba = asen.GetBytes(message);
                                byte[] data = new byte[5];

                                for (int i = 0; i < message.Length; i++)
                                    data[i] = ba[i];

                                data[3] = 0x0d;
                                data[4] = 0x0a;
                                sw.Write(data, 0, data.Length);
                                Thread.Sleep(1000);
                                ClusterClient.Client.Shutdown(SocketShutdown.Both);
                                ClusterClient.Client.Close(1000);
                            }
                        }
                        break;
                }

                return true;
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
                ClusterClient.Client.Shutdown(SocketShutdown.Both);
                ClusterClient.Client.Close();
                return false;
            }
        }

        public void Start(string remote_address)
        {
            try
            {
                string[] address = null;
                if (remote_address.Contains(":"))
                {
                    address = remote_address.Split(':');
                    remote_addr = address[0];
                    remote_port = address[1];
                }
                else
                {
                    remote_addr = remote_address;
                    remote_port = "23";
                }
                ClusterClient = new TcpClient();
                Thread t = new Thread(new ThreadStart(ClientServiceLoop));
                t.Start();
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
                MessageBox.Show("Error creating client!", "DX Cluster error");
            }
        }

        public bool Close()
        {
            try
            {
                sr.Close();
                sr.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
                return false;
            }
        }

        public void ClientServiceLoop()
        {
            try
            {
                IPAddress ipAddress = null;
                if (remote_addr == "localhost")
                    ipAddress = IPAddress.Loopback;
                else
                {
                    IPHostEntry ipHostInfo = Dns.GetHostEntry(remote_addr);
                    ipAddress = ipHostInfo.AddressList[0];
                }
                IPEndPoint ipepRemote = new IPEndPoint(ipAddress, int.Parse(remote_port));
                
                byte[] buffer = new byte[2048];
                int count = 0;
                string text = "";
                ASCIIEncoding buf = new ASCIIEncoding();

                if (!ClusterForm.closing)
                {
                    text = "DXClusterClient - Connecting to " + remote_addr.ToString();
                    buf.GetBytes(text, 0, text.Length, buffer, 0);
                    ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 1, buffer, text.Length);
                }

                ClusterClient.Connect(ipepRemote);

                if (ClusterClient.Connected && !ClusterForm.closing)
                {
                    ClusterForm.btnConn.ForeColor = Color.Red;
                    sw = ClusterClient.GetStream();
                    sr = ClusterClient.GetStream();
                    text = "DXClusterClient - Connected to " + remote_addr.ToString();
                    buf.GetBytes(text, 0, text.Length, buffer, 0);
                    ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 1, buffer, text.Length);
                }
                else
                {
                    if (!ClusterForm.closing)
                    {
                        text = "DXClusterClient - Unable to connect to " + remote_addr.ToString();
                        buf.GetBytes(text, 0, text.Length, buffer, 0);
                        ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 1, buffer, text.Length);
                        ClusterClient.Close();
                    }
                    return;
                }

                while (ClusterClient.Connected)
                {
                    count = sr.Read(buffer, 0, 2048);
                    ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 0, buffer, count);
                }

                if (!ClusterForm.closing)
                {
                    ClusterForm.btnConn.ForeColor = Color.Black;
                    text = "DXClusterClient - Disconnected";
                    buf = new ASCIIEncoding();
                    buf.GetBytes(text, 0, text.Length, buffer, 0);
                    ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 1, buffer, text.Length);
                }

                ClusterClient.Close();
            }
            catch (Exception ex)
            {
                if (!ClusterForm.closing)
                {
                    byte[] buffer = new byte[100];
                    string text = "";
                    ASCIIEncoding buf = new ASCIIEncoding();
                    text = "DXClusterClient - Error while connecting to " + remote_addr.ToString();
                    buf.GetBytes(text, 0, text.Length, buffer, 0);
                    ClusterForm.Invoke(new CrossThreadCallback(ClusterForm.CrossThreadCommand), 1, buffer, text.Length);
                    Debug.Write(ex.ToString());
                }
            }
        }

        #endregion
    }

    #endregion

    #region RichTextBox Extension

    public static class RichTextBoxExtension
    {
        public static void AppendText(this RichTextBox rtbDX, string text, Color color)
        {
            if (rtbDX.Lines.Length > 500)
            {
                // this method preserves the text colouring
                // find the first end-of-line marker
                int endmarker = rtbDX.Text.IndexOf('\n') + 1;

                rtbDX.Select(0, endmarker);
                rtbDX.SelectedText = "";
            }

            rtbDX.SelectionStart = rtbDX.TextLength;
            rtbDX.SelectionLength = 0;
            rtbDX.SelectionColor = color;
            rtbDX.AppendText(text);
            rtbDX.SelectionColor = rtbDX.ForeColor;
        }
    }

    #endregion
}
