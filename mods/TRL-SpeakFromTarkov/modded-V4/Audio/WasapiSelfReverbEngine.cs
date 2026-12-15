using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Audio
{
    /// <summary>
    /// Item 041: Motor isolado em WASAPI Shared Mode (COM Interop puro do Windows, zero DLL externa)
    /// exclusivo para o Self-Voice Reverb local (Wet-Only) em bunkers, subsolos, escadarias e galpões.
    ///
    /// - Abre APENAS em AUDCLNT_SHAREMODE_SHARED (nunca Exclusive): convive sem conflito com
    ///   UnityEngine.Microphone, FMOD do Tarkov, Discord, OBS, etc.
    /// - Latência real ponta a ponta: ~18–28 ms (vs ~110–140 ms do Unity Microphone).
    /// - 0% transmitido pela rede: sinal completamente isolado do VoIP principal.
    /// - Totalmente protegido em try/catch: se o driver recusar ou desconectar, encerra silenciosamente
    ///   e o VoipController faz fallback automático sem afetar o mod.
    /// </summary>
    public sealed class WasapiSelfReverbEngine : IDisposable
    {
        private const int SampleRate = 48000;
        private const int CaptureChannels = 1;
        private const int RenderChannels = 2;

        // WASAPI constants
        private const int CLSCTX_ALL = 23;
        private const int eRender = 0;
        private const int eCapture = 1;
        private const int eConsole = 0;
        private const int eCommunications = 2;
        private const int AUDCLNT_SHAREMODE_SHARED = 0;
        private const uint AUDCLNT_STREAMFLAGS_EVENTCALLBACK = 0x00040000u;
        private const uint AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM = 0x80000000u;
        private const uint AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY = 0x08000000u;
        private const uint AUDCLNT_BUFFERFLAGS_SILENT = 0x2u;
        private const uint COINIT_MULTITHREADED = 0x0u;
        private const ushort WAVE_FORMAT_IEEE_FLOAT = 3;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateEvent(IntPtr lpEventAttributes, bool bManualReset, bool bInitialState, string? lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private static readonly Guid CLSID_MMDeviceEnumerator = new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E");
        private static readonly Guid IID_IAudioClient = new Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2");
        private static readonly Guid IID_IAudioClient3 = new Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42");

        [DllImport("kernel32.dll")]
        private static extern bool QueryPerformanceCounter(out long lpPerformanceCount);

        [DllImport("kernel32.dll")]
        private static extern bool QueryPerformanceFrequency(out long lpFrequency);
        private static readonly Guid IID_IAudioCaptureClient = new Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317");
        private static readonly Guid IID_IAudioRenderClient = new Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2");

        [DllImport("ole32.dll")]
        private static extern int CoInitializeEx(IntPtr pvReserved, uint dwCoInit);

        [DllImport("ole32.dll")]
        private static extern void CoUninitialize();

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct WAVEFORMATEX
        {
            public ushort wFormatTag;
            public ushort nChannels;
            public uint nSamplesPerSec;
            public uint nAvgBytesPerSec;
            public ushort nBlockAlign;
            public ushort wBitsPerSample;
            public ushort cbSize;
        }

        [ComImport]
        [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig]
            int EnumAudioEndpoints(int dataFlow, int dwStateMask, out IMMDeviceCollection ppDevices);

            [PreserveSig]
            int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppDevice);
        }

        [ComImport]
        [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig]
            int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);

            [PreserveSig]
            int OpenPropertyStore(int stgmAccess, out IPropertyStore ppProperties);

            [PreserveSig]
            int GetId(out IntPtr ppstrId);

            [PreserveSig]
            int GetState(out int pdwState);
        }

        [ComImport]
        [Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceCollection
        {
            [PreserveSig]
            int GetCount(out uint pcDevices);

            [PreserveSig]
            int Item(uint nDevice, out IMMDevice ppDevice);
        }

        [ComImport]
        [Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyStore
        {
            [PreserveSig]
            int GetCount(out uint cProps);

            [PreserveSig]
            int GetAt(uint iProp, out PROPERTYKEY pkey);

            [PreserveSig]
            int GetValue(ref PROPERTYKEY key, IntPtr pv);

            [PreserveSig]
            int SetValue(ref PROPERTYKEY key, IntPtr propvar);

            [PreserveSig]
            int Commit();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROPERTYKEY
        {
            public Guid fmtid;
            public uint pid;
        }

        [DllImport("ole32.dll")]
        private static extern int PropVariantClear(IntPtr pvar);

        [ComImport]
        [Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioClient
        {
            [PreserveSig]
            int Initialize(int shareMode, uint streamFlags, long hnsBufferDuration, long hnsPeriodicity, IntPtr pFormat, IntPtr audioSessionGuid);

            [PreserveSig]
            int GetBufferSize(out uint pNumBufferFrames);

            [PreserveSig]
            int GetStreamLatency(out long phnsLatency);

            [PreserveSig]
            int GetCurrentPadding(out uint pNumPaddingFrames);

            [PreserveSig]
            int IsFormatSupported(int shareMode, IntPtr pFormat, out IntPtr ppClosestMatch);

            [PreserveSig]
            int GetMixFormat(out IntPtr ppDeviceFormat);

            [PreserveSig]
            int GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);

            [PreserveSig]
            int Start();

            [PreserveSig]
            int Stop();

            [PreserveSig]
            int Reset();

            [PreserveSig]
            int SetEventHandle(IntPtr eventHandle);

            [PreserveSig]
            int GetService(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
        }

        // v1.25.0: IAudioClient3 (Windows 10+) — permite pedir o MENOR período do motor compartilhado (~3-10 ms).
        // Layout da vtable COM: os 12 métodos do IAudioClient, os 3 do IAudioClient2 e os 3 novos do IAudioClient3.
        [ComImport]
        [Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioClient3
        {
            [PreserveSig] int Initialize(int shareMode, uint streamFlags, long hnsBufferDuration, long hnsPeriodicity, IntPtr pFormat, IntPtr audioSessionGuid);
            [PreserveSig] int GetBufferSize(out uint pNumBufferFrames);
            [PreserveSig] int GetStreamLatency(out long phnsLatency);
            [PreserveSig] int GetCurrentPadding(out uint pNumPaddingFrames);
            [PreserveSig] int IsFormatSupported(int shareMode, IntPtr pFormat, out IntPtr ppClosestMatch);
            [PreserveSig] int GetMixFormat(out IntPtr ppDeviceFormat);
            [PreserveSig] int GetDevicePeriod(out long phnsDefaultDevicePeriod, out long phnsMinimumDevicePeriod);
            [PreserveSig] int Start();
            [PreserveSig] int Stop();
            [PreserveSig] int Reset();
            [PreserveSig] int SetEventHandle(IntPtr eventHandle);
            [PreserveSig] int GetService(ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);
            // IAudioClient2 fica entre o IAudioClient e o IAudioClient3: sem estes 3 métodos a chamada seguinte cai no slot errado (E_INVALIDARG).
            [PreserveSig] int IsOffloadCapable(int category, out int pbOffloadCapable);
            [PreserveSig] int SetClientProperties(IntPtr pProperties);
            [PreserveSig] int GetBufferSizeLimits(IntPtr pFormat, int bEventDriven, out long phnsMinBufferDuration, out long phnsMaxBufferDuration);
            [PreserveSig] int GetSharedModeEnginePeriod(IntPtr pFormat, out uint pDefaultPeriodInFrames, out uint pFundamentalPeriodInFrames, out uint pMinPeriodInFrames, out uint pMaxPeriodInFrames);
            [PreserveSig] int GetCurrentSharedModeEnginePeriod(out IntPtr ppFormat, out uint pCurrentPeriodInFrames);
            [PreserveSig] int InitializeSharedAudioStream(uint streamFlags, uint periodInFrames, IntPtr pFormat, IntPtr audioSessionGuid);
        }

        [ComImport]
        [Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioCaptureClient
        {
            [PreserveSig]
            int GetBuffer(out IntPtr ppData, out uint pNumFramesToRead, out uint pdwFlags, out ulong pu64DevicePosition, out ulong pu64QPCPosition);

            [PreserveSig]
            int ReleaseBuffer(uint numFramesRead);

            [PreserveSig]
            int GetNextPacketSize(out uint pNumFramesInNextPacket);
        }

        [ComImport]
        [Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioRenderClient
        {
            [PreserveSig]
            int GetBuffer(uint numFramesRequested, out IntPtr ppData);

            [PreserveSig]
            int ReleaseBuffer(uint numFramesWritten, uint dwFlags);
        }

        // ── Estado de controle (escrito na main thread, lido na thread WASAPI) ──
        private Thread? _workerThread;
        private volatile bool _running = false;
        private volatile bool _initializedOk = false;
        private volatile bool _failed = false;

        private volatile float _targetWet = 0f;

        /// <summary>Ganho linear extra da cauda (config "Self-Voice Tail Level (dB)"); só sobe o volume do reverb, não muda o tamanho nem o tom.</summary>
        public static volatile float TailLevel = 1f;
        private volatile float _outputVolume = 1.0f;
        private volatile float _gateThreshold = 0.008f;
        private volatile float _inLpfAlpha = 0.105f;
        private volatile int _preDelaySamples = 2400;     // 50 ms @ 48 kHz
        private volatile float _duckDepth = 0.80f;
        private volatile float _duckReleaseCoef = 0.0007f; // ~300 ms
        private volatile float _tailSize = 1.0f;
        private volatile float _tone = 0.0f;
        private volatile bool _allowInput = false;

        private volatile float _dryMonitor = 0f;
        private volatile bool _meterOn = false;
        private volatile bool _testRequested = false;

        /// <summary>Texto do medidor de latência (atualizado ~1x/s pela thread WASAPI) para o overlay F12.</summary>
        public static volatile string LatencyReport = "WASAPI: parado";

        /// <summary>Pede o teste de latência real (cliques pelo fone captados pelo microfone).</summary>
        public void RequestLatencyTest() { _testRequested = true; }

        public bool IsRunning => _running && _initializedOk && !_failed;
        public bool HasFailed => _failed;

        // ── DSP interno (thread WASAPI exclusiva — zero locks, zero GC) ──
        // Cadeia (v1.23.0, "cauda que floresce"): mic → HPF → gate → LPF 2 polos → pré-atraso →
        // convolução só com cauda tardia → ganho da cauda abafado enquanto você fala e liberado
        // depois que você para (a cauda nunca soa como repetição da sílaba que acabou de sair).
        private float _smoothedWet = 0f;
        private float _hpfPrevIn = 0f;
        private float _hpfPrevOut = 0f;
        private float _voiceEnvFast = 0f;
        private float _gateGain = 0f;
        private int _gateHoldSamples = 0;
        private readonly SelfVoiceTailChain _chain = new SelfVoiceTailChain(SampleRate);

        private float[] _captureTemp = new float[4096];
        private float[] _renderTemp = new float[8192];

        public void UpdateParameters(
            float wet,
            float volume,
            float gateThreshold,
            float lowPassHz,
            float tailSize,
            float tone,
            float preDelayMs,
            float duckDepth,
            float releaseMs,
            bool allowInput,
            float dryMonitor = 0f,
            bool meterOn = false)
        {
            _dryMonitor = Mathf.Clamp(dryMonitor, 0f, 1.5f);
            _meterOn = meterOn;
            _targetWet = wet;
            _outputVolume = Mathf.Clamp(volume, 0f, 2.5f);
            _gateThreshold = Mathf.Clamp(gateThreshold, 0.001f, 0.25f);
            _inLpfAlpha = SelfVoiceTailChain.LowPassAlpha(lowPassHz, SampleRate);
            _preDelaySamples = SelfVoiceTailChain.PreDelaySamples(preDelayMs, SampleRate);
            _duckDepth = Mathf.Clamp01(duckDepth);
            _duckReleaseCoef = SelfVoiceTailChain.ReleaseCoef(releaseMs, SampleRate);
            _tailSize = Mathf.Clamp(tailSize, 0.25f, 2.50f);
            _tone = Mathf.Clamp(tone, -1.0f, 1.0f);
            _allowInput = allowInput;
        }

        public void Start()
        {
            if (_running || _failed) return;

            _running = true;
            _initializedOk = false;
            _workerThread = new Thread(AudioLoop)
            {
                Name = "SFT-WASAPI-SelfReverb",
                IsBackground = true,
                Priority = System.Threading.ThreadPriority.AboveNormal
            };
            _workerThread.Start();
        }

        public void Stop()
        {
            _running = false;
            _initializedOk = false;
            if (_workerThread != null)
            {
                try
                {
                    if (_workerThread.IsAlive)
                        _workerThread.Join(400);
                }
                catch { }
                _workerThread = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }

        // ── v1.25.0: streams (IAudioClient3 de menor período, com fallback para o modo compartilhado clássico) ──
        private sealed class StreamSet
        {
            public IAudioClient Cap = null!;
            public IAudioClient Ren = null!;
            public IntPtr CapFmt, RenFmt;
            public bool FmtIsMix;
            public int CapCh = 1, RenCh = 2;
            public bool LowLat;
            public uint CapPeriod, RenPeriod;
            public float CapLatMs, RenLatMs;
            public string Mode = "";

            public void FreeFormats()
            {
                if (CapFmt != IntPtr.Zero) { if (FmtIsMix) Marshal.FreeCoTaskMem(CapFmt); else Marshal.FreeHGlobal(CapFmt); CapFmt = IntPtr.Zero; }
                if (RenFmt != IntPtr.Zero) { if (FmtIsMix) Marshal.FreeCoTaskMem(RenFmt); else Marshal.FreeHGlobal(RenFmt); RenFmt = IntPtr.Zero; }
            }
        }

        private static bool ParseMixFormat(IntPtr fmt, out int ch, out int sr)
        {
            ch = Marshal.ReadInt16(fmt, 2);
            sr = Marshal.ReadInt32(fmt, 4);
            int bits = Marshal.ReadInt16(fmt, 14);
            int tag = (ushort)Marshal.ReadInt16(fmt, 0);
            bool isFloat = tag == 3;
            if (tag == 0xFFFE)
            {
                int cb = (ushort)Marshal.ReadInt16(fmt, 16);
                if (cb >= 22) isFloat = Marshal.ReadInt32(fmt, 24) == 3; // KSDATAFORMAT_SUBTYPE_IEEE_FLOAT
            }
            return isFloat && bits == 32 && ch >= 1 && ch <= 8;
        }

        private bool TryInitStreams(IMMDevice capDev, IMMDevice renDev, bool lowLat, out StreamSet? set, out string err)
        {
            set = null;
            err = "";
            IAudioClient? cap = null, ren = null;
            var ss = new StreamSet { LowLat = lowLat };
            bool ok = false;
            try
            {
                Guid iid = lowLat ? IID_IAudioClient3 : IID_IAudioClient;
                int hr = capDev.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out object co);
                if (hr < 0 || co == null) { err = $"Activate captura hr=0x{hr:X8}"; return false; }
                hr = renDev.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out object ro);
                if (hr < 0 || ro == null) { err = $"Activate render hr=0x{hr:X8}"; return false; }
                cap = (IAudioClient)co;
                ren = (IAudioClient)ro;

                if (lowLat)
                {
                    var cap3 = (IAudioClient3)co;
                    var ren3 = (IAudioClient3)ro;
                    ss.FmtIsMix = true;
                    hr = cap.GetMixFormat(out ss.CapFmt);
                    if (hr < 0 || ss.CapFmt == IntPtr.Zero) { err = $"GetMixFormat captura hr=0x{hr:X8}"; return false; }
                    hr = ren.GetMixFormat(out ss.RenFmt);
                    if (hr < 0 || ss.RenFmt == IntPtr.Zero) { err = $"GetMixFormat render hr=0x{hr:X8}"; return false; }
                    if (!ParseMixFormat(ss.CapFmt, out ss.CapCh, out int capSr) || !ParseMixFormat(ss.RenFmt, out ss.RenCh, out int renSr))
                    { err = "formato do mixer não é float32"; return false; }
                    if (capSr != SampleRate || renSr != SampleRate)
                    { err = $"mixer do Windows em {capSr}/{renSr} Hz (esperado {SampleRate})"; return false; }

                    hr = cap3.GetSharedModeEnginePeriod(ss.CapFmt, out uint capDefP, out _, out uint capMin, out _);
                    if (hr < 0) { err = $"GetSharedModeEnginePeriod captura hr=0x{hr:X8}"; return false; }
                    hr = ren3.GetSharedModeEnginePeriod(ss.RenFmt, out uint renDefP, out _, out uint renMin, out _);
                    if (hr < 0) { err = $"GetSharedModeEnginePeriod render hr=0x{hr:X8}"; return false; }

                    // v1.26.7: se o Windows não oferece período menor que o padrão neste par de dispositivos, o IAudioClient3
                    // não ganha nada (no teste do usuário: 480 frames = 10 ms nos dois) e o caminho clássico, já validado
                    // por ele, é o que fica.
                    if (capMin >= capDefP && renMin >= renDefP)
                    { err = $"IAudioClient3 sem ganho (mínimo {capMin}/{renMin} frames, padrão {capDefP}/{renDefP})"; return false; }

                    hr = cap3.InitializeSharedAudioStream(AUDCLNT_STREAMFLAGS_EVENTCALLBACK, capMin, ss.CapFmt, IntPtr.Zero);
                    if (hr < 0) { err = $"InitializeSharedAudioStream captura hr=0x{hr:X8}"; return false; }
                    hr = ren3.InitializeSharedAudioStream(0u, renMin, ss.RenFmt, IntPtr.Zero);
                    if (hr < 0) { err = $"InitializeSharedAudioStream render hr=0x{hr:X8}"; return false; }

                    ss.CapPeriod = capMin;
                    ss.RenPeriod = renMin;
                    ss.Mode = $"IAudioClient3 min (cap {capMin} fr = {capMin * 1000f / SampleRate:F1} ms, ren {renMin} fr = {renMin * 1000f / SampleRate:F1} ms)";
                }
                else
                {
                    ss.CapFmt = AllocFloatWaveFormat(SampleRate, CaptureChannels);
                    ss.RenFmt = AllocFloatWaveFormat(SampleRate, RenderChannels);
                    ss.CapCh = CaptureChannels;
                    ss.RenCh = RenderChannels;

                    uint capFlags = AUDCLNT_STREAMFLAGS_EVENTCALLBACK | AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;
                    uint renFlags = AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY;
                    long hnsBuffer = 200_000; // 20 ms de capacidade interna

                    hr = cap.Initialize(AUDCLNT_SHAREMODE_SHARED, capFlags, hnsBuffer, 0, ss.CapFmt, IntPtr.Zero);
                    if (hr < 0) { err = $"Capture Initialize hr=0x{hr:X8}"; return false; }
                    hr = ren.Initialize(AUDCLNT_SHAREMODE_SHARED, renFlags, hnsBuffer, 0, ss.RenFmt, IntPtr.Zero);
                    if (hr < 0) { err = $"Render Initialize hr=0x{hr:X8}"; return false; }

                    cap.GetDevicePeriod(out long capDef, out _);
                    ren.GetDevicePeriod(out long renDef, out _);
                    ss.CapPeriod = (uint)(capDef * SampleRate / 10_000_000L);
                    ss.RenPeriod = (uint)(renDef * SampleRate / 10_000_000L);
                    ss.Mode = $"Shared clássico (período padrão cap {capDef / 10000f:F1} ms, ren {renDef / 10000f:F1} ms)";
                }

                cap.GetStreamLatency(out long capLat);
                ren.GetStreamLatency(out long renLat);
                ss.CapLatMs = capLat / 10000f;
                ss.RenLatMs = renLat / 10000f;

                ss.Cap = cap;
                ss.Ren = ren;
                set = ss;
                ok = true;
                return true;
            }
            catch (Exception ex)
            {
                err = "exceção: " + ex.Message;
                return false;
            }
            finally
            {
                if (!ok)
                {
                    ss.FreeFormats();
                    ReleaseCom(ren);
                    ReleaseCom(cap);
                }
            }
        }


        // ── v1.26.0: investigação de dispositivos (quem é o culpado do atraso) ──
        private sealed class DevInfo
        {
            public IMMDevice Dev = null!;
            public string Name = "?";
            public string Id = "";
        }

        private static string _capName = "?", _renName = "?";

        /// <summary>Rótulo da opção "nenhum filtro" nas listas do F12.</summary>
        public const string DefaultDeviceLabel = "(Padrão do Windows)";

        /// <summary>
        /// Nomes dos dispositivos ATIVOS de captura (true) ou saída (false), para montar a lista de escolha do F12.
        /// Chamado uma vez ao carregar o plugin, na thread principal; qualquer falha devolve só a opção padrão.
        /// </summary>
        public static string[] ListDeviceNames(bool capture)
        {
            var names = new List<string> { DefaultDeviceLabel };
            IMMDeviceEnumerator? en = null;
            try
            {
                Type? t = Type.GetTypeFromCLSID(CLSID_MMDeviceEnumerator);
                if (t == null) return names.ToArray();
                en = (IMMDeviceEnumerator)Activator.CreateInstance(t)!;
                var list = EnumerateDevices(en, capture ? eCapture : eRender);
                foreach (var d in list)
                {
                    if (d.Name != "?" && !names.Contains(d.Name)) names.Add(d.Name);
                    ReleaseCom(d.Dev);
                }
            }
            catch (Exception ex)
            {
                VoIPPlugin.Log.LogWarning("[SFT][Devices] não consegui listar dispositivos para o F12: " + ex.Message);
            }
            finally { ReleaseCom(en); }
            return names.ToArray();
        }

        private static string GetDeviceName(IMMDevice dev)
        {
            IntPtr pv = IntPtr.Zero;
            IPropertyStore? ps = null;
            try
            {
                if (dev.OpenPropertyStore(0, out ps) < 0 || ps == null) return "?";
                var key = new PROPERTYKEY { fmtid = new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), pid = 14 }; // PKEY_Device_FriendlyName
                pv = Marshal.AllocHGlobal(32);
                for (int i = 0; i < 32; i++) Marshal.WriteByte(pv, i, 0);
                if (ps.GetValue(ref key, pv) < 0) return "?";
                int vt = (ushort)Marshal.ReadInt16(pv, 0);
                if (vt == 31) // VT_LPWSTR
                {
                    IntPtr p = Marshal.ReadIntPtr(pv, 8);
                    return (p != IntPtr.Zero ? Marshal.PtrToStringUni(p) : null) ?? "?";
                }
                return "?";
            }
            catch { return "?"; }
            finally
            {
                if (pv != IntPtr.Zero)
                {
                    try { PropVariantClear(pv); } catch { }
                    Marshal.FreeHGlobal(pv);
                }
                ReleaseCom(ps);
            }
        }

        private static string GetDeviceId(IMMDevice dev)
        {
            try
            {
                if (dev.GetId(out IntPtr p) < 0 || p == IntPtr.Zero) return "";
                string id = Marshal.PtrToStringUni(p) ?? "";
                Marshal.FreeCoTaskMem(p);
                return id;
            }
            catch { return ""; }
        }

        private static bool LooksVirtual(string name)
        {
            string n = name.ToLowerInvariant();
            string[] marks = { "sonar", "steelseries", "virtual", "voicemeeter", "vb-audio", "cable", "broadcast", "krisp", "wave link", "hands-free", "bluetooth", "stereo mix", "mix estéreo" };
            for (int i = 0; i < marks.Length; i++)
                if (n.Contains(marks[i])) return true;
            return false;
        }

        private static List<DevInfo> EnumerateDevices(IMMDeviceEnumerator en, int flow)
        {
            var list = new List<DevInfo>();
            if (en.EnumAudioEndpoints(flow, 1, out IMMDeviceCollection col) < 0 || col == null) return list;
            try
            {
                col.GetCount(out uint n);
                for (uint i = 0; i < n; i++)
                {
                    if (col.Item(i, out IMMDevice d) >= 0 && d != null)
                        list.Add(new DevInfo { Dev = d, Name = GetDeviceName(d), Id = GetDeviceId(d) });
                }
            }
            finally { ReleaseCom(col); }
            return list;
        }

        private static string DescribeDeviceFormat(IMMDevice dev)
        {
            try
            {
                Guid iid = IID_IAudioClient;
                if (dev.Activate(ref iid, CLSCTX_ALL, IntPtr.Zero, out object o) < 0 || o == null) return "formato indisponível";
                var c = (IAudioClient)o;
                try
                {
                    string fmt = "mix ?";
                    if (c.GetMixFormat(out IntPtr f) >= 0 && f != IntPtr.Zero)
                    {
                        fmt = $"mix {Marshal.ReadInt32(f, 4)} Hz {Marshal.ReadInt16(f, 2)}ch {Marshal.ReadInt16(f, 14)}bit";
                        Marshal.FreeCoTaskMem(f);
                    }
                    string per = "período ?";
                    if (c.GetDevicePeriod(out long def, out long min) >= 0)
                        per = $"período padrão {def / 10000f:F1} ms / mín {min / 10000f:F1} ms";
                    return fmt + " | " + per;
                }
                finally { ReleaseCom(c); }
            }
            catch (Exception ex) { return "erro: " + ex.Message; }
        }

        private static void InvestigateAndSelectDevices(IMMDeviceEnumerator en, ref IMMDevice capDev, ref IMMDevice renDev)
        {
            string capId = GetDeviceId(capDev), renId = GetDeviceId(renDev);
            string capWant = (VoIPPlugin.SelfVoiceCaptureDeviceFilter != null ? VoIPPlugin.SelfVoiceCaptureDeviceFilter.Value : "").Trim();
            string renWant = (VoIPPlugin.SelfVoiceRenderDeviceFilter != null ? VoIPPlugin.SelfVoiceRenderDeviceFilter.Value : "").Trim();
            if (capWant == DefaultDeviceLabel) capWant = "";
            if (renWant == DefaultDeviceLabel) renWant = "";

            for (int flow = 1; flow >= 0; flow--) // 1 = captura, 0 = saída
            {
                bool isCap = flow == 1;
                string want = isCap ? capWant : renWant;
                string defId = isCap ? capId : renId;
                var list = EnumerateDevices(en, flow);
                DevInfo? chosen = null;
                string defName = "?";

                foreach (var d in list)
                {
                    if (d.Id == defId) defName = d.Name;
                    if (chosen == null && want.Length > 0 && d.Name.IndexOf(want, StringComparison.OrdinalIgnoreCase) >= 0)
                        chosen = d;
                }

                VoIPPlugin.Log.LogInfo($"[SFT][Devices] {(isCap ? "CAPTURA" : "SAÍDA")} — {list.Count} ativo(s); padrão do Windows = '{defName}'" + (want.Length > 0 ? $"; filtro '{want}'" : ""));
                foreach (var d in list)
                {
                    string tags = (d.Id == defId ? " [padrão]" : "") + (ReferenceEquals(d, chosen) ? " [ESCOLHIDO]" : "") + (LooksVirtual(d.Name) ? " [virtual/sem fio?]" : "");
                    VoIPPlugin.Log.LogInfo($"[SFT][Devices]   - {d.Name}{tags} | {DescribeDeviceFormat(d.Dev)}");
                }

                if (isCap) _capName = defName; else _renName = defName;
                if (chosen != null)
                {
                    if (isCap) { ReleaseCom(capDev); capDev = chosen.Dev; _capName = chosen.Name; }
                    else { ReleaseCom(renDev); renDev = chosen.Dev; _renName = chosen.Name; }
                }
                foreach (var d in list)
                    if (!ReferenceEquals(d, chosen)) ReleaseCom(d.Dev);
            }
        }

        // ── Medidor de latência (thread WASAPI) ──
        private double _qpcTo100ns = 1.0;
        private float _emaHand = -1f, _emaPad = -1f, _emaProc = 0f, _emaPkt = 0f, _maxProc = 0f;
        private int _drops, _starves, _lastReportTick;
        private float _noiseFloor = 0.001f;
        private float[] _captureRaw = new float[8192];

        // Teste real: cliques pelo fone captados pelo microfone (tempo entre escrever o clique e ouvi-lo de volta)
        private const int ClickLen = 384; // 8 ms @ 48 kHz
        private bool _testActive;
        private int _testClicksLeft, _testNextTick, _testMisses, _clickSentTick, _clickSamplesLeft;
        private bool _emitMark, _emitWait;
        private int _emitFirstIdx;
        private double _clickPendingQpc, _clickPhase;
        private readonly List<float> _testResults = new List<float>(16);
        private string _testSummary = "";

        private void StartTest()
        {
            _testResults.Clear();
            _testMisses = 0;
            _testClicksLeft = 8;
            _testNextTick = Environment.TickCount + 400;
            _clickPendingQpc = 0;
            _clickSamplesLeft = 0;
            _emitMark = _emitWait = false;
            _testActive = true;
            _testSummary = "Teste real: em andamento… (aproxime o fone do microfone)";
            VoIPPlugin.Log.LogInfo("[SFT][Latency] Teste real iniciado: 8 cliques pelo fone, captados pelo microfone.");
        }

        private void FinishTest()
        {
            _testActive = false;
            _clickPendingQpc = 0;
            if (_testResults.Count == 0)
            {
                _testSummary = $"Teste real: sem detecção ({_testMisses} perdidos). Encoste o fone no microfone e repita.";
            }
            else
            {
                var sorted = new List<float>(_testResults);
                sorted.Sort();
                float med = sorted[sorted.Count / 2];
                _testSummary = $"Teste real: mediana {med:F1} ms (mín {sorted[0]:F1} / máx {sorted[sorted.Count - 1]:F1}, {sorted.Count} ok, {_testMisses} perdidos)";
            }
            VoIPPlugin.Log.LogInfo("[SFT][Latency] " + _testSummary);
        }

        private void UpdateReport(StreamSet ss)
        {
            int tick = Environment.TickCount;
            if (tick - _lastReportTick < 1000) return;
            _lastReportTick = tick;

            float hand = _emaHand < 0f ? 0f : _emaHand;
            float pad = _emaPad < 0f ? 0f : _emaPad;
            float total = hand + _emaProc + pad + ss.RenLatMs;
            var sb = new StringBuilder(256);
            sb.Append("[SFT LATENCY] ").Append(ss.Mode).Append('\n');
            sb.Append("Mic: ").Append(_capName).Append(" | Saída: ").Append(_renName).Append('\n');
            sb.Append($"Pacote {_emaPkt:F1} ms | mic→DSP {hand:F1} | DSP {_emaProc:F2} (pico {_maxProc:F2}) | fila saída {pad:F1} | motor saída {ss.RenLatMs:F1}\n");
            sb.Append($"Estimativa sem hardware: {total:F1} ms | quedas {_drops} | vazios {_starves}");
            if (_testSummary.Length > 0) sb.Append('\n').Append(_testSummary);
            LatencyReport = sb.ToString();
            _maxProc = 0f;
        }

        private void ProcessPacket(IntPtr dataPtr, int n, uint bufFlags, ulong qpcPos, StreamSet ss, IAudioRenderClient renderService, uint renderBufferFrames)
        {
            long t0 = Stopwatch.GetTimestamp();
            int capCh = ss.CapCh, renCh = ss.RenCh;

            float targetWet = _targetWet;
            bool wetActive = targetWet > 0.0005f || _smoothedWet > 0.0005f;
            bool meterOn = _meterOn;
            if (_testRequested && !_testActive) { StartTest(); _testRequested = false; }
            bool testActive = _testActive;

            float pktMs = n * 1000f / SampleRate;
            _emaPkt = _emaPkt <= 0f ? pktMs : _emaPkt + (pktMs - _emaPkt) * 0.05f;

            // Bypass de 0% CPU fora de bunker (só drena captura), exceto com o medidor ou o teste ligados
            if (!wetActive && !meterOn && !testActive)
            {
                if (_smoothedWet > 0f)
                {
                    _smoothedWet = 0f;
                    _chain.Reset();
                }
                return;
            }

            if (n > _captureTemp.Length) _captureTemp = new float[n];
            if (n * capCh > _captureRaw.Length) _captureRaw = new float[n * capCh];
            if (n * renCh > _renderTemp.Length) _renderTemp = new float[n * renCh];

            bool isSilent = (bufFlags & AUDCLNT_BUFFERFLAGS_SILENT) != 0 || dataPtr == IntPtr.Zero;
            if (isSilent)
            {
                Array.Clear(_captureTemp, 0, n);
            }
            else if (capCh == 1)
            {
                Marshal.Copy(dataPtr, _captureTemp, 0, n);
            }
            else
            {
                Marshal.Copy(dataPtr, _captureRaw, 0, n * capCh);
                for (int i = 0; i < n; i++)
                    _captureTemp[i] = 0.5f * (_captureRaw[i * capCh] + _captureRaw[i * capCh + 1]);
            }

            long nowQ;
            QueryPerformanceCounter(out nowQ);
            double now100 = nowQ * _qpcTo100ns;
            float handMs = (float)((now100 - (double)qpcPos) / 10000.0);
            if (handMs >= 0f && handMs < 500f)
                _emaHand = _emaHand < 0f ? handMs : _emaHand + (handMs - _emaHand) * 0.05f;

            // Teste real: máquina de estados dos cliques + detecção do clique de volta no microfone
            int tick = Environment.TickCount;
            if (testActive)
            {
                if (_clickPendingQpc > 0 && tick - _clickSentTick > 450)
                {
                    _testMisses++;
                    _clickPendingQpc = 0;
                    _testNextTick = tick + 300;
                }
                if (_clickPendingQpc == 0 && _clickSamplesLeft == 0 && !_emitWait && _testClicksLeft > 0 && tick - _testNextTick >= 0)
                {
                    _clickSamplesLeft = ClickLen;
                    _clickPhase = 0;
                    _testClicksLeft--;
                    _emitMark = true;
                }
                else if (_clickPendingQpc == 0 && _clickSamplesLeft == 0 && !_emitWait && _testClicksLeft == 0 && tick - _testNextTick >= 0)
                {
                    FinishTest();
                    testActive = false;
                }
            }

            float nf = _noiseFloor;
            float thr = Math.Max(0.006f, nf * 6f);
            for (int i = 0; i < n; i++)
            {
                float a = _captureTemp[i];
                if (a < 0f) a = -a;
                if (_clickPendingQpc > 0)
                {
                    double ti = (double)qpcPos + i * 1e7 / SampleRate;
                    if (ti > _clickPendingQpc && a > thr)
                    {
                        float ms = (float)((ti - _clickPendingQpc) / 10000.0);
                        if (ms >= 0.3f)
                        {
                            _testResults.Add(ms);
                            _clickPendingQpc = 0;
                            _testNextTick = tick + 700;
                            VoIPPlugin.Log.LogInfo($"[SFT][Latency] clique {_testResults.Count}: {ms:F1} ms");
                        }
                    }
                }
                else
                {
                    nf += (a - nf) * 0.0003f;
                }
            }
            _noiseFloor = nf;

            float outVol = _outputVolume;
            float gateTh = _gateThreshold;
            bool allowIn = _allowInput && !testActive;
            float dryLevel = _dryMonitor;
            float dryTarget = targetWet > 0.0005f ? 1f : 0f;
            bool native = NativeSelfReverbBridge.Enabled;
            if (wetActive && !native)
                _chain.Configure(_inLpfAlpha, _preDelaySamples, _duckDepth, _duckReleaseCoef, _tailSize, _tone);

            const float hpfAlpha = 0.9845f; // ~120 Hz HPF @ 48 kHz
            const int gateHoldDuration = 9600; // 200 ms hold

            for (int i = 0; i < n; i++)
            {
                _smoothedWet += (targetWet - _smoothedWet) * 0.00018f;
                _dryFade += (dryTarget - _dryFade) * 0.0005f;

                float x = allowIn ? _captureTemp[i] : 0f;

                // 1. HPF ~120Hz (remove vento/rumble)
                float hpf = hpfAlpha * (_hpfPrevOut + x - _hpfPrevIn);
                _hpfPrevIn = x;
                _hpfPrevOut = hpf;

                // 2. Noise Gate limpo na entrada
                float absX = hpf < 0f ? -hpf : hpf;
                _voiceEnvFast += (absX - _voiceEnvFast) * (absX > _voiceEnvFast ? 0.08f : 0.002f);

                if (allowIn && _voiceEnvFast >= gateTh)
                {
                    _gateHoldSamples = gateHoldDuration;
                    _gateGain += (1.0f - _gateGain) * 0.05f;
                }
                else if (_gateHoldSamples > 0)
                {
                    _gateHoldSamples--;
                    _gateGain += (1.0f - _gateGain) * 0.02f;
                }
                else
                {
                    _gateGain += (0.0f - _gateGain) * 0.004f;
                }

                float gated = hpf * _gateGain;

                // Modo nativo: o motor só captura; a voz vai para a fonte do jogo (reverb nativo) e a saída fica muda
                if (native)
                {
                    NativeSelfReverbBridge.Push(gated * _dryFade);
                }

                // 3. Cauda (só quando há reverb de sala ativo)
                float convL = 0f, convR = 0f;
                if (wetActive && !native)
                    _chain.Process(gated, _gateGain, out convL, out convR);

                // 4. Retorno seco (monitor) mais a cauda; o seco só existe em sala reverberante
                float wetGain = _smoothedWet * outVol * 1.15f * TailLevel;
                float dry = native ? 0f : gated * dryLevel * _dryFade * outVol;
                float outL = convL * wetGain + dry;
                float outR = convR * wetGain + dry;

                if (_clickSamplesLeft > 0)
                {
                    float c = 0.35f * (float)Math.Sin(_clickPhase);
                    _clickPhase += 2.0 * Math.PI * 1500.0 / SampleRate;
                    _clickSamplesLeft--;
                    outL += c;
                    outR += c;
                    if (_emitMark) { _emitFirstIdx = i; _emitMark = false; _emitWait = true; }
                }

                if (outL > 0.95f) outL = 0.95f; else if (outL < -0.95f) outL = -0.95f;
                if (outR > 0.95f) outR = 0.95f; else if (outR < -0.95f) outR = -0.95f;

                int o = i * renCh;
                if (renCh == 1)
                {
                    _renderTemp[o] = 0.5f * (outL + outR);
                }
                else
                {
                    _renderTemp[o] = outL;
                    _renderTemp[o + 1] = outR;
                    for (int c2 = 2; c2 < renCh; c2++) _renderTemp[o + c2] = 0f;
                }
            }

            // Escreve na saída, mantendo a fila curta (descarta o pacote se a fila crescer por deriva de relógio)
            long wq;
            QueryPerformanceCounter(out wq);
            double write100 = wq * _qpcTo100ns;
            bool written = false;
            if (ss.Ren.GetCurrentPadding(out uint padding) >= 0)
            {
                if (padding == 0) _starves++;
                uint maxQ = ss.LowLat ? Math.Max(ss.RenPeriod * 3u, (uint)n * 2u + ss.RenPeriod) : renderBufferFrames;
                uint avail = renderBufferFrames > padding ? renderBufferFrames - padding : 0u;
                if (padding + (uint)n > maxQ)
                {
                    _drops++;
                }
                else
                {
                    uint toWrite = Math.Min((uint)n, avail);
                    if (toWrite < (uint)n) _drops++;
                    if (toWrite > 0 && renderService.GetBuffer(toWrite, out IntPtr outPtr) >= 0 && outPtr != IntPtr.Zero)
                    {
                        Marshal.Copy(_renderTemp, 0, outPtr, (int)toWrite * renCh);
                        renderService.ReleaseBuffer(toWrite, 0);
                        written = true;
                    }
                }

                if (written && ss.Ren.GetCurrentPadding(out uint padAfter) >= 0)
                {
                    float padMs = padAfter * 1000f / SampleRate;
                    _emaPad = _emaPad < 0f ? padMs : _emaPad + (padMs - _emaPad) * 0.05f;
                }
            }

            if (_emitWait)
            {
                _emitWait = false;
                if (written)
                {
                    _clickPendingQpc = write100 + _emitFirstIdx * 1e7 / SampleRate;
                    _clickSentTick = tick;
                }
                else
                {
                    // clique perdido (pacote descartado): refaz
                    _clickSamplesLeft = 0;
                    _testClicksLeft++;
                    _testNextTick = tick + 100;
                }
            }

            float procMs = (float)((Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency);
            _emaProc += (procMs - _emaProc) * 0.05f;
            if (procMs > _maxProc) _maxProc = procMs;
        }

        private float _dryFade = 0f;

        private void AudioLoop()
        {
            int comHr = CoInitializeEx(IntPtr.Zero, COINIT_MULTITHREADED);
            bool comInitialized = comHr >= 0; // S_OK ou S_FALSE

            IMMDeviceEnumerator? enumerator = null;
            IMMDevice? captureDevice = null;
            IMMDevice? renderDevice = null;
            StreamSet? streams = null;
            IAudioCaptureClient? captureService = null;
            IAudioRenderClient? renderService = null;
            IntPtr captureEvent = IntPtr.Zero;

            try
            {
                if (QueryPerformanceFrequency(out long qpcFreq) && qpcFreq > 0)
                    _qpcTo100ns = 1e7 / qpcFreq;

                Type? enumType = Type.GetTypeFromCLSID(CLSID_MMDeviceEnumerator);
                if (enumType == null)
                {
                    FailAndLog("CLSID_MMDeviceEnumerator indisponível.");
                    return;
                }

                enumerator = (IMMDeviceEnumerator)Activator.CreateInstance(enumType)!;

                // Prefere dispositivo de comunicação (headset/mic), fallback para console default
                int hr = enumerator.GetDefaultAudioEndpoint(eCapture, eCommunications, out captureDevice);
                if (hr < 0 || captureDevice == null)
                    hr = enumerator.GetDefaultAudioEndpoint(eCapture, eConsole, out captureDevice);
                if (hr < 0 || captureDevice == null)
                {
                    FailAndLog($"Sem dispositivo de captura padrão (hr=0x{hr:X8}).");
                    return;
                }

                hr = enumerator.GetDefaultAudioEndpoint(eRender, eConsole, out renderDevice);
                if (hr < 0 || renderDevice == null)
                    hr = enumerator.GetDefaultAudioEndpoint(eRender, eCommunications, out renderDevice);
                if (hr < 0 || renderDevice == null)
                {
                    FailAndLog($"Sem dispositivo de saída padrão (hr=0x{hr:X8}).");
                    return;
                }

                try
                {
                    IMMDevice capSel = captureDevice;
                    IMMDevice renSel = renderDevice;
                    InvestigateAndSelectDevices(enumerator, ref capSel, ref renSel);
                    captureDevice = capSel;
                    renderDevice = renSel;
                }
                catch (Exception exDev)
                {
                    VoIPPlugin.Log.LogWarning("[SFT][Devices] investigação de dispositivos falhou: " + exDev.Message);
                }

                bool wantLow = VoIPPlugin.EnableWasapiMinLatency == null || VoIPPlugin.EnableWasapiMinLatency.Value;
                string err = "";
                if (wantLow)
                {
                    if (!TryInitStreams(captureDevice, renderDevice, true, out streams, out err))
                    {
                        VoIPPlugin.Log.LogWarning($"[SFT] WASAPI baixa latência (IAudioClient3) indisponível: {err}. Usando modo compartilhado clássico.");
                        streams = null;
                    }
                }
                if (streams == null)
                {
                    if (!TryInitStreams(captureDevice, renderDevice, false, out streams, out err) || streams == null)
                    {
                        FailAndLog($"WASAPI Initialize falhou: {err}");
                        return;
                    }
                }

                IAudioClient captureClient = streams.Cap;
                IAudioClient renderClient = streams.Ren;

                captureEvent = CreateEvent(IntPtr.Zero, false, false, null);
                if (captureEvent == IntPtr.Zero || captureClient.SetEventHandle(captureEvent) < 0)
                {
                    FailAndLog("WASAPI SetEventHandle falhou.");
                    return;
                }

                hr = renderClient.GetBufferSize(out uint renderBufferFrames);
                if (hr < 0 || renderBufferFrames == 0)
                {
                    FailAndLog($"WASAPI GetBufferSize falhou (hr=0x{hr:X8}).");
                    return;
                }

                Guid iidCap = IID_IAudioCaptureClient;
                hr = captureClient.GetService(ref iidCap, out object capSvcObj);
                if (hr < 0 || capSvcObj == null)
                {
                    FailAndLog($"Falha ao obter IAudioCaptureClient (hr=0x{hr:X8}).");
                    return;
                }
                captureService = (IAudioCaptureClient)capSvcObj;

                Guid iidRen = IID_IAudioRenderClient;
                hr = renderClient.GetService(ref iidRen, out object renSvcObj);
                if (hr < 0 || renSvcObj == null)
                {
                    FailAndLog($"Falha ao obter IAudioRenderClient (hr=0x{hr:X8}).");
                    return;
                }
                renderService = (IAudioRenderClient)renSvcObj;

                // Pre-fill: nenhum no modo de baixa latência (cada ms de fila é latência); ~3 ms no clássico
                uint prefill = streams.LowLat ? 0u : Math.Min(renderBufferFrames / 6u, 144u);
                if (prefill > 0 && renderService.GetBuffer(prefill, out IntPtr prePtr) >= 0 && prePtr != IntPtr.Zero)
                {
                    renderService.ReleaseBuffer(prefill, AUDCLNT_BUFFERFLAGS_SILENT);
                }

                hr = captureClient.Start();
                if (hr < 0)
                {
                    FailAndLog($"WASAPI Capture Start falhou (hr=0x{hr:X8}).");
                    return;
                }

                hr = renderClient.Start();
                if (hr < 0)
                {
                    FailAndLog($"WASAPI Render Start falhou (hr=0x{hr:X8}).");
                    return;
                }

                _initializedOk = true;
                VoIPPlugin.Log.LogInfo($"[SFT] WASAPI Self-Reverb iniciado: {streams.Mode}; mic {streams.CapCh} canal(is), saída {streams.RenCh} canal(is); latência de stream cap {streams.CapLatMs:F1} ms / ren {streams.RenLatMs:F1} ms; buffer render {renderBufferFrames} frames.");

                // ── Loop principal em tempo real ──
                while (_running)
                {
                    UpdateReport(streams);

                    hr = captureService.GetNextPacketSize(out uint packetFrames);
                    if (hr < 0)
                    {
                        // Dispositivo desconectado ou invalidado — encerra limpo sem crash
                        FailAndLog($"WASAPI Capture desconectado (hr=0x{hr:X8}).");
                        break;
                    }

                    if (packetFrames == 0)
                    {
                        // Acorda por interrupção do driver WASAPI (0 ms de Thread.Sleep!)
                        WaitForSingleObject(captureEvent, 20u);
                        continue;
                    }

                    while (packetFrames > 0 && _running)
                    {
                        hr = captureService.GetBuffer(out IntPtr dataPtr, out uint framesRead, out uint bufFlags, out _, out ulong qpcPos);
                        if (hr < 0)
                        {
                            FailAndLog($"WASAPI GetBuffer falhou (hr=0x{hr:X8}).");
                            _running = false;
                            break;
                        }

                        try
                        {
                            if (framesRead > 0)
                                ProcessPacket(dataPtr, (int)framesRead, bufFlags, qpcPos, streams, renderService, renderBufferFrames);
                        }
                        finally
                        {
                            captureService.ReleaseBuffer(framesRead);
                        }

                        if (!_running) break;
                        hr = captureService.GetNextPacketSize(out packetFrames);
                        if (hr < 0)
                        {
                            FailAndLog($"WASAPI GetNextPacketSize falhou (hr=0x{hr:X8}).");
                            _running = false;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                FailAndLog($"Exceção no loop WASAPI: {ex.Message}");
            }
            finally
            {
                _initializedOk = false;
                LatencyReport = "WASAPI: parado";
                try { streams?.Cap.Stop(); } catch { }
                try { streams?.Ren.Stop(); } catch { }
                streams?.FreeFormats();
                if (captureEvent != IntPtr.Zero) CloseHandle(captureEvent);
                ReleaseCom(renderService);
                ReleaseCom(captureService);
                ReleaseCom(streams?.Ren);
                ReleaseCom(streams?.Cap);
                ReleaseCom(renderDevice);
                ReleaseCom(captureDevice);
                ReleaseCom(enumerator);
                if (comInitialized)
                {
                    try { CoUninitialize(); } catch { }
                }
            }
        }

        private void FailAndLog(string reason)
        {
            _failed = true;
            _initializedOk = false;
            VoIPPlugin.Log.LogWarning($"[SFT] WASAPI Self-Reverb desativado (fallback seguro ativo): {reason}");
        }

        private static IntPtr AllocFloatWaveFormat(int sampleRate, int channels)
        {
            var fmt = new WAVEFORMATEX
            {
                wFormatTag = WAVE_FORMAT_IEEE_FLOAT,
                nChannels = (ushort)channels,
                nSamplesPerSec = (uint)sampleRate,
                wBitsPerSample = 32,
                nBlockAlign = (ushort)(channels * 4),
                nAvgBytesPerSec = (uint)(sampleRate * channels * 4),
                cbSize = 0
            };
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WAVEFORMATEX)));
            Marshal.StructureToPtr(fmt, ptr, false);
            return ptr;
        }

        private static void ReleaseCom(object? obj)
        {
            if (obj != null)
            {
                try { Marshal.ReleaseComObject(obj); } catch { }
            }
        }
    }
}
