//=================================================================
// host.cs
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
    class Host : IComparable
    {
        /// <summary>
        /// Cluster name
        /// </summary>
        private string host_name;
        public string Cluster
        {
            get { return host_name; }
            set { host_name = value; }
        }

        /// <summary>
        /// Cluster server 
        /// </summary>
        private string host_server;
        public string Server
        {
            get { return host_server; }
            set { host_server = value; }
        }

        /// <summary>
        /// Creates a cluster object
        /// </summary>
        /// <param name="n">Cluster name</param>
        /// <param name="s">Cluster server + optional port</param>
        public Host(string n, string s)
        {
            host_name = n;
            host_server = s;
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            return this.host_name.CompareTo(((Host)obj).host_name);
        }
    }
}
