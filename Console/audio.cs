//=================================================================
// audio.cs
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
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace NaP3
{
    public class Audio
    {
        #region NaP3 Specific Variables
        // ======================================================
        // NaP3 Specific Variables
        // ======================================================

        public static Console console = null;
        public static Setup setup = null;
        unsafe private static void* stream1;
        unsafe private static void* stream2;
        public static bool wave_record = false;
        public static bool wave_playback = false;
        public static WaveFileWriter wave_file_writer;
        public static WaveFileReader wave_file_reader;

        unsafe private static PA19.PaStreamCallback callback1 = new PA19.PaStreamCallback(Callback1);	// Init callbacks to prevent GC
        unsafe private static PA19.PaStreamCallback callbackVAC = new PA19.PaStreamCallback(CallbackVAC);

        public static int callback_return = 0;

        private static double mainrx_volume = 0.0;
        public static double MainRXVolume
        {
            get { return mainrx_volume; }
            set { mainrx_volume = value; }
        }

        private static double subrx_volume = 0.0;
        public static double SubRXVolume
        {
            get { return subrx_volume; }
            set { subrx_volume = value; }
        }

        private static bool record_rx_preprocessed = true;
        public static bool RecordRXPreProcessed
        {
            get { return record_rx_preprocessed; }
            set { record_rx_preprocessed = value; }
        }

        private static float balance_value = 0f;
        public static float BalanceValue
        {
            get { return balance_value; }
            set { balance_value = value; }
        }

        #region VAC Variables

        private static RingBufferFloat rb_vacIN_l;
        private static RingBufferFloat rb_vacIN_r;
        private static RingBufferFloat rb_vacOUT_l;
        private static RingBufferFloat rb_vacOUT_r;

        private static float[] res_inl;
        private static float[] res_inr;
        private static float[] res_outl;
        private static float[] res_outr;

        unsafe private static void* resampPtrIn_l;
        unsafe private static void* resampPtrIn_r;
        unsafe private static void* resampPtrOut_l;
        unsafe private static void* resampPtrOut_r;

        private static bool vac_resample = false;

        #endregion

        #endregion

        #region Local Copies of External Properties

        unsafe private static void* cs_vac;

        private static bool swap_channels = false;
        public static bool SwapChannels
        {
            get { return swap_channels; }
            set { swap_channels = value; }
        }

        private static bool vac_enabled = false;
        public static bool VACEnabled
        {
            set
            {
                vac_enabled = value;
                if (vac_enabled) InitVAC();
                else CleanUpVAC();
            }
            get { return vac_enabled; }
        }

		private static bool vac_bypass = false;
		public static bool VACBypass
		{
			get { return vac_bypass; }
			set { vac_bypass = value; }
		}

        private static bool vac_rb_reset = false;
        public static bool VACRBReset
        {
            set
            {
                vac_rb_reset = value;
            }
            get { return vac_rb_reset; }
        }

		private static double vac_rx_scale = 1.0;
		public static double VACRXScale
		{
			get { return vac_rx_scale; }
			set
			{
				//Debug.WriteLine("vac_rx_scale: "+value.ToString("f3"));
				vac_rx_scale = value;
			}
		}

        private static int sample_rate1 = 48000;
        public static int SampleRate1
        {
            get { return sample_rate1; }
            set
            {
                sample_rate1 = value;
            }
        }

		private static int sample_rate2 = 48000;
		public static int SampleRate2
		{
			get { return sample_rate2; }
			set 
			{
				sample_rate2 = value; 
				if(vac_enabled) InitVAC();
			}			
		}

        private static int block_size1 = 4096;
        public static int BlockSize
        {
            get { return block_size1; }
            set { block_size1 = value; }
        }

		private static int block_size_vac = 2048;
		public static int BlockSizeVAC
		{
			get { return block_size_vac; }
			set { block_size_vac = value; }			
		}

        private static bool vac_stereo = true;
        public static bool VACStereo
        {
            set { vac_stereo = value; }
        }

        private static bool vac_output_iq = false;
        public static bool VACOutputIQ
        {
            set { vac_output_iq = value; }
        }

		private static float iq_phase = 0.0f;
		public static float IQPhase
		{
			set { iq_phase = value; }
		}

		private static float iq_gain = 1.0f;
		public static float IQGain
		{
			set { iq_gain = value; }
		}

        private static float iq_phase2 = 0.0f;
        public static float IQPhase2
        {
            set { iq_phase2 = value; }
        }

        private static float iq_gain2 = 1.0f;
        public static float IQGain2
        {
            set { iq_gain2 = value; }
        }

		private static bool vac_correct_iq = true;
		public static bool VACCorrectIQ
		{
			set { vac_correct_iq = value; }
		}

        private static int num_channels = 2;
        public static int NumChannels
        {
            get { return num_channels; }
            set { num_channels = value; }
        }

        private static int host1 = 0;
        public static int Host1
        {
            get { return host1; }
            set { host1 = value; }
        }

		private static int host2 = 0;
		public static int Host2
		{
			get { return host2; }
			set { host2 = value; }
		}

        private static int input_dev1 = 0;
        public static int Input1
        {
            get { return input_dev1; }
            set { input_dev1 = value; }
        }

		private static int input_dev2 = 0;
		public static int Input2
		{
			get { return input_dev2; }
			set { input_dev2 = value; }
		}

        private static int output_dev1 = 0;
        public static int Output1
        {
            get { return output_dev1; }
            set { output_dev1 = value; }
        }

        private static int output_dev2 = 0; // choose VAC output port in Setup
        public static int Output2
        {
            get { return output_dev2; }
            set { output_dev2 = value; }
        }

        private static int latency1 = 0;
        public static int Latency1
        {
            get { return latency1; }
            set { latency1 = value; }
        }

		private static int latency2 = 120;
		public static int Latency2
		{
			set { latency2 = value; }
		}

        #endregion

        #region Callback Routines
        // ======================================================
        // Callback Routines
        // ======================================================

        private static float overload = 2.0f;
        private static float cal_overload = 0.08f;
        unsafe public static int Callback1(void* input, void* output, int frameCount,
            PA19.PaStreamCallbackTimeInfo* timeInfo, int statusFlags, void* userData)
        {
            int* array_ptr = (int*)input;
            float* in_l_ptr1 = (float*)array_ptr[0];
            float* in_r_ptr1 = (float*)array_ptr[1];
            array_ptr = (int*)output;
            float* out_l_ptr1 = (float*)array_ptr[0];
            float* out_r_ptr1 = (float*)array_ptr[1];

            if (wave_playback)
                wave_file_reader.GetPlayBuffer(in_l_ptr1, in_r_ptr1);
            if (wave_record && record_rx_preprocessed)
                wave_file_writer.AddWriteBuffer(in_l_ptr1, in_r_ptr1);

            float* in_l = null, in_r = null, out_l = null, out_r = null;

            if (!swap_channels)
            {
                in_l = in_l_ptr1;
                in_r = in_r_ptr1;
            }
            else
            {
                in_l = in_r_ptr1;
                in_r = in_l_ptr1;
            }
            
            for (int i = 0; i < frameCount; i++)
            {
                if ((in_l[i] > overload) || (in_l[i] < -overload) || (in_r[i] > overload) || (in_r[i] < -overload))
                {
                    Overdriven(0);
                    break;
                }
                else if ((in_l[i] > cal_overload) || (in_l[i] < -cal_overload) || (in_r[i] > cal_overload) || (in_r[i] < -cal_overload))
                {
                    Overdriven(1);
                    break;
                }
                else
                    Overdriven(2);
            }
            
            out_l = out_l_ptr1;
            out_r = out_r_ptr1;

            if (vac_enabled &&
                rb_vacIN_l != null && rb_vacIN_r != null &&
                rb_vacOUT_l != null && rb_vacOUT_r != null)
            {
                DttSP.ExchangeSamples(in_l, in_r, out_l, out_r, frameCount);

                if ((rb_vacIN_l.ReadSpace() >= frameCount) && (rb_vacIN_r.ReadSpace() >= frameCount))
                {
                    Win32.EnterCriticalSection(cs_vac);
                    rb_vacIN_l.ReadPtr(in_l, frameCount);
                    rb_vacIN_r.ReadPtr(in_r, frameCount);
                    Win32.LeaveCriticalSection(cs_vac);
                }
                else
                {
                    ClearBuffer(in_l, frameCount);
                    ClearBuffer(in_r, frameCount);
                    VACDebug("rb_vacIN_l underflow");
                    VACDebug("rb_vacIN_r underflow");
                }
            }
            else DttSP.ExchangeSamples(in_l, in_r, out_l, out_r, frameCount);

            DoScope(out_l, frameCount);

            ScaleBuffer(out_l, out_l, frameCount, (float)mainrx_volume);
            ScaleBuffer(out_r, out_r, frameCount, (float)subrx_volume);

            if (vac_enabled &&
                rb_vacIN_l != null && rb_vacIN_r != null &&
                rb_vacOUT_l != null && rb_vacOUT_r != null)
            {
                if (sample_rate2 == sample_rate1)
                {
                    if ((rb_vacOUT_l.WriteSpace() >= frameCount) && (rb_vacOUT_r.WriteSpace() >= frameCount))
                    {
                        Win32.EnterCriticalSection(cs_vac);
                        rb_vacOUT_l.WritePtr(out_l, frameCount);
                        rb_vacOUT_r.WritePtr(out_r, frameCount);
                        Win32.LeaveCriticalSection(cs_vac);
                    }
                    else
                    {
                        VACDebug("rb_vacOUT_l overflow");
                        VACDebug("rb_vacOUT_r overflow");
                    }
                }
                else
                {
                    if (vac_stereo)
                    {
                        fixed (float* res_outl_ptr = &(res_outl[0]))
                        fixed (float* res_outr_ptr = &(res_outr[0]))
                        {
                            int outsamps;
                            DttSP.DoResamplerF(out_l, res_outl_ptr, frameCount, &outsamps, resampPtrOut_l);
                            DttSP.DoResamplerF(out_r, res_outr_ptr, frameCount, &outsamps, resampPtrOut_r);
                            if ((rb_vacOUT_l.WriteSpace() >= outsamps) && (rb_vacOUT_r.WriteSpace() >= outsamps))
                            {
                                Win32.EnterCriticalSection(cs_vac);
                                rb_vacOUT_l.WritePtr(res_outl_ptr, outsamps);
                                rb_vacOUT_r.WritePtr(res_outr_ptr, outsamps);
                                Win32.LeaveCriticalSection(cs_vac);
                            }
                            else
                            {
                                VACDebug("rb_vacOUT_l overflow");
                                VACDebug("rb_vacOUT_r overflow");
                            }
                        }
                    }
                    else
                    {
                        fixed (float* res_outl_ptr = &(res_outl[0]))
                        {
                            int outsamps;
                            DttSP.DoResamplerF(out_l, res_outl_ptr, frameCount, &outsamps, resampPtrOut_l);
                            if ((rb_vacOUT_l.WriteSpace() >= outsamps) && (rb_vacOUT_r.WriteSpace() >= outsamps))
                            {
                                Win32.EnterCriticalSection(cs_vac);
                                rb_vacOUT_l.WritePtr(res_outl_ptr, outsamps);
                                rb_vacOUT_r.WritePtr(res_outl_ptr, outsamps);
                                Win32.LeaveCriticalSection(cs_vac);
                            }
                            else
                            {
                                VACDebug("rb_vacOUT_l overflow");
                                VACDebug("rb_vacOUT_r overflow");
                            }
                        }
                    }
                }
            }

            if (wave_record && !record_rx_preprocessed)
                wave_file_writer.AddWriteBuffer(out_l_ptr1, out_r_ptr1);

            return callback_return;
        }

        // The VAC callback from 1.8.0 untouched in any way.
        unsafe public static int CallbackVAC(void* input, void* output, int frameCount,
            PA19.PaStreamCallbackTimeInfo* timeInfo, int statusFlags, void* userData)
        {
            int* array_ptr = (int*)input;
            float* in_l_ptr1 = (float*)array_ptr[0];
            float* in_r_ptr1 = null;
            if (vac_stereo || vac_output_iq) in_r_ptr1 = (float*)array_ptr[1];
            array_ptr = (int*)output;
            float* out_l_ptr1 = (float*)array_ptr[0];
            float* out_r_ptr1 = null;
            if (vac_stereo || vac_output_iq) out_r_ptr1 = (float*)array_ptr[1];

            if (vac_rb_reset)
            {
                vac_rb_reset = false;
                ClearBuffer(out_l_ptr1, frameCount);
                if (vac_stereo || vac_output_iq) ClearBuffer(out_r_ptr1, frameCount);
                Win32.EnterCriticalSection(cs_vac);
                rb_vacIN_l.Reset();
                rb_vacIN_r.Reset();
                rb_vacOUT_l.Reset();
                rb_vacOUT_r.Reset();
                Win32.LeaveCriticalSection(cs_vac);
                return 0;
            }
            if (vac_stereo || vac_output_iq)
            {
                if (vac_resample)
                {
                     fixed (float* res_inl_ptr = &(res_inl[0]))
                    fixed (float* res_inr_ptr = &(res_inr[0]))
                    {
                       int outsamps;
                        DttSP.DoResamplerF(in_l_ptr1, res_inl_ptr, frameCount, &outsamps, resampPtrIn_l);
                        DttSP.DoResamplerF(in_r_ptr1, res_inr_ptr, frameCount, &outsamps, resampPtrIn_r);
                        if ((rb_vacIN_l.WriteSpace() >= outsamps) && (rb_vacIN_r.WriteSpace() >= outsamps))
                        {
                            Win32.EnterCriticalSection(cs_vac);
                            rb_vacIN_l.WritePtr(res_inl_ptr, outsamps);
                            rb_vacIN_r.WritePtr(res_inr_ptr, outsamps);
                            Win32.LeaveCriticalSection(cs_vac);
                        }
                        else
                        {
                            vac_rb_reset = true;
                            VACDebug("rb_vacIN overflow stereo CBvac");
                        }
                    }
                }
                else
                {
                    if ((rb_vacIN_l.WriteSpace() >= frameCount) && (rb_vacIN_r.WriteSpace() >= frameCount))
                    {
                        Win32.EnterCriticalSection(cs_vac);
                        rb_vacIN_l.WritePtr(in_l_ptr1, frameCount);
                        rb_vacIN_r.WritePtr(in_r_ptr1, frameCount);
                        Win32.LeaveCriticalSection(cs_vac);
                    }
                    else
                    {
                        //vac_rb_reset = true;
                        VACDebug("rb_vacIN overflow mono CBvac");
                    }
                }

                if ((rb_vacOUT_l.ReadSpace() >= frameCount) && (rb_vacOUT_r.ReadSpace() >= frameCount))
                {
                    Win32.EnterCriticalSection(cs_vac);
                    rb_vacOUT_l.ReadPtr(out_l_ptr1, frameCount);
                    rb_vacOUT_r.ReadPtr(out_r_ptr1, frameCount);
                    Win32.LeaveCriticalSection(cs_vac);
                }
                else
                {
                    ClearBuffer(out_l_ptr1, frameCount);
                    ClearBuffer(out_r_ptr1, frameCount);
                    VACDebug("rb_vacOUT underflow");
                }
            }
            else
            {
                if (vac_resample)
                {
                    fixed (float* res_inl_ptr = &(res_inl[0]))
                    {
                        int outsamps;
                        DttSP.DoResamplerF(in_l_ptr1, res_inl_ptr, frameCount, &outsamps, resampPtrIn_l);
                        if ((rb_vacIN_l.WriteSpace() >= outsamps) && (rb_vacIN_r.WriteSpace() >= outsamps))
                        {
                            Win32.EnterCriticalSection(cs_vac);
                            rb_vacIN_l.WritePtr(res_inl_ptr, outsamps);
                            rb_vacIN_r.WritePtr(res_inl_ptr, outsamps);
                            Win32.LeaveCriticalSection(cs_vac);
                        }
                        else
                        {
                            //vac_rb_reset = true;
                            VACDebug("rb_vacIN_l overflow");
                        }
                    }
                }
                else
                {
                    if ((rb_vacIN_l.WriteSpace() >= frameCount) && (rb_vacIN_r.WriteSpace() >= frameCount))
                    {
                        Win32.EnterCriticalSection(cs_vac);
                        rb_vacIN_l.WritePtr(in_l_ptr1, frameCount);
                        rb_vacIN_r.WritePtr(in_l_ptr1, frameCount);
                        Win32.LeaveCriticalSection(cs_vac);
                    }
                    else
                    {
                        //vac_rb_reset = true;
                        VACDebug("rb_vacIN_l overflow");
                    }
                }
                if ((rb_vacOUT_l.ReadSpace() >= frameCount) && (rb_vacOUT_r.ReadSpace() >= frameCount))
                {
                    Win32.EnterCriticalSection(cs_vac);
                    rb_vacOUT_l.ReadPtr(out_l_ptr1, frameCount);
                    rb_vacOUT_r.ReadPtr(out_l_ptr1, frameCount);
                    Win32.LeaveCriticalSection(cs_vac);
                }
                else
                {
                    ClearBuffer(out_l_ptr1, frameCount);
                    VACDebug("rb_vacOUT_l underflow");
                }
            }

            return 0;
        }

        #endregion

        #region Buffer Operations

        unsafe private static void ClearBuffer(float* buf, int samples)
        {
            Win32.memset(buf, 0, samples * sizeof(float));
        }

        unsafe private static void ScaleBuffer(float* inbuf, float* outbuf, int samples, float scale)
        {
            for (int i = 0; i < samples; i++)
                outbuf[i] = inbuf[i] * scale;
        }

        unsafe public static float MaxSample(float* buf, int samples)
        {
            float max = float.MinValue;
            for (int i = 0; i < samples; i++)
                if (buf[i] > max) max = buf[i];

            return max;
        }

		unsafe public static float MinSample(float* buf, int samples)
		{
			float min = float.MaxValue;
			for(int i=0; i<samples; i++)
				if(buf[i] < min) min = buf[i];
				
			return min;
		}

		unsafe public static float AvgSample(float* buf, int samples)
		{
			float avg = 0;
			for(int i=0; i<samples; i++)
				avg += buf[i] * buf[i];

            return 43645 * (float)Math.Sqrt(avg / samples);
		}

        unsafe private static void CorrectIQBuffer(float* inbufI, float* inbufQ, float* outbufI, float* outbufQ, int samples)
        {
            //float phase = (float) (0.001 * console.dsp.GetDSPRX(0, 0).RXCorrectIQPhase);
            //float gain = (float) (1.0 + 0.001 * console.dsp.GetDSPRX(0, 0).RXCorrectIQGain);
            for (int i = 0; i < samples; i++)
            {
                outbufI[i] = inbufI[i] + iq_phase * inbufQ[i];
                outbufQ[i] = inbufQ[i] * iq_gain;
            }
        }

        #endregion

        #region Misc Routines
        // ======================================================
        // Misc Routines
        // ======================================================

        private static void VACDebug(string s)
        {
#if(VAC_DEBUG)
			Debug.WriteLine(s);
#endif
        }

        unsafe private static void InitVAC()
        {
            if (rb_vacOUT_l == null) rb_vacOUT_l = new RingBufferFloat(2 * 65536);
            rb_vacOUT_l.Restart(vac_output_iq ? block_size1 : block_size_vac);

            if (rb_vacOUT_r == null) rb_vacOUT_r = new RingBufferFloat(2 * 65536);
            rb_vacOUT_r.Restart(vac_output_iq ? block_size1 : block_size_vac);

            if (rb_vacIN_l == null) rb_vacIN_l = new RingBufferFloat(4 * 65536);
            rb_vacIN_l.Restart(block_size_vac);

            if (rb_vacIN_r == null) rb_vacIN_r = new RingBufferFloat(4 * 65536);
            rb_vacIN_r.Restart(block_size_vac);

            if (sample_rate2 != sample_rate1 && !vac_output_iq)
            {
                vac_resample = true;
                if (res_outl == null) res_outl = new float[65536];
                if (res_outr == null) res_outr = new float[65536];
                if (res_inl == null) res_inl = new float[4 * 65536];
                if (res_inr == null) res_inr = new float[4 * 65536];

                resampPtrIn_l = DttSP.NewResamplerF(sample_rate2, sample_rate1);
                resampPtrIn_r = DttSP.NewResamplerF(sample_rate2, sample_rate1);
                resampPtrOut_l = DttSP.NewResamplerF(sample_rate1, sample_rate2);
                resampPtrOut_r = DttSP.NewResamplerF(sample_rate1, sample_rate2);
            }
            else
            {
                vac_resample = false;
                if (vac_output_iq)
                {
                    if (res_outl == null) res_outl = new float[65536];
                    if (res_outr == null) res_outr = new float[65536];
                }
            }
            cs_vac = (void*)0x0;
            cs_vac = Win32.NewCriticalSection();
            if (Win32.InitializeCriticalSectionAndSpinCount(cs_vac, 0x00000080) == 0)
            {
                vac_enabled = false;
                Debug.WriteLine("CriticalSection Failed");
            }
        }

        unsafe private static void CleanUpVAC()
        {
            Win32.DeleteCriticalSection(cs_vac);
            rb_vacOUT_l = null;
            rb_vacOUT_r = null;
            rb_vacIN_l = null;
            rb_vacIN_r = null;

            res_outl = null;
            res_outr = null;
            res_inl = null;
            res_inr = null;

            resampPtrIn_l = null;
            resampPtrIn_r = null;
            resampPtrOut_l = null;
            resampPtrOut_r = null;
            Win32.DestroyCriticalSection(cs_vac);
        }

        public static ArrayList GetPAHosts() // returns a text list of driver types
        {
            ArrayList a = new ArrayList();
            for (int i = 0; i < PA19.PA_GetHostApiCount(); i++)
            {
                PA19.PaHostApiInfo info = PA19.PA_GetHostApiInfo(i);
                a.Add(info.name);
            }
            return a;
        }

        public static ArrayList GetPAInputDevices(int hostIndex)
        {
            ArrayList a = new ArrayList();

            PA19.PaHostApiInfo hostInfo = PA19.PA_GetHostApiInfo(hostIndex);
            for (int i = 0; i < hostInfo.deviceCount; i++)
            {
                int devIndex = PA19.PA_HostApiDeviceIndexToDeviceIndex(hostIndex, i);
                PA19.PaDeviceInfo devInfo = PA19.PA_GetDeviceInfo(devIndex);
                if (devInfo.maxInputChannels > 0)
                    a.Add(new PADeviceInfo(devInfo.name, i)/* + " - " + devIndex*/);
            }
            return a;
        }

        public static ArrayList GetPAOutputDevices(int hostIndex)
        {
            ArrayList a = new ArrayList();

            PA19.PaHostApiInfo hostInfo = PA19.PA_GetHostApiInfo(hostIndex);
            for (int i = 0; i < hostInfo.deviceCount; i++)
            {
                int devIndex = PA19.PA_HostApiDeviceIndexToDeviceIndex(hostIndex, i);
                PA19.PaDeviceInfo devInfo = PA19.PA_GetDeviceInfo(devIndex);
                if (devInfo.maxOutputChannels > 0)
                    a.Add(new PADeviceInfo(devInfo.name, i)/* + " - " + devIndex*/);
            }
            return a;
        }

        public static bool Start()
        {
            bool retval = false;

            retval = StartAudio(ref callback1, (uint)block_size1, sample_rate1, host1, input_dev1, output_dev1, num_channels, 0, latency1);

            if (!retval) return retval;

            if (vac_enabled)
            {
                int num_chan = 1; // default to single channel
                // ehr add for multirate iq to vac
                int sample_rate = sample_rate2;
                int block_size = block_size_vac;
                int latency = latency2;
                if (vac_output_iq)
                {
                    num_chan = 2;
                    sample_rate = sample_rate1;
                    block_size = block_size1;
                    //latency = 250;
                }
                else if (vac_stereo)
                    num_chan = 2;
                // ehr end				
                vac_rb_reset = true;
                retval = StartAudio(ref callbackVAC, (uint)block_size, sample_rate, host2, input_dev2, output_dev2, num_chan, 1, latency);
            }

            return retval;
        }

        public unsafe static bool StartAudio(ref PA19.PaStreamCallback callback,
            uint block_size, double sample_rate, int host_api_index, int input_dev_index,
            int output_dev_index, int num_channels, int callback_num, int latency_ms)
        {

            int in_dev = PA19.PA_HostApiDeviceIndexToDeviceIndex(host_api_index, input_dev_index);
            int out_dev = PA19.PA_HostApiDeviceIndexToDeviceIndex(host_api_index, output_dev_index);

            PA19.PaStreamParameters inparam = new PA19.PaStreamParameters();
            PA19.PaStreamParameters outparam = new PA19.PaStreamParameters();

            inparam.device = in_dev;
            inparam.channelCount = num_channels;
            inparam.sampleFormat = PA19.paFloat32 | PA19.paNonInterleaved;
            inparam.suggestedLatency = ((float)latency_ms / 1000);

            outparam.device = out_dev;
            outparam.channelCount = num_channels;
            outparam.sampleFormat = PA19.paFloat32 | PA19.paNonInterleaved;
            outparam.suggestedLatency = ((float)latency_ms / 1000);

            int error = 0;
            if (callback_num == 0)
                error = PA19.PA_OpenStream(out stream1, &inparam, &outparam, sample_rate, block_size, 0, callback, 0);
            else
                error = PA19.PA_OpenStream(out stream2, &inparam, &outparam, sample_rate, block_size, 0, callback, 1);

            if (error != 0)
            {
                MessageBox.Show(PA19.PA_GetErrorText(error), "PortAudio Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (callback_num == 0)
                error = PA19.PA_StartStream(stream1);
            else
                error = PA19.PA_StartStream(stream2);

            if (error != 0)
            {
                MessageBox.Show(PA19.PA_GetErrorText(error), "PortAudio Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        public unsafe static void StopAudio()
        {
            PA19.PA_AbortStream(stream1);
            PA19.PA_CloseStream(stream1);
        }

        public unsafe static void StopAudioVAC()
        {
            PA19.PA_AbortStream(stream2);
            PA19.PA_CloseStream(stream2);
        }

        public static bool allow_cal = true;
        private unsafe static void Overdriven(int mode)
        {
            switch (mode)
            {
                case 0:
                    allow_cal = false;
                    MessageBox.Show(
                        "                       ************************************" + "\n" +
                        "                       * NAP3 INPUT LEVEL TOO HIGH! *" + "\n" +
                        "                       *                REDUCE DRIVE!              *" + "\n" +
                        "                       ************************************" + "\n" +
                        "        Clicking OK will only make this message disappear" + "\n" +
                        "                      after the drive to NaP3 is reduced!"
                        );
                    break;
                case 1:
                    allow_cal = false;
                    break;
                case 2:
                    allow_cal = true;
                    break;
            }
        }

        #endregion

        #region Scope Stuff

        private static int scope_samples_per_pixel = 512;
        public static int ScopeSamplesPerPixel
        {
            get { return scope_samples_per_pixel; }
            set { scope_samples_per_pixel = value; }
        }

        private static int scope_display_width = 704;
        public static int ScopeDisplayWidth
        {
            get { return scope_display_width; }
            set { scope_display_width = value; }
        }

        private static int scope_sample_index = 0;
        private static int scope_pixel_index = 0;
        private static float scope_pixel_min = float.MaxValue;
        private static float scope_pixel_max = float.MinValue;
        private static float[] scope_min;
        public static float[] ScopeMin
        {
            set { scope_min = value; }
        }
        public static float[] scope_max;
        public static float[] ScopeMax
        {
            set { scope_max = value; }
        }

        unsafe private static void DoScope(float* buf, int frameCount)
        {
            if (scope_min == null || scope_min.Length < scope_display_width)
            {
                if (Display.ScopeMin == null || Display.ScopeMin.Length < scope_display_width)
                    Display.ScopeMin = new float[scope_display_width];
                scope_min = Display.ScopeMin;
            }
            if (scope_max == null || scope_max.Length < scope_display_width)
            {
                if (Display.ScopeMax == null || Display.ScopeMax.Length < scope_display_width)
                    Display.ScopeMax = new float[scope_display_width];
                scope_max = Display.ScopeMax;
            }

            for (int i = 0; i < frameCount; i++)
            {
                if (buf[i] < scope_pixel_min) scope_pixel_min = buf[i];
                if (buf[i] > scope_pixel_max) scope_pixel_max = buf[i];

                scope_sample_index++;
                if (scope_sample_index >= scope_samples_per_pixel)
                {
                    scope_sample_index = 0;
                    scope_min[scope_pixel_index] = scope_pixel_min;
                    scope_max[scope_pixel_index] = scope_pixel_max;

                    scope_pixel_min = float.MaxValue;
                    scope_pixel_max = float.MinValue;

                    scope_pixel_index++;
                    if (scope_pixel_index >= scope_display_width)
                        scope_pixel_index = 0;
                }
            }
        }

        #endregion
    }
}
