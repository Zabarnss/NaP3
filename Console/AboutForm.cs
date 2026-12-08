//=================================================================
// AboutForm.cs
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
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NaP3
{
    public partial class AboutForm : Form
    {
        #region Variable Declaration

        Console console;

        private System.Windows.Forms.LabelTS lblHackIsBy;
        private System.ComponentModel.IContainer components = null;

        #endregion

        #region Constructor and Destructor

        public AboutForm(Console c)
        {
            console = c;
            InitializeComponent();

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            this.lblHackIsBy = new System.Windows.Forms.LabelTS();
            this.SuspendLayout();
            // 
            // lblHackIsBy
            // 
            this.lblHackIsBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHackIsBy.Image = null;
            this.lblHackIsBy.Location = new System.Drawing.Point(12, 9);
            this.lblHackIsBy.Name = "lblHackIsBy";
            this.lblHackIsBy.Size = new System.Drawing.Size(393, 132);
            this.lblHackIsBy.TabIndex = 2;
            this.lblHackIsBy.Text = resources.GetString("lblHackIsBy.Text");
            this.lblHackIsBy.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AboutForm
            // 
            this.ClientSize = new System.Drawing.Size(409, 150);
            this.Controls.Add(this.lblHackIsBy);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AboutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About NaP3";
            this.ResumeLayout(false);

        }

        #endregion
    }
}
