//=============================================================================
// K3Rig.cs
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
	public class K3Rig : KenwoodRig
	{
		new public enum Mode
		{
			LSB = 1,
			USB = 2,
			CWL = 3,
			FM = 4,
			AM = 5,
			DIGL = 6,
			CWU = 7,
			DIGU = 9,
		}

		public K3Rig(RigHW hw,Console console)
			: base(hw,console)
		{
		}

		#region Initialization

		protected override void setRTS()
		{
			this.SIO.setRTS(false);
		}
		
		#endregion Initialization

		#region Defaults & Supported Functions

		public override int defaultBaudRate()
		{
			return 38400;
		}

		public override bool needsPollVFOB()
		{
			return true;
		}

		public override bool supportsIFFreq()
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

		public override int iqSwapFreq()
		{
			return 48;
		}

		public override double minFreq()
		{
			return 0.1;
		}

		public override double maxFreq()
		{
			return 54.0;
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
					return (int) Mode.CWL;
				case DSPMode.CWU:
					return (int) Mode.CWU;
				case DSPMode.FMN:
					return (int) Mode.FM;
				case DSPMode.AM:
					return (int) Mode.AM;
				case DSPMode.DIGU:
					return (int) Mode.DIGU;
				case DSPMode.DIGL:
					return (int) Mode.DIGL;
				default:
					return (int) Mode.LSB;
			}
		}

		public override void setConsoleModeFromString(string mode)
		{
			switch (mode)
			{
				case "1":								
					this.console.RX1DSPMode = DSPMode.LSB;
					break;
				case "2":
					this.console.RX1DSPMode = DSPMode.USB;
					break;
				case "3":
					this.console.RX1DSPMode = DSPMode.CWL;
					break;
				case "4":
					this.console.RX1DSPMode = DSPMode.FMN;
					break;
				case "5":
				    this.console.RX1DSPMode = DSPMode.AM;
                    break;
				case "6":
					this.console.RX1DSPMode = DSPMode.DIGL;
					break;
				case "7":
					this.console.RX1DSPMode = DSPMode.CWU;
					break;
				case "9":
					this.console.RX1DSPMode = DSPMode.DIGU;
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
            return false;
        }

        public override bool hasPKTU()
        {
            return false;
        }

		#endregion Defaults & Supported Functions

		#region Get CAT Commands

		public override void getRX1FilterWidth()
		{
			this.doRigCATCommand("BW;");
		}

		public override void getPitchFreq()
		{
			this.doRigCATCommand("CW;");
		}

        public override void getText()
        {
            this.doRigCATCommand("TB;");
        }

        public override void getDigiMode()
        {
            this.doRigCATCommand("DT;");
        }

        public override void getIcons()
        {
            this.doRigCATCommand("IC;");
        }

		public override void getIFFreq()
		{
			this.doRigCATCommand("FI;",false,false);
		}

		public override void getRX1FilterShift()
		{
			this.doRigCATCommand("IS;");
		}

        public override void getPreampState()
        {
            this.doRigCATCommand("PA;");
        }

        public override void getAttenState()
        {
            this.doRigCATCommand("RA;");
        }

		public override void getSubRX()
		{
			this.doRigCATCommand("SB;");
		}

        public override void getTX()
        {
        }

        public override void getTXVFO()
        {
        }

		#endregion Get CAT Commands

		#region Set CAT Commands

        public override void setK(string cmode)
        {
            this.doRigCATCommand("K" + cmode + ";");
        }

        public override void setMode(DSPMode mode)
        {
            int setMode = this.getModeFromDSPMode(mode);

            if (!this.active || this.VFOAMode == setMode)
                return;

            this.VFOAMode = setMode; // do DT too, to workaround the DT 'reverts to last set' bug
            //if (console.K3 && (setMode == 6 || setMode == 9))
                this.doRigCATCommand("MD" + setMode + ';' + "DT" + VFOADigiMode + ';' + ';', true, false);
            //else
            //    this.doRigCATCommand("MD" + setMode + ';', true, false);
        }

        public override void setDigiMode(int digimode)
        {
            if (!this.active || this.VFOADigiMode == digimode)
                return;

            this.doRigCATCommand("DT" + digimode + ';', true, false);
            this.VFOADigiMode = digimode;
        }

		public override void setSplit(bool splitOn)
		{
			if (!this.active || this.Split == splitOn)
				return;
            if (splitOn)
			    this.doRigCATCommand("FT1;",true,false); // tx on VFOB
            else
			    this.doRigCATCommand("FR0;",true,false); // Elecraft say use this to cancel split
			this.Split = splitOn;
		}

        public override void setSubOn(bool sub_on)
        {
            if (sub_on == this.console.SubOn)
                return;

            this.doRigCATCommand("SB" + ((sub_on) ? '1' : '0') + ';', true, false);
            //this.SubOn = sub_on;
        }

		public override void setVFOA()
		{
			// :TODO:
		}

		public override void setVFOB()
		{
			// :TODO:
		}

		public override void setRX1FilterWidth(int width)
		{
			if (width/10 == this.RX1FilterWidth/10)
				return;

			this.RX1FilterWidth = width;

			// :NOTE: BW value is in 10Hz.
			width /= 10;
            this.doRigCATCommand("BW" + width.ToString().PadLeft(4, '0') + ';', true, false);
		}

		public override void setRX1FilterShift(int shift)
		{
			if (shift == this.RX1FilterShift)
				return;

			this.RX1FilterShift = shift;

			this.doRigCATCommand("IS" + shift.ToString().PadLeft(5,'0') + ';', true, false);
		}

		public override void setSWT(string tap)
		{
            this.doRigCATCommand("SWT" + tap + ';', true, false);
		}

		public override void setSWH(string hold)
		{
            this.doRigCATCommand("SWH" + hold + ';', true, false);
		}

		public override void sendText(string keys)
		{
            this.doRigCATCommand("KY " + keys + ';', true, false);
		}

		public override void doMacro(string macrostring)
		{
            this.doRigCATCommand(macrostring + ';', true, false);
		}

		#endregion Set CAT Commands
	}
}
