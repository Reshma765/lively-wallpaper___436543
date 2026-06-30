using Lively.Models;
using MathNet.Numerics.IntegralTransforms;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;

namespace Lively.Common.Services
{
    //Ref: https://github.com/Quozul/Audio-Visualizer
    //MIT License Copyright (c) 2019 Erwan Le Gloannec.
    public class NAudioVisualizerService : IAudioVisualizerService, IMMNotificationClient
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        public event EventHandler<double[]> AudioDataAvailable;

        private readonly int maxSample = 128;
        private WasapiLoopbackCapture capture;
        private readonly List<Complex[]> smooth = new();
        private readonly static int vertical_smoothness = 2;
        private readonly static int horizontal_smoothness = 1;
        private readonly MMDeviceEnumerator deviceEnum = new();
        private string captureDeviceId = null;

        public NAudioVisualizerService()
        {
            var HRESULT = deviceEnum.RegisterEndpointNotificationCallback(this);
            if (HRESULT != 0)
            {
                Logger.Warn("Failed to register audio device notifications, HRESULT: {0}", HRESULT);
            }
        }

        public void Start(string deviceId = null)
        {
            try
            {
                captureDeviceId = deviceId;
                capture ??= CreateWasapiLoopbackCapture(captureDeviceId);
                capture?.StartRecording();
            }
            catch (Exception ex) {
                Logger.Error(ex, "Failed to initialize audio visualizer");
            }
        }

        public void Stop()
        {
            capture?.StopRecording();
        }

        private WasapiLoopbackCapture CreateWasapiLoopbackCapture(string deviceId)
        {
            var device = GetDeviceById(deviceId);
            var tempCapture = device != null ? new WasapiLoopbackCapture(device) : new WasapiLoopbackCapture();
            tempCapture.DataAvailable += ProcessAudioData;
            tempCapture.RecordingStopped += (s, a) =>
            {
                tempCapture?.Dispose();
            };
            return tempCapture;
        }

        private void ProcessAudioData(object sender, WaveInEventArgs e)
        {
            try
            {
                var buffer = new WaveBuffer(e.Buffer); // save the buffer in the class variable

                int len = buffer.FloatBuffer.Length / 8;

                // fft
                var values = new Complex[len];
                for (int i = 0; i < len; i++)
                    values[i] = new Complex(buffer.FloatBuffer[i], 0.0);
                Fourier.Forward(values, FourierOptions.Default);

                // shift array
                smooth.Add(values);
                if (smooth.Count > vertical_smoothness)
                    smooth.RemoveAt(0);

                var audioData = new double[maxSample];
                for (int i = 0; i < maxSample; i++)
                {
                    audioData[i] = BothSmooth(i);
                }
                AudioDataAvailable?.Invoke(this, audioData);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to process audio data");
            }
        }

        private double BothSmooth(int i)
        {
            var s = smooth.ToArray();
            double value = 0;
            for (int h = Math.Max(i - horizontal_smoothness, 0); h < Math.Min(i + horizontal_smoothness, maxSample); h++)
                value += VSmooth(h, s);

            return value / ((horizontal_smoothness + 1) * 2);
        }

        private static double VSmooth(int i, Complex[][] s)
        {
            double value = 0;

            for (int v = 0; v < s.Length; v++)
                value += Math.Abs(s[v] != null ? s[v][i].Magnitude : 0.0);

            return value / s.Length;
        }

        public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId)
        {
            if (flow == DataFlow.Render)
            {
                try
                {
                    capture?.StopRecording();
                    //var enumerator = new MMDeviceEnumerator();
                    //var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                    capture = CreateWasapiLoopbackCapture(captureDeviceId);
                    capture.StartRecording();
                }
                catch (Exception e)
                {
                    Logger.Error(e, "Failed to update WasapiLoopbackCapture device");
                }
            }
        }

        public void OnDeviceStateChanged(string deviceId, DeviceState newState)
        {
            Logger.Info("Audio device state changed: Device Id -> {0} State -> {1}", deviceId, newState);
        }

        public void OnDeviceAdded(string pwstrDeviceId)
        {
            Logger.Info("Audio device added: {0}", pwstrDeviceId);
        }

        public void OnDeviceRemoved(string deviceId)
        {
            Logger.Info("Audio device removed: {0}", deviceId);
        }

        public void OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key)
        {
            Logger.Debug("Audio device property changed: formatId -> {0}  propertyId -> {1}", key.formatId, key.propertyId);
        }

        public void Dispose()
        {
            deviceEnum?.UnregisterEndpointNotificationCallback(this);
            Stop();
            //Calling dispose outside hangs.
            //capture?.Dispose();
        }

        private static MMDevice GetDeviceById(string id)
        {
            try
            {
                using var enumerator = new MMDeviceEnumerator();
                return enumerator.GetDevice(id);
            }
            catch (Exception ex)
            {
                Logger.Warn(ex, "Audio device not found or unavailable: {0}", id);
                return null;
            }
        }
    }
}
