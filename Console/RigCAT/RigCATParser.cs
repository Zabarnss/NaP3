//=============================================================================
// RigCATParser.cs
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
using System.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Diagnostics;

namespace NaP3
{
	public class RigCATParser
	{
		#region Variables

		private RigCATCommands rigCmdList;
        private Console console;

        private string current_cat;
        private string prefix;
        private string suffix;
        private char[] term = new char[1] { ';' };
        private char[] oterm = new char[1] { '\r' };
        private char[] ostart = new char[1] { '@' };
        public string Error1 = "?;";
        private Regex sfxpattern = new Regex("^[A-Za-z0-9 +-]*$");  // F5VNB: changed to handle K3 options query (OM;)

        protected ASCIIEncoding AE = new ASCIIEncoding();

		#endregion Variables

		#region Constructor

		public RigCATParser(Console c, RigHW hw, SerialRig rig)
		{
			console = c;
			this.rigCmdList = new RigCATCommands(c,hw,rig,this);
		}

		#endregion Constructor

		#region Answer

		// Overloaded Get method accepts either byte or string
		public string Answer(byte[] pCmdString)
		{
			string rtncmd = this.Answer(AE.GetString(pCmdString));
			return rtncmd;
		}

		public string Answer(string pCmdString)
		{
			string rtncmd = null;
			this.current_cat = pCmdString;

			// Abort if the overall string length is less than 3 (aa;)
			if (current_cat.Length < 3)
				return Error1;

			if (!this.CheckFormat())
				return Error1;

			switch (prefix)
			{
				case "BW":
					rtncmd = this.rigCmdList.BW(suffix);
					break;
                case "BN":
                    //rtncmd = this.rigCmdList.BN(suffix);
                    break;
                case "CW":  // K3 cw pitch
                    rtncmd = this.rigCmdList.CW(suffix);
                    break;
                case "DT":
                    rtncmd = this.rigCmdList.DT(suffix);
                    break;
                case "EX":  // Yaesu Menu settings
                    rtncmd = this.rigCmdList.EX(suffix);
                    break;
				case "FA":
					rtncmd = this.rigCmdList.FA(suffix);
					break;
				case "FB":
					rtncmd = this.rigCmdList.FB(suffix);
					break;
				case "FI":  // K3 if offset with filter offsets
					rtncmd = this.rigCmdList.FI(suffix);
					break;
				case "FR": // Yaesu rx_on_vfob !|| subrx
					rtncmd = this.rigCmdList.FR(suffix);
					break;
				case "FT":
					rtncmd = this.rigCmdList.FT(suffix);
					break;
				case "FW":  // K2 filter width
					rtncmd = this.rigCmdList.FW(suffix);
					break;
				case "IC":  // K3 display icon status
					rtncmd = this.rigCmdList.IC(suffix);
					break;
				case "IF":
					rtncmd = this.rigCmdList.IF(suffix);
					break;
                case "IS":
                    rtncmd = this.rigCmdList.IS(suffix);
                    break;
                case "KP":  // Yaesu cw pitch
                    rtncmd = this.rigCmdList.KP(suffix);
                    break;
                case "KY":  // K3 send text
                    rtncmd = this.rigCmdList.KY(suffix);
                    break;
				case "MD":
					rtncmd = this.rigCmdList.MD(suffix);
					break;
				case "NA":
					rtncmd = this.rigCmdList.NA(suffix);
					break;
                case "PA":
                    rtncmd = this.rigCmdList.PA(suffix);
                    break;
                case "RA":
                    rtncmd = this.rigCmdList.RA(suffix);
                    break;
                case "SB":  // K3 sub rx
                    rtncmd = this.rigCmdList.SB(suffix);
                    break;
                case "SH":  // Yaesu width
                    rtncmd = this.rigCmdList.SH(suffix);
                    break;
				case "TB":  // K3 text decoder
					rtncmd = this.rigCmdList.TB(suffix);
					break;
				case "TQ":
					rtncmd = this.rigCmdList.TQ(suffix);
					break;
				case "TX":
					rtncmd = this.rigCmdList.TX(suffix);
					break;
                /////////////////
                // Orion prefixes
                /////////////////
                case "AF":
                    rtncmd = this.rigCmdList.AF(suffix);
                    break;
                case "BF":
                    rtncmd = this.rigCmdList.BF(suffix);
                    break;
                case "CT":
                    rtncmd = this.rigCmdList.CT(suffix);
                    break;
                case "KV":
                    rtncmd = this.rigCmdList.KV(suffix);
                    break;
                case "RME":
                    rtncmd = this.rigCmdList.RME(suffix);
                    break;
                case "RMF":
                    rtncmd = this.rigCmdList.RMF(suffix);
                    break;
                case "RMM":
                    rtncmd = this.rigCmdList.RMM(suffix);
                    break;
                case "RMP":
                    rtncmd = this.rigCmdList.RMP(suffix);
                    break;
                case "RMR":
                    rtncmd = this.rigCmdList.RMR(suffix);
                    break;
                case "RMT":
                    rtncmd = this.rigCmdList.RMT(suffix);
                    break;
                case "RMX":
                    rtncmd = this.rigCmdList.RMX(suffix);
                    break;
                case "ST":
                    rtncmd = this.rigCmdList.ST(suffix);
                    break;
                case "SR":
                    rtncmd = this.rigCmdList.SR(suffix);
                    break;
            }

			return rtncmd;	// Read successfully executed
		}

		#endregion Answer

        #region Helpers

        protected bool CheckFormat()
        {
            bool goodprefix, goodsuffix;
            // If there is no terminator, or the prefix or suffix
            // is invalid, abort.

            // If the command has a leading ; terminator(s) (like sent by WriteLog)
            // dump it and check the rest of the command.
            if (current_cat.StartsWith(";"))
                current_cat = current_cat.TrimStart(term);

            // Trim the leading @ from an Orion answer
            if (!this.console.Orion)
            {
                // If there is no terminator, or the prefix
                // is invalid, abort.
                if (current_cat.IndexOfAny(term) < 2)
                    return false;
            }
            else
            {
                current_cat = current_cat.TrimStart(ostart);

                if (current_cat.IndexOfAny(oterm) < 2)
                    return false;
            }

            // Check the prefix
            goodprefix = FindPrefix();
            if (!goodprefix)
                return false;

            // Check the suffix
            goodsuffix = FindSuffix();
            if (!goodsuffix)
                return false;

            return true;
        }

        private bool FindPrefix()
        {
            string pfx = "";

            // Extract the prefix from the command string
            if (!this.console.Orion)
            {
                pfx = current_cat.Substring(0, 2).ToUpper();
                if (pfx == "SM" && this.console.K3)
                    pfx = current_cat.Substring(0, 3).ToUpper(); // for the SMH response
            }
            else // Orions have variable length prefixes
            {
                pfx = current_cat.Substring(0, 1).ToUpper();     // get first char
                if (pfx == "R")
                    pfx = current_cat.Substring(0, 3).ToUpper(); // 3-char instruction
                else
                    pfx = current_cat.Substring(0, 2).ToUpper(); // 2-char instruction
            }

            prefix = pfx;
            return true; // 'cos now it always is without CATStructs.xml
        }

        private bool FindSuffix()
        {
            string sfx;
            int len = 3;
            int start = 2;
            int end = 2;
            int start3 = 3;
            int end3 = 3;

            // Define the suffix as everything after the prefix and before
            // the first terminator
            if (current_cat.Length > len)
            {
                if (!this.console.Orion)
                {
                    if (prefix == "SMH") // K3 hi res S meter
                        sfx = current_cat.Substring(start3, current_cat.IndexOf(";") - end3);
                    else
                        sfx = current_cat.Substring(start, current_cat.IndexOf(";") - end);
                }
                else
                {
                    if (prefix.StartsWith("R"))
                        sfx = current_cat.Substring(start3, current_cat.IndexOf("\r") - end3);
                    else if (prefix.StartsWith("S"))
                        sfx = current_cat.Substring(start, 1);
                    else
                        sfx = current_cat.Substring(start, current_cat.IndexOf("\r") - end);
                }

                if (prefix != "KY" && prefix != "IC" && prefix != "TB")
                {
                    // W1CEG: Use new sfxpattern member.
                    if (!this.sfxpattern.IsMatch(sfx))
                        return false;
                }
            }
            else
            {
                sfx = "";
            }

            suffix = sfx;
            return true;
        }

        #endregion Helpers

	}
}
