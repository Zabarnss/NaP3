//=============================================================================
// K2Rig.cs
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
	public class K2Rig : KenwoodRig
	{
		new public enum Mode
		{
			LSB = 1,
			USB = 2,
			CWL = 3,
			DIGL = 6,
			CWU = 7,
			DIGU = 9,
		}

		public K2Rig(RigHW hw,Console console)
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
			return 4800;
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

		public override int iqSwapFreq()
		{
			return 19;
		}

		public override double minFreq()
		{
			return 1.0;
		}

		public override double maxFreq()
		{
			return 30.0;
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
            this.doRigCATCommand("FW;");
		}

		public override void getPreampState()
		{
			this.doRigCATCommand("PA;");
		}

		public override void getAttenState()
		{
			this.doRigCATCommand("RA;");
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

        public override void setVFOA()
        {
            //this.doRigCATCommand("FR0;", false, false);
        }

        public override void setVFOB()
        {
            //this.doRigCATCommand("FR1;", false, false);
        }

		public override void setSplit(bool splitOn)
		{
			if (!this.active || this.Split == splitOn)
				return;

			this.doRigCATCommand("FT" + ((splitOn) ? '1' : '0') + ';',true,false);
			this.Split = splitOn;
		}

		public override void setRX1FilterWidth(int width)
		{
            if (width == this.RX1FilterWidth)
                return;

            this.RX1FilterWidth = width;

            int filter = this.console.K2Filter;

			// :NOTE: FWxxxxn sets filter to n (1 to 4)
            this.doRigCATCommand("FW" + width.ToString().PadLeft(4, '0') + filter.ToString() + ';', true, false);
		}

        /*
		public override void setSW(string nn)
		{
			this.doRigCATCommand("SW" + nn + ';');
		}
        */

		#endregion Set CAT Commands
	}
}
