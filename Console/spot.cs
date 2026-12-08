//=================================================================
// spot.cs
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
    class Spot : IComparable
    {
        /// <summary>
        /// Frequency of the spot in MHz
        /// </summary>
        private double freq;
        public double Freq
        {
            get { return freq; }
            set { freq = value; }
        }

        /// <summary>
        /// Spot callsign
        /// </summary>
        private string call;
        public string CallSign
        {
            get { return call; }
            set { call = value; }
        }

        /// <summary>
        /// Spot callsign
        /// </summary>
        private DateTime start_time;
        public DateTime StartTime
        {
            get { return start_time; }
            set { start_time = value; }
        }

        /// <summary>
        /// Spot label size
        /// </summary>
        private Size label_size;
        public Size LabelSize
        {
            get { return label_size; }
            set { label_size = value; }
        }

        /// <summary>
        /// Spot label location
        /// </summary>
        private Point label_location;
        public Point LabelLocation
        {
            get { return label_location; }
            set { label_location = value; }
        }

        /// <summary>
        /// Creates a spot object
        /// </summary>
        /// <param name="f">Spot frequency in MHz</param>
        /// <param name="c">Spot callsign</param>
        /// <param name="s">Spot time</param>
        public Spot(string c, double f, DateTime d, Size s, Point p)
        {
            call = c;
            freq = f;
            start_time = d;
            label_size = s;
            label_location = p;
        }

        /// <summary>
        /// Displays the spot details in a string
        /// </summary>
        /// <returns>The contents of the spot in a string</returns>
        public override string ToString()
        {
            return freq.ToString("R") + " MHz| " + call + " Time| " + start_time;
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            return this.freq.CompareTo(((Spot)obj).freq);
        }
    }
}
