//=============================================================================
// KX3Rig.cs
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
	public class KX3Rig : K3Rig
	{

		public KX3Rig(RigHW hw,Console console)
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

		public override bool supportsIFFreq()
		{
			return false;
		}

		public override int iqSwapFreq()
		{
			return -1;
		}

		#endregion Defaults & Supported Functions

		#region Get CAT Commands

        public override void getIFFreq()
        {
            // not implemented in KX3
        }

		#endregion Get CAT Commands

		#region Set CAT Commands

		#endregion Set CAT Commands
	}
}
