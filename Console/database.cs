//=================================================================
// database.cs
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
using System.Data;
using System.Windows.Forms;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Linq;

namespace NaP3
{
	class DB
	{
		#region Variable Declaration

		public static DataSet ds;
        public static object[] the_stack = {
								"160M", "CWL", "F4", 1.810000,
								"160M", "CWL", "F2", 1.835000,
								"160M", "LSB", "F3", 1.845000,
								"80M", "CWL", "F4", 3.510000,
								"80M", "LSB", "F3", 3.700000,
								"80M", "LSB", "F2", 3.850000,
								"60M", "USB", "F2", 5.330500,
								"60M", "USB", "F2", 5.346500,
								"60M", "USB", "F2", 5.366500,
								"60M", "USB", "F2", 5.371500,
								"60M", "USB", "F2", 5.403500,
								"40M", "CWL", "F3", 7.010000,
								"40M", "CWL", "F3", 7.040000,
								"40M", "LSB", "F3", 7.160000,
								"30M", "CWU", "F3", 10.120000,
								"30M", "CWU", "F3", 10.130000,
								"30M", "CWU", "F3", 10.140000,
								"20M", "CWU", "F4", 14.010000,
								"20M", "USB", "F4", 14.230000,
								"20M", "USB", "F4", 14.336000,
								"17M", "CWU", "F3", 18.080000,
								"17M", "USB", "F4", 18.125000,
								"17M", "USB", "F4", 18.140000,
								"15M", "CWU", "F3", 21.010000,
								"15M", "USB", "F4", 21.250000,
								"15M", "USB", "F4", 21.300000,
								"12M", "CWU", "F3", 24.895000,
								"12M", "USB", "F3", 24.900000,
								"12M", "USB", "F3", 24.910000,
								"10M", "CWU", "F4", 28.010000,
								"10M", "USB", "F3", 28.400000,
								"10M", "USB", "F3", 28.500000,
								"6M", "CWU", "F3", 50.010000,
								"6M", "USB", "F2", 50.125000,
								"6M", "USB", "F3", 50.200000,
								"2M", "CWU", "F3", 144.100000,
								"2M", "USB", "F2", 144.300000,
								"2M", "USB", "F2", 144.370000,
								"GEN", "AM", "F3", 0.909000,
								"GEN", "AM", "F3", 1.206000,
								"GEN", "AM", "F3", 1.457000,
								"GEN", "AM", "F3", 0.693000,
								"GEN", "AM", "F3", 1.00000,
			};

        private static string app_data_path = "";
        public static string AppDataPath
        {
            set { app_data_path = value; }
        }

		#endregion

		#region Private Member Functions
// ======================================================
// Private Member Functions
// ======================================================

		private static void VerifyTables()
		{
            if (!ds.Tables.Contains("BandStack"))
                AddBandStackTable();

            if (!ds.Tables.Contains("DXClusterOptions"))
                AddClusterTable();

			Update();
		}

		private static void AddFormTable(string name)
		{
			ds.Tables.Add(name);
			ds.Tables[name].Columns.Add("Key", typeof(string));
			ds.Tables[name].Columns.Add("Value", typeof(string));
		}

        private static void AddBandStackTable()
        {
            ds.Tables.Add("BandStack");
            DataTable t = ds.Tables["BandStack"];

            t.Columns.Add("BandName", typeof(string));
            t.Columns.Add("Mode", typeof(string));
			t.Columns.Add("Filter", typeof(string));
            t.Columns.Add("Freq", typeof(double));

            object[] data = the_stack;

            for (int i = 0; i < data.Length / 4; i++)
            {
                DataRow dr = ds.Tables["BandStack"].NewRow();
                dr["BandName"] = (string)data[i * 4 + 0];
                dr["Mode"] = (string)data[i * 4 + 1];
                dr["Filter"] = (string)data[i * 4 + 2];
                dr["Freq"] = ((double)data[i * 4 + 3]).ToString("f6");
                ds.Tables["BandStack"].Rows.Add(dr);
            }
        }

        private static void AddClusterTable()
        {
            ArrayList a = new ArrayList();

            object[] data = {
                                "BYE", "Button text closes cluster",
								"SH/DX", "SH/DX/120",
                                "WWV", "SH/WWV",
                                "SH/F", "SH/FILTER",
                                "ACC ALL", "ACC/ANN ALL",
                                "NO VHF", "REJECT/SPOTS ON VHF",
                                "VHF", "ACCEPT/SPOTS ON VHF",
                                "IOTA", "SH/DX IOTA",
                                "CLEAR", "Clears Telnet window",
                                "CALL", "<- Enter your callsign",
			};

            object[] data2 = {
                                "localhost localhost:7300",
                                "4M5DX 4M5DX.NO-IP.ORG:7300",
                                "6L0NJ DXC.DX.OR.KR",
                                "7N4TWL-7 7N4TWL.HOMEIP.NET:8000",
                                "9A0CSI DXC.HAM.HR:7300",
                                "9A0DXC 9A0DXC.HAMRADIO.HR:8000",
                                "9H1LO-1 DX.9H1LO.NET:7300",
                                "9K2HN 62.150.41.82:8000",
                                "AA2MF DXC.AA2MF.NET",
                                "AB5K DXC.AB5K.NET",
                                "AB5K-2 DXC-US.AB5K.NET",
                                "AB7AA AB7AA.NO-IP.ORG",
                                "AI4OF-1 SKCC.MATRIXLIST.COM:7300",
                                "AI4OF-2 PSK.MATRIXLIST.COM:7300",
                                "AI9T DXC.AI9T.COM",
                                "BA2IA-2 SPOT.BA2IA.COM:7300",
                                "BD5RV DXC.JSDXC.NET:7300",
                                "BG2RVL-9 DX.5IYOU.CN:7373",
                                "CE4UYP-5 146.83.196.31:9000",
                                "CS0RCL-7 CS0RCL.HOPTO.ORG:9000",
                                "CS1SEL-5 HAMRADIO.ISEL.IPL.PT:41112",
                                "CS6ARC-10 CLUSTER.NO-IP.ORG:7300",
                                "CX2SA-6 CX2SA.NET:9000",
                                "DB0ERF-5 WWW.DB0ERF.DE:41113",
                                "DB0FHN-6 DB0FHN.EFI.FH-NUERNBERG.DE:7300",
                                "DB0HGW-6 DB0HGW.DYNDNS.ORG:4111",
                                "DB0HST-6 DXC.DB0HST.DE:8005",
                                "DB0LJ-6 DX.PRGM.ORG:41112",
                                "DB0SPC-7 DB0SPC.ATH.CX:8000",
                                "DB0SUE-7 DB0SUE.DE:8000",
                                "E73DU-6 E73DU.NO-IP.ORG:7300",
                                "E79ZTB E79ZTB.DYNDNS.ORG:7300",
                                "EA1CYZ-5 CLX.INETD.NL:9000",
                                "EA1DX 84.236.130.5:9000",
                                "EA1URF-5 CAMPELO.CDF.UDC.ES:8000",
                                "EA1URP-5 EA1URP.SYTES.NET:9000",
                                "EA3AKS-5 EA3AKS.ORG:8000",
                                "EA3AKS-8 EA3AKS.ORG:41112",
                                "EA3MM-5 80.32.111.228:9000",
                                "EA4RCH-5 EA4RCH.DXFUN.COM:8000",
                                "EA4RCU-5 EA4RCU.SYTES.NET:7300",
                                "EA4RH-5 DX.RADIOCQ.COM:8000",
                                "EA4URE-5 EADX.NET",
                                "EA5CW-5 PROYSTEL.COM:8000",
                                "EA5ELX-5 EA5ELX.SYTES.NET:8000",
                                "EA5RCG-5 CLUSTER.EA5RCG.ORG:8000",
                                "EA5URA EA5URA.SYTES.NET:9000",
                                "EA5URA-5 EA5URA.SYTES.NET:8000",
                                "EA5URM-5 EA5URM.DNS2GO.COM:7000",
                                "EA6VQ-1 VHFDX.INFO:7300",
                                "EA7URG-5 EA7URG.HOMELINUX.ORG:8001",
                                "EA7URM-5 DX.EA7URM.ORG:8000",
                                "EA7URP-5 EA7URP.ORG:8000",
                                "ED7ZAB-5 DX.EA7URC.ORG:8000",
                                "EI7MRE MAYODX.ATH.CX:7300",
                                "EI7SDX SHANDX.ATH.CX:5000",
                                "EI7WDX DXC.EI7WDX.NET:7300",
                                "F1MAC-8 F1MAC.DYNDNS.ORG:9000",
                                "F1ZNR-3 F1ZNR.DYNDNS.ORG:9000",
                                "F3KT-3 F3KT.DYNDNS.ORG",
                                "F4BWT-3 F4BWT.NO-IP.ORG:9000",
                                "F4BWT-6 F4BWT.NO-IP.ORG:7301",
                                "F4ERG-3 F4ERG.DYNDNS.ORG:9000",
                                "F5KBW-3 WWW.F5KBW.ORG:3284",
                                "F5LEN-7 F5LEN.HOMELINUX.ORG:7373",
                                "F5MZN-3 F5MZN.ORG:9000",
                                "F6BVP-2 F6BVP.ORG:7300",
                                "F6CDD-3 88.171.57.115:9000",
                                "F6GGY-3 F6GGY.DYNDNS.ORG:9000",
                                "F6KBI-3 F6KBI.DYNDNS.ORG:9000",
                                "F6KBK-3 F6GCP-PAT.DYNDNS.ORG:7300",
                                "F6KDF-8 F6KDF.ATH.CX:7300",
                                "F8CIY-3 F8CIY.SERVEHTTP.COM:9000",
                                "F8KGK-3 F8KGK.DYNDNS.ORG:9000",
                                "GB7BAA GB7BAA.COM:7300",
                                "GB7CDX CLUSTER.GB7CDX.NET:7373",
                                "GB7CGL GB7CGL.ATH.CX",
                                "GB7DJK GB7DJK.DXCLUSTER.NET:7300",
                                "GB7DXA NT.AMERSHAM.NET:7300",
                                "GB7DXE GB7DXE.DYNDNS.ORG:7300",
                                "GB7DXG-1 GB7DXG.SHACKNET.NU:7300",
                                "GB7DXS 81.149.0.149:7300",
                                "GB7MBC WWW.GB7MBC.NET:8000",
                                "GB7NHR GB7NHR.SHACKNET.NU:7300",
                                "GB7RAU G7RAU.DEMON.CO.UK:7374",
                                "GB7RDX G3LDI.SHACKNET.NU:7000",
                                "GB7TDX GB7TDX.ATH.CX:7300",
                                "GB7UJS GB7UJS.SHACKNET.NU:7373",
                                "GB7WDX GB7WDX.HOMELINUX.NET:8000",
                                "GB7XDX-1 GMDX.TZO.COM",
                                "GB7YDX GB7YDX.ATH.CX:7300",
                                "HA5DI-5 DXC.HASIX.ORG:8000",
                                "HA5DXC HA5DXC.HOMELINUX.NET:8000",
                                "HA6DX DX.HU:9000",
                                "HB9CA TELNET.DX-CLUSTER.NET",
                                "HB9DRV-9 SPIDER.HAM-RADIO-DELUXE.COM:8000",
                                "HB9GL-6 DX.HB9GL.CH:7300",
                                "HB9IAC-8 DXC.IAPC.CH:8000",
                                "HB9ON-9 WWW.HB9ON.ORG:8000",
                                "HG8PRC HG8LXL.HAM.HU:8000",
                                "HP2AT-4 200.46.129.2:9000",
                                "HS0ZER-15 HS0ZER.NO-IP.COM:9000",
                                "I0INU-6 I0INU.DYNDNS.ORG:7300",
                                "I3ITX-6 IK3STG.DYNDNS.ORG:8000",
                                "I5UXJ-2 I5UXJ-2.CLN.IT:8000",
                                "I8NHJ-6 I8NHJ-6.PAGUS.IT",
                                "IK0XWV-6 IK0XWV.DYNDNS.ORG:7300",
                                "IK1HJS-6 IK1HJS.IT:7300",
                                "IK1ZNW-6 DX.IK1ZNW.ORG:8000",
                                "IK2DUW-6 DX.ARILIMBIATE.NET:7300",
                                "IK2XDE-6 80.67.113.160:8000",
                                "IK3EDJ-6 IK3EDJ.DXGANG.NET:9000",
                                "IK4ICZ-6 IK4ICZ.DYNDNS.ORG:8000",
                                "IK5PWJ-6 IR5PIT.ISTI.CNR.IT:8000",
                                "IK5YZW-6 IK5YZW.DYNDNS.ORG:8000",
                                "IK5ZUK-6 IK5ZUK.DXCLUSTER.NET:8000",
                                "IK6IHL-6 HAM.IK6IHL.ORG:40112",
                                "IK6TJX-6 HAM.IK6IHL.ORG:9000",
                                "IK6VXO DX.IK6VXO.NET",
                                "IK6XMI-6 IK6XMI.HOMEPC.IT:7300",
                                "IK7IMO-6 IK7IMO.DYNDNS.ORG:7000",
                                "IK7NXQ-6 IK7NXU.DYNDNS.ORG:9000",
                                "IK7NXU-6 IK7NXU.DYNDNS.ORG:8000",
                                "IK7QLZ-6 IK7QLZ.DYNDNS.ORG:7000",
                                "IK7UXW-6 IK7UXW.DYNDNS.ORG:7300",
                                "IK8HJC-6 IK8HJC.DYNDNS.ORG:8000",
                                "IK8VRN-6 IK8VRN.DYNDNS.ORG:7000",
                                "IQ0SS IQ0SS.MINE.NU",
                                "IQ1GP-6 CLUSTER.ARI-RIVAROLO.ORG:7000",
                                "IQ1RY-6 ARIBRA.IT:7000",
                                "IQ3GO-6 IQ3GO.DYNDNS.ORG:7300",
                                "IQ4AX-6 DXCLUSTER.ARIMODENA.IT:8000",
                                "IQ4RN-6 IQ4RN.ARIRIMINI.IT:8000",
                                "IR3DXC IR3DXC.NET:41112",
                                "IR4AD IR4AD.TZO.COM",
                                "IR4U-6 IR4U.DYNDNS.ORG:8000",
                                "IR4X-6 IQ4BQ.DYNDNS.ORG:8000",
                                "IR5PWJ-6 RADIO-LINUX.ISTI.CNR.IT:8000",
                                "IR8AW-6 IR8AW.DYNDNS.ORG:9000",
                                "IR8AW-8 IR8AW.DYNDNS.ORG:7300",
                                "IR9ESI ESICLU.DYNDNS.ORG:7000",
                                "IS0GRB-6 IS0GRB.IT:41112",
                                "IT9BLB-6 ARIPA.NO-IP.ORG:8000",
                                "IT9OBK-6 IT9OBK.ORG:41112",
                                "IT9WDY-6 IT9WDY-6.DYNDNS.ORG:41112",
                                "IW5DAM-GW RADIO-LINUX.ISTI.CNR.IT",
                                "IW5ECF-6 HAM.HOMELINUX.ORG:8000",
                                "IW9FDD-6 IW9FDD.HOMEIP.NET:7300",
                                "IW9FRA-6 DXSPIDER.IW9FRA.COM:7300",
                                "IW9GTD-6 CLXGTD.DYNDNS.ORG:9000",
                                "IZ0FKE CLX.NOANTRI.ORG",
                                "IZ1CQN-6 DX.IZ1CQN.IT:8000",
                                "IZ3MEZ-8 CLUSTER.IZ3MEZ.IT:8000",
                                "IZ5FSA-6 IZ5FSA.HOMEDNS.ORG:7300",
                                "IZ6FZS-6 IZ6FZS.DYNDNS.ORG:9000",
                                "IZ7AUH-6 DX.IZ7AUH.NET:8000",
                                "IZ8BRI-6 IZ8BRI.DYNDNS.ORG:9000",
                                "IZ8FST-6 IZ8FST.DYNDNS.ORG:9000",
                                "JA1YSS-9 DXC.JA1YSS.ORG:7300",
                                "JA2YYF JA2YYF.DXCLUSTER.JP",
                                "JA2YYF-9 JA2YYF.DXCLUSTER.JP:7300",
                                "JA3AZD-7 JA3AZD.DYNDNS.ORG:9000",
                                "JA4PXC-11 BLD.DXSCAPE.COM:8000",
                                "JA8IYI JA8IYI-TELNET.JP",
                                "JA9IPF JA9IPF.DYNDNS.ORG:9000",
                                "JE3YEK JA3YAQ.AMPR.ORG:9000",
                                "JF1OCQ W1VX.ATNIFTY.COM",
                                "JG1VGX-9 DXC.JG1VGX.NET:7300",
                                "JH1RFM-11 JH1RFM.DDO.JP:9000",
                                "JH1RFM-9 JH1RFM.DDO.JP:7300",
                                "JH2ZYY JH2ZYY.D2G.COM",
                                "JH3LFL WWW.610DX.COM:41112",
                                "JH6VLF-11 JH6VLF.DDO.JP:8000",
                                "JI1MNT DX-CLUSTER.COM:8877",
                                "JI2ZOI-9 JI2ZOI.DXCLUSTER.JP:7373",
                                "JK1ZRW-11 JK1ZRW.DYNDNS.ORG:41112",
                                "JK1ZRW-9 JK1ZRW.DYNDNS.ORG:7300",
                                "K0GND K0GND.UNL.EDU",
                                "K0MN K0MN.NO-IP.ORG",
                                "K1AJ K1AJ.MINE.NU:8000",
                                "K1EA DXC.K1EA.COM:7300",
                                "K1EU K1EU.DYNIP.COM",
                                "K1RK FALARA.WHOI.EDU",
                                "K1TTT DXC.K1TTT.NET",
                                "K2CAN K2CAN.NET:4000",
                                "K2LS DXC.K2LS.COM",
                                "K2UT K2UT.GOFRC.ORG",
                                "K3LR DX.K3LR.COM",
                                "K3NC DXC.K3NC.COM",
                                "K3SKE DXC.K3SKE.NET",
                                "K3WW K3WW.GOFRC.ORG:7300",
                                "K4AU K4AU.NO-IP.ORG",
                                "K4EA DXC.K4EA.NET",
                                "K4FCG K4FCG.DYNDNS.ORG",
                                "K4FX DXC.K4FX.NET:7300",
                                "K4JW K4JW.NO-IP.COM:41414",
                                "K4MD K4MD.NO-IP.COM",
                                "K4QC HVLDX.TZO.COM:41112",
                                "K4SAC-1 K4SAC.BRESCIA.EDU:7300",
                                "K4UGA K4UGA.UGA.EDU:7300",
                                "K4UJ-2 CLUSTER.DX-IS.ORG",
                                "K4UP K4UP.TZO.COM",
                                "K5DX DXC.TDXS.NET",
                                "K5MDX DXC.MDXA.ORG",
                                "K5TL DXC.K5TL.COM",
                                "K6KOZ K6KOZ.SERVEFTP.COM:7300",
                                "K6LLK DXC.K6LLK.COM",
                                "K7AR K7AR.NET:7300",
                                "K7EK-1 WWW.K7EK.NET:9000",
                                "K7SDX K7SDX.NO-IP.ORG:7300",
                                "K7TJ-1 K7TJ.EWARG.ORG:7300",
                                "K8AZ K8AZ.NO-IP.COM",
                                "K8SMC K8SMC.COM",
                                "K9AJ DXC.K9AJ.NET",
                                "K9BBS-5 W9BBS.NO-IP.ORG:73",
                                "K9USA SOLITON.CSL.UIUC.EDU:8000",
                                "KA5EYH-1 DXC-TS-KA5EYH.DRHNET.COM",
                                "KA5EYH-2 DXC-KA5EYH.DRHNET.COM",
                                "KB1H DXC.KB1H.COM:7300",
                                "KB2FAF-12 KB2FAF.NET:7300",
                                "KB2SYD-5 DX.SCARCNJ.ORG:7300",
                                "KB5VJY-1 KB5VJY.COM:8000",
                                "KB7HDX KB7HDX.DYNDNS.ORG:7300",
                                "KB8UVN-2 RADIO-LINUX.ISTI.CNR.IT",
                                "KC0AVQ KC0AVQ.DYNDNS.ORG",
                                "KC2CWT-9 KC2CWT.NET:7300",
                                "KC5NYO KC5NYO.DNS2GO.COM",
                                "KC9GWK-5 DXSPIDER.KC9GWK.COM:7300",
                                "KD4GCA-9 KD4GCA.DYNDNS.ORG:7300",
                                "KE2OI KE2OI.DYNDNS.ORG:7300",
                                "KE4TV-1 DXC.KE4TV.NET",
                                "KF2FK-1 THEMAINCOMPUTER.COM:7300",
                                "KG5NE KG5NE.NO-IP.COM",
                                "KL7G KL7G.ORG:8000",
                                "KN0L KN0L.NO-IP.COM",
                                "KN2M KN2M.D2G.COM",
                                "KN4F DXC.KN4F.NET",
                                "KN8COQ KN8COQ.WMFD.COM",
                                "KN9N KN9N.NO-IP.ORG:7300",
                                "KP4JRS KP4JRS.DYNDNS.ORG",
                                "KR9U KR9U.NET",
                                "KS9W 209.172.190.22",
                                "KY1V DX.ULTRADX.COM",
                                "KY4DX KY4DX.NO-IP.COM",
                                "LA1B-9 193.75.61.192:7300",
                                "LA3R-6 LA3R-6.SHACKNET.NU:9000",
                                "LA3WAA-6 LA3WAA.SHACKNET.NU:9000",
                                "LA7Q-6 LA7Q.SHACKNET.NU:9000",
                                "LU9DA-6 LU9DA.DYNDNS.ORG:9000",
                                "LX0IST-7 RADIO-LINUX.ISTI.CNR.IT",
                                "N0BIL DX.NMDXA.ORG",
                                "N0CDA-1 N0CDA.HOMEDNS.ORG:7300",
                                "N0HI N0HI.DYNDNS.ORG",
                                "N0VD-7 CLUSTER.DXCENTRAL.COM",
                                "N1HEJ 24.151.236.215:7300",
                                "N1OFZ-5 CLUSTER.TWC-INC.NET:7300",
                                "N1UAN-9 N1UAN.ORG:7300",
                                "N2KI DXC.N2KI.COM:7300",
                                "N2QT N2QT.NO-IP.COM",
                                "N2UGA-9 N2UGA.ORG:7300",
                                "N3KDA N3KDA.HAM-RADIO-OP.NET",
                                "N3ME DXC.N3ME.NET",
                                "N3MEQ-2 N3MEQ.DYNIP.COM:8000",
                                "N3UA DXC.N3UA.COM",
                                "N4LEM-5 N4LEM.NET:7300",
                                "N4VFF-2 DX.HARWOOD.COM:8000",
                                "N4ZKF DXC.N4ZKF.COM",
                                "N4ZKF-1 DXC.N4ZKF.COM:7373",
                                "N5IN DXSPOTS.COM",
                                "N5IN-2 DXSPOTS.NET",
                                "N6WS-6 N6WS.DYNDNS.ORG:7300",
                                "N7AZ N7AZ.NET",
                                "N7OD N7OD.PENTUX.NET",
                                "N7TR DXC.N7TR.COM",
                                "N7XG-7 N7XG.NO-IP.ORG:7300",
                                "N7XY N7XY.NET:7300",
                                "N8NM N8NM.SERVEBEER.COM",
                                "N8NOE-1 N8NOE.HOMEIP.NET",
                                "N8YIB-10 N8YIB.DYNDNS.ORG",
                                "N9AI 206.40.107.209",
                                "N9JR-2 DX.N9JR.COM:7300",
                                "N9KT-2 N9KT.DYNDNS.ORG:8000",
                                "N9MW WWW.N9MW.COM",
                                "N9PMO-6 N9PMO.DYNDNS.ORG",
                                "NC7J DXC.NC7J.COM",
                                "NE3H DXC.NE3H.NET",
                                "NG2P NG2P.HAM-RADIO-OP.NET:7300",
                                "NG9R-1 NG9R.HOMEIP.NET:7300",
                                "NN1D NN1D.ATH.CX:7300",
                                "NP3N DXC.NP3N.COM:7300",
                                "OE6XPE-5 RADIO-LINUX.ISTI.CNR.IT",
                                "OE9XPR-9 OE9XPR.AMPR.ORG:8000",
                                "OH1RCF OH1AB.DY.FI:8000",
                                "OH2J-7 HAM.CONNECT.FI:7300",
                                "OH5RBI OH5RBI-CL.OH5AI.FI:8000",
                                "OK0DXH OK0DXH.GOO.CZ:8000",
                                "OK0DXI OK0DXI.NAGANO.CZ:41112",
                                "OK0DXP RADIO-LINUX.ISTI.CNR.IT",
                                "OK0DXU OK0NTU.AMPR.CZ:7373",
                                "ON0AN ON0AN.DYNDNS.ORG:8000",
                                "ON0DXC ON0DXC.DYNDNS.ORG:8000",
                                "ON0DXK-5 ON0DXK.DYNDNS.ORG:8000",
                                "ON0LG ON0LG.DYNDNS.INFO:7373",
                                "ON0NOL-9 NOLCLUSTER.DYNDNS.ORG:9000",
                                "ON3VHF ON3VHF.NO-IP.ORG:8000",
                                "ON4KVI ON4KVI.DYNDNS.ORG:7300",
                                "ON6LR-3 ON6LR.DYNDNS.ORG:8000",
                                "OZ5BBS-7 OZ5BBS.NO-IP.ORG:8000",
                                "P43L-8 P43L.SERVEFTP.ORG:7300",
                                "PA1RBZ PA1RBZ.DYNDNS.ORG:9000",
                                "PA2DX-7 DXC.PA2DX.NL:9000",
                                "PA4AB-14 EA1.PA4AB.NET:8000",
                                "PA4JJ-1 PA4JJ.HAM-RADIO-OP.NET:7300",
                                "PA4JJ-2 PA4JJ.NO-IP.ORG:8000",
                                "PA5KT-15 WWW.REMIJN.NET:7530",
                                "PE1ITR-8 DXC.PE1ITR.COM:7300",
                                "PI4CC DXC.PI4CC.NL:8000",
                                "PI5EHV-8 CLAUDIA.ESRAC.ELE.TUE.NL:8000",
                                "PI8CDR-7 WWW.PI8CDR.HOMELINUX.ORG:7000",
                                "PI8DAZ-7 RADIO-LINUX.ISTI.CNR.IT",
                                "PI8DXC PI8DXC.DYNANIC.COM:41112",
                                "PI8DXF-7 DX.A63.ORG",
                                "PI8DXG RADIO-LINUX.ISTI.CNR.IT",
                                "PI8RWD-7 RADIO-LINUX.ISTI.CNR.IT",
                                "PP5MCB DXC.PP5MCB.COM.BR:8000",
                                "PP5MCB-1 DXC.PP5MCB.COM.BR:9000",
                                "PY3NZ-8 DXC.BAEPENDI.COM.BR:8000",
                                "PY5JO-11 PY5JO.NO-IP.ORG:8000",
                                "PY5UFP-11 DXC.AMPRNET.ORG.BR:9000",
                                "RK2FWB 212.44.71.130:8000",
                                "RK6EWX RK6EWX.CHERKESSK.NET:7300",
                                "RN6BN RN6BN.73.RU",
                                "RV0AEV-1 DXC.VXNET.RU:8000",
                                "RW3XA-8 DX.OBNINSK.ORG:8000",
                                "RX4HW 81.200.209.35",
                                "S50CLX S50CLX.INFRAX.SI:41112",
                                "S50DXS S50DXS.ODS.ORG:8000",
                                "SK0BU-5 THR-1.MATH.KTH.SE:8000",
                                "SK2AU-6 SK2AU.MINE.NU",
                                "SK3GW-6 SK3GW.SHACKNET.NU:8000",
                                "SK3W-6 SK3W.SE:8000",
                                "SM0RUX-6 AX25.ORG:8000",
                                "SM4ONW-14 CLUSTER.SK4BW.NET:8000",
                                "SM6HOC-4 SM6HOC2.DYNDNS.ORG:7300",
                                "SM6HOC-6 SM6HOC.DYNDNS.ORG:7300",
                                "SM6YOU-2 SECTOR7.NU:8000",
                                "SM7GVF-6 SM7GVF.DYNDNS.ORG:8000",
                                "SR1DXZ WWW.SR1BSZ.AMPR.ORG:9000",
                                "SR2BOX-12 AMPR.BSB.COM.PL:9000",
                                "SR4DXC-1 DXCLUSTER.PL:7300",
                                "SR6BDX 212.160.178.100:9000",
                                "SV1CMG-4 SV1CMG.DYNDNS.ORG:8000",
                                "SV1CPO-8 AGRINIO.AMPR.ORG:9000",
                                "SV1DAY-5 SV1DAY.HOMEIP.NET",
                                "SV1IW-9 SV1IW.REDIRECTME.NET:7300",
                                "SV2BZQ-2 SV2BZQ.DYNDNS.ORG:8000",
                                "SV2DWG-8 79.129.45.154:7300",
                                "SZ1SV SZ1SV.REDIRECTME.NET",
                                "SZ2TSL-2 SZ2TSL.DYNDNS.ORG:8000",
                                "TR0A-3 TR8CA.NO-IP.ORG:9000",
                                "UA4CC REMO3.RENET.RU:8000",
                                "UA4FBG UA4FBG.RU:8000",
                                "US5WE FAIRS.ORG.UA:41112",
                                "US5WE-5 FAIRS.ORG.UA:9000",
                                "US6IQ-1 DXC.US6IQ.COM:7300",
                                "UU1DX-1 UU1DX.COM",
                                "VA3MW-7 VA3MW.DXCLUSTER.ORG:41112",
                                "VE1CFB SPARC.NO-IP.INFO:7300",
                                "VE1DXI VE1DXI.NO-IP.COM",
                                "VE2PKT-9 VE2PKT.DYNDNS.ORG:9000",
                                "VE3CGR-5 VE3CGR.DYNDNS.ORG:7300",
                                "VE3EY-7 DX.FIREROUTE.COM",
                                "VE3ZIN-2 DXC.VE3ZIN.COM:7300",
                                "VE5BT-7 VE5BT.NO-IP.CA:41112",
                                "VE6DXC DXC.MIDDLEBROOK.CA:8000",
                                "VE6DXD VE6DXD.TZO.COM",
                                "VE6TN-7 DXC.MIDDLEBROOK.CA",
                                "VE7CC-1 VE7CC.NET",
                                "VE9EMO-9 VE9EMO.GNB.CA",
                                "VE9SC VE9SC.NO-IP.ORG:6300",
                                "VE9SC-3 VE9SC.NO-IP.ORG:7373",
                                "VK3APC-4 VK3APC.MDRC.ORG.AU:41112",
                                "VK3AVE-4 CLUSTER.VK3AVE.NET:7300",
                                "VK4TRS-7 VK4TRS.ATH.CX:8000",
                                "VK7HDM-2 115.69.164.130:7300",
                                "VK8NSB-7 VK8NSB.SHACKNET.NU:7300",
                                "W0MU-1 W0MU.NET",
                                "W0MW W0MW.DYNIP.COM",
                                "W1DX DXUSA.NET:7300",
                                "W1GQ DX.W1GQ.NET",
                                "W1NGL-3 W1NGL.NO-IP.ORG:9000",
                                "W1NR DXC.W1NR.NET",
                                "W1UJ W1UJ.NO-IP.ORG:7300",
                                "W1VE DXC.W1VE.COM",
                                "W2GSB 96.224.230.165",
                                "W2PS W2PS.TZO.COM",
                                "W3LPL DXC.W3LPL.NET",
                                "W3NR W3NR.NO-IP.ORG:8000",
                                "W3TUA TUACLUSTER.NO-IP.ORG",
                                "W4LEE 204.29.106.100",
                                "W4ML DXC.W4ML.NET",
                                "W4MR W4MR.TZO.COM",
                                "W4NJA-1 207.162.164.157",
                                "W4QB NADXC.NO-IP.ORG:7300",
                                "W4TO W4TO.NO-IP.ORG",
                                "W4UAT W4UAT.NO-IP.COM",
                                "W5DAV-2 W5DAV.HAM-RADIO-OP.NET",
                                "W5LW-2 USRDUDE.WEBHOP.NET:7300",
                                "W6CUA W6CUA.NO-IP.ORG",
                                "W6KK W6KK.ZAPTO.ORG:7300",
                                "W6RFU UCSBDX.ECE.UCSB.EDU:7300",
                                "W6RK-2 CH.W6RK.COM:7300",
                                "W6TK-6 W6TK.HAM-RADIO-OP.NET:8000",
                                "W7DX W7DX.NET",
                                "W7JD-2 WWW.K7EK.NET:7373",
                                "W7PKT W7PKT.NET:7300",
                                "W8ALC W8ALC.OHIOPACKET.ORG",
                                "W8BS W8BS.DYNDNS.ORG:8000",
                                "W8FT W8FT.NO-IP.COM",
                                "W9AZ 69.212.234.48",
                                "W9BG W9BG.COM",
                                "W9NIU 131.156.2.135:41112",
                                "W9ODD W9ODD.BIEN.MU.EDU",
                                "W9YB W9YB-DX.STUDENT-ORGS.PURDUE.EDU",
                                "W9ZRX DXC.W9ZRX.NET",
                                "WA0ROI WA0ROI.NO-IP.COM",
                                "WA2UMX RICH.IPLOCATE.NET:7300",
                                "WA4ET DXC.W4DFU.UFL.EDU",
                                "WB2ONA DX.N1URO.COM:9001",
                                "WB6JAR WB6JAR.NO-IP.ORG",
                                "WB9CIF WB9CIF.NO-IP.COM",
                                "WC2L DXC.WC2L.COM",
                                "WC4J DXC.WC4J.NET",
                                "WD1L DXC.WD1L.NET:7300",
                                "WD4IXD DXC.WD4IXD.NET",
                                "WE9R WE9R.NO-IP.ORG",
                                "WF5E WF5E.NO-IP.COM",
                                "WG9L WG9L.NO-IP.COM",
                                "WJ3G-3 WJ3G.NO-IP.ORG:7300",
                                "WM3T DXC.WM3T.COM:7300",
                                "WN9O DXC.WN9O.NET",
                                "WP3C WP3C.HOPTO.ORG",
                                "WR3D WR3D.DXCLUSTER.NET:7300",
                                "WR3L DXC.WR3L.NET",
                                "WT8C W8GN.NO-IP.COM",
                                "WW1R-9 DXC.WW1R.COM:7300",
                                "YC7GNS-10 119.47.89.14",
                                "YL7DXC DXC.ARDI.LV:8000",
                                "YO5OAG-5 YO5OAG.RO:8000",
                                "YO7JYL-10 BASTUS.RO:8000",
                                "YU0DXK DX.KG.AC.YU:8000",
                                "YU1EXY-7 WWW.YU1EXY.ORG:8000",
                                "YV5AJ YV5AJ.ORG:7000",
                                "YV5KXE YV5KXE.ORG:7300",
                                "YV6BTF-7 YV6BTF.NO-IP.ORG:8000",
                                "ZL2AQY-10 OLSON.NET.NZ:9000",
                                "ZL2ARN-10 ZL2ARN.ATH.CX:7300",
                                "ZP6DEM-6 ZP6DEM.CX2SA.NET:9000",
                                "ZS6RO-1 WWW.ZS6RO.CO.ZA:8050",
			};

            for (int i = 0; i < data.Length / 2; i++)
            {
                a.Add("btn" + (i+1).ToString() + "txt" + "/" + (string)data[i * 2 + 0]);
                a.Add("btn" + (i+1).ToString() + "cmd" + "/" + (string)data[i * 2 + 1]);
            }

            a.Add("last_server/0");
            a.Add("spot_timeout/30");

            for (int i = 0; i < data2.Length; i++)
            {
                a.Add("cluster" + i.ToString() + "/" + (string)data2[i + 0]);
            }
            DB.SaveVars("DXClusterOptions", ref a);		    // save the values to the DB
        
        }

		#endregion

		#region Public Member Functions
// ======================================================
// Public Member Functions 
// ======================================================

		public static void Init()
		{
			ds = new DataSet("Data");

            // if no existing database, needs new default
            if (!File.Exists(app_data_path + "\\NaP3.xml"))
            {
                Update();
            }
            
            try
            {
                ds.ReadXml(app_data_path + "\\NaP3.xml");
            }
            catch
            {
                Splash.HideForm();
                DialogResult dr = MessageBox.Show("           A corrupt database has been detected.\n" +
                    "Startup will continue with a new default database.\n\n" +
                    "       You will need to re-enter your settings\n" +
                    "       or import a previously saved database.",
                    "Click OK to continue",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Splash.UnHideForm();
                Update();
            }

			VerifyTables();
		}

		public static void Update()
		{
            ds.WriteXml(app_data_path + "\\NaP3.xml", XmlWriteMode.WriteSchema);
		}

		public static void Exit()
		{
			Update();
            ds = null;
		}

		public static int[] GetBandStackNum()
		{
			string[] band_list = {"160M", "80M", "60M", "40M", "30M", "20M", "17M",
									 "15M", "12M", "10M", "6M", "2M", "GEN" };

			int[] retvals = new int[band_list.Length];

			for(int i=0; i<band_list.Length; i++)
			{
				string s = band_list[i];
				DataRow[] rows = ds.Tables["BandStack"].Select("'"+s+"' = BandName");
				retvals[i] = rows.Length;
			}

			return retvals;
		}

        public static bool GetBandStack(string band, int index, out string mode, out string filter, out double freq)
        {
            DataRow[] rows = ds.Tables["BandStack"].Select("'" + band + "' = BandName");

            if (rows.Length == 0)
            {
                MessageBox.Show("No Entries found for Band: " + band, "No Entry Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mode = "";
                filter = "";
                freq = 0.0f;
                return false;
            }

            index = index % rows.Length;

            mode = (string)((DataRow)rows[index])["Mode"];
            filter = (string)((DataRow)rows[index])["Filter"];
            freq = (double)((DataRow)rows[index])["Freq"];
            return true;
        }

        public static void AddBandStack(string band, string mode, string filter, double freq)
        {
            DataRow dr = ds.Tables["BandStack"].NewRow();
            dr["BandName"] = band;
            dr["Mode"] = mode;
            dr["Filter"] = filter;
            dr["Freq"] = freq;
            ds.Tables["BandStack"].Rows.Add(dr);
        }

        public static void SaveBandStack(string band, int index, string mode, string filter, double freq)
        {
            DataRow[] rows = ds.Tables["BandStack"].Select("'" + band + "' = BandName");

            if (rows.Length == 0) return;

            foreach (DataRow datarow in rows)			// prevent duplicates
            {
                if ((string)datarow["BandName"] == band &&
                    (double)datarow["Freq"] == freq)
                {
                    datarow["Filter"] = filter;
                    datarow["Mode"] = mode;
                    return;
                }
            }

            index = index % rows.Length;

            DataRow d = (DataRow)rows[index];
            d["Mode"] = mode;
            d["Filter"] = filter;
            d["Freq"] = freq;
        }

		public static void SaveVars(string tableName, ref ArrayList list)
		{
			if(!ds.Tables.Contains(tableName))
				AddFormTable(tableName);

			foreach(string s in list)
			{
				string[] vals = s.Split('/');
				if(vals.Length > 2)
				{
					for(int i=2; i<vals.Length; i++)
						vals[1] += "/"+vals[i];
				}

				DataRow[] rows = ds.Tables[tableName].Select("Key = '"+vals[0]+"'");
				if(rows.Length == 0)	// name is not in list
				{
					DataRow newRow = ds.Tables[tableName].NewRow();
					newRow[0] = vals[0];
					newRow[1] = vals[1];
					ds.Tables[tableName].Rows.Add(newRow);
				}
				else if(rows.Length == 1)
				{
					rows[0][1] = vals[1];
				}
			}
		}

		public static ArrayList GetVars(string tableName)
		{
			ArrayList list = new ArrayList();
			if(!ds.Tables.Contains(tableName))
				return list;

			DataTable t = ds.Tables[tableName];

			for(int i=0; i<t.Rows.Count; i++)
			{
				list.Add(t.Rows[i][0].ToString()+"/"+t.Rows[i][1].ToString());
			}

			return list;
		}

		public static bool ImportDatabase(string filename)
		{
			if(!File.Exists(filename)) return false;

			DataSet file = new DataSet();

			try
			{
				file.ReadXml(filename);
			}
			catch(Exception)
			{
				return false;
			}

			ds = file;
			return true;
		}

        public static void ChangeModeStack(string band, int depth)
        {
            DataRow[] rows = ds.Tables["BandStack"].Select("'" + band + "' = BandName");
            if (rows.Length == 0)
            {
                MessageBox.Show("No Entries found for Band: " + band, "No Entry Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = 0; i < rows.Length; i++)
            {
                string mode = (string)((DataRow)rows[i])["Mode"];
                if (mode == "LSB")
                    mode = "1";
                else if (mode == "USB")
                    mode = "2";
                else if (mode == "CWU")
                    mode = "3";
                else if (mode == "AM")
                    mode = "5";
                else if (mode == "CWL")
                    mode = "7";

                DataRow d = (DataRow)rows[i];
                d["Mode"] = mode;
            }
        }

        public static void SaveModeStack(string band, int depth, string mode)
        {
            DataRow[] rows = ds.Tables["BandStack"].Select("'" + band + "' = BandName");

            if (rows.Length == 0) return;

            for (int i = 0; i < depth; i++)
            {
                DataRow d = (DataRow)rows[i];
                d["Mode"] = mode;
            }
        }

		#endregion
	}
}
