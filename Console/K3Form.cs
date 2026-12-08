//=================================================================
// K3Form.cs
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
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace NaP3
{
    /// <summary>
    /// Summary description for K3Form.
    /// </summary>
    public class K3Form : Form
    {
        #region Variable Declaration

        private Console console;
        private CWEdit CWEdit;
        private Thread data_thread;
        private bool shift_down = false;
        private bool control_down = false;
        private bool alt_down = false;
        private Regex regex = new Regex("[\u0004\\-.,'/(=?+%*!_~<>@A-Z0-9 ]");  // F5VNB: no : or ) in K3 KY command
        public string[] cw_string;

        private ContextMenuStrip cmenuRX;
        private ToolStripMenuItem cmnuRXFont;
        private ToolStripMenuItem cmnuBackground;
        private ToolStripMenuItem cmnuRXClear;
        private FontDialog fontDialogRX;
        private ColorDialog colorDialogBG;
        private SplitContainer splitContainer1;
        private TextBoxTS txtRX;
        private ContextMenuStrip cmenuTX;
        private ToolStripMenuItem cmnuTXFont;
        private ToolStripMenuItem cmnuTXBackground;
        private ToolStripMenuItem cmuTXClear;
        private FontDialog fontDialogTX;
        private ColorDialog colorDialogTXBG;
        private TextBoxTS txtTX;
        private ToolTip toolTip1;
        private IContainer components = null;

        #endregion

        #region Constructor and Destructor

        public K3Form(Console c)
        {
            console = c;
            InitializeComponent();
            cw_string = new string[12];

            for (int i = 0; i < 12; i++)
                cw_string[i] = "";

            CWEdit = new CWEdit(this);
            for (int i = 0; i < 12; i++)
                this.cw_string[i] = this.CWEdit.cw_string[i].Text;
            Common.RestoreForm(this, "K3Form", true);

            ClearText();

            RX_Text = new char[128];
            data_thread = new Thread(new ThreadStart(DataText));
            data_thread.Name = "Data Text Thread";
            data_thread.Priority = ThreadPriority.Normal;
            data_thread.IsBackground = true;
            data_thread.Start();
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(K3Form));
            this.cmenuRX = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmnuRXFont = new System.Windows.Forms.ToolStripMenuItem();
            this.cmnuBackground = new System.Windows.Forms.ToolStripMenuItem();
            this.cmnuRXClear = new System.Windows.Forms.ToolStripMenuItem();
            this.fontDialogRX = new System.Windows.Forms.FontDialog();
            this.colorDialogBG = new System.Windows.Forms.ColorDialog();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtRX = new System.Windows.Forms.TextBoxTS();
            this.txtTX = new System.Windows.Forms.TextBoxTS();
            this.cmenuTX = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmnuTXFont = new System.Windows.Forms.ToolStripMenuItem();
            this.cmnuTXBackground = new System.Windows.Forms.ToolStripMenuItem();
            this.cmuTXClear = new System.Windows.Forms.ToolStripMenuItem();
            this.fontDialogTX = new System.Windows.Forms.FontDialog();
            this.colorDialogTXBG = new System.Windows.Forms.ColorDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.cmenuRX.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.cmenuTX.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmenuRX
            // 
            this.cmenuRX.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmnuRXFont,
            this.cmnuBackground,
            this.cmnuRXClear});
            this.cmenuRX.Name = "cmenuRX";
            this.cmenuRX.Size = new System.Drawing.Size(158, 70);
            // 
            // cmnuRXFont
            // 
            this.cmnuRXFont.Name = "cmnuRXFont";
            this.cmnuRXFont.Size = new System.Drawing.Size(157, 22);
            this.cmnuRXFont.Text = "RX Font, Colour";
            this.cmnuRXFont.Click += new System.EventHandler(this.cmnuRXFont_Click);
            // 
            // cmnuBackground
            // 
            this.cmnuBackground.Name = "cmnuBackground";
            this.cmnuBackground.Size = new System.Drawing.Size(157, 22);
            this.cmnuBackground.Text = "RX Background";
            this.cmnuBackground.Click += new System.EventHandler(this.cmnuBackground_Click);
            // 
            // cmnuRXClear
            // 
            this.cmnuRXClear.Name = "cmnuRXClear";
            this.cmnuRXClear.Size = new System.Drawing.Size(157, 22);
            this.cmnuRXClear.Text = "RX Clear";
            this.cmnuRXClear.Click += new System.EventHandler(this.cmnuRXClear_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txtRX);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.txtTX);
            this.splitContainer1.Size = new System.Drawing.Size(674, 126);
            this.splitContainer1.SplitterDistance = 60;
            this.splitContainer1.TabIndex = 3;
            // 
            // txtRX
            // 
            this.txtRX.ContextMenuStrip = this.cmenuRX;
            this.txtRX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRX.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRX.ForeColor = System.Drawing.Color.Green;
            this.txtRX.Location = new System.Drawing.Point(0, 0);
            this.txtRX.MaxLength = 3200;
            this.txtRX.MinimumSize = new System.Drawing.Size(675, 60);
            this.txtRX.Multiline = true;
            this.txtRX.Name = "txtRX";
            this.txtRX.Size = new System.Drawing.Size(675, 60);
            this.txtRX.TabIndex = 3;
            this.txtRX.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtRX_MouseDown);
            // 
            // txtTX
            // 
            this.txtTX.BackColor = System.Drawing.Color.Azure;
            this.txtTX.ContextMenuStrip = this.cmenuTX;
            this.txtTX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTX.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTX.ForeColor = System.Drawing.Color.IndianRed;
            this.txtTX.Location = new System.Drawing.Point(0, 0);
            this.txtTX.MaxLength = 3200;
            this.txtTX.MinimumSize = new System.Drawing.Size(675, 60);
            this.txtTX.Multiline = true;
            this.txtTX.Name = "txtTX";
            this.txtTX.Size = new System.Drawing.Size(675, 62);
            this.txtTX.TabIndex = 4;
            // 
            // cmenuTX
            // 
            this.cmenuTX.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmnuTXFont,
            this.cmnuTXBackground,
            this.cmuTXClear});
            this.cmenuTX.Name = "cmenuTX";
            this.cmenuTX.Size = new System.Drawing.Size(158, 70);
            // 
            // cmnuTXFont
            // 
            this.cmnuTXFont.Name = "cmnuTXFont";
            this.cmnuTXFont.Size = new System.Drawing.Size(157, 22);
            this.cmnuTXFont.Text = "TX Font, Colour";
            this.cmnuTXFont.Click += new System.EventHandler(this.cmnuTXFont_Click);
            // 
            // cmnuTXBackground
            // 
            this.cmnuTXBackground.Name = "cmnuTXBackground";
            this.cmnuTXBackground.Size = new System.Drawing.Size(157, 22);
            this.cmnuTXBackground.Text = "TX Background";
            this.cmnuTXBackground.Click += new System.EventHandler(this.cmnuTXBackground_Click);
            // 
            // cmuTXClear
            // 
            this.cmuTXClear.Name = "cmuTXClear";
            this.cmuTXClear.Size = new System.Drawing.Size(157, 22);
            this.cmuTXClear.Text = "TX Clear";
            this.cmuTXClear.Click += new System.EventHandler(this.cmnuTXClear_Click);
            // 
            // K3Form
            // 
            this.ClientSize = new System.Drawing.Size(674, 126);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(690, 162);
            this.Name = "K3Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "K3 Data";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.K3Form_Closing);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.K3Form_KeyPress);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.K3Form_KeyDown);
            this.cmenuRX.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.cmenuTX.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        #region Properties

        #endregion

        #region Misc Routines

        public char[] RX_Text;
        public string TX_Text = String.Empty;
        private void DataText()
        {
            if (console.initializing)
                return;
            while (console.data_run)
            {
                if (RX_Text != null)
                {
                    int tx_buflen = RX_Text[0] - '0'; // chars in tx buffer
                    int rx_buflen = (RX_Text[2] - '0') + (RX_Text[1] - '0') * 10;

                    if (tx_buflen == 0 && rx_buflen > 0) // finished sending, characters received
                    {
                        for (int i = 3; i < RX_Text.Length; i++) // one char at a time
                        {
                            if ((int)RX_Text[i] < 32)
                                this.console.textBox1.Text = "!";
                            this.RXText(RX_Text[i]);
                        }
                    }
                    RX_Text = null;
                }
                else if (TX_Text != String.Empty) // chars ready and in tx
                {
                    foreach (char c in TX_Text)
                    {
                        this.TXText(c.ToString());
                        this.console.TXdata(c.ToString());
                    }
                    TX_Text = String.Empty;
                }

                Thread.Sleep(10);
            }
        }

        public void RXText(char rxtext)
        {
            try
            {
                if (this.txtRX.Text.Length > this.txtRX.MaxLength && this.txtRX.GetFirstCharIndexFromLine(1) > 0)
                    this.txtRX.Text = this.txtRX.Text.Substring(this.txtRX.GetFirstCharIndexFromLine(1));

                this.txtRX.AppendText(rxtext.ToString());

                if (this.txtRX.Text.Length - rxtext.ToString().Length + 2 >= 0)
                {
                    this.txtRX.SelectionStart = this.txtRX.Text.Length - rxtext.ToString().Length + 2;
                    this.txtRX.ScrollToCaret();
                }
            }
            catch (Exception)
            {
                //txtRX.Dispose();
            }
        }

        public void TXText(string txtext)
        {
            try
            {
                if (this.txtTX.Text.Length > this.txtTX.MaxLength && this.txtTX.GetFirstCharIndexFromLine(1) > 0)
                    this.txtTX.Text = this.txtTX.Text.Substring(this.txtTX.GetFirstCharIndexFromLine(1));

                this.txtTX.AppendText(txtext.ToString());

                if (this.txtTX.Text.Length - txtext.ToString().Length + 2 >= 0)
                {
                    this.txtTX.SelectionStart = this.txtTX.Text.Length - txtext.ToString().Length + 2;
                    this.txtTX.ScrollToCaret();
                }
            }
            catch (Exception)
            {
                txtTX.Dispose();
            }
        }

        public void SendCW(string didah)
        {
            if (didah.Contains("$"))
                didah = didah.Replace("$", their_call);

            TX_Text = didah;
        }

        public void ClearText()
        {
            txtRX.Clear();
            txtTX.Clear();
            txtTX.Focus();
        }

        #endregion

        #region Event Handlers

        private void K3Form_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (CWEdit != null)
            {
                CWEdit.Hide();
                Common.SaveForm(CWEdit, "CWEdit");
            }
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "K3Form");
            console.data_run = false;
            console.DataIn(console.data_run);
        }

        private void cmnuRXFont_Click(object sender, EventArgs e)
        {
            FontDialog fontDialogRX = new FontDialog();
            fontDialogRX.ShowColor = true;

            fontDialogRX.Font = txtRX.Font;
            fontDialogRX.Color = txtRX.ForeColor;

            if (fontDialogRX.ShowDialog(this) == DialogResult.OK &&
            (fontDialogRX.Font != txtRX.Font || fontDialogRX.Color != txtRX.ForeColor))
            {
                txtRX.Font = fontDialogRX.Font;
                txtRX.ForeColor = fontDialogRX.Color;
            }
            txtRX.Font = fontDialogRX.Font;
        }

        private void cmnuBackground_Click(object sender, EventArgs e)
        {
            colorDialogBG.Color = txtRX.BackColor;

            if (colorDialogBG.ShowDialog(this) == DialogResult.OK &&
            colorDialogBG.Color != txtRX.BackColor)
                txtRX.BackColor = colorDialogBG.Color;
        }

        private void cmnuRXClear_Click(object sender, EventArgs e)
        {
            txtRX.Clear();
            txtRX.Focus();
        }

        private void cmnuTXFont_Click(object sender, EventArgs e)
        {
            FontDialog fontDialogTX = new FontDialog();
            fontDialogTX.ShowColor = true;

            fontDialogTX.Font = txtTX.Font;

            if (fontDialogTX.ShowDialog(this) == DialogResult.OK &&
            (fontDialogTX.Font != txtTX.Font || fontDialogTX.Color != txtTX.ForeColor))
            {
                txtTX.Font = fontDialogTX.Font;
                txtTX.ForeColor = fontDialogTX.Color;
            }
            txtTX.Font = fontDialogTX.Font;
        }

        private void cmnuTXBackground_Click(object sender, EventArgs e)
        {
            colorDialogTXBG.Color = txtTX.BackColor;

            if (colorDialogTXBG.ShowDialog(this) == DialogResult.OK &&
            colorDialogTXBG.Color != txtTX.BackColor)
                txtTX.BackColor = colorDialogTXBG.Color;
        }

        private void cmnuTXClear_Click(object sender, EventArgs e)
        {
            txtTX.Clear();
            txtTX.Focus();
        }

        private string their_call = "";
        void txtRX_MouseDown(object sender, MouseEventArgs e)
        {
            if (!(sender is TextBoxTS)) return;
            var targetTextBox = sender as TextBoxTS;
            if (targetTextBox.TextLength < 1) return;

            var currentTextIndex = targetTextBox.GetCharIndexFromPosition(e.Location);

            var wordRegex = new Regex(@"(\w+)");
            var words = wordRegex.Matches(targetTextBox.Text);
            if (words.Count < 1) return;

            var currentWord = string.Empty;
            for (var i = words.Count - 1; i >= 0; i--)
            {
                if (words[i].Index <= currentTextIndex)
                {
                    currentWord = words[i].Value;
                    break;
                }
            }
            if (currentWord == string.Empty) return;
            their_call = currentWord;
            toolTip1.SetToolTip(targetTextBox, currentWord);
        }

        const char EOT = '\u0004';
        const char RX = '\u0012'; // Receive -ASCII DC2
        const char TX = '\u0014'; // Transmit - ASCII DC4
        private string keyString = String.Empty;
        void K3Form_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == RX)
            {
                this.console.DoTX(false);
                e.Handled = true;
            }
            else if (e.KeyChar == TX)
            {
                this.console.DoTX(true);
                e.Handled = true;
            }
            else
            {
                keyString = e.KeyChar.ToString().ToUpper();
                if (!this.regex.IsMatch(keyString))
                    e.Handled = true;
                else
                {
                    this.TX_Text = keyString;
                    e.Handled = true;
                }
            }
        }

        void K3Form_KeyDown(object sender, KeyEventArgs e)
        {
            int test = (int)e.KeyCode;

            if (e.Shift == true && !shift_down)
                shift_down = true;

            if (e.Control == true && !this.control_down)
                this.control_down = true;

            if (e.Alt == true && !this.alt_down)
                this.alt_down = true;

            if (control_down && e.KeyCode == Keys.M)
            {
                if (CWEdit == null || CWEdit.IsDisposed)
                {
                    CWEdit = new CWEdit(this);
                    CWEdit.StartPosition = FormStartPosition.CenterParent;
                }
                CWEdit.Show();
                CWEdit.Focus();
                control_down = false;
            }

            if ((int)e.KeyCode > 111 && (int)e.KeyCode < 124)
                SendCW(cw_string[(int)e.KeyCode - 112]);

            if (control_down && alt_down)
            {
                control_down = false;
                alt_down = false;
                their_call = string.Empty;
            }
            shift_down = false;
            control_down = false;
            alt_down = false;
        }

        #endregion

    }

}
