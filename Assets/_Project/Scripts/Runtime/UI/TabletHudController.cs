using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Input;
using AmericanDiesel.Runtime.CameraSystem;
using AmericanDiesel.Runtime.Gameplay;

namespace AmericanDiesel.Runtime.UI
{
    /// <summary>
    /// Responsive 16:10 Android Tablet landscape HUD for Phase 1 vertical slice.
    /// Features touch steering wheel/buttons, gas & brake pedals, D/N/R/L shifter,
    /// DIFF/AWD/JAKE/SPIKE/CHAINS/WIPERS toggles, live diesel fuel pumping at truck stops,
    /// brake-fade & jackknife warnings, camera/weather/rig/contract switchers, and optional PiP mirrors.
    /// </summary>
    public class TabletHudController : MonoBehaviour
    {
        [SerializeField] private TruckController truck;
        [SerializeField] private TrailerHitchController trailer;
        [SerializeField] private ModularTruckAssembler assembler;
        [SerializeField] private TruckMirrorRig mirrorRig;
        [SerializeField] private TabletInputManager inputManager;
        [SerializeField] private TruckCameraRig cameraRig;
        [SerializeField] private JobSessionController jobSession;
        [SerializeField] private PhotoModeStudioController photoStudio;
        [SerializeField] private AmericanDiesel.Runtime.Audio.DieselEngineAudioController dieselAudio;

        private readonly DownhillStabilitySimulation _downhillSim = new DownhillStabilitySimulation();
        private DownhillStabilityOutput _downhillTelemetry;

        private float _uiSteer;
        private float _uiThrottle;
        private float _uiBrake;
        private bool _uiTrolleySpike;
        private bool _uiAirHorn;
        private bool _showPipMirrors = true;
        private bool _isPumpingFuel;

        private GUIStyle _panelStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _activeButtonStyle;
        private GUIStyle _warnButtonStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _bigReadoutStyle;

        public void BindSystems(
            TruckController targetTruck,
            TrailerHitchController targetTrailer,
            ModularTruckAssembler targetAssembler,
            TruckMirrorRig targetMirrors,
            TabletInputManager targetInput,
            TruckCameraRig targetCamRig,
            JobSessionController targetJobs,
            PhotoModeStudioController targetPhotoStudio = null,
            AmericanDiesel.Runtime.Audio.DieselEngineAudioController targetDieselAudio = null)
        {
            truck = targetTruck;
            trailer = targetTrailer;
            assembler = targetAssembler;
            mirrorRig = targetMirrors;
            inputManager = targetInput;
            cameraRig = targetCamRig;
            jobSession = targetJobs;
            photoStudio = targetPhotoStudio;
            dieselAudio = targetDieselAudio;
        }

        private void FixedUpdate()
        {
            if (truck == null) return;

            // Compute live downhill grade, gross combination weight, and trailer articulation angle
            float gradeSin = Mathf.Sin(-truck.transform.eulerAngles.x * Mathf.Deg2Rad);
            float gcwKg = truck.Body != null ? truck.Body.mass : 9500f;
            float kingpinDeg = 0f;

            if (trailer != null && trailer.IsAttached)
            {
                Rigidbody trb = trailer.GetComponent<Rigidbody>();
                if (trb != null) gcwKg += trb.mass;
                kingpinDeg = Vector3.SignedAngle(truck.transform.forward, trailer.transform.forward, Vector3.up);
            }

            var stabilityInput = new DownhillStabilityInput
            {
                ServiceBrakeInput = inputManager != null ? inputManager.ActiveBrake : _uiBrake,
                TrailerTrolleyBrake = inputManager != null ? inputManager.TrolleySpikeBrakeHeld : _uiTrolleySpike,
                SpeedMps = truck.Body != null ? truck.Body.linearVelocity.magnitude : 0f,
                GrossCombinationMassKg = gcwKg,
                GradeSlopeSin = gradeSin,
                KingpinAngleDegrees = kingpinDeg,
                SurfaceForwardGrip = truck.CurrentSurfaceStats.ForwardGrip,
                IsTurningHard = Mathf.Abs(truck.SmoothedSteer) > 0.55f
            };
            _downhillTelemetry = _downhillSim.Step(stabilityInput, Time.fixedDeltaTime);

            // Apply Trailer Trolley/Spike Brake straightening drag directly to trailer rear when pulled
            if (_downhillTelemetry.TrailerStabilizingDragN > 10f && trailer != null && trailer.IsAttached)
            {
                Rigidbody trb = trailer.GetComponent<Rigidbody>();
                if (trb != null && trb.linearVelocity.sqrMagnitude > 0.25f)
                {
                    trb.AddForce(-trb.linearVelocity.normalized * _downhillTelemetry.TrailerStabilizingDragN, ForceMode.Force);
                }
            }
        }

        private void Update()
        {
            if (inputManager != null)
            {
                inputManager.SetTouchInputs(_uiSteer, _uiThrottle, _uiBrake, _uiTrolleySpike);
            }
            if (dieselAudio != null)
            {
                dieselAudio.SetAirHornHeld(_uiAirHorn);
            }

            // Pump diesel smoothly while FUEL button is held at a truck stop
            if (_isPumpingFuel && FuelStationZone.ActiveStation != null && FuelStationZone.ActiveStation.IsTruckReadyToFuel)
            {
                if (FuelStationZone.ActiveStation.PumpFuelStep(jobSession, Time.deltaTime, out float liters, out int cost))
                {
                    if (jobSession != null && cost > 0)
                    {
                        jobSession.ShowToast($"Pumping Diesel at {FuelStationZone.ActiveStation.StationName}...", 0.5f);
                    }
                }
            }

            // Reset momentary touch pedal states each frame (OnGUI sets them while pressed)
            _uiSteer = Mathf.MoveTowards(_uiSteer, 0f, Time.deltaTime * 4f);
            _uiThrottle = 0f;
            _uiBrake = 0f;
            _uiTrolleySpike = false;
            _uiAirHorn = false;
            _isPumpingFuel = false;
        }

        private void OnGUI()
        {
            if (truck == null) return;
            if (cameraRig != null && cameraRig.CurrentMode == TruckCameraMode.ShowTruckPhotoCam)
            {
                EnsureStyles();
                DrawPhotoModeStudioUi();
                return;
            }

            EnsureStyles();
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Clamp(w / 1280f, 0.75f, 1.5f);

            // Top Slim Tablet Telemetry & Job Strip
            DrawTopBar(w, scale);

            // Optional PiP Side Mirrors when driving outside or wanting wide tablet mirrors
            if (_showPipMirrors && mirrorRig != null && mirrorRig.LeftMirrorTexture != null && mirrorRig.RightMirrorTexture != null)
            {
                float mw = 130f * scale;
                float mh = 210f * scale;
                GUI.Box(new Rect(14f, 84f * scale, mw + 8f, mh + 24f), "L MIRROR", _panelStyle);
                GUI.DrawTexture(new Rect(18f, 104f * scale, mw, mh), mirrorRig.LeftMirrorTexture, ScaleMode.StretchToFill);

                GUI.Box(new Rect(w - mw - 22f, 84f * scale, mw + 8f, mh + 24f), "R MIRROR", _panelStyle);
                GUI.DrawTexture(new Rect(w - mw - 18f, 104f * scale, mw, mh), mirrorRig.RightMirrorTexture, ScaleMode.StretchToFill);
            }

            // Bottom-Left: Steering + Vocational Assist Cluster
            DrawLeftTabletControls(h, scale);

            // Bottom-Right: Pedals + Shifter + Jake + Trailer Trolley Spike Brake
            DrawRightTabletControls(w, h, scale);

            // Active Fuel Station Pull-In Prompt
            if (FuelStationZone.ActiveStation != null && FuelStationZone.ActiveStation.IsTruckReadyToFuel)
            {
                float fw = 320f * scale;
                float fh = 64f * scale;
                if (GUI.RepeatButton(new Rect((w - fw) * 0.5f, h - 135f * scale, fw, fh),
                    $"HOLD TO PUMP DIESEL (${FuelStationZone.ActiveStation.DieselPricePerGallon:0.00}/gal)", _activeButtonStyle))
                {
                    _isPumpingFuel = true;
                }
            }

            // Center Warnings (Brake Fade, Jackknife Risk, Low Clearance Bottom-Out, Low Fuel)
            DrawSafetyWarnings(w, scale);
        }

        private void DrawTopBar(float w, float scale)
        {
            float barH = 68f * scale;
            GUI.Box(new Rect(10f, 8f, w - 20f, barH), string.Empty, _panelStyle);

            DrivetrainOutput t = truck.Telemetry;
            string dutyTag = truck.BuildConfig.DutyClass == TruckDutyClass.SevereVocational ? "VOCATIONAL" : "HIGHWAY";
            string rigName = truck.BuildConfig.PresetName;
            string surfaceName = truck.DominantSurface.ToString().ToUpperInvariant();
            string weatherName = WeatherManager.Instance != null ? WeatherManager.Instance.CurrentWeather.ToString() : "Clear";

            string jobLine = "Free Roam";
            if (jobSession != null && jobSession.ActiveContract != null)
            {
                float dist = jobSession.GetDistanceToDeliveryMeters();
                jobLine = $"{jobSession.ActiveContract.Title} | {dist:0}m to {jobSession.ActiveContract.DeliveryZone}";
            }

            int cash = jobSession != null && jobSession.Economy != null ? jobSession.Economy.PlayerCash : 0;
            float fuelPct = truck.FuelNormalized * 100f;

            GUI.Label(new Rect(22f, 14f, w * 0.52f, 26f * scale),
                $"[{dutyTag}] {rigName}  |  ${cash:N0}  |  Fuel: {fuelPct:0}%  |  Surface: {surfaceName} (Grip {truck.CurrentSurfaceStats.ForwardGrip:0.00})",
                _labelStyle);
            GUI.Label(new Rect(22f, 38f * scale, w * 0.56f, 24f * scale),
                $"Job: {jobLine}  |  Weather: {weatherName}",
                _labelStyle);

            // Top-right quick tablet action buttons
            float btnW = 104f * scale;
            float btnH = 44f * scale;
            float x = w - 20f;

            x -= btnW;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), $"CAM: {GetShortCamName()}", _buttonStyle))
            {
                cameraRig?.CycleCameraMode();
            }

            x -= btnW + 6f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), _showPipMirrors ? "MIRROR: ON" : "MIRROR: OFF", _showPipMirrors ? _activeButtonStyle : _buttonStyle))
            {
                _showPipMirrors = !_showPipMirrors;
            }

            x -= btnW + 6f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "WEATHER", _buttonStyle))
            {
                WeatherManager.Instance?.CycleWeather();
            }

            x -= btnW + 6f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "NEXT RIG", _buttonStyle))
            {
                if (assembler != null)
                {
                    TruckBuildConfig next = assembler.CyclePreset(truck);
                    jobSession?.ShowToast($"Rig Loaded: {next.PresetName} ({next.DutyClass})");
                    if (jobSession != null && jobSession.ActiveContract != null)
                    {
                        jobSession.StartContractByIndex(0);
                    }
                }
            }

            x -= btnW + 6f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "NEXT LOAD", _buttonStyle))
            {
                jobSession?.CycleContract();
            }

            // Toast notification banner
            if (jobSession != null && !string.IsNullOrEmpty(jobSession.StatusToast))
            {
                GUI.Box(new Rect(w * 0.25f, barH + 14f, w * 0.50f, 34f * scale), jobSession.StatusToast, _activeButtonStyle);
            }
        }

        private void DrawLeftTabletControls(float h, float scale)
        {
            float pad = 16f;
            float btnSize = 96f * scale;
            float y = h - btnSize - pad;

            // Left / Right Steering Controls (works cleanly on tablet multi-touch)
            if (GUI.RepeatButton(new Rect(pad, y, btnSize, btnSize), "◀ STEER", _buttonStyle))
            {
                _uiSteer = -1f;
            }
            if (GUI.RepeatButton(new Rect(pad + btnSize + 10f, y, btnSize, btnSize), "STEER ▶", _buttonStyle))
            {
                _uiSteer = 1f;
            }

            // Vocational & Cab Utility Row right above steering
            float utilW = 78f * scale;
            float utilH = 44f * scale;
            float uy = y - utilH - 10f;
            float ux = pad;

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "DIFF", truck.DiffLockEngaged ? _activeButtonStyle : _buttonStyle))
            {
                truck.ToggleDiffLock();
            }
            ux += utilW + 6f;

            if (truck.BuildConfig.SupportsAwd6x6)
            {
                if (GUI.Button(new Rect(ux, uy, utilW, utilH), "AWD 6x6", truck.Awd6x6Engaged ? _activeButtonStyle : _buttonStyle))
                {
                    truck.ToggleAwd6x6();
                }
                ux += utilW + 6f;
            }

            if (truck.BuildConfig.DutyClass == TruckDutyClass.SevereVocational)
            {
                if (GUI.Button(new Rect(ux, uy, utilW, utilH), "CHAINS", truck.TireChainsActive ? _activeButtonStyle : _buttonStyle))
                {
                    truck.ToggleTireChains();
                }
                ux += utilW + 6f;
            }

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "WIPER", truck.WipersOn ? _activeButtonStyle : _buttonStyle))
            {
                truck.ToggleWipers();
            }
            ux += utilW + 6f;

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "LIGHTS", truck.HeadlightsOn ? _activeButtonStyle : _buttonStyle))
            {
                truck.ToggleHeadlights();
            }
            ux += utilW + 6f;

            if (GUI.RepeatButton(new Rect(ux, uy, utilW, utilH), "HORN", _uiAirHorn ? _activeButtonStyle : _buttonStyle))
            {
                _uiAirHorn = true;
            }
        }

        private void DrawRightTabletControls(float w, float h, float scale)
        {
            float pad = 16f;
            float pedalW = 86f * scale;
            float pedalH = 126f * scale;
            float py = h - pedalH - pad;

            // Gas & Brake Pedals
            if (GUI.RepeatButton(new Rect(w - pedalW - pad, py, pedalW, pedalH), "GAS", _activeButtonStyle))
            {
                _uiThrottle = 1f;
            }
            if (GUI.RepeatButton(new Rect(w - (pedalW * 2f) - pad - 10f, py, pedalW, pedalH), "BRAKE", _warnButtonStyle))
            {
                _uiBrake = 1f;
            }

            // Shifter & Engine Brake + Trailer Trolley Spike Brake Cluster
            float ctrlW = 74f * scale;
            float ctrlH = 44f * scale;
            float cy = py - ctrlH - 10f;
            float cx = w - pad - ctrlW;

            if (GUI.Button(new Rect(cx, cy, ctrlW, ctrlH), "PARK", truck.ParkingBrake ? _warnButtonStyle : _buttonStyle))
            {
                truck.ToggleParkingBrake();
            }
            cx -= ctrlW + 6f;

            if (GUI.Button(new Rect(cx, cy, ctrlW, ctrlH), "JAKE", truck.JakeBrakeEnabled ? _activeButtonStyle : _buttonStyle))
            {
                truck.ToggleJakeBrake();
            }
            cx -= ctrlW + 6f;

            if (GUI.RepeatButton(new Rect(cx, cy, ctrlW + 10f, ctrlH), "SPIKE", _uiTrolleySpike ? _activeButtonStyle : _buttonStyle))
            {
                _uiTrolleySpike = true;
            }
            cx -= ctrlW + 14f;

            // Drive mode pill (D / L / R)
            string modeLabel = truck.CurrentDriveMode == DriveMode.LowRangeCrawler ? "GEAR: L" :
                               truck.CurrentDriveMode == DriveMode.Reverse ? "GEAR: R" : "GEAR: D";
            if (GUI.Button(new Rect(cx, cy, ctrlW + 10f, ctrlH), modeLabel, _activeButtonStyle))
            {
                if (truck.CurrentDriveMode == DriveMode.DriveAuto) truck.SetDriveMode(DriveMode.LowRangeCrawler);
                else if (truck.CurrentDriveMode == DriveMode.LowRangeCrawler) truck.SetDriveMode(DriveMode.Reverse);
                else truck.SetDriveMode(DriveMode.DriveAuto);
            }

            // Digital Speed / RPM / Gear / Brake Temp Gauge Readout
            float boxW = 240f * scale;
            float boxH = 74f * scale;
            float bx = (w - boxW) * 0.5f;
            float by = h - boxH - pad;
            DrivetrainOutput t = truck.Telemetry;
            string gearText = t.CurrentGear < 0 ? "R" : (t.CurrentGear == 0 ? "N" : (t.IsLowRangeActive ? $"L{t.CurrentGear}" : $"D{t.CurrentGear}"));

            GUI.Box(new Rect(bx, by, boxW, boxH), string.Empty, _panelStyle);
            GUI.Label(new Rect(bx + 10f, by + 6f, boxW - 20f, 34f * scale),
                $"{t.SpeedMph:0} MPH   |   {gearText}", _bigReadoutStyle);
            GUI.Label(new Rect(bx + 10f, by + 40f * scale, boxW - 20f, 24f * scale),
                $"RPM: {t.EngineRpm:0}   |   Brakes: {_downhillTelemetry.BrakeTemperatureNormalized * 100f:0}%", _labelStyle);
        }

        private void DrawSafetyWarnings(float w, float scale)
        {
            float y = 114f * scale;
            float warnW = 360f * scale;
            float warnH = 30f * scale;
            float x = (w - warnW) * 0.5f;

            if (_downhillTelemetry.IsBrakeFadeWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "BRAKE OVERHEAT! USE JAKE BRAKE & LOW GEAR", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (_downhillTelemetry.IsJackknifeWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "TRAILER SWINGING! HOLD SPIKE BRAKE TO STRAIGHTEN", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (truck.CurrentSurfaceStats.IsBottomingOut)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "LOW CLEARANCE! SHOW RIG BOTTOMING OUT IN MUD", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (truck.IsLowFuel)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "LOW DIESEL! PULL INTO TRUCK STOP FUEL LANE", _warnButtonStyle);
            }
        }

        private void DrawPhotoModeStudioUi()
        {
            float w = Screen.width;
            float h = Screen.height;
            float panelW = 360f;
            float panelH = 260f;

            GUI.Box(new Rect(18f, h - panelH - 18f, panelW, panelH), "AMERICAN DIESEL — ULTRA PHOTO STUDIO", _panelStyle);

            if (photoStudio != null)
            {
                float elev = photoStudio.SunElevation;
                float azim = photoStudio.SunAzimuth;
                float fov = photoStudio.CameraFov;

                GUI.Label(new Rect(32f, h - panelH + 16f, 320f, 22f), $"Sun Elevation (Golden Hour): {elev:0}°", _labelStyle);
                float newElev = GUI.HorizontalSlider(new Rect(32f, h - panelH + 40f, 320f, 20f), elev, 5f, 75f);

                GUI.Label(new Rect(32f, h - panelH + 66f, 320f, 22f), $"Sun Angle (Chrome Glint): {azim:0}°", _labelStyle);
                float newAzim = GUI.HorizontalSlider(new Rect(32f, h - panelH + 90f, 320f, 20f), azim, 0f, 360f);

                GUI.Label(new Rect(32f, h - panelH + 116f, 320f, 22f), $"Camera Lens FOV: {fov:0}°", _labelStyle);
                float newFov = GUI.HorizontalSlider(new Rect(32f, h - panelH + 140f, 320f, 20f), fov, 24f, 70f);

                if (Mathf.Abs(newElev - elev) > 0.1f || Mathf.Abs(newAzim - azim) > 0.1f || Mathf.Abs(newFov - fov) > 0.1f)
                {
                    photoStudio.SetStudioParameters(newElev, newAzim, newFov);
                }

                if (GUI.Button(new Rect(32f, h - panelH + 170f, 155f, 40f), "BAKE CHROME", _buttonStyle))
                {
                    photoStudio.RefreshHeroChromeReflection();
                }

                if (GUI.Button(new Rect(197f, h - panelH + 170f, 155f, 40f), "SAVE 2X HD PHOTO", _activeButtonStyle))
                {
                    string saved = photoStudio.CaptureHdScreenshot();
                    jobSession?.ShowToast($"Saved HD Photo: {saved}", 4f);
                }

                if (GUI.Button(new Rect(32f, h - panelH + 216f, 155f, 34f), "NEXT RIG", _buttonStyle))
                {
                    if (assembler != null)
                    {
                        assembler.CyclePreset(truck);
                        photoStudio.RefreshHeroChromeReflection();
                    }
                }

                if (GUI.Button(new Rect(197f, h - panelH + 216f, 155f, 34f), "WEATHER / SHEEN", _buttonStyle))
                {
                    WeatherManager.Instance?.CycleWeather();
                    photoStudio.RefreshHeroChromeReflection();
                }
            }

            if (GUI.Button(new Rect(w - 196f, 18f, 178f, 48f), "EXIT PHOTO MODE", _warnButtonStyle))
            {
                cameraRig.SetCameraMode(TruckCameraMode.CabFirstPerson);
            }
        }

        private string GetShortCamName()
        {
            if (cameraRig == null) return "CAB";
            switch (cameraRig.CurrentMode)
            {
                case TruckCameraMode.CabFirstPerson: return "CAB";
                case TruckCameraMode.LongHoodCam: return "HOOD";
                case TruckCameraMode.ChaseOrbitCam: return "CHASE";
                case TruckCameraMode.HeavyHaulAxleCheck: return "AXLE";
                case TruckCameraMode.ShowTruckPhotoCam: return "PHOTO";
                default: return "CAM";
            }
        }

        private void EnsureStyles()
        {
            if (_panelStyle != null) return;

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = MakeTex(new Color(0.06f, 0.08f, 0.11f, 0.80f));
            _panelStyle.normal.textColor = Color.white;
            _panelStyle.fontSize = 13;

            _buttonStyle = new GUIStyle(GUI.skin.button);
            _buttonStyle.normal.background = MakeTex(new Color(0.14f, 0.17f, 0.22f, 0.90f));
            _buttonStyle.hover.background = MakeTex(new Color(0.22f, 0.26f, 0.34f, 0.95f));
            _buttonStyle.normal.textColor = Color.white;
            _buttonStyle.fontStyle = FontStyle.Bold;
            _buttonStyle.fontSize = 13;

            _activeButtonStyle = new GUIStyle(_buttonStyle);
            _activeButtonStyle.normal.background = MakeTex(new Color(0.84f, 0.45f, 0.08f, 0.95f));

            _warnButtonStyle = new GUIStyle(_buttonStyle);
            _warnButtonStyle.normal.background = MakeTex(new Color(0.76f, 0.12f, 0.14f, 0.95f));

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = Color.white;
            _labelStyle.fontSize = 14;
            _labelStyle.fontStyle = FontStyle.Bold;

            _bigReadoutStyle = new GUIStyle(_labelStyle);
            _bigReadoutStyle.fontSize = 20;
            _bigReadoutStyle.alignment = TextAnchor.MiddleCenter;
        }

        private static Texture2D MakeTex(Color color)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
