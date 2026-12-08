//=================================================================
// MacroForm.cs
//=================================================================
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and extension to PowerSDR by Flexradio Systems
// and PowerSDR/IF by Scott McClements, WU2X, Chad Gatesman, W1CEG'
// Copyright (C) 2011-2018 Pete Connors, G4PLZ.
//
// This program is free software; you can redistribute it and/or
// modify it under the terms of the aGNU General Public License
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
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NaP3
{
    public class MacroForm : Form
    {
        #region Variable Declaration

        Console console;
        private MacroEdit MacroEdit;

        public ButtonTS[] macrobutton;
        public string[] macrostring;

        public ButtonTS btnMacro1;
        public ButtonTS btnMacro2;
        public ButtonTS btnMacro3;
        public ButtonTS btnMacro4;
        public ButtonTS btnMacro5;
        public ButtonTS btnMacro6;
        public ButtonTS btnMacro7;
        public ButtonTS btnMacro8;
        public ButtonTS btnMacro9;
        public ButtonTS btnMacro10;
        public ButtonTS btnMacro11;
        public ButtonTS btnMacro12;
        public ButtonTS btnMacro13;
        public ButtonTS btnMacro14;
        public ButtonTS btnMacro15;
        public ButtonTS btnMacro16;
        private ButtonTS btnEdit;

        private System.ComponentModel.IContainer components = null;

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MacroForm));
            this.btnMacro1 = new System.Windows.Forms.ButtonTS();
            this.btnMacro2 = new System.Windows.Forms.ButtonTS();
            this.btnMacro3 = new System.Windows.Forms.ButtonTS();
            this.btnMacro4 = new System.Windows.Forms.ButtonTS();
            this.btnMacro5 = new System.Windows.Forms.ButtonTS();
            this.btnMacro6 = new System.Windows.Forms.ButtonTS();
            this.btnMacro7 = new System.Windows.Forms.ButtonTS();
            this.btnMacro8 = new System.Windows.Forms.ButtonTS();
            this.btnMacro9 = new System.Windows.Forms.ButtonTS();
            this.btnMacro10 = new System.Windows.Forms.ButtonTS();
            this.btnMacro11 = new System.Windows.Forms.ButtonTS();
            this.btnMacro12 = new System.Windows.Forms.ButtonTS();
            this.btnMacro13 = new System.Windows.Forms.ButtonTS();
            this.btnMacro14 = new System.Windows.Forms.ButtonTS();
            this.btnMacro15 = new System.Windows.Forms.ButtonTS();
            this.btnMacro16 = new System.Windows.Forms.ButtonTS();
            this.btnEdit = new System.Windows.Forms.ButtonTS();
            this.SuspendLayout();
            // 
            // btnMacro1
            // 
            this.btnMacro1.Image = null;
            this.btnMacro1.Location = new System.Drawing.Point(21, 22);
            this.btnMacro1.Name = "btnMacro1";
            this.btnMacro1.Size = new System.Drawing.Size(75, 23);
            this.btnMacro1.TabIndex = 68;
            this.btnMacro1.Text = "Macro1";
            this.btnMacro1.UseVisualStyleBackColor = true;
            this.btnMacro1.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro2
            // 
            this.btnMacro2.Image = null;
            this.btnMacro2.Location = new System.Drawing.Point(21, 49);
            this.btnMacro2.Name = "btnMacro2";
            this.btnMacro2.Size = new System.Drawing.Size(75, 23);
            this.btnMacro2.TabIndex = 72;
            this.btnMacro2.Text = "etc";
            this.btnMacro2.UseVisualStyleBackColor = true;
            this.btnMacro2.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro3
            // 
            this.btnMacro3.Image = null;
            this.btnMacro3.Location = new System.Drawing.Point(21, 76);
            this.btnMacro3.Name = "btnMacro3";
            this.btnMacro3.Size = new System.Drawing.Size(75, 23);
            this.btnMacro3.TabIndex = 60;
            this.btnMacro3.UseVisualStyleBackColor = true;
            this.btnMacro3.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro4
            // 
            this.btnMacro4.Image = null;
            this.btnMacro4.Location = new System.Drawing.Point(21, 103);
            this.btnMacro4.Name = "btnMacro4";
            this.btnMacro4.Size = new System.Drawing.Size(75, 23);
            this.btnMacro4.TabIndex = 64;
            this.btnMacro4.UseVisualStyleBackColor = true;
            this.btnMacro4.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro5
            // 
            this.btnMacro5.Image = null;
            this.btnMacro5.Location = new System.Drawing.Point(21, 130);
            this.btnMacro5.Name = "btnMacro5";
            this.btnMacro5.Size = new System.Drawing.Size(75, 23);
            this.btnMacro5.TabIndex = 67;
            this.btnMacro5.UseVisualStyleBackColor = true;
            this.btnMacro5.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro6
            // 
            this.btnMacro6.Image = null;
            this.btnMacro6.Location = new System.Drawing.Point(21, 157);
            this.btnMacro6.Name = "btnMacro6";
            this.btnMacro6.Size = new System.Drawing.Size(75, 23);
            this.btnMacro6.TabIndex = 71;
            this.btnMacro6.UseVisualStyleBackColor = true;
            this.btnMacro6.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro7
            // 
            this.btnMacro7.Image = null;
            this.btnMacro7.Location = new System.Drawing.Point(21, 184);
            this.btnMacro7.Name = "btnMacro7";
            this.btnMacro7.Size = new System.Drawing.Size(75, 23);
            this.btnMacro7.TabIndex = 59;
            this.btnMacro7.UseVisualStyleBackColor = true;
            this.btnMacro7.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro8
            // 
            this.btnMacro8.Image = null;
            this.btnMacro8.Location = new System.Drawing.Point(21, 211);
            this.btnMacro8.Name = "btnMacro8";
            this.btnMacro8.Size = new System.Drawing.Size(75, 23);
            this.btnMacro8.TabIndex = 63;
            this.btnMacro8.UseVisualStyleBackColor = true;
            this.btnMacro8.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro9
            // 
            this.btnMacro9.Image = null;
            this.btnMacro9.Location = new System.Drawing.Point(21, 238);
            this.btnMacro9.Name = "btnMacro9";
            this.btnMacro9.Size = new System.Drawing.Size(75, 23);
            this.btnMacro9.TabIndex = 66;
            this.btnMacro9.UseVisualStyleBackColor = true;
            this.btnMacro9.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro10
            // 
            this.btnMacro10.Image = null;
            this.btnMacro10.Location = new System.Drawing.Point(21, 265);
            this.btnMacro10.Name = "btnMacro10";
            this.btnMacro10.Size = new System.Drawing.Size(75, 23);
            this.btnMacro10.TabIndex = 70;
            this.btnMacro10.UseVisualStyleBackColor = true;
            this.btnMacro10.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro11
            // 
            this.btnMacro11.Image = null;
            this.btnMacro11.Location = new System.Drawing.Point(21, 292);
            this.btnMacro11.Name = "btnMacro11";
            this.btnMacro11.Size = new System.Drawing.Size(75, 23);
            this.btnMacro11.TabIndex = 58;
            this.btnMacro11.UseVisualStyleBackColor = true;
            this.btnMacro11.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro12
            // 
            this.btnMacro12.Image = null;
            this.btnMacro12.Location = new System.Drawing.Point(21, 319);
            this.btnMacro12.Name = "btnMacro12";
            this.btnMacro12.Size = new System.Drawing.Size(75, 23);
            this.btnMacro12.TabIndex = 62;
            this.btnMacro12.UseVisualStyleBackColor = true;
            this.btnMacro12.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro13
            // 
            this.btnMacro13.Image = null;
            this.btnMacro13.Location = new System.Drawing.Point(21, 346);
            this.btnMacro13.Name = "btnMacro13";
            this.btnMacro13.Size = new System.Drawing.Size(75, 23);
            this.btnMacro13.TabIndex = 69;
            this.btnMacro13.UseVisualStyleBackColor = true;
            this.btnMacro13.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro14
            // 
            this.btnMacro14.Image = null;
            this.btnMacro14.Location = new System.Drawing.Point(21, 373);
            this.btnMacro14.Name = "btnMacro14";
            this.btnMacro14.Size = new System.Drawing.Size(75, 23);
            this.btnMacro14.TabIndex = 65;
            this.btnMacro14.UseVisualStyleBackColor = true;
            this.btnMacro14.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro15
            // 
            this.btnMacro15.Image = null;
            this.btnMacro15.Location = new System.Drawing.Point(21, 400);
            this.btnMacro15.Name = "btnMacro15";
            this.btnMacro15.Size = new System.Drawing.Size(75, 23);
            this.btnMacro15.TabIndex = 61;
            this.btnMacro15.UseVisualStyleBackColor = true;
            this.btnMacro15.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnMacro16
            // 
            this.btnMacro16.Image = null;
            this.btnMacro16.Location = new System.Drawing.Point(21, 427);
            this.btnMacro16.Name = "btnMacro16";
            this.btnMacro16.Size = new System.Drawing.Size(75, 23);
            this.btnMacro16.TabIndex = 57;
            this.btnMacro16.UseVisualStyleBackColor = true;
            this.btnMacro16.Click += new System.EventHandler(this.btnMacro_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Image = null;
            this.btnEdit.Location = new System.Drawing.Point(21, 468);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 55;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // MacroForm
            // 
            this.ClientSize = new System.Drawing.Size(120, 512);
            this.Controls.Add(this.btnMacro1);
            this.Controls.Add(this.btnMacro2);
            this.Controls.Add(this.btnMacro3);
            this.Controls.Add(this.btnMacro4);
            this.Controls.Add(this.btnMacro5);
            this.Controls.Add(this.btnMacro6);
            this.Controls.Add(this.btnMacro7);
            this.Controls.Add(this.btnMacro8);
            this.Controls.Add(this.btnMacro9);
            this.Controls.Add(this.btnMacro10);
            this.Controls.Add(this.btnMacro11);
            this.Controls.Add(this.btnMacro12);
            this.Controls.Add(this.btnMacro13);
            this.Controls.Add(this.btnMacro14);
            this.Controls.Add(this.btnMacro15);
            this.Controls.Add(this.btnMacro16);
            this.Controls.Add(this.btnEdit);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(132, 551);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(132, 551);
            this.Name = "MacroForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Macros";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.MacroForm_Closing);
            this.ResumeLayout(false);

        }

        #endregion

        #region Constructor and Destructor

        public MacroForm(Console c)
        {
            console = c;
            InitializeComponent();

            macrobutton = new ButtonTS[16];
            macrobutton[0] = btnMacro1;
            macrobutton[1] = btnMacro2;
            macrobutton[2] = btnMacro3;
            macrobutton[3] = btnMacro4;
            macrobutton[4] = btnMacro5;
            macrobutton[5] = btnMacro6;
            macrobutton[6] = btnMacro7;
            macrobutton[7] = btnMacro8;
            macrobutton[8] = btnMacro9;
            macrobutton[9] = btnMacro10;
            macrobutton[10] = btnMacro11;
            macrobutton[11] = btnMacro12;
            macrobutton[12] = btnMacro13;
            macrobutton[13] = btnMacro14;
            macrobutton[14] = btnMacro15;
            macrobutton[15] = btnMacro16;

            macrostring = new string[16];

            for (int i = 0; i < 16; i++)
            {
                macrobutton[i].Text = "";
                macrostring[i] = "";
            }
            MacroEdit = new MacroEdit(this);

            Common.RestoreForm(this, "MacroForm", false);

            for (int i = 0; i < 16; i++)
            {
                this.macrobutton[i].Text = this.MacroEdit.macroname[i].Text;
                this.macrostring[i] = this.MacroEdit.macrostring[i].Text;
            }

            this.Size = MinimumSize;
        }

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

        #endregion

        #region Misc Routines

        #endregion Misc Routines

        #region Event Handlers

        private void btnMacro_Click(object sender, EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(8));
            --val;
            this.console.DoMacro(macrostring[val]);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (MacroEdit == null || MacroEdit.IsDisposed)
            {
                MacroEdit = new MacroEdit(this);
                MacroEdit.StartPosition = FormStartPosition.CenterParent;
            }
            MacroEdit.Show();
            MacroEdit.Focus();
            
            /*if (btnEdit.Text == "Edit")
            {
                this.Size = MaximumSize;
                btnEdit.Text = "Hide";
            }
            else
            {
                this.Width = btnMacro1.Width * 3 / 4;
                Common.SaveForm(this, "MacroForm");
                btnEdit.Text = "Edit";
            }*/
        }

        void MacroForm_Closing(object sender, CancelEventArgs e)
        {
            if (MacroEdit != null)
            {
                MacroEdit.Hide();
                Common.SaveForm(MacroEdit, "MacroEdit");
            }
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "MacroForm");
        }

        #endregion Event Handlers

    }
}
