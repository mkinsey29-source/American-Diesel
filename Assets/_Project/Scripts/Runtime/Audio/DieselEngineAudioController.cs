using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;

namespace AmericanDiesel.Runtime.Audio
{
    /// <summary>
    /// Authentic heavy American diesel sound system.
    /// Supports studio .wav/.ogg loops per engine family (CAT C15, Detroit Series 60, Cummins X15, PACCAR MX-13),
    /// straight-pipe vs. muffled exhaust acoustics, turbo spool whistle, 3-stage Jake Brake bark,
    /// pneumatic air-brake hiss, and dual-trumpet air horn — with a built-in procedural synthesizer fallback
    /// so every truck sounds rich and alive immediately on Press Play.
    /// </summary>
    public class DieselEngineAudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TruckController truck;

        [Header("Optional Studio Audio Clips (Leave empty to use built-in procedural diesel synth)")]
        [SerializeField] private AudioClip engineIdleLoop;
        [SerializeField] private AudioClip engineLoadLoop;
        [SerializeField] private AudioClip turboWhistleLoop;
        [SerializeField] private AudioClip jakeBrakeLoop;
        [SerializeField] private AudioClip airBrakeHissOneShot;
        [SerializeField] private AudioClip airHornLoop;

        private AudioSource _idleSource;
        private AudioSource _turboSource;
        private AudioSource _jakeSource;
        private AudioSource _sfxSource;
        private AudioSource _hornSource;

        private float _turboBoost;
        private bool _wasParkingBrake;
        private bool _hornHeld;

        public void BindTruck(TruckController targetTruck)
        {
            truck = targetTruck;
            InitializeAudioSources();
        }

        public void SetAirHornHeld(bool held)
        {
            _hornHeld = held;
        }

        private void Awake()
        {
            if (truck == null) truck = GetComponent<TruckController>();
            InitializeAudioSources();
        }

        private void InitializeAudioSources()
        {
            if (_idleSource != null) return;

            _idleSource = CreateLoopSource("DieselEngineBase", 0.55f);
            _turboSource = CreateLoopSource("DieselTurboWhistle", 0.0f);
            _jakeSource = CreateLoopSource("DieselJakeBrake", 0.0f);
            _hornSource = CreateLoopSource("DualTrumpetAirHorn", 0.0f);

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0.6f;

            // Populate clips (or synthesize clean procedural diesel audio if studio clips aren't assigned yet)
            _idleSource.clip = engineIdleLoop != null ? engineIdleLoop : SynthesizeDieselRumbleClip();
            _turboSource.clip = turboWhistleLoop != null ? turboWhistleLoop : SynthesizeTurboWhistleClip();
            _jakeSource.clip = jakeBrakeLoop != null ? jakeBrakeLoop : SynthesizeJakeBrakeClip();
            _hornSource.clip = airHornLoop != null ? airHornLoop : SynthesizeAirHornClip();
            if (airBrakeHissOneShot == null) airBrakeHissOneShot = SynthesizeAirBrakeHissClip();

            _idleSource.Play();
            _turboSource.Play();
            _jakeSource.Play();
            _hornSource.Play();
        }

        private AudioSource CreateLoopSource(string label, float initialVolume)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0.45f;
            src.volume = initialVolume;
            return src;
        }

        private void Update()
        {
            if (truck == null || _idleSource == null) return;

            // Mute cleanly when paused (e.g. Photo Mode)
            if (Time.timeScale < 0.05f)
            {
                _idleSource.volume = 0f;
                _turboSource.volume = 0f;
                _jakeSource.volume = 0f;
                _hornSource.volume = 0f;
                return;
            }

            DrivetrainOutput t = truck.Telemetry;
            TruckBuildConfig cfg = truck.BuildConfig;
            float rpmNorm = Mathf.Clamp01((t.EngineRpm - 600f) / 1550f);

            // Family-specific acoustic flavor (CAT deep bass, Detroit high turbo, Cummins sharp bark, PACCAR smooth)
            float familyBasePitch = 1.0f;
            float familyTurboGain = 0.22f;
            float familyJakeGain = 0.50f;

            switch (cfg.EngineSoundFamily)
            {
                case DieselEngineSoundFamily.CatC15StraightPipe:
                    familyBasePitch = 0.84f;
                    familyTurboGain = 0.34f;
                    familyJakeGain = 0.72f;
                    break;
                case DieselEngineSoundFamily.DetroitSeries60Whistle:
                    familyBasePitch = 0.96f;
                    familyTurboGain = 0.42f;
                    familyJakeGain = 0.56f;
                    break;
                case DieselEngineSoundFamily.CumminsX15HeavyBark:
                    familyBasePitch = 0.90f;
                    familyTurboGain = 0.28f;
                    familyJakeGain = 0.68f;
                    break;
                case DieselEngineSoundFamily.PaccarMx13Modern:
                    familyBasePitch = 1.02f;
                    familyTurboGain = 0.18f;
                    familyJakeGain = 0.42f;
                    break;
            }

            // Straight-pipe 8" tall stacks sound louder & rawer than under-frame weed-burners
            float stackGain = cfg.HasStraightPipeAcoustics ? 1.25f : 0.88f;

            // Main diesel idle + throttle pitch/volume
            _idleSource.pitch = Mathf.Lerp(0.75f, 1.85f, rpmNorm) * familyBasePitch;
            _idleSource.volume = Mathf.Clamp01((0.36f + rpmNorm * 0.34f) * stackGain);

            // Spooling turbo whistle builds smoothly under RPM & torque
            float targetBoost = t.TotalWheelDriveTorqueNm > 100f ? rpmNorm : rpmNorm * 0.25f;
            _turboBoost = Mathf.MoveTowards(_turboBoost, targetBoost, Time.deltaTime * 1.8f);
            _turboSource.pitch = Mathf.Lerp(0.70f, 1.95f, _turboBoost);
            _turboSource.volume = Mathf.Clamp01(_turboBoost * familyTurboGain * stackGain);

            // Signature Jake Brake exhaust rattle when coasting off-throttle in gear
            float jake = t.JakeBrakeActiveIntensity;
            _jakeSource.pitch = Mathf.Lerp(0.85f, 1.45f, rpmNorm) * familyBasePitch;
            _jakeSource.volume = Mathf.Clamp01(jake * familyJakeGain * stackGain);

            // Pneumatic air-brake release hiss when toggling parking brake
            if (_wasParkingBrake != truck.ParkingBrake)
            {
                _wasParkingBrake = truck.ParkingBrake;
                if (airBrakeHissOneShot != null)
                {
                    _sfxSource.PlayOneShot(airBrakeHissOneShot, 0.55f);
                }
            }

            // Air Horn (keyboard H or HUD button)
            bool horn = _hornHeld || UnityEngine.Input.GetKey(KeyCode.H);
            _hornSource.volume = Mathf.MoveTowards(_hornSource.volume, horn ? 0.58f : 0f, Time.deltaTime * 9f);
        }

        private static AudioClip SynthesizeDieselRumbleClip()
        {
            const int sr = 22050;
            int samples = sr * 2;
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                // 6-cylinder heavy diesel firing cadence + low sub-bass harmonics
                float fundamental = Mathf.Sin(2f * Mathf.PI * 36f * t) * 0.50f;
                float harmonic2 = Mathf.Sin(2f * Mathf.PI * 72f * t) * 0.28f;
                float harmonic3 = Mathf.Sin(2f * Mathf.PI * 108f * t) * 0.14f;
                float clatter = Mathf.Sin(2f * Mathf.PI * 18f * t) * 0.15f;
                data[i] = Mathf.Clamp((fundamental + harmonic2 + harmonic3 + clatter) * 0.65f, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create("ProceduralDieselRumble", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip SynthesizeTurboWhistleClip()
        {
            const int sr = 22050;
            int samples = sr;
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                data[i] = (Mathf.Sin(2f * Mathf.PI * 1650f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * 2480f * t) * 0.25f) * 0.35f;
            }
            AudioClip clip = AudioClip.Create("ProceduralTurboWhistle", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip SynthesizeJakeBrakeClip()
        {
            const int sr = 22050;
            int samples = sr;
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                // Pulsed heavy compression-release bark
                float pulse = Mathf.Sin(2f * Mathf.PI * 28f * t) > 0f ? 1f : 0.18f;
                float bark = (Mathf.Sin(2f * Mathf.PI * 92f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 184f * t)) * pulse;
                data[i] = Mathf.Clamp(bark * 0.55f, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create("ProceduralJakeBrake", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip SynthesizeAirHornClip()
        {
            const int sr = 22050;
            int samples = sr;
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sr;
                // Classic dual-trumpet semi air horn chord (F4 + A4 + C5 harmonic warmth)
                float s = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.45f
                        + Mathf.Sin(2f * Mathf.PI * 277.18f * t) * 0.40f
                        + Mathf.Sin(2f * Mathf.PI * 329.63f * t) * 0.25f;
                data[i] = Mathf.Clamp(s * 0.7f, -1f, 1f);
            }
            AudioClip clip = AudioClip.Create("ProceduralAirHorn", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip SynthesizeAirBrakeHissClip()
        {
            const int sr = 22050;
            int samples = (int)(sr * 0.45f);
            float[] data = new float[samples];
            System.Random rng = new System.Random(42);
            for (int i = 0; i < samples; i++)
            {
                float env = 1f - ((float)i / samples);
                data[i] = ((float)rng.NextDouble() * 2f - 1f) * env * env * 0.45f;
            }
            AudioClip clip = AudioClip.Create("ProceduralAirBrakeHiss", samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
