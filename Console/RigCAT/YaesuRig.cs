//=============================================================================
// YaesuRig.cs
//=============================================================================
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
//=============================================================================
//
// Based on work by Chad Gatesman (W1CEG)
//
//=================================================================

using System;
using System.Threading;


namespace NaP3
{
	public class YaesuRig : KenwoodRig
	{
		new public enum Mode
		{
			LSB = 1,
			USB = 2,
			CWU = 3,
			FM = 4,
			AM = 5,
			FSKL = 6,
			CWL = 7,
			PKTL = 8,
			FSKU = 9,
			PKTFM = 10,
			FMN = 11,
			PKTU = 12,
            AMN = 13
		}

	
		public YaesuRig(RigHW hw, Console console)
			: base(hw,console)
		{
		}

		#region Defaults & Supported Functions

		public override int defaultBaudRate()
		{
			return 38400;
		}

		public override bool needsPollVFOB()
		{
			return true;
		}

        public override bool supportsFilterWidth()
        {
            return true;
        }

        public override bool supportsFilterShift()
        {
            return true;
        }

        public override double minFreq()
        {
            return 0.03;
        }

        public override double maxFreq()
        {
            return 56.0;
        }

		public override bool ritAppliedInIFCATCommand()
		{
			return false;
		}

        public override int getModeFromDSPMode(DSPMode dspMode)
        {
            int yaesu_mode = 0;

            switch (dspMode)
            {
                case DSPMode.LSB:
                    yaesu_mode = (int)Mode.LSB;
                    break;
                case DSPMode.USB:
                    yaesu_mode = (int)Mode.USB;
                    break;
                case DSPMode.CWL:
                    yaesu_mode = (int)Mode.CWL;
                    break;
                case DSPMode.CWU:
                    yaesu_mode = (int)Mode.CWU;
                    break;
                case DSPMode.FMN:
                    if (console.YaesuMode == "4")
                        yaesu_mode = (int)Mode.FM;
                    else if (console.YaesuMode == "B")
                        yaesu_mode = (int)Mode.FMN;
                    else if (console.YaesuMode == "A")
                        yaesu_mode = (int)Mode.PKTFM;
                    break;
                case DSPMode.AM:
                    if (console.YaesuMode == "5")
                        yaesu_mode = (int)Mode.AM;
                    else if (console.YaesuMode == "D")
                        yaesu_mode = (int)Mode.AMN;
                    break;
                case DSPMode.SAM:
                    if (console.YaesuMode == "5")
                        yaesu_mode = (int)Mode.AM;
                    else if (console.YaesuMode == "D")
                        yaesu_mode = (int)Mode.AMN;
                    break;
                case DSPMode.DIGU:
                    if (console.YaesuMode == "9")
                        yaesu_mode = (int)Mode.FSKU;
                    else if (console.YaesuMode == "C")
                        yaesu_mode = (int)Mode.PKTU;
                    break;
                case DSPMode.DIGL:
                    if (console.YaesuMode == "6")
                        yaesu_mode = (int)Mode.FSKL;
                    else if (console.YaesuMode == "8")
                        yaesu_mode = (int)Mode.PKTL;
                    break;
                default:
                    yaesu_mode = (int)Mode.LSB;
                    break;
            }

            return yaesu_mode;
        }

		public override void setConsoleModeFromString(string mode)
		{
            this.console.YaesuMode = mode; // Simple
        }

		public override bool useRITForVFOB()
		{
			return false;
		}

		public override bool hasCWL()
		{
			return true;
		}

		public override bool hasCWU()
		{
			return true;
		}

		public override bool hasFSKL()
		{
			return true;
		}

		public override bool hasFSKU()
		{
			return true;
		}

		public override bool hasPKTL()
		{
			return true;
		}

		public override bool hasPKTU()
		{
			return true;
		}

		#endregion Defaults & Supported Functions

		#region Get CAT Commands

		public override void getTX()
		{
			this.doRigCATCommand("TX;");
		}

		public override void getTXVFO()
		{
			this.doRigCATCommand("FT;");
		}

		public override void getRX1FilterWidth()
		{
			this.doRigCATCommand("SH0;");
		}

		public override void getRX1FilterShift()
		{
			this.doRigCATCommand("IS0;");
		}

		public override void getPreampState()
		{
			this.doRigCATCommand("PA0;");
		}

		public override void getAttenState()
		{
			this.doRigCATCommand("RA0;");
		}

		public override void getPitchFreq()
		{
			this.doRigCATCommand("KP;");
		}

		public override void getPKToffset()
		{
            if (this.hw.RigType == "Yaesu FT-950")
                this.doRigCATCommand("EX055;");
            else if (this.hw.RigType == "Yaesu FT-2000")
                this.doRigCATCommand("EX071;");
            else if (this.hw.RigType == "Yaesu FT-5000")
                this.doRigCATCommand("EX088;");
		}

        public override void getRXonVFOB()
        {
            this.doRigCATCommand("FR;");
        }

        public override void getFilterGroup()
        {
            this.doRigCATCommand("NA0;");
        }

		#endregion Get CAT Commands

		#region Set CAT Commands

		public override void setVFOAFreq(double freq)
		{
			if (!this.active)
				return;

			string frequency =
				freq.ToString("f6").Replace(Rig.separator, "").PadLeft(8, '0');

			// Only do this if our Frequency State has changed.
			// :TODO: Do we need to pay attention to the VFO state?
			if (frequency == this.VFOAFrequency)
				return;

			this.enqueueRigCATCommand("FA" + frequency + ';');

			// Set our Frequency State so we don't do this again.
			this.VFOAFrequency = frequency;
		}

		public override void setVFOAFreq(string freq)
		{
			if (!this.active)
				return;

			freq = freq.Substring(3);

			// Only do this if our Frequency State has changed.
			if (freq == this.VFOAFrequency)
				return;

			this.doRigCATCommand("FA" + freq + ';', false, false);

			// Set our Frequency State so we don't do this again.
			this.VFOAFrequency = freq;
		}

		public override void setVFOBFreq(double freq)
		{
			if (!this.active)
				return;

			string frequency =
				freq.ToString("f6").Replace(Rig.separator, "").PadLeft(8, '0');

			// Only do this if our Frequency State has changed.
			// :TODO: Do we need to pay attention to the VFO state?
			if (frequency == this.VFOBFrequency)
				return;

			this.enqueueRigCATCommand("FB" + frequency + ';');

			// Set our Frequency State so we don't do this again.
			this.VFOBFrequency = frequency;
		}

		public override void setVFOBFreq(string freq)
		{
			if (!this.active)
				return;

			freq = freq.Substring(3);

			// Only do this if our Frequency State has changed.
			if (freq == this.VFOBFrequency)
				return;

			this.doRigCATCommand("FB" + freq + ';', false, false);

			// Set our Frequency State so we don't do this again.
			this.VFOBFrequency = freq;
		}

		public override void setSplit(bool splitOn)
		{
			if (!this.active || this.Split == splitOn)
				return;

            this.doRigCATCommand("FT" + ((splitOn) ? '3' : '2') + ';', true, false);
            this.Split = splitOn;
		}

        public override void setSubOn(bool rx_vfob)
        {
            if (rx_vfob == this.SubOn)
                return;

            if (this.hw.getRigName() == "Yaesu FT-2000" || this.hw.getRigName() == "Yaesu FT-5000")
                this.doRigCATCommand("FR" + ((rx_vfob) ? '2' : '0') + ';', true, false);
            //if (this.hw.getRigName() == "Yaesu FT-950")
            //    this.doRigCATCommand("FR" + ((rx_vfob) ? '4' : '0') + ';', true, false);
            this.SubOn = rx_vfob;
        }

		public override void setMode(DSPMode mode)
		{
			int setMode = this.getModeFromDSPMode(mode);

			if (!this.active || this.VFOAMode == setMode)
				return;

			this.VFOAMode = setMode;
            string yaesu_mode = ""; // why an alphanumeric string, Yaesu?
            if (setMode == 10)
                yaesu_mode = "A";
            else if (setMode == 11)
                yaesu_mode = "B";
            else if (setMode == 12)
                yaesu_mode = "C";
            else if (setMode == 13)
                yaesu_mode = "D";
            else
                yaesu_mode = setMode.ToString();

            this.doRigCATCommand("MD0" + yaesu_mode + ';', true, false);
        }

		public override void setDigiMode(int digimode)
		{
			// to do
		}

        public override void setVFOA()
        {
            // :TODO:
        }

        public override void setRIT(int ritOffset)
        {
            if (!this.RITOffsetInitialized || ritOffset == this.RITXITOffset)
                return;

            int deltaOffset = ritOffset - this.RITXITOffset;

            if (deltaOffset > 0)
            {
                this.doRigCATCommand("RU" + deltaOffset.ToString().PadLeft(4, '0') + ';', true, false);
            }
            else if (deltaOffset < 0)
            {
                deltaOffset = deltaOffset * -1;  // Its negative, make it positive. 
                this.doRigCATCommand("RD" + deltaOffset.ToString().PadLeft(4, '0') + ';', true, false);
            }

            this.RITXITOffset = ritOffset;
        }

		public override void setRX1FilterWidth(int width)
		{
            if (width == this.RX1FilterWidth)
				return;
            this.RX1FilterWidth = width;

            int width_index = LookupWidthIndex(width);

            this.doRigCATCommand("SH" + width_index.ToString().PadLeft(3, '0') + ';', true, false);
		}

		public override void setRX1FilterShift(int shift)
		{
			if (shift == this.RX1FilterShift)
				return;
            this.RX1FilterShift = shift;
            // this is only used for +0 to reset console filters
            this.doRigCATCommand("IS0+" + shift.ToString().PadLeft(4, '0') + ';', true, false);
        }

        public override void setFilterGroup(bool filter_group)
        {
			if (!this.active || this.FilterGroup == filter_group)
				return;

            this.FilterGroup = filter_group;

            this.doRigCATCommand("NA0" + ((filter_group) ? '1' : '0') + ';', true, false);
        }

		#endregion Set CAT Commands

        #region Helper Methods

        private int LookupWidthIndex(int width)
        {
            int width_index = 0;

            // off we go into Yaesu fairyland again...
            if (this.hw.getRigName() == "Yaesu FT-950")
            {
                switch (this.VFOAMode)
                {
                    case 1: // LSB
                    case 2: // USB
                        switch (width)
                        {
                            case 200:
                            case 400:
                            case 600:
                                width_index = width / 200;
                                break;
                            case 850:
                            case 1100:
                            case 1350:
                                width_index = ((width - 850) / 250) + 4;
                                break;
                            case 1500:
                            case 1650:
                            case 1800: // width_index = 00; // narrow
                            case 1950:
                            case 2100:
                            case 2250:
                            case 2400:
                                width_index = ((width - 1500) / 150) + 7;
                                break;
                            case 2450:
                                width_index = 14;
                                break;
                            case 2500:
                            case 2600:
                            case 2700:
                            case 2800:
                            case 2900:
                            case 3000:
                                width_index = ((width - 2500) / 100) + 15;
                                break;
                        }
                        break;
                    case 3: // CW
                    case 6: // FSK (RTTY-LSB)
                    case 7: // CW-R
                    case 8: // PKT-L
                    case 9: // FSK-R(RTTY-USB)
                    case 12: // PKT-U
                        switch (width)
                        {
                            case 100:
                            case 200:
                            case 300:
                            case 400:
                            case 500:
                                width_index = ((width - 100) / 100) + 3;
                                break;
                            case 800:
                                width_index = 08;
                                break;
                            case 1200:
                                width_index = 09;
                                break;
                            case 1400:
                                width_index = 10;
                                break;
                            case 1700:
                                width_index = 11;
                                break;
                            case 2000:
                                width_index = 12;
                                break;
                            case 2400:
                                width_index = 13;
                                break;
                        }
                        break;
                    //  following cases do not respond to width control
                    case 4: // FM
                    case 11: // FM-N
                    case 10: // PKT-FM
                    case 5: // AM
                        break;
                }
            }
            else if (this.hw.getRigName() == "Yaesu FT-2000" || this.hw.getRigName() == "Yaesu FT-5000")
            {
                switch (this.VFOAMode)
                {
                    case 1: // LSB
                    case 2: // USB
                        switch (width)
                        {
                            case 200:
                            case 400:
                            case 600:
                                width_index = width / 200;
                                break;
                            case 850:
                            case 1100:
                            case 1350:
                                width_index = ((width - 850) / 250) + 4;
                                break;
                            case 1500:
                            case 1650:
                            case 1800: // width_index = 00; // narrow
                            case 1950:
                            case 2100:
                            case 2250:
                            case 2400:
                                width_index = ((width - 1500) / 150) + 7;
                                break;
                            case 2450:
                                width_index = 14;
                                break;
                            case 2500:
                            case 2600:
                            case 2700:
                            case 2800:
                            case 2900:
                            case 3000:
                                width_index = ((width - 2500) / 100) + 15;
                                break;
                            case 21:
                            case 22:
                            case 23:
                            case 24:
                            case 25:
                                width_index = ((width - 3200) / 200) + 21;
                                break;
                        }
                        break;
                    case 3: // CW
                    case 6: // FSK (RTTY-LSB)
                    case 7: // CW-R
                    case 8: // PKT-L
                    case 9: // FSK-R(RTTY-USB)
                    case 12: // PKT-U
                        switch (width)
                        {
                            case 50:
                            case 100:
                            case 150:
                            case 200:
                            case 250:
                            case 300:
                            case 350:
                            case 400:
                            case 450:
                            case 500:
                                width_index = ((width - 50) / 50) + 1;
                                break;
                            case 800:
                                width_index = 11;
                                break;
                            case 1200:
                                width_index = 12;
                                break;
                            case 1400:
                                width_index = 13;
                                break;
                            case 1700:
                                width_index = 14;
                                break;
                            case 2000:
                                width_index = 15;
                                break;
                            case 2400:
                                width_index = 16;
                                break;
                        }
                        break;
                    //  following cases do not respond to width control
                    case 4: // FM
                    case 11: // FM-N
                    case 10: // PKT-FM
                    case 5: // AM
                        break;
                }
            }

            return width_index;
        }

        #endregion Helper Methods
    }
}
