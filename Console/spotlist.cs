//=================================================================
// spotlist.cs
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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace NaP3
{
    class SpotList
    {
        private static List<Spot> list = new List<Spot>();
        public static List<Spot> List
        {
            get { return list; }
        }

        /// <summary>
        /// Returns a list of spots in a given RF window.        /// </summary>
        /// <param name="freq">The RF frequency in MHz</param>
        /// <param name="low">The low offset from the RF frequency in Hz</param>
        /// <param name="high">The high offset from the RF frequency in Hz</param>
        /// <returns>A List of the spots within the RF window</returns>
        public static List<Spot> SpotsInBW(double freq, int low, int high)
        {
            List<Spot> l = new List<Spot>();
            double min = freq + low*1e-6;
            double max = freq + high*1e-6;

            foreach (Spot n in list)
            {
                if (n.Freq + 200*1e-6 > min && n.Freq - 200*1e-6 < max)
                    l.Add(n);
            }

            return l;
        }

        /// <summary>
        /// Removes a spot
        /// </summary>
        /// <param name="spot">The spot to be removed from the list</param>
        /// <returns>void</returns>
        public static void RemoveSpot(Spot spot)
        {
            list.Remove(spot);
        }

    }
}
