//=================================================================
// DXClusterSetup
//=================================================================
// Nap3 is a C# implementation of a rig control sdr based on an 
// extensive rewrite and extension to PowerSDR by Flexradio Systems
// and PowerSDR/IF by Scott McClements, WU2X, Chad Gatesman, W1CEG'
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

namespace NaP3
{
    public class ButtonSetup : Form
    {
        #region Variables

        ClusterForm ParentForm;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ButtonTS btnOK;
        private System.Windows.Forms.ButtonTS btnCancel;
        public System.Windows.Forms.TextBoxTS txtButton1;
        public System.Windows.Forms.TextBoxTS txtButton2;
        public System.Windows.Forms.TextBoxTS txtButton3;
        public System.Windows.Forms.TextBoxTS txtButton4;
        public System.Windows.Forms.TextBoxTS txtButton5;
        public System.Windows.Forms.TextBoxTS txtButton7;
        public System.Windows.Forms.TextBoxTS txtButton6;
        public System.Windows.Forms.TextBoxTS txtButton8;
        public System.Windows.Forms.TextBoxTS txtButton9;
        public System.Windows.Forms.TextBoxTS txtButton10;
        private System.Windows.Forms.LabelTS lblButton1;
        private System.Windows.Forms.LabelTS lblButton2;
        private System.Windows.Forms.LabelTS lblButton3;
        private System.Windows.Forms.LabelTS lblButton4;
        private System.Windows.Forms.LabelTS lblButton5;
        private System.Windows.Forms.LabelTS lblButton6;
        private System.Windows.Forms.LabelTS lblButton7;
        private System.Windows.Forms.LabelTS lblButton8;
        private System.Windows.Forms.LabelTS lblButton9;
        private System.Windows.Forms.LabelTS lblButton10;
        public System.Windows.Forms.TextBoxTS btn2cmd;
        public System.Windows.Forms.TextBoxTS btn3cmd;
        public System.Windows.Forms.TextBoxTS btn4cmd;
        public System.Windows.Forms.TextBoxTS btn5cmd;
        public System.Windows.Forms.TextBoxTS btn6cmd;
        public System.Windows.Forms.TextBoxTS btn7cmd;
        public System.Windows.Forms.TextBoxTS btn8cmd;
        public System.Windows.Forms.TextBoxTS btn9cmd;
        public TextBoxTS btn1cmd;
        private LabelTS lblBtnName;
        private LabelTS lblBtnText;
        public System.Windows.Forms.TextBoxTS btn10cmd;

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ButtonSetup));
            this.lblBtnText = new System.Windows.Forms.LabelTS();
            this.lblBtnName = new System.Windows.Forms.LabelTS();
            this.txtButton10 = new System.Windows.Forms.TextBoxTS();
            this.txtButton9 = new System.Windows.Forms.TextBoxTS();
            this.lblButton10 = new System.Windows.Forms.LabelTS();
            this.btn9cmd = new System.Windows.Forms.TextBoxTS();
            this.lblButton9 = new System.Windows.Forms.LabelTS();
            this.btn10cmd = new System.Windows.Forms.TextBoxTS();
            this.txtButton8 = new System.Windows.Forms.TextBoxTS();
            this.txtButton6 = new System.Windows.Forms.TextBoxTS();
            this.txtButton4 = new System.Windows.Forms.TextBoxTS();
            this.txtButton7 = new System.Windows.Forms.TextBoxTS();
            this.txtButton2 = new System.Windows.Forms.TextBoxTS();
            this.txtButton5 = new System.Windows.Forms.TextBoxTS();
            this.txtButton3 = new System.Windows.Forms.TextBoxTS();
            this.lblButton8 = new System.Windows.Forms.LabelTS();
            this.txtButton1 = new System.Windows.Forms.TextBoxTS();
            this.btn7cmd = new System.Windows.Forms.TextBoxTS();
            this.lblButton4 = new System.Windows.Forms.LabelTS();
            this.lblButton7 = new System.Windows.Forms.LabelTS();
            this.btn3cmd = new System.Windows.Forms.TextBoxTS();
            this.btn8cmd = new System.Windows.Forms.TextBoxTS();
            this.lblButton3 = new System.Windows.Forms.LabelTS();
            this.lblButton6 = new System.Windows.Forms.LabelTS();
            this.btn4cmd = new System.Windows.Forms.TextBoxTS();
            this.btn5cmd = new System.Windows.Forms.TextBoxTS();
            this.lblButton2 = new System.Windows.Forms.LabelTS();
            this.lblButton5 = new System.Windows.Forms.LabelTS();
            this.btn6cmd = new System.Windows.Forms.TextBoxTS();
            this.lblButton1 = new System.Windows.Forms.LabelTS();
            this.btn1cmd = new System.Windows.Forms.TextBoxTS();
            this.btn2cmd = new System.Windows.Forms.TextBoxTS();
            this.btnCancel = new System.Windows.Forms.ButtonTS();
            this.btnOK = new System.Windows.Forms.ButtonTS();
            this.SuspendLayout();
            // 
            // lblBtnText
            // 
            this.lblBtnText.AutoSize = true;
            this.lblBtnText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBtnText.Image = null;
            this.lblBtnText.Location = new System.Drawing.Point(269, 18);
            this.lblBtnText.Name = "lblBtnText";
            this.lblBtnText.Size = new System.Drawing.Size(129, 15);
            this.lblBtnText.TabIndex = 84;
            this.lblBtnText.Text = "Button Command Text";
            // 
            // lblBtnName
            // 
            this.lblBtnName.AutoSize = true;
            this.lblBtnName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBtnName.Image = null;
            this.lblBtnName.Location = new System.Drawing.Point(98, 18);
            this.lblBtnName.Name = "lblBtnName";
            this.lblBtnName.Size = new System.Drawing.Size(105, 15);
            this.lblBtnName.TabIndex = 84;
            this.lblBtnName.Text = "Button Name Text";
            // 
            // txtButton10
            // 
            this.txtButton10.BackColor = System.Drawing.SystemColors.Window;
            this.txtButton10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton10.Location = new System.Drawing.Point(95, 333);
            this.txtButton10.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton10.MaxLength = 16;
            this.txtButton10.Name = "txtButton10";
            this.txtButton10.Size = new System.Drawing.Size(98, 21);
            this.txtButton10.TabIndex = 82;
            this.txtButton10.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton9
            // 
            this.txtButton9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton9.Location = new System.Drawing.Point(95, 301);
            this.txtButton9.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton9.MaxLength = 16;
            this.txtButton9.Name = "txtButton9";
            this.txtButton9.Size = new System.Drawing.Size(98, 21);
            this.txtButton9.TabIndex = 83;
            this.txtButton9.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // lblButton10
            // 
            this.lblButton10.AutoSize = true;
            this.lblButton10.Image = null;
            this.lblButton10.Location = new System.Drawing.Point(23, 337);
            this.lblButton10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton10.Name = "lblButton10";
            this.lblButton10.Size = new System.Drawing.Size(53, 13);
            this.lblButton10.TabIndex = 81;
            this.lblButton10.Text = "Button 10";
            // 
            // btn9cmd
            // 
            this.btn9cmd.BackColor = System.Drawing.Color.Azure;
            this.btn9cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn9cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn9cmd.ForeColor = System.Drawing.SystemColors.WindowText;
            this.btn9cmd.Location = new System.Drawing.Point(208, 299);
            this.btn9cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn9cmd.MaxLength = 256;
            this.btn9cmd.Multiline = true;
            this.btn9cmd.Name = "btn9cmd";
            this.btn9cmd.ReadOnly = true;
            this.btn9cmd.Size = new System.Drawing.Size(249, 24);
            this.btn9cmd.TabIndex = 78;
            this.btn9cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // lblButton9
            // 
            this.lblButton9.AutoSize = true;
            this.lblButton9.Image = null;
            this.lblButton9.Location = new System.Drawing.Point(23, 305);
            this.lblButton9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton9.Name = "lblButton9";
            this.lblButton9.Size = new System.Drawing.Size(47, 13);
            this.lblButton9.TabIndex = 79;
            this.lblButton9.Text = "Button 9";
            // 
            // btn10cmd
            // 
            this.btn10cmd.BackColor = System.Drawing.Color.Azure;
            this.btn10cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn10cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn10cmd.ForeColor = System.Drawing.SystemColors.WindowText;
            this.btn10cmd.Location = new System.Drawing.Point(208, 331);
            this.btn10cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn10cmd.MaxLength = 256;
            this.btn10cmd.Multiline = true;
            this.btn10cmd.Name = "btn10cmd";
            this.btn10cmd.ReadOnly = true;
            this.btn10cmd.Size = new System.Drawing.Size(249, 24);
            this.btn10cmd.TabIndex = 80;
            this.btn10cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // txtButton8
            // 
            this.txtButton8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton8.Location = new System.Drawing.Point(95, 269);
            this.txtButton8.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton8.MaxLength = 16;
            this.txtButton8.Name = "txtButton8";
            this.txtButton8.Size = new System.Drawing.Size(98, 21);
            this.txtButton8.TabIndex = 75;
            this.txtButton8.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton6
            // 
            this.txtButton6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton6.Location = new System.Drawing.Point(95, 205);
            this.txtButton6.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton6.MaxLength = 16;
            this.txtButton6.Name = "txtButton6";
            this.txtButton6.Size = new System.Drawing.Size(98, 21);
            this.txtButton6.TabIndex = 77;
            this.txtButton6.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton4
            // 
            this.txtButton4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton4.Location = new System.Drawing.Point(95, 141);
            this.txtButton4.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton4.MaxLength = 16;
            this.txtButton4.Name = "txtButton4";
            this.txtButton4.Size = new System.Drawing.Size(98, 21);
            this.txtButton4.TabIndex = 75;
            this.txtButton4.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton7
            // 
            this.txtButton7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton7.Location = new System.Drawing.Point(95, 237);
            this.txtButton7.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton7.MaxLength = 16;
            this.txtButton7.Name = "txtButton7";
            this.txtButton7.Size = new System.Drawing.Size(98, 21);
            this.txtButton7.TabIndex = 76;
            this.txtButton7.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton2
            // 
            this.txtButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton2.Location = new System.Drawing.Point(95, 77);
            this.txtButton2.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton2.MaxLength = 16;
            this.txtButton2.Name = "txtButton2";
            this.txtButton2.Size = new System.Drawing.Size(98, 21);
            this.txtButton2.TabIndex = 77;
            // 
            // txtButton5
            // 
            this.txtButton5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton5.Location = new System.Drawing.Point(95, 173);
            this.txtButton5.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton5.MaxLength = 16;
            this.txtButton5.Name = "txtButton5";
            this.txtButton5.Size = new System.Drawing.Size(98, 21);
            this.txtButton5.TabIndex = 74;
            this.txtButton5.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // txtButton3
            // 
            this.txtButton3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton3.Location = new System.Drawing.Point(95, 109);
            this.txtButton3.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton3.MaxLength = 16;
            this.txtButton3.Name = "txtButton3";
            this.txtButton3.Size = new System.Drawing.Size(98, 21);
            this.txtButton3.TabIndex = 76;
            this.txtButton3.TextChanged += new System.EventHandler(this.txtButton_TextChanged);
            // 
            // lblButton8
            // 
            this.lblButton8.AutoSize = true;
            this.lblButton8.Image = null;
            this.lblButton8.Location = new System.Drawing.Point(23, 273);
            this.lblButton8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton8.Name = "lblButton8";
            this.lblButton8.Size = new System.Drawing.Size(47, 13);
            this.lblButton8.TabIndex = 73;
            this.lblButton8.Text = "Button 8";
            // 
            // txtButton1
            // 
            this.txtButton1.BackColor = System.Drawing.SystemColors.Window;
            this.txtButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtButton1.Location = new System.Drawing.Point(95, 45);
            this.txtButton1.Margin = new System.Windows.Forms.Padding(4);
            this.txtButton1.MaxLength = 16;
            this.txtButton1.Name = "txtButton1";
            this.txtButton1.Size = new System.Drawing.Size(98, 21);
            this.txtButton1.TabIndex = 74;
            // 
            // btn7cmd
            // 
            this.btn7cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn7cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7cmd.Location = new System.Drawing.Point(208, 235);
            this.btn7cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn7cmd.MaxLength = 256;
            this.btn7cmd.Multiline = true;
            this.btn7cmd.Name = "btn7cmd";
            this.btn7cmd.Size = new System.Drawing.Size(249, 24);
            this.btn7cmd.TabIndex = 70;
            this.btn7cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // lblButton4
            // 
            this.lblButton4.AutoSize = true;
            this.lblButton4.Image = null;
            this.lblButton4.Location = new System.Drawing.Point(23, 145);
            this.lblButton4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton4.Name = "lblButton4";
            this.lblButton4.Size = new System.Drawing.Size(47, 13);
            this.lblButton4.TabIndex = 73;
            this.lblButton4.Text = "Button 4";
            // 
            // lblButton7
            // 
            this.lblButton7.AutoSize = true;
            this.lblButton7.Image = null;
            this.lblButton7.Location = new System.Drawing.Point(23, 241);
            this.lblButton7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton7.Name = "lblButton7";
            this.lblButton7.Size = new System.Drawing.Size(47, 13);
            this.lblButton7.TabIndex = 71;
            this.lblButton7.Text = "Button 7";
            // 
            // btn3cmd
            // 
            this.btn3cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn3cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3cmd.Location = new System.Drawing.Point(208, 107);
            this.btn3cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn3cmd.MaxLength = 256;
            this.btn3cmd.Multiline = true;
            this.btn3cmd.Name = "btn3cmd";
            this.btn3cmd.Size = new System.Drawing.Size(249, 24);
            this.btn3cmd.TabIndex = 70;
            this.btn3cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // btn8cmd
            // 
            this.btn8cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn8cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8cmd.Location = new System.Drawing.Point(208, 267);
            this.btn8cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn8cmd.MaxLength = 256;
            this.btn8cmd.Multiline = true;
            this.btn8cmd.Name = "btn8cmd";
            this.btn8cmd.Size = new System.Drawing.Size(249, 24);
            this.btn8cmd.TabIndex = 72;
            this.btn8cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // lblButton3
            // 
            this.lblButton3.AutoSize = true;
            this.lblButton3.Image = null;
            this.lblButton3.Location = new System.Drawing.Point(23, 113);
            this.lblButton3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton3.Name = "lblButton3";
            this.lblButton3.Size = new System.Drawing.Size(47, 13);
            this.lblButton3.TabIndex = 71;
            this.lblButton3.Text = "Button 3";
            // 
            // lblButton6
            // 
            this.lblButton6.AutoSize = true;
            this.lblButton6.Image = null;
            this.lblButton6.Location = new System.Drawing.Point(23, 209);
            this.lblButton6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton6.Name = "lblButton6";
            this.lblButton6.Size = new System.Drawing.Size(47, 13);
            this.lblButton6.TabIndex = 69;
            this.lblButton6.Text = "Button 6";
            // 
            // btn4cmd
            // 
            this.btn4cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn4cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4cmd.Location = new System.Drawing.Point(208, 139);
            this.btn4cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn4cmd.MaxLength = 256;
            this.btn4cmd.Multiline = true;
            this.btn4cmd.Name = "btn4cmd";
            this.btn4cmd.Size = new System.Drawing.Size(249, 24);
            this.btn4cmd.TabIndex = 72;
            this.btn4cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // btn5cmd
            // 
            this.btn5cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn5cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5cmd.Location = new System.Drawing.Point(208, 171);
            this.btn5cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn5cmd.MaxLength = 256;
            this.btn5cmd.Multiline = true;
            this.btn5cmd.Name = "btn5cmd";
            this.btn5cmd.Size = new System.Drawing.Size(249, 24);
            this.btn5cmd.TabIndex = 66;
            this.btn5cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // lblButton2
            // 
            this.lblButton2.AutoSize = true;
            this.lblButton2.Image = null;
            this.lblButton2.Location = new System.Drawing.Point(23, 81);
            this.lblButton2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton2.Name = "lblButton2";
            this.lblButton2.Size = new System.Drawing.Size(47, 13);
            this.lblButton2.TabIndex = 69;
            this.lblButton2.Text = "Button 2";
            // 
            // lblButton5
            // 
            this.lblButton5.AutoSize = true;
            this.lblButton5.Image = null;
            this.lblButton5.Location = new System.Drawing.Point(23, 177);
            this.lblButton5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton5.Name = "lblButton5";
            this.lblButton5.Size = new System.Drawing.Size(47, 13);
            this.lblButton5.TabIndex = 67;
            this.lblButton5.Text = "Button 5";
            // 
            // btn6cmd
            // 
            this.btn6cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn6cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6cmd.Location = new System.Drawing.Point(208, 203);
            this.btn6cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn6cmd.MaxLength = 256;
            this.btn6cmd.Multiline = true;
            this.btn6cmd.Name = "btn6cmd";
            this.btn6cmd.Size = new System.Drawing.Size(249, 24);
            this.btn6cmd.TabIndex = 68;
            this.btn6cmd.TextChanged += new System.EventHandler(this.btncmd_TextChanged);
            // 
            // lblButton1
            // 
            this.lblButton1.AutoSize = true;
            this.lblButton1.Image = null;
            this.lblButton1.Location = new System.Drawing.Point(23, 49);
            this.lblButton1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblButton1.Name = "lblButton1";
            this.lblButton1.Size = new System.Drawing.Size(47, 13);
            this.lblButton1.TabIndex = 67;
            this.lblButton1.Text = "Button 1";
            // 
            // btn1cmd
            // 
            this.btn1cmd.BackColor = System.Drawing.Color.Azure;
            this.btn1cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn1cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1cmd.ForeColor = System.Drawing.SystemColors.WindowText;
            this.btn1cmd.Location = new System.Drawing.Point(208, 43);
            this.btn1cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn1cmd.MaxLength = 256;
            this.btn1cmd.Multiline = true;
            this.btn1cmd.Name = "btn1cmd";
            this.btn1cmd.ReadOnly = true;
            this.btn1cmd.Size = new System.Drawing.Size(249, 24);
            this.btn1cmd.TabIndex = 68;
            // 
            // btn2cmd
            // 
            this.btn2cmd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.btn2cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2cmd.Location = new System.Drawing.Point(208, 75);
            this.btn2cmd.Margin = new System.Windows.Forms.Padding(4);
            this.btn2cmd.MaxLength = 256;
            this.btn2cmd.Multiline = true;
            this.btn2cmd.Name = "btn2cmd";
            this.btn2cmd.Size = new System.Drawing.Size(249, 24);
            this.btn2cmd.TabIndex = 68;
            // 
            // btnCancel
            // 
            this.btnCancel.Image = null;
            this.btnCancel.Location = new System.Drawing.Point(272, 377);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 29);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Image = null;
            this.btnOK.Location = new System.Drawing.Point(122, 377);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 29);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // ButtonSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(478, 425);
            this.Controls.Add(this.lblBtnText);
            this.Controls.Add(this.lblBtnName);
            this.Controls.Add(this.txtButton10);
            this.Controls.Add(this.txtButton9);
            this.Controls.Add(this.lblButton10);
            this.Controls.Add(this.btn9cmd);
            this.Controls.Add(this.lblButton9);
            this.Controls.Add(this.btn10cmd);
            this.Controls.Add(this.txtButton8);
            this.Controls.Add(this.txtButton6);
            this.Controls.Add(this.txtButton4);
            this.Controls.Add(this.txtButton7);
            this.Controls.Add(this.txtButton2);
            this.Controls.Add(this.txtButton5);
            this.Controls.Add(this.txtButton3);
            this.Controls.Add(this.lblButton8);
            this.Controls.Add(this.txtButton1);
            this.Controls.Add(this.btn7cmd);
            this.Controls.Add(this.lblButton4);
            this.Controls.Add(this.lblButton7);
            this.Controls.Add(this.btn3cmd);
            this.Controls.Add(this.btn8cmd);
            this.Controls.Add(this.lblButton3);
            this.Controls.Add(this.lblButton6);
            this.Controls.Add(this.btn4cmd);
            this.Controls.Add(this.btn5cmd);
            this.Controls.Add(this.lblButton2);
            this.Controls.Add(this.lblButton5);
            this.Controls.Add(this.btn6cmd);
            this.Controls.Add(this.lblButton1);
            this.Controls.Add(this.btn1cmd);
            this.Controls.Add(this.btn2cmd);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(494, 463);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(494, 463);
            this.Name = "ButtonSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Telnet Button Editor";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.ButtonSetup_Closing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Constructor/Destructor

        public ButtonSetup(ClusterForm form)
        {
            InitializeComponent();
            int dpi = (int)this.CreateGraphics().DpiX;

            if (dpi > 96)
            {
                string font_name = this.Font.Name;
                System.Drawing.Font new_font = new System.Drawing.Font(font_name, 6.5f);
                this.Font = new_font;
            }

            ParentForm = form;
            GetButtons();

            this.Focus();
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

        public void GetButtons()
        {
            try
            {
                ArrayList a = DB.GetVars("DXClusterOptions");
                a.Sort();

                foreach (string s in a)
                {
                    string[] vals = s.Split(new char[] { '/' }, 2);
                    string name = vals[0];
                    string val = vals[1];

                    if (s.StartsWith("btn1txt"))
                    {
                        txtButton1.Text = val;
                    }
                    else if (s.StartsWith("btn2txt"))
                    {
                        txtButton2.Text = val;
                    }
                    else if (s.StartsWith("btn3txt"))
                    {
                        txtButton3.Text = val;
                    }
                    else if (s.StartsWith("btn4txt"))
                    {
                        txtButton4.Text = val;
                    }
                    else if (s.StartsWith("btn5txt"))
                    {
                        txtButton5.Text = val;
                    }
                    else if (s.StartsWith("btn6txt"))
                    {
                        txtButton6.Text = val;
                    }
                    else if (s.StartsWith("btn7txt"))
                    {
                        txtButton7.Text = val;
                    }
                    else if (s.StartsWith("btn8txt"))
                    {
                        txtButton8.Text = val;
                    }
                    else if (s.StartsWith("btn9txt"))
                    {
                        txtButton9.Text = val;
                    }
                    else if (s.StartsWith("btn10txt"))
                    {
                        txtButton10.Text = val;
                    }
                    else if (s.StartsWith("btn1cmd"))
                    {
                        btn1cmd.Text = val;
                    }
                    else if (s.StartsWith("btn2cmd"))
                    {
                        btn2cmd.Text = val;
                    }
                    else if (s.StartsWith("btn3cmd"))
                    {
                        btn3cmd.Text = val;
                    }
                    else if (s.StartsWith("btn4cmd"))
                    {
                        btn4cmd.Text = val;
                    }
                    else if (s.StartsWith("btn5cmd"))
                    {
                        btn5cmd.Text = val;
                    }
                    else if (s.StartsWith("btn6cmd"))
                    {
                        btn6cmd.Text = val;
                    }
                    else if (s.StartsWith("btn7cmd"))
                    {
                        btn7cmd.Text = val;
                    }
                    else if (s.StartsWith("btn8cmd"))
                    {
                        btn8cmd.Text = val;
                    }
                    else if (s.StartsWith("btn9cmd"))
                    {
                        btn9cmd.Text = val;
                    }
                    else if (s.StartsWith("btn10cmd"))
                    {
                        btn10cmd.Text = val;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        public void SaveButtons()
        {
            try
            {
                ArrayList a = new ArrayList();

                a.Add("btn1txt/" + txtButton1.Text);
                a.Add("btn2txt/" + txtButton2.Text);
                a.Add("btn3txt/" + txtButton3.Text);
                a.Add("btn4txt/" + txtButton4.Text);
                a.Add("btn5txt/" + txtButton5.Text);
                a.Add("btn6txt/" + txtButton6.Text);
                a.Add("btn7txt/" + txtButton7.Text);
                a.Add("btn8txt/" + txtButton8.Text);
                a.Add("btn9txt/" + txtButton9.Text);
                a.Add("btn10txt/" + txtButton10.Text);
                a.Add("btn1cmd/" + btn1cmd.Text);
                a.Add("btn2cmd/" + btn2cmd.Text);
                a.Add("btn3cmd/" + btn3cmd.Text);
                a.Add("btn4cmd/" + btn4cmd.Text);
                a.Add("btn5cmd/" + btn5cmd.Text);
                a.Add("btn6cmd/" + btn6cmd.Text);
                a.Add("btn7cmd/" + btn7cmd.Text);
                a.Add("btn8cmd/" + btn8cmd.Text);
                a.Add("btn9cmd/" + btn9cmd.Text);
                a.Add("btn10cmd/" + btn10cmd.Text);

                DB.SaveVars("DXClusterOptions", ref a);		    // save the values to the DB
                DB.Update();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in DXCluster SaveOptions function!\n" + ex.ToString());
            }
        }

        #region Event Handlers

        void ButtonSetup_Closing(object sender, CancelEventArgs e)
        {
            SaveButtons();
            this.Hide();
            e.Cancel = true;
            ParentForm.Focus();
        }

        private void txtButton_TextChanged(object sender, EventArgs e)
        {
            if (((TextBoxTS)sender).Text.Contains("/n"))
            ParentForm.UpdateButtons();
        }

        private void btncmd_TextChanged(object sender, EventArgs e)
        {
            if (((TextBoxTS)sender).Text.Contains("/n"))
            ParentForm.UpdateButtons();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                ParentForm.UpdateButtons();
                this.Close();
            }
            catch (Exception ex)
            {
                Debug.Write(ex.ToString());
            }
        }

        #endregion

    }
}
