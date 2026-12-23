using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.World;
using AmericanDiesel.Runtime.Input;
using AmericanDiesel.Runtime.CameraSystem;
using AmericanDiesel.Runtime.Gameplay;
using AmericanDiesel.Runtime.Character;
using AmericanDiesel.Runtime.HQ;

namespace AmericanDiesel.Runtime.UI
{
    /// <summary>
    /// Full Android Tablet & Steam PC HUD for American Diesel.
    /// Features per-transmission shifting, 3-stage Jake Brake, Air Brake PSI, physical 5th-wheel
    /// coupling, precision backing telemetry, live 3D dock alignment, 6-zone damage callouts,
    /// diesel pumping, STEP OUT on-foot walking, regional sector display, live mirrors, and Photo Studio UI.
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
        [SerializeField] private TruckDamageController damageController;
        [SerializeField] private CabEntryExitController cabEntryExit;
        [SerializeField] private HqDispatchAndShopUi hqUi;
        [SerializeField] private WorldSectorStreamer sectorStreamer;
        [SerializeField] private TruckRolloverAndWinchController rolloverWinch;

        private readonly DownhillStabilitySimulation _downhillSim = new DownhillStabilitySimulation();
        private DownhillStabilityOutput _downhillTelemetry;

        private float _uiSteer;
        private float _uiThrottle;
        private float _uiBrake;
        private bool _uiTrolleySpike;
        private bool _uiAirHorn;
        private bool _uiWinchPull;
        private bool _showPipMirrors = true;
        private bool _isPumpingFuel;
        private float _currentKingpinAngleDeg;

        private GUIStyle _panelStyle;
        private GUIStyle _buttonStyle;
        private GUIStyle _activeButtonStyle;
        private GUIStyle _greenButtonStyle;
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
            AmericanDiesel.Runtime.Audio.DieselEngineAudioController targetDieselAudio = null,
            TruckDamageController targetDamage = null,
            CabEntryExitController targetCabExit = null,
            HqDispatchAndShopUi targetHqUi = null,
            WorldSectorStreamer targetStreamer = null,
            TruckRolloverAndWinchController targetRolloverWinch = null)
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
            damageController = targetDamage != null ? targetDamage : (targetTruck != null ? targetTruck.GetComponent<TruckDamageController>() : null);
            cabEntryExit = targetCabExit;
            hqUi = targetHqUi;
            sectorStreamer = targetStreamer;
            if (rolloverWinch != null) rolloverWinch.OnBelowWorldSafetyRecovered -= HandleBelowWorldSafetyRecovered;
            rolloverWinch = targetRolloverWinch;
            if (rolloverWinch != null) rolloverWinch.OnBelowWorldSafetyRecovered += HandleBelowWorldSafetyRecovered;
        }

        private void OnDestroy()
        {
            if (rolloverWinch != null) rolloverWinch.OnBelowWorldSafetyRecovered -= HandleBelowWorldSafetyRecovered;
        }

        private void HandleBelowWorldSafetyRecovered()
        {
            jobSession?.ShowToast("Safety Net: Rig recovered to solid ground!", 4.0f);
        }

        private void FixedUpdate()
        {
            if (truck == null) return;

            float gradeSin = Mathf.Sin(-truck.transform.eulerAngles.x * Mathf.Deg2Rad);
            float gcwKg = truck.Body != null ? truck.Body.mass : 9500f;
            float kingpinDeg = 0f;

            if (trailer != null && trailer.IsAttached)
            {
                Rigidbody trb = trailer.GetComponent<Rigidbody>();
                if (trb != null) gcwKg += trb.mass;
                kingpinDeg = Vector3.SignedAngle(truck.transform.forward, trailer.transform.forward, Vector3.up);
            }
            _currentKingpinAngleDeg = kingpinDeg;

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
            truck.SetBrakeEffectivenessMultiplier(_downhillTelemetry.BrakeEffectivenessMultiplier);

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
            if (inputManager != null) inputManager.SetTouchInputs(_uiSteer, _uiThrottle, _uiBrake, _uiTrolleySpike);
            if (dieselAudio != null) dieselAudio.SetAirHornHeld(_uiAirHorn);
            if (rolloverWinch != null) rolloverWinch.SetWinchPullHeld(_uiWinchPull);

            if (_isPumpingFuel && FuelStationZone.ActiveStation != null && FuelStationZone.ActiveStation.IsTruckReadyToFuel)
            {
                if (FuelStationZone.ActiveStation.PumpFuelStep(jobSession, Time.deltaTime, out float liters, out int cost) && cost > 0)
                {
                    jobSession?.ShowToast($"Pumping Diesel at {FuelStationZone.ActiveStation.StationName}...", 0.5f);
                }
            }

            _uiSteer = Mathf.MoveTowards(_uiSteer, 0f, Time.deltaTime * 4.5f);
            _uiThrottle = 0f;
            _uiBrake = 0f;
            _uiTrolleySpike = false;
            _uiAirHorn = false;
            _uiWinchPull = false;
            _isPumpingFuel = false;
        }

        private void OnGUI()
        {
            if (truck == null) return;
            // Hide driving HUD cleanly when walking on foot around the HQ Yard or using Office/Shop modals
            if ((cabEntryExit != null && cabEntryExit.IsOnFoot) || (hqUi != null && hqUi.IsModalOpen))
            {
                return;
            }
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

            DrawTopBar(w, scale);

            if (_showPipMirrors && mirrorRig != null && mirrorRig.LeftMirrorTexture != null && mirrorRig.RightMirrorTexture != null)
            {
                float mw = 128f * scale;
                float mh = 205f * scale;
                GUI.Box(new Rect(14f, 84f * scale, mw + 8f, mh + 24f), "L MIRROR", _panelStyle);
                GUI.DrawTexture(new Rect(18f, 104f * scale, mw, mh), mirrorRig.LeftMirrorTexture, ScaleMode.StretchToFill);

                GUI.Box(new Rect(w - mw - 22f, 84f * scale, mw + 8f, mh + 24f), "R MIRROR", _panelStyle);
                GUI.DrawTexture(new Rect(w - mw - 18f, 104f * scale, mw, mh), mirrorRig.RightMirrorTexture, ScaleMode.StretchToFill);
            }

            DrawLeftTabletControls(h, scale);
            DrawRightTabletControls(w, h, scale);
            DrawBackingAndCouplingPrompts(w, h, scale);
            DrawSafetyAndDamageAlerts(w, scale);
        }

        private void DrawTopBar(float w, float scale)
        {
            float barH = 68f * scale;
            GUI.Box(new Rect(10f, 8f, w - 20f, barH), string.Empty, _panelStyle);

            DrivetrainOutput t = truck.Telemetry;
            string dutyTag = truck.BuildConfig.DutyClass == TruckDutyClass.SevereVocational ? "VOCATIONAL" : "HIGHWAY";
            string transTag = truck.BuildConfig.Transmission == TransmissionType.DetroitDT12Automated ? "DT12 AUTO" :
                              truck.BuildConfig.Transmission == TransmissionType.Eaton18SpeedHeavyManual ? "EATON 18-SPD" :
                              truck.BuildConfig.Transmission == TransmissionType.Eaton13SpeedManual ? "EATON 13-SPD" : "EATON 10-SPD";
            string sectorTag = sectorStreamer != null ? sectorStreamer.CurrentSectorLabel : "Harbor City";

            string jobLine = "No Active Load — Tap NEXT LOAD or visit HQ Dispatch";
            if (jobSession != null && jobSession.ActiveContract != null)
            {
                float dist = jobSession.GetDistanceToDeliveryMeters();
                string phaseTag = jobSession.ActiveContractState == ContractLifecycleState.AssignedAwaitingPickup
                    ? "[PICKUP]"
                    : "[DELIVER]";
                string dockName = jobSession.ActiveDockBay != null
                    ? jobSession.ActiveDockBay.DepotName
                    : (jobSession.ActiveContractState == ContractLifecycleState.AssignedAwaitingPickup
                        ? jobSession.ActiveContract.PickupZone
                        : jobSession.ActiveContract.DeliveryZone);
                jobLine = $"{phaseTag} {jobSession.ActiveContract.Title} -> {dockName} ({dist:0}m)";
            }

            int cash = jobSession != null && jobSession.Economy != null ? jobSession.Economy.PlayerCash : 0;
            float fuelPct = truck.FuelNormalized * 100f;
            float dmgPct = damageController != null ? damageController.OverallTractorDamage * 100f : 0f;

            GUI.Label(new Rect(20f, 12f, w * 0.50f, 26f * scale),
                $"[{dutyTag} | {transTag}] ${cash:N0} | Fuel {fuelPct:0}% | Air {t.AirPressurePsi:0} PSI | Dmg {dmgPct:0}%",
                _labelStyle);
            GUI.Label(new Rect(20f, 38f * scale, w * 0.52f, 24f * scale),
                $"{sectorTag}  |  {jobLine}",
                _labelStyle);

            float btnW = 86f * scale;
            float btnH = 44f * scale;
            float x = w - 18f;

            x -= btnW;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), $"CAM: {GetShortCamName()}", _buttonStyle)) cameraRig?.CycleCameraMode();

            x -= btnW + 5f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "STEP OUT", _greenButtonStyle))
            {
                if (cabEntryExit != null && !cabEntryExit.TryExitCab())
                {
                    jobSession?.ShowToast("Stop your rig completely before stepping out of the cab!", 3f);
                }
            }

            x -= btnW + 5f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), _showPipMirrors ? "MIRRORS" : "NO MIRR", _showPipMirrors ? _activeButtonStyle : _buttonStyle))
            {
                _showPipMirrors = !_showPipMirrors;
            }

            x -= btnW + 5f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "WEATHER", _buttonStyle)) WeatherManager.Instance?.CycleWeather();

            x -= btnW + 5f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "NEXT RIG", _buttonStyle))
            {
                if (assembler != null)
                {
                    TruckBuildConfig next = assembler.CyclePreset(truck);
                    jobSession?.ShowToast($"Rig: {next.PresetName} ({next.Transmission})");
                }
            }

            x -= btnW + 5f;
            if (GUI.Button(new Rect(x, 18f, btnW, btnH), "NEXT LOAD", _buttonStyle)) jobSession?.CycleContract();

            if (jobSession != null && !string.IsNullOrEmpty(jobSession.StatusToast))
            {
                GUI.Box(new Rect(w * 0.24f, barH + 14f, w * 0.52f, 34f * scale), jobSession.StatusToast, _greenButtonStyle);
            }
        }

        private void DrawLeftTabletControls(float h, float scale)
        {
            float pad = 16f;
            float btnSize = 96f * scale;
            float y = h - btnSize - pad;

            bool steerLeft = UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(pad, y, btnSize, btnSize), "◀ STEER", _buttonStyle, _activeButtonStyle);
            bool steerRight = UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(pad + btnSize + 10f, y, btnSize, btnSize), "STEER ▶", _buttonStyle, _activeButtonStyle);
            if (steerLeft && !steerRight) _uiSteer = -1f;
            else if (steerRight && !steerLeft) _uiSteer = 1f;

            float utilW = 74f * scale;
            float utilH = 44f * scale;
            float uy = y - utilH - 10f;
            float ux = pad;

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "DIFF", truck.DiffLockEngaged ? _activeButtonStyle : _buttonStyle)) truck.ToggleDiffLock();
            ux += utilW + 6f;

            if (truck.BuildConfig.SupportsAwd6x6)
            {
                if (GUI.Button(new Rect(ux, uy, utilW, utilH), "AWD 6x6", truck.Awd6x6Engaged ? _activeButtonStyle : _buttonStyle)) truck.ToggleAwd6x6();
                ux += utilW + 6f;
            }

            if (truck.BuildConfig.DutyClass == TruckDutyClass.SevereVocational)
            {
                if (GUI.Button(new Rect(ux, uy, utilW, utilH), "CHAINS", truck.TireChainsActive ? _activeButtonStyle : _buttonStyle)) truck.ToggleTireChains();
                ux += utilW + 6f;
            }

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "WIPER", truck.WipersOn ? _activeButtonStyle : _buttonStyle)) truck.ToggleWipers();
            ux += utilW + 6f;

            if (GUI.Button(new Rect(ux, uy, utilW, utilH), "LIGHTS", truck.HeadlightsOn ? _activeButtonStyle : _buttonStyle)) truck.ToggleHeadlights();
            ux += utilW + 6f;

            if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(ux, uy, utilW, utilH), "HORN", _buttonStyle, _activeButtonStyle)) _uiAirHorn = true;
        }

        private void DrawRightTabletControls(float w, float h, float scale)
        {
            float pad = 16f;
            float pedalW = 84f * scale;
            float pedalH = 122f * scale;
            float py = h - pedalH - pad;

            if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(w - pedalW - pad, py, pedalW, pedalH), "GAS", _activeButtonStyle, _greenButtonStyle)) _uiThrottle = 1f;
            if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(w - (pedalW * 2f) - pad - 10f, py, pedalW, pedalH), "BRAKE", _warnButtonStyle, _activeButtonStyle)) _uiBrake = 1f;

            // Shifter & Engine Controls Row (PARK, JAKE 0-3, SPIKE, + / - Shift, HOLD / R)
            float ctrlW = 72f * scale;
            float ctrlH = 44f * scale;
            float cy = py - ctrlH - 10f;
            float cx = w - pad - ctrlW;

            if (GUI.Button(new Rect(cx, cy, ctrlW, ctrlH), "PARK", truck.ParkingBrake ? _warnButtonStyle : _buttonStyle)) truck.ToggleParkingBrake();
            cx -= ctrlW + 6f;

            string jakeLbl = truck.JakeBrakeStage == 0 ? "JAKE OFF" : $"JAKE {truck.JakeBrakeStage}";
            if (GUI.Button(new Rect(cx, cy, ctrlW + 10f, ctrlH), jakeLbl, truck.JakeBrakeStage > 0 ? _activeButtonStyle : _buttonStyle))
            {
                truck.CycleJakeBrakeStage();
            }
            cx -= ctrlW + 16f;

            if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(cx, cy, ctrlW, ctrlH), "SPIKE", _buttonStyle, _activeButtonStyle)) _uiTrolleySpike = true;
            cx -= ctrlW + 6f;

            // Per-Transmission Shifting: + / - for Eaton 10/13/18-speed manuals (or Gear Hold override on DT12)
            if (GUI.Button(new Rect(cx, cy, 46f * scale, ctrlH), "+", _buttonStyle)) truck.ShiftManualGear(+1);
            cx -= 50f * scale;

            if (GUI.Button(new Rect(cx, cy, 46f * scale, ctrlH), "-", _buttonStyle)) truck.ShiftManualGear(-1);
            cx -= ctrlW + 10f;

            if (truck.IsAutomatedTransmission)
            {
                string holdLbl = truck.GearHoldEnabled ? "HOLD ON" : "AUTO";
                if (GUI.Button(new Rect(cx, cy, ctrlW, ctrlH), holdLbl, truck.GearHoldEnabled ? _activeButtonStyle : _buttonStyle))
                {
                    if (truck.CurrentDriveMode == DriveMode.SequentialManual) truck.SetDriveMode(DriveMode.DriveAuto);
                    else truck.ToggleGearHold();
                }
                cx -= ctrlW + 6f;
            }

            if (GUI.Button(new Rect(cx, cy, 52f * scale, ctrlH), "REV", truck.CurrentDriveMode == DriveMode.Reverse ? _activeButtonStyle : _buttonStyle))
            {
                if (truck.CurrentDriveMode == DriveMode.Reverse)
                {
                    truck.SetDriveMode(truck.IsAutomatedTransmission ? DriveMode.DriveAuto : DriveMode.SequentialManual);
                }
                else
                {
                    truck.SetDriveMode(DriveMode.Reverse);
                }
            }

            // Center Bottom Gauge Cluster (Speed, Gear + Governed Cap, RPM, Air PSI, Steer & Kingpin Angle)
            float boxW = 320f * scale;
            float boxH = 92f * scale;
            float bx = (w - boxW) * 0.5f;
            float by = h - boxH - pad;
            DrivetrainOutput t = truck.Telemetry;
            string gearLbl = string.IsNullOrEmpty(t.GearLabel) ? "N" : t.GearLabel;
            string govTag = t.IsGovernorLimiting ? " [GOV]" : string.Empty;

            GUI.Box(new Rect(bx, by, boxW, boxH), string.Empty, _panelStyle);
            GUI.Label(new Rect(bx + 10f, by + 4f, boxW - 20f, 32f * scale),
                $"{t.SpeedMph:0} MPH  |  GEAR {gearLbl}{govTag} (Max {t.GearMaxGovernedSpeedMph:0})",
                _bigReadoutStyle);
            GUI.Label(new Rect(bx + 10f, by + 38f * scale, boxW - 20f, 22f * scale),
                $"RPM {t.EngineRpm:0}  |  Air {t.AirPressurePsi:0} PSI  |  Brakes {_downhillTelemetry.BrakeTemperatureNormalized * 100f:0}%",
                _labelStyle);
            GUI.Label(new Rect(bx + 10f, by + 62f * scale, boxW - 20f, 22f * scale),
                $"Steer: {truck.CurrentSteerAngleDegrees:+0;-0;0}°  |  Trailer Angle: {_currentKingpinAngleDeg:+0;-0;0}°",
                _labelStyle);
        }

        private void DrawBackingAndCouplingPrompts(float w, float h, float scale)
        {
            float promptY = h - 160f * scale;

            // Live 3D Dock Alignment Guidance when approaching or backing into a loading bay
            if (jobSession != null && jobSession.ActiveDockAlignment.State != DockAlignmentState.NotInDockArea &&
                !string.IsNullOrEmpty(jobSession.ActiveDockAlignment.GuidancePrompt))
            {
                bool ready = jobSession.ActiveDockAlignment.State == DockAlignmentState.ReadyToSetParkingBrake ||
                             jobSession.ActiveDockAlignment.State == DockAlignmentState.DockedComplete;
                float gw = 460f * scale;
                GUI.Box(new Rect((w - gw) * 0.5f, promptY, gw, 38f * scale),
                    jobSession.ActiveDockAlignment.GuidancePrompt,
                    ready ? _greenButtonStyle : _activeButtonStyle);
                promptY -= 46f * scale;
            }

            // Physical 5th-Wheel Trailer Coupling / Uncoupling Button
            if (trailer != null && truck.Telemetry.SpeedMph < 2.2f)
            {
                if (trailer.IsAttached && truck.ParkingBrake)
                {
                    if (GUI.Button(new Rect((w - 220f * scale) * 0.5f, promptY, 220f * scale, 40f * scale), "UNCOUPLE 5TH WHEEL", _buttonStyle))
                    {
                        trailer.Detach();
                        jobSession?.ShowToast("Landing gear dropped & 5th wheel uncoupled.");
                    }
                    promptY -= 46f * scale;
                }
                else if (!trailer.IsAttached && trailer.CanPhysicallyCouple(truck, out _))
                {
                    if (GUI.Button(new Rect((w - 260f * scale) * 0.5f, promptY, 260f * scale, 44f * scale), "COUPLE KINGPIN & AIR LINES", _greenButtonStyle))
                    {
                        if (trailer.TryPhysicalCouple(truck))
                        {
                            jobSession?.ShowToast("Kingpin locked, air lines connected, landing gear raised!");
                        }
                    }
                    promptY -= 50f * scale;
                }
            }

            // Pull-in Diesel Truck Stop Fueling Button + Quick Repair
            if (FuelStationZone.ActiveStation != null && FuelStationZone.ActiveStation.IsTruckReadyToFuel)
            {
                float fw = 300f * scale;
                if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect((w - fw) * 0.5f, promptY, fw, 46f * scale),
                    $"HOLD TO PUMP DIESEL (${FuelStationZone.ActiveStation.DieselPricePerGallon:0.00}/gal)", _activeButtonStyle, _greenButtonStyle))
                {
                    _isPumpingFuel = true;
                }

                if (damageController != null && damageController.Simulation != null && damageController.Simulation.HasAnyRepairableDamage)
                {
                    int repairCost = damageController.Simulation.EstimateRepairCostUsd();
                    if (GUI.Button(new Rect((w + fw) * 0.5f + 10f, promptY, 170f * scale, 46f * scale), $"REPAIR (${repairCost:N0})", _greenButtonStyle))
                    {
                        if (jobSession != null && jobSession.Economy != null && jobSession.Economy.TrySpendCash(repairCost))
                        {
                            damageController.RepairTruckAndTrailer();
                        }
                    }
                }
                promptY -= 52f * scale;
            }

            // Rural Hydraulic Winch Pull button when a sturdy pine tree / steel piling / quarry bollard is within 32m!
            if (rolloverWinch != null && rolloverWinch.HasAnchorInRange)
            {
                float ww = 340f * scale;
                string lbl = $"HOLD WINCH [V] -> {rolloverWinch.NearestAnchor.AnchorLabel} ({rolloverWinch.NearestAnchorDistance:0}m)";
                if (UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect((w - ww) * 0.5f, promptY, ww, 44f * scale), lbl, _activeButtonStyle, _greenButtonStyle))
                {
                    _uiWinchPull = true;
                }
                promptY -= 50f * scale;
            }

            // Heavy Wrecker Recovery when rolled over on a switchback or hopelessly bogged down in deep mud!
            if (rolloverWinch != null && (rolloverWinch.State.IsRolledOver || rolloverWinch.State.IsBoggedDownStuck))
            {
                float rw = 360f * scale;
                string cause = rolloverWinch.State.IsRolledOver ? "RIG ROLLED OVER!" : "BOGGED DOWN IN MUD!";
                if (GUI.Button(new Rect((w - rw) * 0.5f, promptY, rw, 50f * scale),
                    $"{cause} CALL HEAVY WRECKER (${RolloverAndRecoverySimulation.HeavyWreckerRecoveryFeeUsd})", _warnButtonStyle))
                {
                    int paidNow = 0;
                    int addedDebt = 0;
                    jobSession?.Economy?.ChargeWreckerRecovery(
                        RolloverAndRecoverySimulation.HeavyWreckerRecoveryFeeUsd,
                        out paidNow,
                        out addedDebt);
                    rolloverWinch.ExecuteHeavyWreckerRecovery();
                    string toast = addedDebt > 0
                        ? $"Heavy Wrecker recovered your rig! Paid ${paidNow:N0} now, ${addedDebt:N0} added to wrecker tab."
                        : $"Heavy Wrecker recovered your rig for ${paidNow:N0}!";
                    jobSession?.ShowToast(toast, 5.0f);
                }
            }
        }

        private void DrawSafetyAndDamageAlerts(float w, float scale)
        {
            float y = 114f * scale;
            float warnW = 420f * scale;
            float warnH = 30f * scale;
            float x = (w - warnW) * 0.5f;

            if (rolloverWinch != null && rolloverWinch.State.IsTipWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), $"ROLLOVER RISK! TILT {rolloverWinch.State.PeakRollDegrees:0}° — COUNTER-STEER & SLOW!", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (damageController != null && !string.IsNullOrEmpty(damageController.ActiveDamageCallout))
            {
                GUI.Box(new Rect(x, y, warnW, warnH), damageController.ActiveDamageCallout, _warnButtonStyle);
                y += warnH + 6f;
            }
            if (truck.Telemetry.AreSpringBrakesLocked)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "SPRING BRAKES LOCKED! REBUILD AIR ABOVE 65 PSI", _warnButtonStyle);
                y += warnH + 6f;
            }
            else if (truck.Telemetry.IsLowAirWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), $"LOW AIR PRESSURE BUZZER! ({truck.Telemetry.AirPressurePsi:0} PSI)", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (_downhillTelemetry.IsBrakeFadeWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "BRAKE OVERHEAT! USE JAKE BRAKE & HOLD LOW GEAR", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (_downhillTelemetry.IsJackknifeWarning)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "TRAILER SWINGING! HOLD SPIKE BRAKE TO STRAIGHTEN", _warnButtonStyle);
                y += warnH + 6f;
            }
            if (truck.CurrentSurfaceStats.IsBottomingOut)
            {
                GUI.Box(new Rect(x, y, warnW, warnH), "LOW CLEARANCE! RIG SCRAPING IN MUD", _warnButtonStyle);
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

                if (GUI.Button(new Rect(32f, h - panelH + 170f, 155f, 40f), "BAKE CHROME", _buttonStyle)) photoStudio.RefreshHeroChromeReflection();
                if (GUI.Button(new Rect(197f, h - panelH + 170f, 155f, 40f), "SAVE 2X HD PHOTO", _activeButtonStyle))
                {
                    string saved = photoStudio.CaptureHdScreenshot();
                    jobSession?.ShowToast($"Saved HD Photo: {saved}", 4f);
                }
                if (GUI.Button(new Rect(32f, h - panelH + 216f, 155f, 34f), "NEXT RIG", _buttonStyle))
                {
                    if (assembler != null) { assembler.CyclePreset(truck); photoStudio.RefreshHeroChromeReflection(); }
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
            _panelStyle.normal.background = MakeTex(new Color(0.06f, 0.08f, 0.11f, 0.82f));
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

            _greenButtonStyle = new GUIStyle(_buttonStyle);
            _greenButtonStyle.normal.background = MakeTex(new Color(0.12f, 0.62f, 0.26f, 0.95f));

            _warnButtonStyle = new GUIStyle(_buttonStyle);
            _warnButtonStyle.normal.background = MakeTex(new Color(0.76f, 0.12f, 0.14f, 0.95f));

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = Color.white;
            _labelStyle.fontSize = 13;
            _labelStyle.fontStyle = FontStyle.Bold;

            _bigReadoutStyle = new GUIStyle(_labelStyle);
            _bigReadoutStyle.fontSize = 18;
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
