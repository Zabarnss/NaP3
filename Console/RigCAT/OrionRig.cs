//=============================================================================
// OrionRig.cs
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
    class OrionRig : SerialRig
    {
		public enum Mode
		{
			USB = 0,
			LSB = 1,
			UCW = 2,
			LCW = 3,
			AM = 4,
			FM = 5,
			FSK = 6,
		}

		public OrionRig(RigHW hw,Console console)
			: base(hw,console)
		{
		}

        #region Initialisation

        protected override void setRTS() // Orion needs 
        {
            this.SIO.setRTS(true);
        }

        #endregion Initialisation

        #region Defaults & Supported Functions

        public override int defaultBaudRate()
		{
			return 57600;
		}

		public override bool needsPollVFOB()
		{
			return true;
		}

		public override bool supportsIFFreq()
		{
			return false;
		}

        public override bool supportsFilterWidth()
        {
            return true;
        }

        public override bool supportsFilterShift()
        {
            return true;
        }

		public override int getModeFromDSPMode(DSPMode dspMode)
		{
			switch (dspMode)
			{
				case DSPMode.LSB:
					return (int) Mode.LSB;
				case DSPMode.USB:
					return (int) Mode.USB;
				case DSPMode.CWL:
					return (int) Mode.LCW;
				case DSPMode.CWU:
					return (int) Mode.UCW;
				case DSPMode.FMN:
					return (int) Mode.FM;
				case DSPMode.AM:
					return (int) Mode.AM;
				case DSPMode.DIGL:
					return (int) Mode.FSK;
				default:
					return (int) Mode.LSB;
			}
		}

		public override void setConsoleModeFromString(string mode)
		{
			switch (mode)
			{
				case "0":
					this.console.RX1DSPMode = DSPMode.USB;
					break;
				case "1":
					this.console.RX1DSPMode = DSPMode.LSB;
					break;
				case "2":
					this.console.RX1DSPMode = DSPMode.CWU;
					break;
				case "3":
					this.console.RX1DSPMode = DSPMode.CWL;
					break;
				case "4":
					this.console.RX1DSPMode = DSPMode.AM;
					break;
				case "5":
					this.console.RX1DSPMode = DSPMode.FMN;
					break;
				case "6":
					this.console.RX1DSPMode = DSPMode.DIGL;
					break;
				default:
					break;
			}
		}

		public override bool ritAppliedInIFCATCommand()
		{
			return false;
		}

		public override bool useRITForVFOB()
		{
			return false;
		}

		public override int iqSwapFreq()
		{
			return -1;
		}

		public override double minFreq()
		{
			return 0.5;
		}

		public override double maxFreq()
		{
			return 30.0;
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
			return false;
		}

		public override bool hasPKTL()
		{
			return false;
		}

		public override bool hasPKTU()
		{
			return false;
		}

		#endregion Defaults & Supported Functions

		#region Get CAT Commands

		public override void getRigInformation()
		{

            // get VFO
			this.doRigCATCommand("?KV\r"); // response will indicate split

            // digimode
            // locked at digimode 2, 'FSKD'

            // get RIT status, return value != 0 is on
			this.doRigCATCommand("?RMR\r");

            // get XIT status return value !- 0 is on
            // NOT implemented because RIT and XIT offsets not the same, unlike other rigs
			//this.doRigCATCommand("?RMX\r");
 
            // get Mode
			this.doRigCATCommand("?RMM\r"); // rx mode

            // get digiMode?
		}

		public override void getVFOAFreq()
		{
			this.doRigCATCommand("?AF\r");
		}

		public override void getVFOBFreq()
		{
			this.doRigCATCommand("?BF\r");
		}

		public override void getIFFreq()
		{
		}

		public override void getTX()
		{
            this.doRigCATCommand("?S\r"); // @ST response prefix = tx
        }

		public override void getTXVFO()
		{
		}

		public override void getRX1FilterWidth()
		{
			this.doRigCATCommand("?RMF\r");
		}

		public override void getRX1FilterShift()
		{
			this.doRigCATCommand("?RMP\r");
		}

		public override void getPreampState()
		{
			this.doRigCATCommand("?RME\r");
		}

		public override void getAttenState()
		{
			this.doRigCATCommand("?RMT\r");
		}

		public override void getPitchFreq()
		{
			this.doRigCATCommand("?CT\r");
		}

        public override void getDigiMode()
        {
        }

        public override void getIcons()
        {
        }

        public override void setK(string cmode)
        {
        }

        public override void setAI()
        {
        }

        public override void getPKToffset()
        {
        }

        public override void getRXonVFOB()
        {
        }

        public override void getFilterGroup()
        {
        }

        public override void getText()
        {
        }
public override void getSubRX()
        {
        }

		#endregion Get CAT Commands

		#region Set CAT Commands

		public override void setVFOAFreq(double freq)
		{
			if (!this.active)
				return;

			string frequency =
				freq.ToString("f6").PadLeft(8,'0');

			// Only do this if our Frequency State has changed.
			// :TODO: Do we need to pay attention to the VFO state?
			if (frequency == this.VFOAFrequency)
				return;

			this.enqueueRigCATCommand("*AF" + frequency + '\r');

			// Set our Frequency State so we don't do this again.
			this.VFOAFrequency = frequency;
		}

		public override void setVFOAFreq(string freq)
		{
			if (!this.active)
				return;

			// Only do this if our Frequency State has changed.
			if (freq == this.VFOAFrequency)
				return;

            this.doRigCATCommand("*AF" + freq + '\r', false, false);

			// Set our Frequency State so we don't do this again.
			this.VFOAFrequency = freq;
		}

		public override void setVFOBFreq(double freq)
		{
			if (!this.active)
				return;

			string frequency =
				freq.ToString("f6").PadLeft(8,'0');

			// Only do this if our Frequency State has changed.
			// :TODO: Do we need to pay attention to the VFO state?
			if (frequency == this.VFOBFrequency)
				return;

            this.enqueueRigCATCommand("*BF" + frequency + '\r');

			// Set our Frequency State so we don't do this again.
			this.VFOBFrequency = frequency;
		}

		public override void setVFOBFreq(string freq)
		{
			if (!this.active)
				return;

			// Only do this if our Frequency State has changed.
			if (freq == this.VFOBFrequency)
				return;

            this.doRigCATCommand("*BF" + freq + '\r', false, false);

			// Set our Frequency State so we don't do this again.
			this.VFOBFrequency = freq;
		}

		public override void setVFOA()
		{
			this.doRigCATCommand("*KVA\r",false,false);
		}

		public override void setVFOB()
		{
			this.doRigCATCommand("*KVB\r",false,false);
		}

		public override void setMode(DSPMode mode)
		{
			int setMode = this.getModeFromDSPMode(mode);

			if (!this.active || this.VFOAMode == setMode)
				return;

			this.VFOAMode = setMode;
			this.doRigCATCommand("*RMM" + setMode + '\r',true,false);
			this.doRigCATCommand("*RSM" + setMode + '\r',true,false);
		}

		public override void setDigiMode(int digimode)
		{
		}

		public override void setSplit(bool splitOn)
		{
            if (!this.active || this.Split == splitOn)
                return;
            if (splitOn)
                this.doRigCATCommand("*KVANB\r", true, false); // tx on VFOB
            else
                this.doRigCATCommand("*KVANA\r", true, false); 
            this.Split = splitOn;
        }

        public override void setSubOn(bool sub_on)
        {
            if (sub_on == this.console.SubOn)
                return;

            this.doRigCATCommand("*RSM" + VFOAMode.ToString() + ';', true, false);
            //this.SubOn = sub_on;
        }

		public override void clearRIT()
		{
			this.doRigCATCommand("*RMR0\r",false,false);
			this.RITXITOffset = 0;
		}

		public override void setRIT(bool rit)
		{
			//this.doRigCATCommand("RT" + ((rit) ? '1' : '0') + ';',true,false);
		}

		public override void setRIT(int ritOffset)
		{
			if (!this.RITOffsetInitialized || ritOffset == this.RITXITOffset)
				return;

			// If offsets have opposite polarity or difference from 0 is less,
			// clear RIT, first.
			if (ritOffset == 0 || ritOffset < 0 && this.RITXITOffset > 0 ||
				ritOffset > 0 && this.RITXITOffset < 0 ||
				Math.Abs(ritOffset) < Math.Abs(this.RITXITOffset - ritOffset))
			{
                this.doRigCATCommand("*RMR0\r", true, false);
				this.RITXITOffset = 0;
				Thread.Sleep(this.hw.RigTuningPollingInterval);
			}

			for (int count = Math.Abs(ritOffset - this.RITXITOffset) / 10; count > 0; count--)
			{
                this.doRigCATCommand("*RMR" + ritOffset +'\r', true, false);

				if (count > 1)
					Thread.Sleep(this.hw.RigTuningPollingInterval);
			}

			this.RITXITOffset = ritOffset;
		}

		public override void setRX1FilterWidth(int width)
		{
            if (width== this.RX1FilterWidth)
                return;

            this.RX1FilterWidth = width;

            // :NOTE: BW value is in Hz.
            this.doRigCATCommand("*RMF" + width.ToString().PadLeft(4, '0') + '\r', true, false);
        }

		public override void setRX1FilterShift(int shift)
		{
            if (shift == this.RX1FilterShift)
                return;

            this.doRigCATCommand("*RMP" + shift.ToString().PadLeft(4, '0') + '\r', true, false);
            this.RX1FilterShift = shift;
        }

        public override void setSWT(string tap)
        {
        }

        public override void setSWH(string hold)
        {
        }

        public override void sendText(string keys)
        {
        }

        public override void doMacro(string macrostring)
        {
            this.doRigCATCommand(macrostring + ';', true, false);
        }

        public override void setFilterGroup(bool filter_group)
        {
        }

		#endregion Set CAT Commands
    }
}
