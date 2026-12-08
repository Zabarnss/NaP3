//=============================================================================
// RigCATCommands.cs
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
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;


namespace NaP3
{
	public class RigCATEventArgs : EventArgs
	{
		public RigCATEventArgs() { }
	}

	public class RigCATCommands
	{
		#region Variable Definitions

        private Console console;
		private RigHW hw;
		private SerialRig rig;
		private RigCATParser parser;
        protected string separator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

		#endregion Variable Definitions

		#region Constructors

		public RigCATCommands(Console c, RigHW hw, SerialRig rig, RigCATParser parser)
		{
            console = c;
            this.hw = hw;
            this.rig = rig;
            this.parser = parser;

        }

		#endregion Constructors

        #region CAT Commands

        public string BW(string s)
		{
			int width = int.Parse(s);

			// Store Filter Width Status for RigSerialPoller Performance.
			this.rig.RX1FilterWidthChanged = (width != this.rig.RX1FilterWidth/10);

			if (width == this.rig.RX1FilterWidth/10 || width > 1998) // avoid the K3 autotrack bug
				return null;

			width *= 10;

			// Set the cache value, first, so that setting the UI filter
			// doesn't trigger changing it on the rig.
			this.rig.RX1FilterWidth = width;
            this.console.RX1FilterWidth = width;
            this.console.DoWidthShift();

			return null;
		}

        public string CW(string s)
        {
            int pitch = int.Parse(s);

            if (pitch == this.rig.CWPitch / 10)
                return null;

            pitch *= 10;

            this.rig.CWPitch = pitch;
            this.console.CWPitch = pitch;

            return null;
        }

        public string DT(string s)
        {
            int digimode = (s[0]) - '0';

            if (digimode == this.rig.VFOADigiMode)
                return null;

            this.rig.VFOADigiMode = digimode;
            this.console.DigiMode = digimode;

            return null;
        }

        public string EX(string s)
        {
            int pkt_offset = int.Parse(s.Substring(3, 5));

            if (pkt_offset == this.rig.PKToffset)
                return null;

            this.rig.PKToffset = pkt_offset;
            this.console.PKToffset = pkt_offset;

            return null;
        }

		// Sets or reads the frequency of VFO A
		public string FA(string s)
		{
			if (this.rig is YaesuRig)
				s = s.PadLeft(11,'0');

			this.changeVFOA(s);
			return null;
		}

		// Sets or reads the frequency of VFO B
		public string FB(string s)
		{
			if (this.rig is YaesuRig)
				s = s.PadLeft(11, '0');

			this.changeVFOB(s);
			return null;
		}

        public string FI(string s)
        {
            // only the K3 makes this call
            // NB: roofing filter offsets are factored in by the firmware
            // :NOTE: K3 IF Frequency is 8210000 Hz plus the value returned by FI
            int fi = int.Parse(s);

            int freq = 8210000 + fi;
            // K3 IF centre freq = 8215000
            freq = 8215000 - freq;

            double ifFreq = ((double)freq) / 1000000 + this.console.globalIFOffset;

            double ifMode = 0;

            switch ((K3Rig.Mode)this.rig.VFOAMode)
            {
                case K3Rig.Mode.LSB:
                    ifMode = this.console.IFLSB;
                    break;
                case K3Rig.Mode.USB:
                    ifMode = this.console.IFUSB;
                    break;
                case K3Rig.Mode.CWL:
                    ifMode = this.console.IFCWL;
                    break;
                case K3Rig.Mode.CWU:
                    ifMode = this.console.IFCWU;
                    break;
                case K3Rig.Mode.FM:
                    ifMode = this.console.IFFM;
                    break;
                case K3Rig.Mode.AM:
                    ifMode = this.console.IFAM;
                    break;
                case K3Rig.Mode.DIGU:
                    ifMode = this.console.IFFSKU;
                    break;
                case K3Rig.Mode.DIGL:
                    ifMode = this.console.IFFSKL;
                    break;
            }

            ifFreq += ifMode;

            if (this.console.IQSwapped)
                ifFreq = -ifFreq;

            switch ((K3Rig.Mode)this.rig.VFOAMode)
            {
                case K3Rig.Mode.CWL:
                    ifFreq += (double)this.rig.CWPitch * 0.0000010;
                    break;
                case K3Rig.Mode.CWU:
                    ifFreq -= (double)this.rig.CWPitch * 0.0000010;
                    break;
                case K3Rig.Mode.DIGL:
                    if (this.rig.VFOADigiMode == 1 || this.rig.VFOADigiMode == 2)       // asymmetric mode
                        ifFreq += (double)((this.console.DigiModeOffset - 85) * 0.0000010);
                    else if (this.rig.VFOADigiMode == 3)
                        ifFreq -= (double)this.console.DigiModeOffset * 0.0000010;
                    break;
                case K3Rig.Mode.DIGU:
                    if (this.rig.VFOADigiMode == 1 || this.rig.VFOADigiMode == 2)
                        ifFreq -= (double)((this.console.DigiModeOffset - 85) * 0.0000010);
                    else if (this.rig.VFOADigiMode == 3)
                        ifFreq += (double)this.console.DigiModeOffset * 0.0000010;
                    break;
            }

            if (this.console.IFFreq != ifFreq)
                this.console.IFFreq = ifFreq;

            return null;
        }

		public string FR(string s)
		{
			bool rx_vfob = false;
            if (this.hw.getRigName() == "Yaesu FT-2000" || this.hw.getRigName() == "Yaesu FT-5000")
                rx_vfob = (s[0] == '2');
            if (this.hw.getRigName() == "Yaesu FT-950")
                rx_vfob = (s[0] == '4');
			
			if (this.rig.YSubOn != rx_vfob)
            {
                this.rig.YSubOn = rx_vfob;
                this.console.SubOn = rx_vfob;
            }

			return null;
		}

		public string FT(string s)
		{
			bool split = (s[0] == '1');
			
			if (this.rig.Split != split)
            {
                this.rig.Split = split;
                this.console.VFOSplit = split;
                this.rig.setSplit(split);
            }
			return null;
		}

        public string FW(string s)
        {
            if (!(this.rig is K2Rig))
                return null;
            // For K2 width+filter+af filter = xxxxnm where xxxx is width, n is filter number,
            // m is af filter, width+filter matches set command
            int width = int.Parse(s.Substring(0, 4));
            //int k2_filter = s[4] - '0';
            //int af_filter = s[5] - '0';

            // Store Filter Width Status for RigSerialPoller Performance.
            this.rig.RX1FilterWidthChanged = (width != this.rig.RX1FilterWidth);

            if (width == this.rig.RX1FilterWidth)
                return null;

            // Set the cache value, first, so that setting the UI filter
            // doesn't trigger changing it on the rig.
            this.rig.RX1FilterWidth = width;
            //this.console.K2Filter = k2_filter;
            this.console.RX1FilterWidth = width;
            this.console.DoWidthShift();

            return null;
        }

        // Reads K3 icon bitmap
        public string IC(string s)
        {
            byte[] icons = Encoding.GetEncoding(1252).GetBytes(s);

            byte a = icons[0];
            byte b = icons[1];
            byte c = icons[2];
            byte d = icons[3];
            byte e = icons[4];

            // mask bits
            if (this.console.K3ams != ((d & 0x08) == 8))
                this.console.K3ams = ((d & 0x08) == 8);

            if (this.console.AMS_usb != ((e & 0x20) == 32))
                this.console.AMS_usb = ((e & 0x20) == 32);

            if (this.console.K3FilterII != ((a & 0x01) == 1))
                this.console.K3FilterII = ((a & 0x01) == 1);

            if (this.console.K3fm != 0 && (((d & 0x01) != 1) && ((d & 0x02) != 2)))
                this.console.K3fm = 0;
            if (this.console.K3fm != 1 && ((d & 0x01) == 1))
                this.console.K3fm = 1;
            if (this.console.K3fm != 2 && ((d & 0x02) == 2))
                this.console.K3fm = 2;

            //if (!(this.rig is KX3Rig) && this.console.Linked != ((b & 0x40) == 64)) // Linked
            //    this.console.Linked = ((b & 0x40) == 64);
            this.rig.Icons = icons;

            return null;
        }

		// Reads the transceiver status
		public string IF(string s)
		{
			if (this.rig is YaesuRig)
			{
				bool rit = (s[16] == '1');
				bool xit = (s[17] == '1');
				int ritxitOffset = int.Parse(s.Substring(11, 5));
				char vfo = s[19];
                int mode = s[18] - '0';
				string yaesu_mode = s[18].ToString();
                if (yaesu_mode == "A")
                    mode = 10;
                if (yaesu_mode == "B")
                    mode = 11;
                if (yaesu_mode == "C")
                    mode = 12;
                if (yaesu_mode == "D")
                    mode = 13;

				// Frequency
				// :NOTE: Store Frequency Status for RigSerialPoller Performance.
				string frequency = s.Substring(3, 8).PadLeft(11, '0');

				// :NOTE: When RIT is on, some rigs return Current VFO Frequency + RIT.
				//        We need to revert the RIT Offset from the Frequency.
				if (this.rig.ritAppliedInIFCATCommand() && rit)
					frequency = (int.Parse(frequency) - ritxitOffset).ToString().PadLeft(11, '0');

				if (vfo == '0')
				{
					this.rig.VFO = 0;
					this.changeVFOA(frequency);

					// Mode
					if (this.rig.VFOAMode != mode)
					{
						this.rig.VFOAMode = mode;
						this.rig.setConsoleModeFromString(yaesu_mode);
					}
				}

				// RIT
				if (this.console.RITOn != rit)
					this.console.RITOn = rit;
                // XIT
                if (this.console.XITOn != xit)  // f5vnb: both RIT and XIT
                    this.console.XITOn = xit;

				bool changeRITXIT = false;
				if (this.rig.RITXITOffset != ritxitOffset)
					changeRITXIT = true;

				this.rig.RITXITOffset = ritxitOffset;

				if (changeRITXIT)
                    this.console.RITXITValue = ritxitOffset;

				this.rig.RITOffsetInitialized = true;
			}
			else // not Yaesu)
			{
				bool rit = (s[21] == '1');
                bool xit = (s[22] == '1');  // f5vnb: added XIT
				int ritxitOffset = int.Parse(s.Substring(16, 5));
                bool tx = (s[26] == '1');
				int mode = s[27] - '0';
                string extended_mode = s[27].ToString();
                if (extended_mode == "A")
                    mode = 10;
                if (extended_mode == "B")
                    mode = 11;
                char vfo = s[28];
                int digimode = s[32] - '0'; // only K3

				// Frequency
				// :NOTE: Store Frequency Status for RigSerialPoller Performance.
				// :TODO: Deal with vfo = 2 or 3
				string frequency = s.Substring(0, 11);

				// :NOTE: When RIT is on, some rigs return Current VFO Frequency + RIT.
				//        We need to revert the RIT Offset from the Frequency.
				if (this.rig.ritAppliedInIFCATCommand() && rit)
					frequency = (int.Parse(frequency) - ritxitOffset).ToString().PadLeft(11, '0');
				if (vfo == '0')
				{
					this.rig.VFO = 0;
                    this.changeVFOA(frequency);

					// Mode
					if (this.rig.VFOAMode != mode)
					{
                        this.rig.VFOAMode = mode;
						this.rig.setConsoleModeFromString(extended_mode);
					}
                    // Digimode
                    if (this.rig is K3Rig && this.rig.VFOADigiMode != digimode)
                    {
                        this.rig.VFOADigiMode = digimode;
                        this.console.DigiMode = digimode;
                    }
				}
				else if (vfo == '1')
				{
					// Force the Rig on VFO-A to conform to the way NaP3 handles RX1
					this.rig.setVFOA();
					this.rig.VFO = 1;
                    this.changeVFOB(frequency);
					this.rig.VFO = 0;

					// Mode
					this.rig.VFOBMode = mode;
				}

				// RIT
				if (this.console.RITOn != rit)
					this.console.RITOn = rit;
                // XIT
                if (this.console.XITOn != xit)  // f5vnb: doing both RIT and XIT for non-Yaesu
                    this.console.XITOn = xit;

				bool changeRITXIT = false;
				if (this.rig.RITXITOffset != ritxitOffset)
					changeRITXIT = true;

				// Control VFO-B when RIT and XIT are off
				if (this.rig.useRITForVFOB())
				{
					if (!rit && s[22] == '0')   // i.e. XIT is off
					{
						int offsetDiff = ritxitOffset - this.rig.RITXITOffset;
						this.rig.RITXITOffset = ritxitOffset;

						if (offsetDiff != 0)
						{
							frequency = (int.Parse(this.rig.VFOBFrequency) +
								offsetDiff).ToString().PadLeft(11, '0');

							this.rig.setVFOBFreq(frequency);
							this.changeVFOB(frequency);
						}

						// Reset RIT when it gets close to 9.990 max.
						if (Math.Abs(ritxitOffset) > 8000)
						{
							this.rig.clearRIT();
							this.rig.RITXITOffset = 0;
						}
					}
					else
						this.rig.RITXITOffset = ritxitOffset;
				}
				else
					this.rig.RITXITOffset = ritxitOffset;

                if (changeRITXIT)
                    this.console.RITXITValue = ritxitOffset;

				this.rig.RITOffsetInitialized = true;

				// RX/TX
                this.setTX(tx);

				// Split
				bool split = (s[30] == '1');
				if (this.rig.Split != split)
				{
					this.rig.Split = split;
                    this.console.VFOSplit = split;
				}
			}

			return null;
		}

        private int last_shift = 0; // to doctor IFFreq incrementally.
        public string IS(string s)
        {
            int shift = 0;
            if (this.rig is K3Rig)
                shift = int.Parse(s.Substring(1, 4));
            else if (this.rig is YaesuRig)
                shift = int.Parse(s.Substring(1, 5));

            // Store Filter Shift Status for RigSerialPoller Performance.
            this.rig.RX1FilterShiftChanged = (shift != this.rig.RX1FilterShift);

            if (shift == this.rig.RX1FilterShift)
                return null;

            // Set the cache value, first, so that setting the UI filter
            // doesn't trigger changing it on the hw.
            this.rig.RX1FilterShift = shift;

            double shift_change = (double)(shift - last_shift) * 0.0000010;
            if (this.rig is YaesuRig)
            {
                switch (this.rig.VFOAMode)
                {
                    case 1: // LSB
                    case 7: // CWL
                    case 6: // RTTY-L
                    case 8: // PKT-L
                        this.console.IFFreq += shift_change;
                        break;
                    case 2: // USB
                    case 3: // CWU
                    case 9: // RTTY-U
                    case 12: // PKT-U
                        this.console.IFFreq -= shift_change;
                        break;
                    //  following cases do not respond to shift control
                    case 4: // FM
                    case 11: // FM-N
                    case 10: // PKT-FM
                    case 5: // AM
                    case 13: // AM-N
                        break;
                }
                last_shift = shift;
            }

            this.console.RX1FilterShift = shift;
            this.console.DoWidthShift();

            return null;
        }

        // Reads Yaesu CW pitch
        public string KP(string s)
        {
            int pitch_index = int.Parse(s);
            int pitch = LookupYaesuPitch(pitch_index);

            if (pitch == this.console.CWPitch)
                return null;

            this.console.CWPitch = pitch;

            return null;
        }

        // Sends K3 text to data
        public string KY(string s)
        {
            return null;
        }

		public string MD(string s)
		{
			int mode = ((this.rig is YaesuRig) ? s[1] : s[0]) - '0';

			if (this.rig.VFOAMode != mode)
			{
				this.rig.VFOAMode = mode;
				this.rig.setConsoleModeFromString(s);
			}

			return null;
		}

        // Reads Yaesu narrow filter status
		public string NA(string s)
		{
			bool filter_group = Convert.ToBoolean(s[1] - '0');

            if (this.rig.FilterGroup!= filter_group)
            {
                this.rig.FilterGroup = filter_group;
                this.console.YaesuNAR = filter_group; // true = Yaesu main RX is NARrow
            }

			return null;
		}

        public string PA(string s)
        {
            // 
            int preamp_on = 0;
            if (this.rig is YaesuRig)
                preamp_on = s[1] - '0';
            else
                preamp_on = s[0] - '0';

            if (this.rig.PreampOn == preamp_on)
                return null;
            else
            {
                this.rig.PreampOn = preamp_on;
                /*if (preamp_on == 1 && !(this.rig is YaesuRig))
                {
                    if (this.rig is K3Rig)
                        preamp_on = 4;  // K3 and KX3
                    else if (this.rig is K2Rig || this.rig is KenwoodRig)
                        preamp_on = 5;  // K2
                }*/

                this.console.PreampOn = preamp_on;
            }

            return null;
        }

        public string RA(string s)
        {
            int atten_on = s[1] - '0'; // Yaesu, Kenwood, K3
            switch (s)
            {
                case "00":
                    atten_on = 0;   // Yaesu, Kenwood, K3, K3S
                    break;
                case "01":
                    atten_on = 1;   // Yaesu, Kenwood, K3. K3S
                    break;
                case "05":
                    atten_on = 5;   // K3S
                    break;
                case "10":
                    atten_on = 10;   // K3S
                    break;
                case "15":
                    atten_on = 15;   // K3S
                    break;
                default:
                    atten_on = s[1] - '0';
                    break;
            }

            if (this.rig.AttenOn != atten_on)
            {
                this.rig.AttenOn = atten_on;

                this.console.AttenOn = atten_on;
            }

            return null;
        }

        // Reads K3 SubRX, KX3 dual watch
		public string SB(string s)
		{
			bool sub_on = Convert.ToBoolean(s[0] - '0');

            if (this.rig.SubOn != sub_on)
            {
                this.rig.SubOn = sub_on;
                this.console.SubOn = sub_on;
            }

			return null;
		}

        // Reads Yaesu bandwidth
        public string SH(string s)
        {
            int width = 0;
            if (this.console.Yaesu)
            {
                width = LookupYaesuWidth(int.Parse(s.Substring(1, 2)));

                // Store Filter Width Status for RigSerialPoller Performance.
                this.rig.RX1FilterWidthChanged = (width != this.rig.RX1FilterWidth);

                if (width == this.rig.RX1FilterWidth)
                    return null;

                // Set the cache value, first, so that setting the UI filter
                // doesn't trigger changing it on the rig.
                this.rig.RX1FilterWidth = width;
                this.console.RX1FilterWidth = width;
            }
            this.console.DoWidthShift();

            return null;
        }

		public string TB(string s)
		{
            char[] data = s.ToCharArray();
            this.console.RX_Text(data);
			return null;
		}

		public string TQ(string s)
		{
			this.setTX(s[0] == '1');

			return null;
		}

		public string TX(string s)
		{
			this.setTX(s[0] != '0');

			return null;
        }

        #region Orion CAT Commands

        // Sets or reads the frequency of VFO A
        public string AF(string s)
        {
            s = s.PadLeft(8, '0');
            this.changeVFOA(s);
            return null;
        }

        // Sets or reads the frequency of VFO B
        public string BF(string s)
        {
            s = s.PadLeft(8, '0');
            this.changeVFOB(s);
            return null;
        }

        public string CT(string s) // cw pitch
        {
            int pitch = int.Parse(s);

            if (pitch == this.rig.CWPitch)
                return null;

            this.rig.CWPitch = pitch;
            this.console.CWPitch = pitch;

            return null;
        }

        public string KV(string s) // split
        {
            bool split = ((s[0] == 'A' && s[2] == 'B') ||(s[0] == 'B' && s[2] == 'A'));

            if (this.rig.Split != split)
            {
                this.rig.Split = split;
                this.console.VFOSplit = split;
                this.rig.setSplit(split);
            }
            return null;
        }

        public string RME(string s) // preamp
        {
            //
            int preamp_on = s[0] - '0';

            if (this.rig.PreampOn == preamp_on)
                return null;

            if (this.rig.PreampOn != preamp_on)
            {
                this.rig.PreampOn = preamp_on;
                if (preamp_on == 1 )
                    preamp_on = 6; // convert to Orion case

                this.console.PreampOn = preamp_on;
            }

            return null;
        }

        public string RMF(string s) // width
        {
            int width = int.Parse(s);

            // Store Filter Width Status for RigSerialPoller Performance.
            this.rig.RX1FilterWidthChanged = (width != this.rig.RX1FilterWidth);

            if (width == this.rig.RX1FilterWidth)
                return null;

            // Set the cache value, first, so that setting the UI filter
            // doesn't trigger changing it on the rig.
            this.rig.RX1FilterWidth = width;
            this.console.RX1FilterWidth = width;
            this.console.DoWidthShift(); // RMF

            return null;
        }

        public string RMM(string s) // mode
        {
            int mode = s[0] - '0';

            if (this.rig.VFOAMode != mode)
            {
                this.rig.VFOAMode = mode;
                this.rig.setConsoleModeFromString(s);
            }

            return null;
        }

        public string RMP(string s) // pbt
        {
            int shift = int.Parse(s);

            // Store Filter Shift Status for RigSerialPoller Performance.
            this.rig.RX1FilterShiftChanged = (shift != this.rig.RX1FilterShift);

            if (shift == this.rig.RX1FilterShift)
                return null;

            // Set the cache value, first, so that setting the UI filter
            // doesn't trigger changing it on the hw.
            this.rig.RX1FilterShift = shift;

            double shift_change = (double)(shift - last_shift) * 0.0000010;
            if (this.rig is OrionRig)
            {
                switch (this.rig.VFOAMode)
                {
                    case 0: // LSB
                    case 3: // LCW
                    case 6: // FSK
                        this.console.IFFreq -= shift_change; // shift sign, sigh!
                        break;
                    case 1: // USB
                    case 2: // UCW
                        this.console.IFFreq -= shift_change;
                        break;
                    //  following cases do not respond to shift control
                    case 4: // FM
                    case 5: // AM
                        break;
                }
                last_shift = shift;
            }

            this.console.RX1FilterShift = shift;
            this.console.DoWidthShift(); // RMP Orion

            return null;
        }

        public string RMR(string s) // RIT
        {
            // RIT
            int rit_value = Int32.Parse(s);

             if (this.rig.RITXITOffset != rit_value)
             {
                 if (rit_value != 0)
                     this.console.RITOn = true;
                  else
                     this.console.RITOn = false;
                this.rig.RITXITOffset = rit_value;
                this.console.RITXITValue = rit_value;
            }

            this.rig.RITOffsetInitialized = true;

            return null;
        }

        public string RMT(string s) // atten
        {
            int atten_on = s[0] - '0'; // Orion

            if (this.rig.AttenOn != atten_on)
            {
                this.rig.AttenOn = atten_on;

                this.console.AttenOn = atten_on;
            }

            return null;
        }

        public string RMX(string s) // XIT
        {
            // XIT NOT implemented
            /*int xit_value = Int32.Parse(s);

            if (this.rig.RITXITOffset != xit_value)
            {
                if (xit_value != 0)
                    this.console.XITOn = true;
                else
                    this.console.XITOn = false;
                this.rig.RITXITOffset = xit_value;
                this.console.RITXITValue = xit_value;
            }

            this.rig.RITOffsetInitialized = true;*/

            return null;
        }

        public string SR(string s) // in rx mode
        {
            // "M" in rx
            if (s[0] == 'M')
                this.setTX(false);

            return null;
        }

        public string ST(string s) // in tx mode
        {
            // "F" in tx
            if (s[0] == 'F')
                this.setTX(true);

            return null;
        }

        #endregion Orion CAT Commands

        #endregion CAT Commands

        #region CAT Functions

        private void changeVFOA(string s)
		{
			if (this.rig.VFO != 0 || s != this.rig.VFOAFrequency)
			{
                double freq = 7.0;
                freq = double.Parse(s.Insert(5,separator));
                if (freq > 148 && this.console.K3ams) // avoid K3 autotrack bug
                    return;
				this.console.txtVFOAFreq.Text = freq.ToString("f6");
				this.console.txtVFOAFreq_LostFocus(this,new RigCATEventArgs());
			}

			// Store Frequency Status for RigSerialPoller Performance.
			this.rig.VFOAFrequencyChanged = (this.rig.VFOAFrequency != s);

			this.rig.VFOAFrequency = s;
		}

		private void changeVFOB(string s)
		{
            if (this.rig.VFO != 1 || s != this.rig.VFOBFrequency)
			{
                double freq = 7.0;
                freq = double.Parse(s.Insert(5, separator));
                if (freq > 148 && this.console.K3ams) // avoid K3 autotrack bug
                    return;
                this.console.txtVFOBFreq.Text = freq.ToString("f6");
				this.console.txtVFOBFreq_LostFocus(this,new RigCATEventArgs());
			}

			// Store Frequency Status for RigSerialPoller Performance.
			this.rig.VFOBFrequencyChanged = (this.rig.VFOBFrequency != s);

			this.rig.VFOBFrequency = s;
		}

		private void setTX(bool tx)
		{
            if (!this.console.CacheTX && tx)    // from rx to tx
            {
                if (this.console.MUT)           // chkMUT already checked
                    this.rig.TXWithMute = true; // cache chkMUT
                else
                {
                    this.rig.TXWithMute = false;    // reset cache chkMUT
                    this.console.MUT = true;        // check chkMUT
                }
            }
            else if (this.console.CacheTX && !tx)   // from rx to tx
            {
                if (!this.rig.TXWithMute)       // only if chkMUT cache false
                    this.console.MUT = false;   // uncheck chkMUT
                }

            // On RX/TX change, set the console's CacheTX
            if (!this.console.CacheTX && tx || this.console.CacheTX && !tx)
                this.console.CacheTX = tx;
        }

        #endregion CAT Functions

        #region Helper methods

        private int LookupYaesuWidth(int width_index)
        {
            int width = 0;
            // and now, more Yaesu chaos
            if (this.hw.getRigName() == "Yaesu FT-950")
            {
                switch (this.rig.VFOAMode)
                {
                    case 1: // LSB
                    case 2: // USB
                        switch (width_index)
                        {
                            case 00:
                                // why is this *and* other values the default width, Yaesu? 
                                // width = 2400; // wide
                                // width = 1800; // narrow
                                break;
                            case 01:
                            case 02:
                            case 03:
                                width = width_index * 200;
                                break;
                            case 04:
                            case 05:
                            case 06:
                                width = ((width_index - 4) * 250) + 850;
                                break;
                            case 07:
                            case 08:
                            case 09:
                            case 10:
                            case 11:
                            case 12:
                            case 13:
                                width = ((width_index - 7) * 150) + 1500;
                                break;
                            case 14:
                                width = 2450;
                                break;
                            case 15:
                            case 16:
                            case 17:
                            case 18:
                            case 19:
                            case 20:
                                width = ((width_index - 15) * 100) + 2500;
                                break;
                        }
                        break;
                    case 3: // CW
                    case 6: // FSK (RTTY-LSB)
                    case 7: // CW-R
                    case 8: // PKT-L
                    case 9: // FSK-R(RTTY-USB)
                    case 12: // PKT-U
                        switch (width_index)
                        {
                            case 00:
                                //width = 2400; // wide
                                // width = 500; // narrow
                                break;
                            case 03:
                            case 04:
                            case 05:
                            case 06:
                            case 07:
                                width = ((width_index - 3) * 100) + 100;
                                break;
                            case 08:
                                width = 800;
                                break;
                            case 09:
                                width = 1200;
                                break;
                            case 10:
                                width = 1400;
                                break;
                            case 11:
                                width = 1700;
                                break;
                            case 12:
                                width = 2000;
                                break;
                            case 13:
                                width = 2400;
                                break;
                        }
                        break;
                    case 4: // FM
                    case 11: // FM-N
                    case 10: // PKT-FM
                        if (this.rig.VFOAMode == 11)
                            width = 9000;
                        else
                            width = 16000;
                        break;
                    case 5: // AM
                    case 13: // AMN
                        if (this.rig.VFOAMode == 13)
                            width = 6000;
                        else
                            width = 9000;
                        break;
                }
            }
            else if (this.hw.getRigName() == "Yaesu FT-2000" || this.hw.getRigName() == "Yaesu FT-5000")
            {
                switch (this.rig.VFOAMode)
                {
                    case 1: // LSB
                    case 2: // USB
                        switch (width_index)
                        {
                            case 00:
                                // why is this *and* other values the default width, Yaesu? 
                                // width = 2400; // wide
                                // width = 1800; // narrow
                                break;
                            case 01:
                            case 02:
                            case 03:
                                width = width_index * 200;
                                break;
                            case 04:
                            case 05:
                            case 06:
                                width = ((width_index - 4) * 250) + 850;
                                break;
                            case 07:
                            case 08:
                            case 09:
                            case 10:
                            case 11:
                            case 12:
                            case 13:
                                width = ((width_index - 7) * 150) + 1500;
                                break;
                            case 14:
                                width = 2450;
                                break;
                            case 15:
                            case 16:
                            case 17:
                            case 18:
                            case 19:
                            case 20:
                                width = ((width_index - 15) * 100) + 2500;
                                break;
                            case 21:
                            case 22:
                            case 23:
                            case 24:
                            case 25:
                                width = 3200;
                                width = ((width_index - 21) * 200) + 3200;
                                break;
                        }
                        break;
                    case 3: // CW
                    case 6: // FSK (RTTY-LSB)
                    case 7: // CW-R
                    case 8: // PKT-L
                    case 9: // FSK-R(RTTY-USB)
                    case 12: // PKT-U
                        switch (width_index)
                        {
                            case 00:
                                //width = 2400; // wide
                                // width = 500; // narrow
                                break;
                            case 01:
                            case 02:
                            case 03:
                            case 04:
                            case 05:
                            case 06:
                            case 07:
                            case 08:
                            case 09:
                            case 10:
                                width = ((width_index - 1) * 50) + 50;
                                break;
                            case 11:
                                width = 800;
                                break;
                            case 12:
                                width = 1200;
                                break;
                            case 13:
                                width = 1400;
                                break;
                            case 14:
                                width = 1700;
                                break;
                            case 15:
                                width = 2000;
                                break;
                            case 16:
                                width = 2400;
                                break;
                        }
                        break;
                    case 4: // FM
                    case 11: // FM-N
                    case 10: // PKT-FM
                        if (this.console.YaesuMode == "B")
                            width = 125000;
                        else
                            width = 25000;
                        break;
                    case 5: // AM
                    case 13: // AMN
                        if (this.console.YaesuMode == "D")
                            width = 6000;
                        else
                            width = 9000;
                        break;
                }
            }

            return width;
        }

        private int LookupYaesuPitch(int pitch_index)
        {
            int pitch = 0;
            if (this.console.RigType == "Yaesu FT-950")
                pitch = (pitch_index * 50) + 300;
            else if (this.console.RigType == "Yaesu FT-2000" || this.console.RigType == "Yaesu FT-5000") // Yaesu. Sigh.
                pitch = (pitch_index * 10) + 300;

            return pitch;
        }

        #endregion Helper Methods
    }
}

