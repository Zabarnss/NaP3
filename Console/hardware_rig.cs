//=============================================================================
// hardware_rig.cs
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
//
//=============================================================================
//
// Based on work by the original author: Chad Gatesman (W1CEG)
//
//=================================================================

using System.IO.Ports;
using SDRSerialSupportII;
using System.Diagnostics;


namespace NaP3
{
	public class RigHW
	{
		#region Variable Declarations

		private Console console;
		private Rig rig;

		private enum RigTypeEnum
		{
			Kenwood940,
			Kenwood950,
            K2,
			K3,
            KX3,
            Orion,
			Yaesu,
			HRD,
		}

		#endregion Variable Declarations

		#region Constructor

		public RigHW(Console console)
		{
			this.console = console;
		}

		#endregion Constructor

		#region IF Settings

		public Rig Rig
		{
			get { return this.rig; }
		}

		private string rigType = "";
		public string RigType
		{
			get { return this.rigType; }
			set
			{
				this.rigType = value;

				// :NOTE: We can only reassign the Rig if the Power is off.
				// :TODO: See if we can force a power off to do this.
				if (!this.console.PowerOn)
				{
					switch (RigHW.getRigType(this.rigType))
					{
						case RigTypeEnum.Kenwood940:
							this.rig = new KenwoodRig(this,this.console);
							break;
						case RigTypeEnum.Kenwood950:
							this.rig = new Kenwood950Rig(this,this.console);
							break;
                        case RigTypeEnum.K2:
                            this.rig = new K2Rig(this, this.console);
                            break;
                        case RigTypeEnum.K3:
							this.rig = new K3Rig(this, this.console);
							break;
						case RigTypeEnum.KX3:
							this.rig = new KX3Rig(this, this.console);
							break;
						case RigTypeEnum.Yaesu:
							this.rig = new YaesuRig(this, this.console);
							break;
						case RigTypeEnum.Orion:
							this.rig = new OrionRig(this, this.console);
							break;
						case RigTypeEnum.HRD:
							this.rig = new HRDRig(this,this.console);
							break;
					}
				}
			}
		}

		private int com_port;
		public int COMPort
		{
			get { return this.com_port; }
			set { this.com_port = value; }
		}

		private StopBits com_stop_bits;
		public StopBits COMStopBits
		{
			set { this.com_stop_bits = value; }
			get { return this.com_stop_bits; }
		}

		public SDRSerialPort.DataBits COMDataBits = SDRSerialPort.DataBits.EIGHT;
		public Parity COMParity = Parity.None;

		private int com_baud_rate;
		public int COMBaudRate
		{
			set { this.com_baud_rate = value; }
			get { return this.com_baud_rate; }
		}
        
		private int rigPollingInterval = 300;
		public int RigPollingInterval
		{
			get { return this.rigPollingInterval; }
			set { this.rigPollingInterval = value; }
		}

		private int rigTuningPollingInterval = 50;
		public int RigTuningPollingInterval
		{
			get { return this.rigTuningPollingInterval; }
			set { this.rigTuningPollingInterval = value; }
		}

		private int rigTuningCATInterval = 200;
		public int RigTuningCATInterval
		{
			get { return this.rigTuningCATInterval; }
			set { this.rigTuningCATInterval = value; }
		}

		private int rigPollingLockoutTime = 500;
		public int RigPollingLockoutTime
		{
			get { return this.rigPollingLockoutTime; }
			set { this.rigPollingLockoutTime = value; }
		}
        
		public bool rigPollVFOB = false;
		public bool RigPollVFOB
		{
			get { return this.rigPollVFOB; }
			set { this.rigPollVFOB = value; }
		}

		public bool rigPollIFFreq = false;
		public bool RigPollIFFreq
		{
			get { return this.rigPollIFFreq; }
			set { this.rigPollIFFreq = value; }
		}

		public bool rigPollFilterWidth = false;
		public bool RigPollFilterWidth
		{
			get { return this.rigPollFilterWidth; }
			set { this.rigPollFilterWidth = value; }
		}

		public bool rigPollFilterShift = false;
		public bool RigPollFilterShift
		{
			get { return this.rigPollFilterShift; }
			set { this.rigPollFilterShift = value; }
		}

		#endregion IF Settings

		#region Public Functions

        public void logGeneral(string msg)
        {
            if (this.console.SetupForm != null)
                this.console.SetupForm.logGeneral(msg);
        }

        public void logIncomingCAT(string msg)
        {
            if (this.console.SetupForm != null)
                this.console.SetupForm.logIncomingCAT(msg);
        }

        public void logOutgoingCAT(string msg)
        {
            if (this.console.SetupForm != null)
                this.console.SetupForm.logOutgoingCAT(msg);
        }

		public void DisconnectRig()
		{
			if (this.rig != null)
				this.rig.disconnect();
		}

		public void ConnectRig()
		{
			if (this.rig != null)
				this.rig.connect();
		}

		public string getRigName()
		{
			string rigName = null;
			if (this.rigType == "Ham Radio Deluxe")
			{
				if (this.rig != null && this.rig is HRDRig)
					rigName = ((HRDRig) this.rig).getRigName();

				return (rigName != null) ? rigName : "Ham Radio Deluxe";
			}
			return this.rigType;
		}

        public void triggerRigAnsInjection()
        {
            if (this.rig != null && this.rig is SerialRig)
                ((SerialRig)this.rig).rigSerialPoller.SerialRXEventHandler(this.console, new SerialRXEvent(new byte[0], 0));
        }

        #endregion Public Functions

        #region Rig Get Commands

        public void getVFOAFreq(double freq)
        {
            if (this.rig != null)
                this.rig.getVFOAFreq();
        }

        public void getVFOBFreq(double freq)
        {
            if (this.rig != null)
                this.rig.getVFOBFreq();
        }

        public void getRX1FilterWidth()
        {
            if (this.rig != null && this.RigPollFilterWidth)
                this.rig.getRX1FilterWidth();
        }

        public void getRX1FilterShift()
        {
            if (this.rig != null && this.RigPollFilterShift)
                this.rig.getRX1FilterShift();
        }

        public void getDigiMode()
        {
            if (this.rig != null)
                this.rig.getDigiMode();
        }

        public void getText()
        {
            if (this.rig != null)
                this.rig.getText();
        }


        #endregion Rig Get Commands

        #region Rig Set Commands

        public void setVFOAFreq(double freq)
		{
			if (this.rig != null)
				this.rig.setVFOAFreq(freq);
		}

		public void setVFOBFreq(double freq)
		{
			if (this.rig != null)
				this.rig.setVFOBFreq(freq);
		}

		public void setMode(DSPMode mode)
		{
			if (this.rig != null)
				this.rig.setMode(mode);
		}

		public void setDigiMode(int digimode)
		{
			if (this.rig != null)
				this.rig.setDigiMode(digimode);
		}

		public void setSplit(bool splitOn)
		{
			if (this.rig != null)
				this.rig.setSplit(splitOn);
		}

		public void setSubOn(bool sub_on)
		{
			if (this.rig != null)
				this.rig.setSubOn(sub_on);
		}

		public void setRIT(bool rit)
		{
			if (this.rig != null)
				this.rig.setRIT(rit);
		}

		public void setRIT(int ritOffset)
		{
			if (this.rig != null)
				this.rig.setRIT(ritOffset);
		}

		public void setRX1FilterWidth(int width)
		{
			// :NOTE: VAR2 is used as an override and does not sync.
			if (this.rig != null && this.RigPollFilterWidth)
				this.rig.setRX1FilterWidth(width);
		}

		public void setRX1FilterShift(int shift)
		{
			// :NOTE: VAR2 is used as an override and does not sync.
			if (this.rig != null && this.RigPollFilterShift)
				this.rig.setRX1FilterShift(shift);
		}

        public void setFilterGroup(bool filter_group)
        {
            this.rig.setFilterGroup(filter_group);
        }

        public void setSWT(string tap)
        {
            this.rig.setSWT(tap);
        }

        public void setSWH(string hold)
        {
            this.rig.setSWH(hold);
        }

        public void SendText(string keys)
        {
            this.rig.sendText(keys);
        }

        public void doMacro(string macrostring)
        {
            this.rig.doMacro(macrostring);
        }

        #endregion Rig Set Commands

        #region Rig Defaults

        public int defaultBaudRate()
		{
			if (this.rig != null)
				return this.rig.defaultBaudRate();

			return 4800;
		}

		public bool needsPollVFOB()
		{
			if (this.rig != null)
				return this.rig.needsPollVFOB();

			return false;
		}

		public bool supportsIFFreq()
		{
			if (this.rig != null)
				return this.rig.supportsIFFreq();

			return false;
		}

		public bool supportsFilterWidth()
		{
			if (this.rig != null)
				return this.rig.supportsFilterWidth();

			return false;
		}

		public bool supportsFilterShift()
		{
			if (this.rig != null)
				return this.rig.supportsFilterShift();

			return false;
		}

		public int iqSwapFreq()
		{
			if (this.rig != null)
				return this.rig.iqSwapFreq();

			return -1;
		}

		public double minFreq()
		{
			if (this.rig != null)
				return this.rig.minFreq();

			return 0.1;
		}

		public double maxFreq()
		{
			if (this.rig != null)
				return this.rig.maxFreq();

			return 30.0;
		}

		public bool hasSerialConnection()
		{
			return (this.rig == null || !(this.rig is HRDRig));
		}

		public bool hasCWL()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasCWL();
		}

		public bool hasCWU()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasCWU();
		}

		public bool hasFSKL()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasFSKL();
		}

		public bool hasFSKU()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasFSKU();
		}

		public bool hasPKTL()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasPKTL();
		}

		public bool hasPKTU()
		{
			if (this.rig == null)
				return true;

			return this.rig.hasPKTU();
		}

		#endregion Rig Defaults

		#region Private Functions

		private static RigTypeEnum getRigType(string rigType)
		{
			switch (rigType)
			{
				case "Kenwood TS-940S":
					return RigTypeEnum.Kenwood940;
				case "Kenwood TS-950":
					return RigTypeEnum.Kenwood950;
                case "Elecraft K2":
                    return RigTypeEnum.K2;
                case "Elecraft K3":
					return RigTypeEnum.K3;
				case "Elecraft KX3":
					return RigTypeEnum.KX3;
				case "Yaesu FT-950":
				case "Yaesu FT-2000":
				case "Yaesu FT-5000":
					return RigTypeEnum.Yaesu;
				case "TenTec Orion":
					return RigTypeEnum.Orion;
				case "Ham Radio Deluxe":
					return RigTypeEnum.HRD;
				default:
					return RigTypeEnum.Kenwood940;
			}
		}

		#endregion Private Functions

		#region Overrided Configurations

		#endregion Overrided Configurations

    }
}
