//=================================================================
//CWForm.cs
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
    public class CWEdit : Form
    {
        #region Variable Declaration

        private K3Form K3Form;

        public TextBoxTS[] stringname;
        public TextBoxTS[] cw_string;

        private LabelTS lblMemoryStrings;
        private TextBoxTS txtMacro1;
        private TextBoxTS txtMacro2;
        private TextBoxTS txtMacro3;
        private TextBoxTS txtMacro4;
        private TextBoxTS txtMacro5;
        private TextBoxTS txtMacro6;
        private TextBoxTS txtMacro7;
        private TextBoxTS txtMacro8;
        private TextBoxTS txtMacro9;
        private TextBoxTS txtMacro10;
        private TextBoxTS txtMacro11;
        private TextBoxTS txtMacro12;
        private LabelTS lblMemories;
        public ButtonTS btnF1;
        public ButtonTS btnF2;
        public ButtonTS btnF3;
        public ButtonTS btnF4;
        public ButtonTS btnF5;
        public ButtonTS btnF6;
        public ButtonTS btnF7;
        public ButtonTS btnF8;
        public ButtonTS btnF9;
        public ButtonTS btnF10;
        public ButtonTS btnF11;
        public ButtonTS btnF12;

        private System.ComponentModel.IContainer components = null;

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CWEdit));
            this.lblMemoryStrings = new System.Windows.Forms.LabelTS();
            this.txtMacro1 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro2 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro3 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro4 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro5 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro6 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro7 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro8 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro9 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro10 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro11 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro12 = new System.Windows.Forms.TextBoxTS();
            this.lblMemories = new System.Windows.Forms.LabelTS();
            this.btnF1 = new System.Windows.Forms.ButtonTS();
            this.btnF2 = new System.Windows.Forms.ButtonTS();
            this.btnF3 = new System.Windows.Forms.ButtonTS();
            this.btnF4 = new System.Windows.Forms.ButtonTS();
            this.btnF5 = new System.Windows.Forms.ButtonTS();
            this.btnF6 = new System.Windows.Forms.ButtonTS();
            this.btnF7 = new System.Windows.Forms.ButtonTS();
            this.btnF8 = new System.Windows.Forms.ButtonTS();
            this.btnF9 = new System.Windows.Forms.ButtonTS();
            this.btnF10 = new System.Windows.Forms.ButtonTS();
            this.btnF11 = new System.Windows.Forms.ButtonTS();
            this.btnF12 = new System.Windows.Forms.ButtonTS();
            this.SuspendLayout();
            // 
            // lblMemoryStrings
            // 
            this.lblMemoryStrings.AutoSize = true;
            this.lblMemoryStrings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMemoryStrings.Image = null;
            this.lblMemoryStrings.Location = new System.Drawing.Point(239, 9);
            this.lblMemoryStrings.Name = "lblMemoryStrings";
            this.lblMemoryStrings.Size = new System.Drawing.Size(111, 13);
            this.lblMemoryStrings.TabIndex = 73;
            this.lblMemoryStrings.Text = "CW Memory String";
            // 
            // txtMacro1
            // 
            this.txtMacro1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro1.Location = new System.Drawing.Point(100, 28);
            this.txtMacro1.Name = "txtMacro1";
            this.txtMacro1.Size = new System.Drawing.Size(414, 20);
            this.txtMacro1.TabIndex = 48;
            this.txtMacro1.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro2
            // 
            this.txtMacro2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro2.Location = new System.Drawing.Point(100, 55);
            this.txtMacro2.Name = "txtMacro2";
            this.txtMacro2.Size = new System.Drawing.Size(414, 20);
            this.txtMacro2.TabIndex = 50;
            this.txtMacro2.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro3
            // 
            this.txtMacro3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro3.Location = new System.Drawing.Point(100, 82);
            this.txtMacro3.Name = "txtMacro3";
            this.txtMacro3.Size = new System.Drawing.Size(414, 20);
            this.txtMacro3.TabIndex = 53;
            this.txtMacro3.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro4
            // 
            this.txtMacro4.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro4.Location = new System.Drawing.Point(100, 109);
            this.txtMacro4.Name = "txtMacro4";
            this.txtMacro4.Size = new System.Drawing.Size(414, 20);
            this.txtMacro4.TabIndex = 40;
            this.txtMacro4.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro5
            // 
            this.txtMacro5.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro5.Location = new System.Drawing.Point(100, 136);
            this.txtMacro5.Name = "txtMacro5";
            this.txtMacro5.Size = new System.Drawing.Size(414, 20);
            this.txtMacro5.TabIndex = 49;
            this.txtMacro5.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro6
            // 
            this.txtMacro6.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro6.Location = new System.Drawing.Point(100, 163);
            this.txtMacro6.Name = "txtMacro6";
            this.txtMacro6.Size = new System.Drawing.Size(414, 20);
            this.txtMacro6.TabIndex = 54;
            this.txtMacro6.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro7
            // 
            this.txtMacro7.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro7.Location = new System.Drawing.Point(100, 190);
            this.txtMacro7.Name = "txtMacro7";
            this.txtMacro7.Size = new System.Drawing.Size(414, 20);
            this.txtMacro7.TabIndex = 42;
            this.txtMacro7.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro8
            // 
            this.txtMacro8.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro8.Location = new System.Drawing.Point(100, 217);
            this.txtMacro8.Name = "txtMacro8";
            this.txtMacro8.Size = new System.Drawing.Size(414, 20);
            this.txtMacro8.TabIndex = 45;
            this.txtMacro8.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro9
            // 
            this.txtMacro9.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro9.Location = new System.Drawing.Point(100, 244);
            this.txtMacro9.Name = "txtMacro9";
            this.txtMacro9.Size = new System.Drawing.Size(414, 20);
            this.txtMacro9.TabIndex = 51;
            this.txtMacro9.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro10
            // 
            this.txtMacro10.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro10.Location = new System.Drawing.Point(100, 271);
            this.txtMacro10.Name = "txtMacro10";
            this.txtMacro10.Size = new System.Drawing.Size(414, 20);
            this.txtMacro10.TabIndex = 41;
            this.txtMacro10.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro11
            // 
            this.txtMacro11.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro11.Location = new System.Drawing.Point(100, 298);
            this.txtMacro11.Name = "txtMacro11";
            this.txtMacro11.Size = new System.Drawing.Size(414, 20);
            this.txtMacro11.TabIndex = 43;
            this.txtMacro11.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro12
            // 
            this.txtMacro12.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro12.Location = new System.Drawing.Point(100, 325);
            this.txtMacro12.Name = "txtMacro12";
            this.txtMacro12.Size = new System.Drawing.Size(414, 20);
            this.txtMacro12.TabIndex = 44;
            this.txtMacro12.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // lblMemories
            // 
            this.lblMemories.AutoSize = true;
            this.lblMemories.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMemories.Image = null;
            this.lblMemories.Location = new System.Drawing.Point(34, 9);
            this.lblMemories.Name = "lblMemories";
            this.lblMemories.Size = new System.Drawing.Size(50, 13);
            this.lblMemories.TabIndex = 73;
            this.lblMemories.Text = "Memory";
            // 
            // btnF1
            // 
            this.btnF1.Image = null;
            this.btnF1.Location = new System.Drawing.Point(19, 26);
            this.btnF1.Name = "btnF1";
            this.btnF1.Size = new System.Drawing.Size(75, 23);
            this.btnF1.TabIndex = 85;
            this.btnF1.Text = "F1";
            this.btnF1.UseVisualStyleBackColor = true;
            this.btnF1.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF2
            // 
            this.btnF2.Image = null;
            this.btnF2.Location = new System.Drawing.Point(19, 53);
            this.btnF2.Name = "btnF2";
            this.btnF2.Size = new System.Drawing.Size(75, 23);
            this.btnF2.TabIndex = 89;
            this.btnF2.Text = "F2";
            this.btnF2.UseVisualStyleBackColor = true;
            this.btnF2.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF3
            // 
            this.btnF3.Image = null;
            this.btnF3.Location = new System.Drawing.Point(19, 80);
            this.btnF3.Name = "btnF3";
            this.btnF3.Size = new System.Drawing.Size(75, 23);
            this.btnF3.TabIndex = 77;
            this.btnF3.Text = "F3";
            this.btnF3.UseVisualStyleBackColor = true;
            this.btnF3.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF4
            // 
            this.btnF4.Image = null;
            this.btnF4.Location = new System.Drawing.Point(19, 107);
            this.btnF4.Name = "btnF4";
            this.btnF4.Size = new System.Drawing.Size(75, 23);
            this.btnF4.TabIndex = 81;
            this.btnF4.Text = "F4";
            this.btnF4.UseVisualStyleBackColor = true;
            this.btnF4.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF5
            // 
            this.btnF5.Image = null;
            this.btnF5.Location = new System.Drawing.Point(19, 134);
            this.btnF5.Name = "btnF5";
            this.btnF5.Size = new System.Drawing.Size(75, 23);
            this.btnF5.TabIndex = 84;
            this.btnF5.Text = "F5";
            this.btnF5.UseVisualStyleBackColor = true;
            this.btnF5.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF6
            // 
            this.btnF6.Image = null;
            this.btnF6.Location = new System.Drawing.Point(19, 161);
            this.btnF6.Name = "btnF6";
            this.btnF6.Size = new System.Drawing.Size(75, 23);
            this.btnF6.TabIndex = 88;
            this.btnF6.Text = "F6";
            this.btnF6.UseVisualStyleBackColor = true;
            this.btnF6.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF7
            // 
            this.btnF7.Image = null;
            this.btnF7.Location = new System.Drawing.Point(19, 188);
            this.btnF7.Name = "btnF7";
            this.btnF7.Size = new System.Drawing.Size(75, 23);
            this.btnF7.TabIndex = 76;
            this.btnF7.Text = "F7";
            this.btnF7.UseVisualStyleBackColor = true;
            this.btnF7.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF8
            // 
            this.btnF8.Image = null;
            this.btnF8.Location = new System.Drawing.Point(19, 215);
            this.btnF8.Name = "btnF8";
            this.btnF8.Size = new System.Drawing.Size(75, 23);
            this.btnF8.TabIndex = 80;
            this.btnF8.Text = "F8";
            this.btnF8.UseVisualStyleBackColor = true;
            this.btnF8.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF9
            // 
            this.btnF9.Image = null;
            this.btnF9.Location = new System.Drawing.Point(19, 242);
            this.btnF9.Name = "btnF9";
            this.btnF9.Size = new System.Drawing.Size(75, 23);
            this.btnF9.TabIndex = 83;
            this.btnF9.Text = "F9";
            this.btnF9.UseVisualStyleBackColor = true;
            this.btnF9.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF10
            // 
            this.btnF10.Image = null;
            this.btnF10.Location = new System.Drawing.Point(19, 269);
            this.btnF10.Name = "btnF10";
            this.btnF10.Size = new System.Drawing.Size(75, 23);
            this.btnF10.TabIndex = 87;
            this.btnF10.Text = "F10";
            this.btnF10.UseVisualStyleBackColor = true;
            this.btnF10.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF11
            // 
            this.btnF11.Image = null;
            this.btnF11.Location = new System.Drawing.Point(19, 296);
            this.btnF11.Name = "btnF11";
            this.btnF11.Size = new System.Drawing.Size(75, 23);
            this.btnF11.TabIndex = 75;
            this.btnF11.Text = "F11";
            this.btnF11.UseVisualStyleBackColor = true;
            this.btnF11.Click += new System.EventHandler(this.btnF_Click);
            // 
            // btnF12
            // 
            this.btnF12.Image = null;
            this.btnF12.Location = new System.Drawing.Point(19, 323);
            this.btnF12.Name = "btnF12";
            this.btnF12.Size = new System.Drawing.Size(75, 23);
            this.btnF12.TabIndex = 79;
            this.btnF12.Text = "F12";
            this.btnF12.UseVisualStyleBackColor = true;
            this.btnF12.Click += new System.EventHandler(this.btnF_Click);
            // 
            // CWEdit
            // 
            this.ClientSize = new System.Drawing.Size(538, 362);
            this.Controls.Add(this.btnF1);
            this.Controls.Add(this.btnF2);
            this.Controls.Add(this.btnF3);
            this.Controls.Add(this.btnF4);
            this.Controls.Add(this.btnF5);
            this.Controls.Add(this.btnF6);
            this.Controls.Add(this.btnF7);
            this.Controls.Add(this.btnF8);
            this.Controls.Add(this.btnF9);
            this.Controls.Add(this.btnF10);
            this.Controls.Add(this.btnF11);
            this.Controls.Add(this.btnF12);
            this.Controls.Add(this.lblMemoryStrings);
            this.Controls.Add(this.lblMemories);
            this.Controls.Add(this.txtMacro1);
            this.Controls.Add(this.txtMacro2);
            this.Controls.Add(this.txtMacro3);
            this.Controls.Add(this.txtMacro4);
            this.Controls.Add(this.txtMacro5);
            this.Controls.Add(this.txtMacro6);
            this.Controls.Add(this.txtMacro7);
            this.Controls.Add(this.txtMacro8);
            this.Controls.Add(this.txtMacro9);
            this.Controls.Add(this.txtMacro10);
            this.Controls.Add(this.txtMacro11);
            this.Controls.Add(this.txtMacro12);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CWEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "CW Memories";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.MacroEdit_Closing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Constructor and Destructor

        public CWEdit(K3Form m)
        {
            K3Form = m;
            InitializeComponent();

            cw_string = new TextBoxTS[12];
            cw_string[0] = txtMacro1;
            cw_string[1] = txtMacro2;
            cw_string[2] = txtMacro3;
            cw_string[3] = txtMacro4;
            cw_string[4] = txtMacro5;
            cw_string[5] = txtMacro6;
            cw_string[6] = txtMacro7;
            cw_string[7] = txtMacro8;
            cw_string[8] = txtMacro9;
            cw_string[9] = txtMacro10;
            cw_string[10] = txtMacro11;
            cw_string[11] = txtMacro12;

            Common.RestoreForm(this, "CWEdit", false);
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

        private void txtMacro_TextChanged(object sender, System.EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(8));
            --val;
            cw_string[val].Text = ((Control)sender).Text;
            K3Form.cw_string[val] = cw_string[val].Text;
        }

        private void btnF_Click(object sender, EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(4));
            --val;
            this.K3Form.SendCW(cw_string[val].Text);
        }

        void MacroEdit_Closing(object sender, CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "CWEdit");
        }

        #endregion Event Handlers

    }
}
