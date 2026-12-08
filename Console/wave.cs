//=================================================================
// wave.cs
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
using System.Diagnostics;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Media;

namespace NaP3
{
    public class WaveControl : System.Windows.Forms.Form
    {
        #region Variable Declaration

        private Console console;
        private ArrayList file_list;
        private SoundPlayer snd;
        public bool isPlaying = false;
        private string waveDataPath = "";

        private IContainer components;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.CheckBoxTS checkBoxPlay;
        private System.Windows.Forms.GroupBoxTS grpRecord;
        private System.Windows.Forms.CheckBoxTS chkIQRecord;
        private System.Windows.Forms.GroupBoxTS grpPlayback;
        private System.Windows.Forms.ButtonTS btnStop;
        private System.Windows.Forms.CheckBoxTS checkBoxPause;
        private System.Windows.Forms.ButtonTS btnPrevious;
        private System.Windows.Forms.ButtonTS btnNext;
        private System.Windows.Forms.ListBox lstPlaylist;
        private System.Windows.Forms.ButtonTS btnAdd;
        private System.Windows.Forms.ButtonTS btnRemove;
        private System.Windows.Forms.CheckBoxTS checkBoxRandom;
        private System.Windows.Forms.GroupBox grpPlaylist;
        private System.Windows.Forms.LabelTS lblCurrentlyPlaying;
        private System.Windows.Forms.CheckBoxTS checkBoxLoop;
        private System.Windows.Forms.MainMenu mainMenu1;
        private System.Windows.Forms.CheckBoxTS chkQuickRec;
        private System.Windows.Forms.GroupBoxTS grpAudio;
        private System.Windows.Forms.LabelTS lblSampleRate;
        private System.Windows.Forms.ComboBoxTS comboSampleRate;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ButtonTS btnPlayStop;
        private System.Windows.Forms.Timer timer_wave;
        private OpenFileDialog openFileDialog2;
        private System.Windows.Forms.RichTextBox richTextBoxCurrentFile;

        #endregion

        #region Constructor and Destructor

        public WaveControl(Console c)
        {
            InitializeComponent();
            console = c;
            waveDataPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\NaP3 Recordings\\";
            if (!Directory.Exists(waveDataPath))
                Directory.CreateDirectory(waveDataPath);     // create new wave data dir
            openFileDialog1.InitialDirectory = waveDataPath;
            openFileDialog2.InitialDirectory = waveDataPath;

            file_list = new ArrayList();
            currently_playing = -1;
            this.ActiveControl = btnAdd;
            comboSampleRate.Text = "12000";
            Common.RestoreForm(this, "WaveOptions", false);
        }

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WaveControl));
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.grpPlaylist = new System.Windows.Forms.GroupBox();
            this.checkBoxRandom = new System.Windows.Forms.CheckBoxTS();
            this.checkBoxLoop = new System.Windows.Forms.CheckBoxTS();
            this.btnAdd = new System.Windows.Forms.ButtonTS();
            this.lstPlaylist = new System.Windows.Forms.ListBox();
            this.btnRemove = new System.Windows.Forms.ButtonTS();
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.comboSampleRate = new System.Windows.Forms.ComboBoxTS();
            this.chkQuickRec = new System.Windows.Forms.CheckBoxTS();
            this.chkIQRecord = new System.Windows.Forms.CheckBoxTS();
            this.checkBoxPlay = new System.Windows.Forms.CheckBoxTS();
            this.timer_wave = new System.Windows.Forms.Timer(this.components);
            this.grpAudio = new System.Windows.Forms.GroupBoxTS();
            this.btnPlayStop = new System.Windows.Forms.ButtonTS();
            this.lblSampleRate = new System.Windows.Forms.LabelTS();
            this.grpRecord = new System.Windows.Forms.GroupBoxTS();
            this.grpPlayback = new System.Windows.Forms.GroupBoxTS();
            this.richTextBoxCurrentFile = new System.Windows.Forms.RichTextBox();
            this.lblCurrentlyPlaying = new System.Windows.Forms.LabelTS();
            this.btnNext = new System.Windows.Forms.ButtonTS();
            this.btnPrevious = new System.Windows.Forms.ButtonTS();
            this.checkBoxPause = new System.Windows.Forms.CheckBoxTS();
            this.btnStop = new System.Windows.Forms.ButtonTS();
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.grpPlaylist.SuspendLayout();
            this.grpAudio.SuspendLayout();
            this.grpRecord.SuspendLayout();
            this.grpPlayback.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "WAV files (*.wav)|*.wav|All files (*.*)|*.*";
            this.openFileDialog1.Multiselect = true;
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // grpPlaylist
            // 
            this.grpPlaylist.Controls.Add(this.checkBoxRandom);
            this.grpPlaylist.Controls.Add(this.checkBoxLoop);
            this.grpPlaylist.Controls.Add(this.btnAdd);
            this.grpPlaylist.Controls.Add(this.lstPlaylist);
            this.grpPlaylist.Controls.Add(this.btnRemove);
            this.grpPlaylist.Location = new System.Drawing.Point(11, 128);
            this.grpPlaylist.Margin = new System.Windows.Forms.Padding(4);
            this.grpPlaylist.Name = "grpPlaylist";
            this.grpPlaylist.Padding = new System.Windows.Forms.Padding(4);
            this.grpPlaylist.Size = new System.Drawing.Size(405, 226);
            this.grpPlaylist.TabIndex = 6;
            this.grpPlaylist.TabStop = false;
            this.grpPlaylist.Text = "Span Playlist";
            // 
            // checkBoxRandom
            // 
            this.checkBoxRandom.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxRandom.Enabled = false;
            this.checkBoxRandom.Image = null;
            this.checkBoxRandom.Location = new System.Drawing.Point(299, 30);
            this.checkBoxRandom.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxRandom.Name = "checkBoxRandom";
            this.checkBoxRandom.Size = new System.Drawing.Size(75, 28);
            this.checkBoxRandom.TabIndex = 13;
            this.checkBoxRandom.Text = "Random";
            this.checkBoxRandom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxRandom.Visible = false;
            this.checkBoxRandom.CheckedChanged += new System.EventHandler(this.checkBoxRandom_CheckedChanged);
            // 
            // checkBoxLoop
            // 
            this.checkBoxLoop.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxLoop.Enabled = false;
            this.checkBoxLoop.Image = null;
            this.checkBoxLoop.Location = new System.Drawing.Point(235, 30);
            this.checkBoxLoop.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxLoop.Name = "checkBoxLoop";
            this.checkBoxLoop.Size = new System.Drawing.Size(53, 28);
            this.checkBoxLoop.TabIndex = 12;
            this.checkBoxLoop.Text = "Loop";
            this.checkBoxLoop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxLoop.CheckedChanged += new System.EventHandler(this.checkBoxLoop_CheckedChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Image = null;
            this.btnAdd.Location = new System.Drawing.Point(32, 30);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(64, 28);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add...";
            this.toolTip1.SetToolTip(this.btnAdd, "Select a span recording for playback.");
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lstPlaylist
            // 
            this.lstPlaylist.Location = new System.Drawing.Point(21, 69);
            this.lstPlaylist.Margin = new System.Windows.Forms.Padding(4);
            this.lstPlaylist.Name = "lstPlaylist";
            this.lstPlaylist.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstPlaylist.Size = new System.Drawing.Size(361, 121);
            this.lstPlaylist.TabIndex = 0;
            this.lstPlaylist.SelectedIndexChanged += new System.EventHandler(this.lstPlaylist_SelectedIndexChanged);
            this.lstPlaylist.DoubleClick += new System.EventHandler(this.lstPlaylist_DoubleClick);
            // 
            // btnRemove
            // 
            this.btnRemove.Enabled = false;
            this.btnRemove.Image = null;
            this.btnRemove.Location = new System.Drawing.Point(107, 30);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(75, 28);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Remove";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // comboSampleRate
            // 
            this.comboSampleRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSampleRate.DropDownWidth = 64;
            this.comboSampleRate.FormattingEnabled = true;
            this.comboSampleRate.Items.AddRange(new object[] {
            "6000",
            "12000",
            "24000",
            "48000",
            "96000",
            "192000"});
            this.comboSampleRate.Location = new System.Drawing.Point(13, 56);
            this.comboSampleRate.Margin = new System.Windows.Forms.Padding(4);
            this.comboSampleRate.Name = "comboSampleRate";
            this.comboSampleRate.Size = new System.Drawing.Size(84, 21);
            this.comboSampleRate.TabIndex = 57;
            this.toolTip1.SetToolTip(this.comboSampleRate, "Audio recording sample rate - lower rates will yield smaller files but\r\nadd laten" +
                    "cy, chopping a little off the beginning and end. .");
            // 
            // chkQuickRec
            // 
            this.chkQuickRec.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkQuickRec.Image = null;
            this.chkQuickRec.Location = new System.Drawing.Point(11, 126);
            this.chkQuickRec.Margin = new System.Windows.Forms.Padding(4);
            this.chkQuickRec.Name = "chkQuickRec";
            this.chkQuickRec.Size = new System.Drawing.Size(96, 30);
            this.chkQuickRec.TabIndex = 54;
            this.chkQuickRec.Text = "Record AF";
            this.chkQuickRec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip1.SetToolTip(this.chkQuickRec, "Records audio from sdr Main rx on left channel,\r\nsdr Sub rx on right channel.");
            this.chkQuickRec.CheckedChanged += new System.EventHandler(this.chkQuickRec_CheckedChanged);
            // 
            // chkIQRecord
            // 
            this.chkIQRecord.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkIQRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIQRecord.Image = null;
            this.chkIQRecord.Location = new System.Drawing.Point(21, 39);
            this.chkIQRecord.Margin = new System.Windows.Forms.Padding(4);
            this.chkIQRecord.Name = "chkIQRecord";
            this.chkIQRecord.Size = new System.Drawing.Size(75, 44);
            this.chkIQRecord.TabIndex = 0;
            this.chkIQRecord.Text = "Record Span";
            this.chkIQRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip1.SetToolTip(this.chkIQRecord, "Records the complete span data for later playback.");
            this.chkIQRecord.CheckedChanged += new System.EventHandler(this.chkIQRecord_CheckedChanged);
            // 
            // checkBoxPlay
            // 
            this.checkBoxPlay.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxPlay.Enabled = false;
            this.checkBoxPlay.Image = null;
            this.checkBoxPlay.Location = new System.Drawing.Point(107, 69);
            this.checkBoxPlay.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxPlay.Name = "checkBoxPlay";
            this.checkBoxPlay.Size = new System.Drawing.Size(53, 28);
            this.checkBoxPlay.TabIndex = 3;
            this.checkBoxPlay.Text = "Play";
            this.checkBoxPlay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip1.SetToolTip(this.checkBoxPlay, "This will play the selected span recording, overriding the rx audio.");
            this.checkBoxPlay.CheckedChanged += new System.EventHandler(this.checkBoxPlay_CheckedChanged);
            // 
            // timer_wave
            // 
            this.timer_wave.Tick += new System.EventHandler(this.timer_wave_Tick);
            // 
            // grpAudio
            // 
            this.grpAudio.Controls.Add(this.btnPlayStop);
            this.grpAudio.Controls.Add(this.comboSampleRate);
            this.grpAudio.Controls.Add(this.lblSampleRate);
            this.grpAudio.Controls.Add(this.chkQuickRec);
            this.grpAudio.Location = new System.Drawing.Point(427, 128);
            this.grpAudio.Margin = new System.Windows.Forms.Padding(4);
            this.grpAudio.Name = "grpAudio";
            this.grpAudio.Padding = new System.Windows.Forms.Padding(4);
            this.grpAudio.Size = new System.Drawing.Size(117, 229);
            this.grpAudio.TabIndex = 56;
            this.grpAudio.TabStop = false;
            this.grpAudio.Text = "RX Audio";
            // 
            // btnPlayStop
            // 
            this.btnPlayStop.BackColor = System.Drawing.Color.Transparent;
            this.btnPlayStop.Image = null;
            this.btnPlayStop.Location = new System.Drawing.Point(10, 176);
            this.btnPlayStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnPlayStop.Name = "btnPlayStop";
            this.btnPlayStop.Size = new System.Drawing.Size(95, 28);
            this.btnPlayStop.TabIndex = 58;
            this.btnPlayStop.Text = "Play AF";
            this.btnPlayStop.UseVisualStyleBackColor = false;
            this.btnPlayStop.Click += new System.EventHandler(this.btnPlayStop_Click);
            // 
            // lblSampleRate
            // 
            this.lblSampleRate.AutoSize = true;
            this.lblSampleRate.Image = null;
            this.lblSampleRate.Location = new System.Drawing.Point(24, 35);
            this.lblSampleRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSampleRate.Name = "lblSampleRate";
            this.lblSampleRate.Size = new System.Drawing.Size(68, 13);
            this.lblSampleRate.TabIndex = 56;
            this.lblSampleRate.Text = "Sample Rate";
            this.lblSampleRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpRecord
            // 
            this.grpRecord.Controls.Add(this.chkIQRecord);
            this.grpRecord.Location = new System.Drawing.Point(427, 10);
            this.grpRecord.Margin = new System.Windows.Forms.Padding(4);
            this.grpRecord.Name = "grpRecord";
            this.grpRecord.Padding = new System.Windows.Forms.Padding(4);
            this.grpRecord.Size = new System.Drawing.Size(117, 108);
            this.grpRecord.TabIndex = 5;
            this.grpRecord.TabStop = false;
            this.grpRecord.Text = "Span Record";
            // 
            // grpPlayback
            // 
            this.grpPlayback.Controls.Add(this.richTextBoxCurrentFile);
            this.grpPlayback.Controls.Add(this.lblCurrentlyPlaying);
            this.grpPlayback.Controls.Add(this.btnNext);
            this.grpPlayback.Controls.Add(this.btnPrevious);
            this.grpPlayback.Controls.Add(this.checkBoxPause);
            this.grpPlayback.Controls.Add(this.btnStop);
            this.grpPlayback.Controls.Add(this.checkBoxPlay);
            this.grpPlayback.Location = new System.Drawing.Point(11, 10);
            this.grpPlayback.Margin = new System.Windows.Forms.Padding(4);
            this.grpPlayback.Name = "grpPlayback";
            this.grpPlayback.Padding = new System.Windows.Forms.Padding(4);
            this.grpPlayback.Size = new System.Drawing.Size(405, 108);
            this.grpPlayback.TabIndex = 4;
            this.grpPlayback.TabStop = false;
            this.grpPlayback.Text = "Span Playback";
            // 
            // richTextBoxCurrentFile
            // 
            this.richTextBoxCurrentFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxCurrentFile.ForeColor = System.Drawing.Color.IndianRed;
            this.richTextBoxCurrentFile.Location = new System.Drawing.Point(77, 27);
            this.richTextBoxCurrentFile.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBoxCurrentFile.Name = "richTextBoxCurrentFile";
            this.richTextBoxCurrentFile.Size = new System.Drawing.Size(311, 24);
            this.richTextBoxCurrentFile.TabIndex = 11;
            this.richTextBoxCurrentFile.Text = "";
            // 
            // lblCurrentlyPlaying
            // 
            this.lblCurrentlyPlaying.Image = null;
            this.lblCurrentlyPlaying.Location = new System.Drawing.Point(11, 26);
            this.lblCurrentlyPlaying.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentlyPlaying.Name = "lblCurrentlyPlaying";
            this.lblCurrentlyPlaying.Size = new System.Drawing.Size(69, 28);
            this.lblCurrentlyPlaying.TabIndex = 10;
            this.lblCurrentlyPlaying.Text = "Playing:";
            this.lblCurrentlyPlaying.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            this.btnNext.Enabled = false;
            this.btnNext.Image = null;
            this.btnNext.Location = new System.Drawing.Point(309, 69);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(53, 28);
            this.btnNext.TabIndex = 8;
            this.btnNext.Text = "Next";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Enabled = false;
            this.btnPrevious.Image = null;
            this.btnPrevious.Location = new System.Drawing.Point(245, 69);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(53, 28);
            this.btnPrevious.TabIndex = 7;
            this.btnPrevious.Text = "Prev";
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // checkBoxPause
            // 
            this.checkBoxPause.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBoxPause.Enabled = false;
            this.checkBoxPause.Image = null;
            this.checkBoxPause.Location = new System.Drawing.Point(171, 69);
            this.checkBoxPause.Margin = new System.Windows.Forms.Padding(4);
            this.checkBoxPause.Name = "checkBoxPause";
            this.checkBoxPause.Size = new System.Drawing.Size(64, 28);
            this.checkBoxPause.TabIndex = 5;
            this.checkBoxPause.Text = "Pause";
            this.checkBoxPause.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxPause.CheckedChanged += new System.EventHandler(this.checkBoxPause_CheckedChanged);
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Image = null;
            this.btnStop.Location = new System.Drawing.Point(43, 69);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(53, 28);
            this.btnStop.TabIndex = 4;
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "WAV files (*.wav)|*.wav|All files (*.*)|*.*";
            this.openFileDialog2.FileName = "openFileDialog2";
            this.openFileDialog2.FileOk += new CancelEventHandler(openFileDialog2_FileOk);
            // 
            // WaveControl
            // 
            this.ClientSize = new System.Drawing.Size(555, 372);
            this.Controls.Add(this.grpAudio);
            this.Controls.Add(this.grpPlaylist);
            this.Controls.Add(this.grpRecord);
            this.Controls.Add(this.grpPlayback);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Menu = this.mainMenu1;
            this.Name = "WaveControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Record/Playback Controls";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.WaveControl_Closing);
            this.grpPlaylist.ResumeLayout(false);
            this.grpAudio.ResumeLayout(false);
            this.grpAudio.PerformLayout();
            this.grpRecord.ResumeLayout(false);
            this.grpPlayback.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        #region Properties

        private int currently_playing;
        private int CurrentlyPlaying
        {
            get { return currently_playing; }
            set
            {
                if (value > lstPlaylist.Items.Count - 1)
                    value = lstPlaylist.Items.Count - 1;

                currently_playing = value;
                if (currently_playing == 0)
                    btnPrevious.Enabled = false;
                else
                    btnPrevious.Enabled = true;

                if (currently_playing == lstPlaylist.Items.Count - 1)
                {
                    if (!checkBoxLoop.Checked)
                        btnNext.Enabled = false;
                }
                else
                    btnNext.Enabled = true;
            }
        }

        public int SampleRate
        {
            get { return int.Parse(comboSampleRate.Text); }
        }

        #endregion

        #region Misc Routines

        private bool OpenWaveFile(string filename)
        {
            RIFFChunk riff = null;
            fmtChunk fmt = null;
            dataChunk data_chunk = null;

            if (!File.Exists(filename))
            {
                MessageBox.Show("Filename doesn't exist. (" + filename + ")",
                    "Bad Filename",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            BinaryReader reader = null;
            try
            {
                reader = new BinaryReader(File.Open(filename, FileMode.Open, FileAccess.Read));
            }
            catch (Exception)
            {
                MessageBox.Show("File is already open.");
                return false;
            }

            if (reader.PeekChar() != 'R')
            {
                reader.Close();
                MessageBox.Show("File is not in the correct format.",
                    "Wrong File Format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            while ((data_chunk == null ||
                riff == null || fmt == null) &&
                reader.PeekChar() != -1)
            {
                Chunk chunk = Chunk.ReadChunk(ref reader);
                if (chunk.GetType() == typeof(RIFFChunk))
                    riff = (RIFFChunk)chunk;
                else if (chunk.GetType() == typeof(fmtChunk))
                    fmt = (fmtChunk)chunk;
                else if (chunk.GetType() == typeof(dataChunk))
                    data_chunk = (dataChunk)chunk;
            }

            if (reader.PeekChar() == -1)
            {
                reader.Close();
                MessageBox.Show("File is not in the correct format.",
                    "Wrong File Format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            if (riff.riff_type != 0x45564157)
            {
                reader.Close();
                MessageBox.Show("File is not an RIFF Wave file.",
                    "Wrong file format",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            if (!CheckSampleRate(fmt.sample_rate) ||
                (fmt.format == 1 && fmt.sample_rate != Audio.SampleRate1))
            {
                reader.Close();
                MessageBox.Show("File has the wrong sample rate.",
                    "Wrong Sample Rate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            if (fmt.channels != 2)
            {
                reader.Close();
                MessageBox.Show("Wave File is not stereo.",
                    "Wrong Number of Channels",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                file_list.RemoveAt(currently_playing);
                return false;
            }

            Audio.wave_file_reader = new WaveFileReader(
                this,
                console.BlockSize,
                (int)fmt.format,	// use floating point
                (int)fmt.sample_rate,
                (int)fmt.channels,
                ref reader);

            return true;
        }

        private int GetDuration(string filename)
        {
            RIFFChunk riff = null;
            fmtChunk fmt = null;
            dataChunk data_chunk = null;

            BinaryReader reader = null;
            try
            {
                reader = new BinaryReader(File.Open(filename, FileMode.Open, FileAccess.Read));
            }
            catch (Exception)
            {
                MessageBox.Show("File is already open.");
                return 0;
            }

            while ((data_chunk == null ||
                riff == null || fmt == null) &&
                reader.PeekChar() != -1)
            {
                Chunk chunk = Chunk.ReadChunk(ref reader);
                if (chunk.GetType() == typeof(RIFFChunk))
                    riff = (RIFFChunk)chunk;
                else if (chunk.GetType() == typeof(fmtChunk))
                    fmt = (fmtChunk)chunk;
                else if (chunk.GetType() == typeof(dataChunk))
                    data_chunk = (dataChunk)chunk;
            }
            reader.Close();
            int f_size = riff.file_size;
            int f_bytes = fmt.bits_per_sample / 8;
            int f_channels = fmt.channels;
            int f_rate = fmt.sample_rate;
            int time = 0;

            return time = f_size / (f_channels * f_bytes * f_rate);
        }

        private bool CheckSampleRate(int rate)
        {
            bool retval = false;
            switch (rate)
            {
                case 6000:
                case 12000:
                case 24000:
                case 48000:
                case 96000:
                case 192000:
                    retval = true; break;
            }
            return retval;
        }

        private void UpdatePlaylist()
        {
            lstPlaylist.BeginUpdate();
            lstPlaylist.Items.Clear();
            int index = lstPlaylist.SelectedIndex;
            foreach (string s in file_list)
            {
                int i = s.LastIndexOf("\\") + 1;
                string file = s.Substring(i, s.IndexOf(".wav") - i);
                lstPlaylist.Items.Add(file);
            }

            if (index < 0 && lstPlaylist.Items.Count > 0)
                lstPlaylist.SelectedIndex = 0;
            else if (lstPlaylist.Items.Count > index)
                lstPlaylist.SelectedIndex = index;
            lstPlaylist.EndUpdate();

            if (lstPlaylist.Items.Count > 0)
            {
                checkBoxPlay.Enabled = true;
                btnRemove.Enabled = true;
                checkBoxLoop.Enabled = true;
            }
            else
            {

                checkBoxPlay.Enabled = false;
                checkBoxPlay.Checked = false;
                btnRemove.Enabled = false;
                checkBoxLoop.Enabled = false;
            }

            if (lstPlaylist.Items.Count > 1)
                checkBoxRandom.Enabled = true;
            else
                checkBoxRandom.Enabled = false;
        }

        public void Next()
        {
            if (checkBoxPlay.Checked)
            {
                if (btnNext.Enabled)
                    btnNext_Click(this, EventArgs.Empty);
                else if (checkBoxLoop.Checked && lstPlaylist.Items.Count == 1)
                {
                    checkBoxPlay_CheckedChanged(this, EventArgs.Empty);
                }
                else
                    checkBoxPlay.Checked = false;
            }
            //k6jca added code...
            if (btnPlayStop.Enabled)
                btnPlayStop.Enabled = false;

        }

        #endregion

        #region Event Handlers

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            foreach (string s in openFileDialog1.FileNames)
            {
                if (!file_list.Contains(s))
                    file_list.Add(s);
            }

            UpdatePlaylist();
        }

        void openFileDialog2_FileOk(object sender, CancelEventArgs e)
        {
            string filename = openFileDialog2.FileName;

            if (snd == null)
                snd = new SoundPlayer(filename);

            if (!isPlaying)
            {
                timer_wave.Stop();
                timer_wave.Interval = (GetDuration(filename) * 1000);
                timer_wave.Start();
                isPlaying = true;
                console.MUT = true;
                snd.SoundLocation = filename;
                btnPlayStop.Text = "Stop";
                snd.Play();
            }
            else
            {
                timer_wave.Stop();
                snd.Stop();
                console.MUT = false;
                isPlaying = false;
                btnPlayStop.Text = "Play";
            }
        }

        private void checkBoxPlay_CheckedChanged(object sender, System.EventArgs e)
        {
            if (checkBoxPlay.Checked)
            {
                string filename = (string)file_list[currently_playing];
                if (!OpenWaveFile(filename))
                {
                    checkBoxPlay.Checked = false;
                    currently_playing = -1;
                    UpdatePlaylist();
                    return;
                }
                richTextBoxCurrentFile.Text = (string)lstPlaylist.Items[currently_playing];
                checkBoxPlay.BackColor = console.ButtonSelectedColor;
                checkBoxPause.Enabled = true;
            }
            else
            {
                if (Audio.wave_file_reader != null)
                    Audio.wave_file_reader.Stop();
                if (checkBoxPause.Checked) checkBoxPause.Checked = false;
                checkBoxPause.Enabled = false;
                richTextBoxCurrentFile.Text = "";
                checkBoxPlay.BackColor = SystemColors.Control;

            }
            Audio.wave_playback = checkBoxPlay.Checked;
            console.WavePlayback = checkBoxPlay.Checked;
        }

        private void chkIQRecord_CheckedChanged(object sender, System.EventArgs e)
        {
            if (chkIQRecord.Checked)
            {
                // record max IQ spectrum
                Audio.RecordRXPreProcessed = true;
                chkIQRecord.BackColor = console.ButtonSelectedColor;
                string file_name = "Span ";
                file_name += console.VFOAFreq.ToString("f6") + "MHz ";
                file_name += DateTime.Now.ToString() + ".wav";
                file_name = file_name.Replace("/", "-");
                file_name = file_name.Replace(":", " ");
                file_name = waveDataPath + file_name;

                Audio.wave_file_writer = new WaveFileWriter(console.BlockSize, 2, console.SampleRate, file_name);
            }
            else
            {
                string file_name = Audio.wave_file_writer.Stop();
                chkIQRecord.BackColor = SystemColors.Control;
                file_name = file_name.Substring(file_name.IndexOf("Span "), file_name.Length - file_name.IndexOf("Span "));
                MessageBox.Show("The file \n\n\"" + file_name + "\"\n\n has been saved");
            }
            Audio.wave_record = chkIQRecord.Checked;
        }

        private void btnAdd_Click(object sender, System.EventArgs e)
        {
            openFileDialog1.FileName = "Span *.wav";
            openFileDialog1.ShowDialog();
        }

        private void btnRemove_Click(object sender, System.EventArgs e)
        {
            if (lstPlaylist.Items.Count == 0 ||
                lstPlaylist.SelectedIndices.Count == 0) return;

            ArrayList selections = new ArrayList();

            foreach (int i in lstPlaylist.SelectedIndices)
            {
                if (i == currently_playing && checkBoxPlay.Checked)
                {
                    DialogResult dr = MessageBox.Show(
                        (string)lstPlaylist.Items[i] +
                        " is currently playing.\n" +
                        "Stop playing and remove from Playlist?",
                        "Stop and Remove?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        selections.Add(i);
                        checkBoxPlay.Checked = false;

                    }
                }
                else
                    selections.Add(i);
            }

            selections.Sort();

            for (int i = selections.Count - 1; i >= 0; i--)
                file_list.RemoveAt((int)selections[i]);
            UpdatePlaylist();
        }

        private void checkBoxLoop_CheckedChanged(object sender, System.EventArgs e)
        {
            if (checkBoxLoop.Checked)
                checkBoxLoop.BackColor = console.ButtonSelectedColor;
            else
                checkBoxLoop.BackColor = SystemColors.Control;
        }

        private void btnStop_Click(object sender, System.EventArgs e)
        {
            checkBoxPlay.Checked = false;
        }

        private void checkBoxRandom_CheckedChanged(object sender, System.EventArgs e)
        {
            if (checkBoxRandom.Checked)
                checkBoxRandom.BackColor = console.ButtonSelectedColor;
            else
                checkBoxRandom.BackColor = SystemColors.Control;
        }

        private void lstPlaylist_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (lstPlaylist.SelectedIndex < 0)
            {
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
                return;
            }

            if (!checkBoxPlay.Checked)
            {
                CurrentlyPlaying = lstPlaylist.SelectedIndex;
            }
        }

        private void btnPrevious_Click(object sender, System.EventArgs e)
        {
            if (checkBoxPlay.Checked)
            {
                checkBoxPlay.Checked = false;
                CurrentlyPlaying--;
                checkBoxPlay.Checked = true;
            }
            else
                lstPlaylist.SelectedIndex--;
        }

        private void btnNext_Click(object sender, System.EventArgs e)
        {
            if (checkBoxPlay.Checked)
            {
                checkBoxPlay.Checked = false;
                if (CurrentlyPlaying == lstPlaylist.Items.Count - 1)
                {
                    CurrentlyPlaying = 0;
                }
                else CurrentlyPlaying++;
                checkBoxPlay.Checked = true;
            }
            else
            {
                int temp = lstPlaylist.SelectedIndex + 1;
                if (temp == lstPlaylist.Items.Count) temp = 0;
                lstPlaylist.SelectedIndex = -1;
                lstPlaylist.SelectedIndex = temp;
            }
        }

        private void WaveControl_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            if (snd != null)
                snd.Stop();
            console.MUT = false;
            timer_wave.Stop();
            btnPlayStop.Text = "Play";
            chkQuickRec.Checked = false;
            chkIQRecord.Checked = false;
            checkBoxPlay.Checked = false;
            Common.SaveForm(this, "WaveOptions");
        }

        private void checkBoxPause_CheckedChanged(object sender, System.EventArgs e)
        {
            if (checkBoxPlay.Checked)
                Audio.wave_playback = !checkBoxPause.Checked;

            if (checkBoxPause.Checked)
                checkBoxPause.BackColor = console.ButtonSelectedColor;
            else
                checkBoxPause.BackColor = SystemColors.Control;
        }

        private void lstPlaylist_DoubleClick(object sender, System.EventArgs e)
        {
            if (checkBoxPlay.Checked)
            {
                CurrentlyPlaying = lstPlaylist.SelectedIndex;
                checkBoxPlay.Checked = false;
                checkBoxPlay.Checked = true;
            }
            else checkBoxPlay.Checked = true;
        }

        #endregion

        // F5VNB use the system SoundPlayer for QuickRec playback,
        // preserves main/sub outputs in left/right

        void timer_wave_Tick(object sender, EventArgs e)
        {
            isPlaying = false;
            snd.Stop();
            snd = null;
            console.MUT = false;
            timer_wave.Stop();
            btnPlayStop.Text = "Play";
        }
        
        private void btnPlayStop_Click(object sender, EventArgs e)
        {
            openFileDialog2.FileName = "Audio*.wav";
            openFileDialog2.ShowDialog();
        }

        private void chkQuickRec_CheckedChanged(object sender, System.EventArgs e)
        {
            if (chkQuickRec.Checked)
            {
                Audio.RecordRXPreProcessed = false;
                chkQuickRec.BackColor = console.ButtonSelectedColor;
                btnPlayStop.Enabled = true;

                string file_name = "Audio " + console.RX1DSPMode.ToString() + " ";
                file_name += console.VFOAFreq.ToString("f6") + "MHz ";
                file_name += DateTime.Now.ToString() + ".wav";
                file_name = file_name.Replace("/", "-");
                file_name = file_name.Replace(":", " ");
                file_name = waveDataPath + file_name;

                Audio.wave_file_writer = new WaveFileWriter(console.BlockSize, 2, SampleRate, file_name);
            }
            else
            {
                chkQuickRec.BackColor = SystemColors.Control;
                string file_name = Audio.wave_file_writer.Stop();
                file_name = file_name.Substring(file_name.IndexOf("Audio"), file_name.Length - file_name.IndexOf("Audio"));
                MessageBox.Show("The file \n\n\"" + file_name + "\"\n\n has been saved");
            }
            Audio.wave_record = chkQuickRec.Checked;
        }

        public bool QuickRec
        {
            get { return chkQuickRec.Checked; }
            set { chkQuickRec.Checked = value; }
        }

    }

    #region Wave File Header Helper Classes

    public class Chunk
    {
        public int chunk_id;

        public static Chunk ReadChunk(ref BinaryReader reader)
        {
            int data = reader.ReadInt32();
            if (data == 0x46464952)	// RIFF chunk
            {
                RIFFChunk riff = new RIFFChunk();
                riff.chunk_id = data;
                riff.file_size = reader.ReadInt32();
                riff.riff_type = reader.ReadInt32();
                return riff;
            }
            else if (data == 0x20746D66)	// fmt chunk
            {
                fmtChunk fmt = new fmtChunk();
                fmt.chunk_id = data;
                fmt.chunk_size = reader.ReadInt32();
                fmt.format = reader.ReadInt16();
                fmt.channels = reader.ReadInt16();
                fmt.sample_rate = reader.ReadInt32();
                fmt.bytes_per_sec = reader.ReadInt32();
                fmt.block_align = reader.ReadInt16();
                fmt.bits_per_sample = reader.ReadInt16();
                return fmt;
            }
            else if (data == 0x61746164) // data chunk
            {
                dataChunk data_chunk = new dataChunk();
                data_chunk.chunk_id = data;
                data_chunk.chunk_size = reader.ReadInt32();
                return data_chunk;
            }
            else
            {
                Chunk c = new Chunk();
                c.chunk_id = data;
                return c;
            }
        }
    }

    public class RIFFChunk : Chunk
    {
        public int file_size;
        public int riff_type;
    }

    public class fmtChunk : Chunk
    {
        public int chunk_size;
        public short format;
        public short channels;
        public int sample_rate;
        public int bytes_per_sec;
        public short block_align;
        public short bits_per_sample;
    }

    public class dataChunk : Chunk
    {
        public int chunk_size;
        public int[] data;
    }

    #endregion

    #region WaveFile Class

    public class WaveFile
    {
        #region Variable Declaration

        private string filename;
        private int format;
        private int sample_rate;
        private int channels;
        private TimeSpan length;
        private bool valid = false;

        #endregion

        #region Constructor

        public WaveFile(string file)
        {
            RIFFChunk riff = null;
            fmtChunk fmt = null;
            dataChunk data_chunk = null;

            filename = file;
            if (!File.Exists(filename))
            {
                valid = false;
                return;
            }

            BinaryReader reader = null;
            try
            {
                reader = new BinaryReader(File.Open(filename, FileMode.Open, FileAccess.Read));
            }
            catch (Exception)
            {
                MessageBox.Show("File is already open.");
                valid = false;
                return;
            }

            while ((data_chunk == null ||
                riff == null || fmt == null) &&
                reader.PeekChar() != -1)
            {
                Chunk chunk = Chunk.ReadChunk(ref reader);
                if (chunk.GetType() == typeof(RIFFChunk))
                    riff = (RIFFChunk)chunk;
                else if (chunk.GetType() == typeof(fmtChunk))
                    fmt = (fmtChunk)chunk;
                else if (chunk.GetType() == typeof(dataChunk))
                    data_chunk = (dataChunk)chunk;
            }

            reader.Close();

            format = fmt.format;
            sample_rate = fmt.sample_rate;
            channels = fmt.channels;

            if (fmt.bytes_per_sec == 0)
            {
                valid = false;
                return;
            }

            length = new TimeSpan(0, 0, data_chunk.data.Length / fmt.bytes_per_sec);

            valid = true;
        }

        #endregion

        #region Properties

        public int Format
        {
            get { return format; }
        }

        public int SampleRate
        {
            get { return sample_rate; }
        }

        public int Channels
        {
            get { return channels; }
        }

        public TimeSpan Length
        {
            get { return length; }
        }

        public bool Valid
        {
            get { return valid; }
        }

        #endregion

        #region Misc Routines

        public new string ToString()
        {
            string s = filename.PadRight(20, ' ');
            s += length.Hours.ToString("10") + ":" +
                length.Minutes.ToString("nn") + ":" +
                length.Seconds.ToString("nn");
            return s;
        }

        #endregion
    }

    #endregion

    #region Playlist

    public class Playlist
    {
        //ArrayList wave_files;

        public void Add(WaveFile w)
        {
            //wave_files.Add(w);
        }

        public void Remove(int i)
        {
            //wave_files.RemoveAt(i);
        }
    }

    #endregion

    #region Wave File Writer Class

    unsafe public class WaveFileWriter
    {
        private BinaryWriter writer;
        private bool record;
        private int frames_per_buffer;
        private short channels;
        private int sample_rate;
        private int length_counter;
        private RingBufferFloat rb_l;
        private RingBufferFloat rb_r;
        private float[] in_buf_l;
        private float[] in_buf_r;
        private float[] out_buf_l;
        private float[] out_buf_r;
        private float[] out_buf;
        private byte[] byte_buf;
        private const int IN_BLOCK = 2048;
        private string filename;

        unsafe private void* resamp_l, resamp_r;

        public WaveFileWriter(int frames, short chan, int samp_rate, string file)
        {
            frames_per_buffer = frames;
            channels = chan;
            sample_rate = samp_rate;

            int OUT_BLOCK = (int)Math.Ceiling(IN_BLOCK * (double)sample_rate / Audio.SampleRate1);
            rb_l = new RingBufferFloat(IN_BLOCK * 16);
            rb_r = new RingBufferFloat(IN_BLOCK * 16);
            in_buf_l = new float[IN_BLOCK];
            in_buf_r = new float[IN_BLOCK];
            out_buf_l = new float[OUT_BLOCK];
            out_buf_r = new float[OUT_BLOCK];
            out_buf = new float[OUT_BLOCK * 2];
            byte_buf = new byte[OUT_BLOCK * 2 * 4];

            length_counter = 0;
            record = true;

            if (sample_rate != Audio.SampleRate1)
            {
                resamp_l = DttSP.NewResamplerF(Audio.SampleRate1, sample_rate);
                if (channels > 1) resamp_r = DttSP.NewResamplerF(Audio.SampleRate1, sample_rate);
            }

            writer = new BinaryWriter(File.Open(file, FileMode.Create));
            filename = file;

            Thread t = new Thread(new ThreadStart(ProcessRecordBuffers));
            t.Name = "Wave File Write Thread";
            t.IsBackground = true;
            t.Priority = ThreadPriority.Normal;
            t.Start();
        }

        private void ProcessRecordBuffers()
        {
            WriteWaveHeader(ref writer, channels, sample_rate, 32, 0);

            while (record == true || rb_l.ReadSpace() > 0)
            {
                while (rb_l.ReadSpace() > IN_BLOCK ||
                    (record == false && rb_l.ReadSpace() > 0))
                {
                    WriteBuffer(ref writer, ref length_counter);
                }
                Thread.Sleep(3);
            }

            writer.Seek(0, SeekOrigin.Begin);
            WriteWaveHeader(ref writer, channels, sample_rate, 32, length_counter);
            writer.Flush();
            writer.Close();
        }

        unsafe public void AddWriteBuffer(float* left, float* right)
        {
            rb_l.WritePtr(left, frames_per_buffer);
            rb_r.WritePtr(right, frames_per_buffer);
            //Debug.WriteLine("ReadSpace: "+rb.ReadSpace());
        }

        public string Stop()
        {
            record = false;
            return filename;
        }

        private void WriteBuffer(ref BinaryWriter writer, ref int count)
        {
            int cnt = rb_l.Read(in_buf_l, IN_BLOCK);
            rb_r.Read(in_buf_r, IN_BLOCK);
            int out_cnt = IN_BLOCK;

            // resample
            if (sample_rate != Audio.SampleRate1)
            {
                fixed (float* in_ptr = &in_buf_l[0])
                fixed (float* out_ptr = &out_buf_l[0])
                    DttSP.DoResamplerF(in_ptr, out_ptr, cnt, &out_cnt, resamp_l);
                if (channels > 1)
                {
                    fixed (float* in_ptr = &in_buf_r[0])
                    fixed (float* out_ptr = &out_buf_r[0])
                        DttSP.DoResamplerF(in_ptr, out_ptr, cnt, &out_cnt, resamp_r);
                }
            }
            else
            {
                in_buf_l.CopyTo(out_buf_l, 0);
                in_buf_r.CopyTo(out_buf_r, 0);
            }

            if (channels > 1)
            {
                // interleave samples
                for (int i = 0; i < out_cnt; i++)
                {
                    out_buf[i * 2] = out_buf_l[i];
                    out_buf[i * 2 + 1] = out_buf_r[i];
                }
            }
            else
            {
                out_buf_l.CopyTo(out_buf, 0);
            }

            byte[] temp = new byte[4];
            int length = out_cnt;
            if (channels > 1) length *= 2;
            for (int i = 0; i < length; i++)
            {
                temp = BitConverter.GetBytes(out_buf[i]);
                for (int j = 0; j < 4; j++)
                    byte_buf[i * 4 + j] = temp[j];
            }

            writer.Write(byte_buf, 0, out_cnt * 2 * 4);
            count += out_cnt * 2 * 4;
        }

        private void WriteWaveHeader(ref BinaryWriter writer, short channels, int sample_rate, short bit_depth, int data_length)
        {
            writer.Write(0x46464952);								// "RIFF"		-- descriptor chunk ID
            writer.Write(data_length + 36);							// size of whole file -- 1 for now
            writer.Write(0x45564157);								// "WAVE"		-- descriptor type
            writer.Write(0x20746d66);								// "fmt "		-- format chunk ID
            writer.Write((int)16);									// size of fmt chunk
            writer.Write((short)3);									// FormatTag	-- 3 for floats
            writer.Write(channels);									// wChannels
            writer.Write(sample_rate);								// dwSamplesPerSec
            writer.Write((int)(channels * sample_rate * bit_depth / 8));	// dwAvgBytesPerSec
            writer.Write((short)(channels * bit_depth / 8));			// wBlockAlign
            writer.Write(bit_depth);								// wBitsPerSample
            writer.Write(0x61746164);								// "data" -- data chunk ID
            writer.Write(data_length);								// chunkSize = length of data
            writer.Flush();											// write the file
        }
    }

    #endregion

    #region Wave File Reader Class

    unsafe public class WaveFileReader
    {
        private WaveControl wave_form;
        private BinaryReader reader;
        private int format;
        private int sample_rate;
        private int channels;
        private bool playback;
        private int frames_per_buffer;
        private RingBufferFloat rb_l;
        private RingBufferFloat rb_r;
        private float[] buf_l_in;
        private float[] buf_r_in;
        private float[] buf_l_out;
        private float[] buf_r_out;
        private int IN_BLOCK;
        private int OUT_BLOCK;
        private byte[] io_buf;
        private int io_buf_size;
        private bool eof = false;

        unsafe private void* resamp_l, resamp_r;

        public WaveFileReader(
            WaveControl form,
            int frames,
            int fmt,
            int samp_rate,
            int chan,
            ref BinaryReader binread)
        {
            wave_form = form;
            frames_per_buffer = frames;
            format = fmt;
            sample_rate = samp_rate;
            channels = chan;

            //OUT_BLOCK = 2048;
            //IN_BLOCK = (int)Math.Floor(OUT_BLOCK*(double)sample_rate/Audio.SampleRate1);
            //OUT_BLOCK = (int)Math.Ceiling(IN_BLOCK*Audio.SampleRate1/(double)sample_rate);
            IN_BLOCK = 2048;
            OUT_BLOCK = (int)Math.Ceiling(IN_BLOCK * Audio.SampleRate1 / (double)sample_rate);
            rb_l = new RingBufferFloat(16 * OUT_BLOCK);
            rb_r = new RingBufferFloat(16 * OUT_BLOCK);
            buf_l_in = new float[IN_BLOCK];
            buf_r_in = new float[IN_BLOCK];
            buf_l_out = new float[OUT_BLOCK];
            buf_r_out = new float[OUT_BLOCK];
            if (format == 1)
            {
                io_buf_size = IN_BLOCK * 2 * 2;
            }
            else if (format == 3)
            {
                io_buf_size = IN_BLOCK * 4 * 2;
                if (sample_rate != Audio.SampleRate1)
                {
                    resamp_l = DttSP.NewResamplerF(sample_rate, Audio.SampleRate1);
                    if (channels > 1) resamp_r = DttSP.NewResamplerF(sample_rate, Audio.SampleRate1);
                }
            }
            io_buf = new byte[io_buf_size];

            playback = true;
            reader = binread;

            Thread t = new Thread(new ThreadStart(ProcessBuffers));
            t.Name = "Wave File Read Thread";
            t.IsBackground = true;
            t.Priority = ThreadPriority.Normal;

            do
            {
                ReadBuffer(ref reader);
            } while (rb_l.WriteSpace() > OUT_BLOCK && !eof);

            t.Start();
        }

        private void ProcessBuffers()
        {
            while (playback == true)
            {
                while (rb_l.WriteSpace() >= OUT_BLOCK && !eof)
                {
                    ReadBuffer(ref reader);
                    if (playback == false)
                        goto end;
                }

                if (playback == false)
                    goto end;

                Thread.Sleep(10);
            }

        end:
            reader.Close();
            wave_form.Next();
        }

        private void ReadBuffer(ref BinaryReader reader)
        {

            int i = 0, num_reads = IN_BLOCK;
            int val = reader.Read(io_buf, 0, io_buf_size);

            if (val < io_buf_size)
            {
                eof = true;
                switch (format)
                {
                    case 1:		// ints
                        num_reads = val / 4;
                        break;
                    case 3:		// floats
                        num_reads = val / 8;
                        break;
                }
            }

            for (; i < num_reads; i++)
            {
                switch (format)
                {
                    case 1:		// ints
                        buf_l_in[i] = (float)((double)BitConverter.ToInt16(io_buf, i * 4) / 32767.0);
                        buf_r_in[i] = (float)((double)BitConverter.ToInt16(io_buf, i * 4 + 2) / 32767.0);
                        break;
                    case 3:		// floats
                        buf_l_in[i] = BitConverter.ToSingle(io_buf, i * 8);
                        buf_r_in[i] = BitConverter.ToSingle(io_buf, i * 8 + 4);
                        break;
                }
            }

            if (num_reads < IN_BLOCK)
            {
                for (int j = i; j < IN_BLOCK; j++)
                    buf_l_in[j] = buf_r_in[j] = 0.0f;

                playback = false;
                reader.Close();
            }

            int out_cnt = IN_BLOCK;
            if (sample_rate != Audio.SampleRate1)
            {
                fixed (float* in_ptr = &buf_l_in[0])
                fixed (float* out_ptr = &buf_l_out[0])
                    DttSP.DoResamplerF(in_ptr, out_ptr, IN_BLOCK, &out_cnt, resamp_l);
                if (channels > 1)
                {
                    fixed (float* in_ptr = &buf_r_in[0])
                    fixed (float* out_ptr = &buf_r_out[0])
                        DttSP.DoResamplerF(in_ptr, out_ptr, IN_BLOCK, &out_cnt, resamp_r);
                }
            }
            else
            {
                buf_l_in.CopyTo(buf_l_out, 0);
                buf_r_in.CopyTo(buf_r_out, 0);
            }

            rb_l.Write(buf_l_out, out_cnt);
            if (channels > 1) rb_r.Write(buf_r_out, out_cnt);
            else rb_r.Write(buf_l_out, out_cnt);
        }

        unsafe public void GetPlayBuffer(float* left, float* right)
        {
            int count = rb_l.ReadSpace();
            if (count == 0) return;

            if (count > frames_per_buffer)
                count = frames_per_buffer;

            rb_l.ReadPtr(left, count);
            rb_r.ReadPtr(right, count);
            if (count < frames_per_buffer)
            {
                for (int i = count; i < frames_per_buffer; i++)
                    left[i] = right[i] = 0.0f;
            }
        }

        // FIXME: implement interleaved version of Get Play Buffer


        public void Stop()
        {
            playback = false;
        }
    }

    #endregion
}
