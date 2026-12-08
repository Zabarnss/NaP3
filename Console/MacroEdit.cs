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
    public class MacroEdit : Form
    {
        #region Variable Declaration

        private MacroForm MacroForm;

        public TextBoxTS[] macroname;
        public TextBoxTS[] macrostring;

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
        private TextBoxTS txtMacro13;
        private TextBoxTS txtMacro14;
        private TextBoxTS txtMacro15;
        private TextBoxTS txtMacro16;
        public TextBoxTS txtName1;
        public TextBoxTS txtName2;
        public TextBoxTS txtName3;
        public TextBoxTS txtName4;
        public TextBoxTS txtName5;
        public TextBoxTS txtName7;
        public TextBoxTS txtName6;
        public TextBoxTS txtName8;
        public TextBoxTS txtName9;
        public TextBoxTS txtName13;
        public TextBoxTS txtName11;
        public TextBoxTS txtName15;
        public TextBoxTS txtName10;
        public TextBoxTS txtName14;
        public TextBoxTS txtName12;
        public TextBoxTS txtName16;
        private LabelTS lblMacros;
        private LabelTS lblCommand;
        private LabelTS lblWarning;

        private System.ComponentModel.IContainer components = null;

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MacroEdit));
            this.lblCommand = new System.Windows.Forms.LabelTS();
            this.lblMacros = new System.Windows.Forms.LabelTS();
            this.txtName16 = new System.Windows.Forms.TextBoxTS();
            this.txtName8 = new System.Windows.Forms.TextBoxTS();
            this.txtName12 = new System.Windows.Forms.TextBoxTS();
            this.txtName4 = new System.Windows.Forms.TextBoxTS();
            this.txtName14 = new System.Windows.Forms.TextBoxTS();
            this.txtName6 = new System.Windows.Forms.TextBoxTS();
            this.txtName10 = new System.Windows.Forms.TextBoxTS();
            this.txtName2 = new System.Windows.Forms.TextBoxTS();
            this.txtName15 = new System.Windows.Forms.TextBoxTS();
            this.txtName7 = new System.Windows.Forms.TextBoxTS();
            this.txtName11 = new System.Windows.Forms.TextBoxTS();
            this.txtName3 = new System.Windows.Forms.TextBoxTS();
            this.txtName13 = new System.Windows.Forms.TextBoxTS();
            this.txtName5 = new System.Windows.Forms.TextBoxTS();
            this.txtName9 = new System.Windows.Forms.TextBoxTS();
            this.txtName1 = new System.Windows.Forms.TextBoxTS();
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
            this.txtMacro13 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro14 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro15 = new System.Windows.Forms.TextBoxTS();
            this.txtMacro16 = new System.Windows.Forms.TextBoxTS();
            this.lblWarning = new System.Windows.Forms.LabelTS();
            this.SuspendLayout();
            // 
            // lblCommand
            // 
            this.lblCommand.AutoSize = true;
            this.lblCommand.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommand.Image = null;
            this.lblCommand.Location = new System.Drawing.Point(239, 9);
            this.lblCommand.Name = "lblCommand";
            this.lblCommand.Size = new System.Drawing.Size(137, 13);
            this.lblCommand.TabIndex = 73;
            this.lblCommand.Text = "Macro Command String";
            // 
            // lblMacros
            // 
            this.lblMacros.AutoSize = true;
            this.lblMacros.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMacros.Image = null;
            this.lblMacros.Location = new System.Drawing.Point(21, 9);
            this.lblMacros.Name = "lblMacros";
            this.lblMacros.Size = new System.Drawing.Size(77, 13);
            this.lblMacros.TabIndex = 73;
            this.lblMacros.Text = "Macro Label";
            // 
            // txtName16
            // 
            this.txtName16.Location = new System.Drawing.Point(24, 433);
            this.txtName16.Name = "txtName16";
            this.txtName16.Size = new System.Drawing.Size(70, 20);
            this.txtName16.TabIndex = 48;
            this.txtName16.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName8
            // 
            this.txtName8.Location = new System.Drawing.Point(24, 217);
            this.txtName8.Name = "txtName8";
            this.txtName8.Size = new System.Drawing.Size(70, 20);
            this.txtName8.TabIndex = 48;
            this.txtName8.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName12
            // 
            this.txtName12.Location = new System.Drawing.Point(24, 325);
            this.txtName12.Name = "txtName12";
            this.txtName12.Size = new System.Drawing.Size(70, 20);
            this.txtName12.TabIndex = 48;
            this.txtName12.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName4
            // 
            this.txtName4.Location = new System.Drawing.Point(24, 109);
            this.txtName4.Name = "txtName4";
            this.txtName4.Size = new System.Drawing.Size(70, 20);
            this.txtName4.TabIndex = 48;
            this.txtName4.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName14
            // 
            this.txtName14.Location = new System.Drawing.Point(24, 379);
            this.txtName14.Name = "txtName14";
            this.txtName14.Size = new System.Drawing.Size(70, 20);
            this.txtName14.TabIndex = 48;
            this.txtName14.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName6
            // 
            this.txtName6.Location = new System.Drawing.Point(24, 163);
            this.txtName6.Name = "txtName6";
            this.txtName6.Size = new System.Drawing.Size(70, 20);
            this.txtName6.TabIndex = 48;
            this.txtName6.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName10
            // 
            this.txtName10.Location = new System.Drawing.Point(24, 271);
            this.txtName10.Name = "txtName10";
            this.txtName10.Size = new System.Drawing.Size(70, 20);
            this.txtName10.TabIndex = 48;
            this.txtName10.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName2
            // 
            this.txtName2.Location = new System.Drawing.Point(24, 55);
            this.txtName2.Name = "txtName2";
            this.txtName2.Size = new System.Drawing.Size(70, 20);
            this.txtName2.TabIndex = 48;
            this.txtName2.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName15
            // 
            this.txtName15.Location = new System.Drawing.Point(24, 406);
            this.txtName15.Name = "txtName15";
            this.txtName15.Size = new System.Drawing.Size(70, 20);
            this.txtName15.TabIndex = 48;
            this.txtName15.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName7
            // 
            this.txtName7.Location = new System.Drawing.Point(24, 190);
            this.txtName7.Name = "txtName7";
            this.txtName7.Size = new System.Drawing.Size(70, 20);
            this.txtName7.TabIndex = 48;
            this.txtName7.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName11
            // 
            this.txtName11.Location = new System.Drawing.Point(24, 298);
            this.txtName11.Name = "txtName11";
            this.txtName11.Size = new System.Drawing.Size(70, 20);
            this.txtName11.TabIndex = 48;
            this.txtName11.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName3
            // 
            this.txtName3.Location = new System.Drawing.Point(24, 82);
            this.txtName3.Name = "txtName3";
            this.txtName3.Size = new System.Drawing.Size(70, 20);
            this.txtName3.TabIndex = 48;
            this.txtName3.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName13
            // 
            this.txtName13.Location = new System.Drawing.Point(24, 352);
            this.txtName13.Name = "txtName13";
            this.txtName13.Size = new System.Drawing.Size(70, 20);
            this.txtName13.TabIndex = 48;
            this.txtName13.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName5
            // 
            this.txtName5.Location = new System.Drawing.Point(24, 136);
            this.txtName5.Name = "txtName5";
            this.txtName5.Size = new System.Drawing.Size(70, 20);
            this.txtName5.TabIndex = 48;
            this.txtName5.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName9
            // 
            this.txtName9.Location = new System.Drawing.Point(24, 244);
            this.txtName9.Name = "txtName9";
            this.txtName9.Size = new System.Drawing.Size(70, 20);
            this.txtName9.TabIndex = 48;
            this.txtName9.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtName1
            // 
            this.txtName1.Location = new System.Drawing.Point(24, 28);
            this.txtName1.Name = "txtName1";
            this.txtName1.Size = new System.Drawing.Size(70, 20);
            this.txtName1.TabIndex = 48;
            this.txtName1.TextChanged += new System.EventHandler(this.txtName_TextChanged);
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
            // txtMacro13
            // 
            this.txtMacro13.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro13.Location = new System.Drawing.Point(100, 352);
            this.txtMacro13.Name = "txtMacro13";
            this.txtMacro13.Size = new System.Drawing.Size(414, 20);
            this.txtMacro13.TabIndex = 52;
            this.txtMacro13.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro14
            // 
            this.txtMacro14.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro14.Location = new System.Drawing.Point(100, 379);
            this.txtMacro14.Name = "txtMacro14";
            this.txtMacro14.Size = new System.Drawing.Size(414, 20);
            this.txtMacro14.TabIndex = 39;
            this.txtMacro14.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro15
            // 
            this.txtMacro15.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro15.Location = new System.Drawing.Point(100, 406);
            this.txtMacro15.Name = "txtMacro15";
            this.txtMacro15.Size = new System.Drawing.Size(414, 20);
            this.txtMacro15.TabIndex = 47;
            this.txtMacro15.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // txtMacro16
            // 
            this.txtMacro16.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMacro16.Location = new System.Drawing.Point(100, 433);
            this.txtMacro16.Name = "txtMacro16";
            this.txtMacro16.Size = new System.Drawing.Size(414, 20);
            this.txtMacro16.TabIndex = 46;
            this.txtMacro16.TextChanged += new System.EventHandler(this.txtMacro_TextChanged);
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.ForeColor = System.Drawing.Color.DarkRed;
            this.lblWarning.Image = null;
            this.lblWarning.Location = new System.Drawing.Point(11, 474);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(517, 13);
            this.lblWarning.TabIndex = 75;
            this.lblWarning.Text = "The use of metacommands, such as K** or AI* with Elecraft equipment, can disrupt " +
                "the COM link with the rig.";
            // 
            // MacroEdit
            // 
            this.ClientSize = new System.Drawing.Size(538, 510);
            this.Controls.Add(this.lblWarning);
            this.Controls.Add(this.lblCommand);
            this.Controls.Add(this.lblMacros);
            this.Controls.Add(this.txtName16);
            this.Controls.Add(this.txtName8);
            this.Controls.Add(this.txtName12);
            this.Controls.Add(this.txtName4);
            this.Controls.Add(this.txtName14);
            this.Controls.Add(this.txtName6);
            this.Controls.Add(this.txtName10);
            this.Controls.Add(this.txtName2);
            this.Controls.Add(this.txtName15);
            this.Controls.Add(this.txtName7);
            this.Controls.Add(this.txtName11);
            this.Controls.Add(this.txtName3);
            this.Controls.Add(this.txtName13);
            this.Controls.Add(this.txtName5);
            this.Controls.Add(this.txtName9);
            this.Controls.Add(this.txtName1);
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
            this.Controls.Add(this.txtMacro13);
            this.Controls.Add(this.txtMacro14);
            this.Controls.Add(this.txtMacro15);
            this.Controls.Add(this.txtMacro16);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(554, 548);
            this.MinimumSize = new System.Drawing.Size(554, 508);
            this.Name = "MacroEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Edit Macros";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.MacroEdit_Closing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Constructor and Destructor

        public MacroEdit(MacroForm m)
        {
            MacroForm = m;
            InitializeComponent();

            macroname = new TextBoxTS[16];
            macroname[0] = txtName1;
            macroname[1] = txtName2;
            macroname[2] = txtName3;
            macroname[3] = txtName4;
            macroname[4] = txtName5;
            macroname[5] = txtName6;
            macroname[6] = txtName7;
            macroname[7] = txtName8;
            macroname[8] = txtName9;
            macroname[9] = txtName10;
            macroname[10] = txtName11;
            macroname[11] = txtName12;
            macroname[12] = txtName13;
            macroname[13] = txtName14;
            macroname[14] = txtName15;
            macroname[15] = txtName16;

            macrostring = new TextBoxTS[16];
            macrostring[0] = txtMacro1;
            macrostring[1] = txtMacro2;
            macrostring[2] = txtMacro3;
            macrostring[3] = txtMacro4;
            macrostring[4] = txtMacro5;
            macrostring[5] = txtMacro6;
            macrostring[6] = txtMacro7;
            macrostring[7] = txtMacro8;
            macrostring[8] = txtMacro9;
            macrostring[9] = txtMacro10;
            macrostring[10] = txtMacro11;
            macrostring[11] = txtMacro12;
            macrostring[12] = txtMacro13;
            macrostring[13] = txtMacro14;
            macrostring[14] = txtMacro15;
            macrostring[15] = txtMacro16;

            Common.RestoreForm(this, "MacroEdit", false);

            /*for (int i = 0; i < 16; i++)
            {
                this.MacroForm.macrobutton[i].Text = this.macroname[i].Text;
                this.MacroForm.macrostring[i] = this.macrostring[i];
            }*/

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

        private void txtName_TextChanged(object sender, System.EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(7));
            --val;
            macroname[val].Text = ((Control)sender).Text;
            MacroForm.macrobutton[val].Text = macroname[val].Text;
        }

        private void txtMacro_TextChanged(object sender, System.EventArgs e)
        {
            int val = Int32.Parse(((Control)sender).Name.Substring(8));
            --val;
            macrostring[val].Text = ((Control)sender).Text;
            MacroForm.macrostring[val] = macrostring[val].Text;
        }

        void MacroEdit_Closing(object sender, CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "MacroEdit");
        }

        #endregion Event Handlers

    }
}
