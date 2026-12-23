using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;
using AmericanDiesel.Runtime.Vehicle;
using AmericanDiesel.Runtime.Gameplay;
using AmericanDiesel.Runtime.Character;

namespace AmericanDiesel.Runtime.HQ
{
    public enum ActiveHqModal
    {
        None = 0,
        DispatchDesk = 1,
        CustomizationShop = 2,
        YardFleetBoard = 3
    }

    /// <summary>
    /// Interactive tablet & Steam PC UI for the Company HQ Office Dispatch Desk,
    /// Drive-In Customization Shop (strictly enforcing Road vs. Vocational compatibility),
    /// and Outdoor Fleet Yard Board. Also renders on-foot walking controls when outside the cab!
    /// </summary>
    public class HqDispatchAndShopUi : MonoBehaviour
    {
        private TruckController _truck;
        private ModularTruckAssembler _assembler;
        private TruckDamageController _damageCtrl;
        private JobSessionController _jobSession;
        private CabEntryExitController _cabController;
        private CompanyHqReferences _hqRefs;

        private readonly FleetAutomationManager _fleetManager = new FleetAutomationManager();
        private readonly CompanyHqYardState _hqState = new CompanyHqYardState();
        private ActiveHqModal _activeModal = ActiveHqModal.None;

        private GUIStyle _windowStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _accentBtnStyle;
        private GUIStyle _greenBtnStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;

        public ActiveHqModal CurrentModal => _activeModal;
        public bool IsModalOpen => _activeModal != ActiveHqModal.None;

        public void Bind(
            TruckController truck,
            ModularTruckAssembler assembler,
            TruckDamageController damageCtrl,
            JobSessionController jobs,
            CabEntryExitController cabCtrl,
            CompanyHqReferences hqRefs)
        {
            _truck = truck;
            _assembler = assembler;
            _damageCtrl = damageCtrl;
            _jobSession = jobs;
            _cabController = cabCtrl;
            _hqRefs = hqRefs;

            if (_fleetManager.Fleet.Count == 0 && _truck != null)
            {
                _fleetManager.AddStarterTruck(_truck.BuildConfig);
                // Seed a second parked company rig so the Dispatch & Yard Boards immediately come alive!
                OwnedFleetTruck second = new OwnedFleetTruck
                {
                    FleetId = "RIG-002",
                    BuildConfig = TruckCatalog.GetHighwayPresets()[6], // Peterman 389 Heritage
                    Status = FleetTruckStatus.AutomatedOnRoute,
                    AssignedDriverName = "Driver Mike",
                    ActiveOriginDepotId = "port_pier4",
                    ActiveDestinationDepotId = "warehouse_cold_01",
                    AssignedTrailer = TrailerType.Reefer53,
                    RoutePayoutUsd = 3600,
                    LifetimeDeliveries = 3,
                    LifetimeProfitUsd = 7560
                };
                _hqState.TryParkFleetTruckInOpenStall("RIG-001", out _);
                _hqState.TryParkFleetTruckInOpenStall(second.FleetId, out _);
            }
        }

        public void OpenModal(ActiveHqModal modal)
        {
            _activeModal = modal;
        }

        public void CloseModal()
        {
            _activeModal = ActiveHqModal.None;
        }

        public bool IsTruckInsideShopBay()
        {
            if (_truck == null || _hqRefs == null || _hqRefs.ShopBayDriveInCenter == null) return false;
            return Vector3.Distance(_truck.transform.position, _hqRefs.ShopBayDriveInCenter.position) <= 10.5f;
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && IsModalOpen)
            {
                CloseModal();
            }

            // Desktop / Steam PC interact shortcut (E) when walking on foot
            if (_cabController != null && _cabController.IsOnFoot && !IsModalOpen && UnityEngine.Input.GetKeyDown(KeyCode.E))
            {
                TriggerFocusedTerminal();
            }
        }

        private void TriggerFocusedTerminal()
        {
            if (_cabController == null || _cabController.WalkingDriver == null) return;
            HqInteractableTerminal term = _cabController.WalkingDriver.FocusedTerminal;
            if (term == null) return;

            switch (term.TerminalType)
            {
                case HqTerminalType.DispatchDesk:
                    OpenModal(ActiveHqModal.DispatchDesk);
                    break;
                case HqTerminalType.CustomizationShopBay:
                    OpenModal(ActiveHqModal.CustomizationShop);
                    break;
                case HqTerminalType.YardFleetBoard:
                    OpenModal(ActiveHqModal.YardFleetBoard);
                    break;
                case HqTerminalType.TruckCabDoor:
                    _cabController.EnterCab();
                    break;
            }
        }

        private void OnGUI()
        {
            EnsureStyles();
            float w = Screen.width;
            float h = Screen.height;

            // 1. If player drove their rig straight into Shop Bay 1, show quick button right from cab!
            if (_cabController != null && !_cabController.IsOnFoot && !IsModalOpen && IsTruckInsideShopBay())
            {
                if (GUI.Button(new Rect((w - 280f) * 0.5f, 120f, 280f, 48f), "SHOP BAY 1: CUSTOMIZE & REPAIR", _greenBtnStyle))
                {
                    OpenModal(ActiveHqModal.CustomizationShop);
                }
            }

            // 2. On-Foot Walking HUD (Move Pad, Turn Buttons, Interact Prompt, Return to Cab)
            if (_cabController != null && _cabController.IsOnFoot && !IsModalOpen)
            {
                DrawOnFootControls(w, h);
            }

            // 3. Active HQ Terminal Modal (Office Dispatch Desk / Customization Shop / Yard Board)
            if (IsModalOpen)
            {
                DrawActiveModal(w, h);
            }
        }

        private void DrawOnFootControls(float w, float h)
        {
            GUI.Box(new Rect(14f, 12f, 440f, 44f), "ON FOOT — COMPANY HQ YARD & OFFICE  (WASD/Touch Walk • E Interact)", _windowStyle);

            // True multitouch D-Pad (Bottom-Left) + Look Left/Right (Bottom-Right) for Android Tablets
            Vector2 move = Vector2.zero;
            Vector2 look = Vector2.zero;

            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(94f, h - 188f, 74f, 64f), "▲", _btnStyle, _accentBtnStyle)) move.y += 1f;
            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(94f, h - 76f, 74f, 64f), "▼", _btnStyle, _accentBtnStyle)) move.y -= 1f;
            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(16f, h - 132f, 74f, 64f), "◀", _btnStyle, _accentBtnStyle)) move.x -= 1f;
            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(172f, h - 132f, 74f, 64f), "▶", _btnStyle, _accentBtnStyle)) move.x += 1f;

            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(w - 220f, h - 104f, 96f, 76f), "LOOK ◀", _btnStyle, _accentBtnStyle)) look.x -= 110f * Time.deltaTime;
            if (AmericanDiesel.Runtime.Input.UnityMultitouchHudInput.DrawMultitouchHoldButton(new Rect(w - 114f, h - 104f, 96f, 76f), "LOOK ▶", _btnStyle, _accentBtnStyle)) look.x += 110f * Time.deltaTime;

            if (_cabController.WalkingDriver != null)
            {
                _cabController.WalkingDriver.SetTouchWalkControls(move, look);

                HqInteractableTerminal focused = _cabController.WalkingDriver.FocusedTerminal;
                if (focused != null)
                {
                    if (GUI.Button(new Rect((w - 380f) * 0.5f, h - 110f, 380f, 54f), $"[TAP / E] {focused.PromptLabel.ToUpperInvariant()}", _greenBtnStyle))
                    {
                        TriggerFocusedTerminal();
                    }
                }
            }

            // Quick return-to-cab button in top-right so players never get lost walking around the yard
            if (GUI.Button(new Rect(w - 205f, 14f, 190f, 46f), "BACK IN TRUCK CAB", _accentBtnStyle))
            {
                _cabController.EnterCab();
            }
        }

        private void DrawActiveModal(float w, float h)
        {
            float mw = Mathf.Min(860f, w - 40f);
            float mh = Mathf.Min(560f, h - 40f);
            float x = (w - mw) * 0.5f;
            float y = (h - mh) * 0.5f;

            GUI.Box(new Rect(x, y, mw, mh), string.Empty, _windowStyle);

            if (GUI.Button(new Rect(x + mw - 124f, y + 12f, 110f, 36f), "CLOSE [ESC]", _accentBtnStyle))
            {
                CloseModal();
                return;
            }

            if (_activeModal == ActiveHqModal.DispatchDesk) DrawDispatchDeskContent(x, y, mw, mh);
            else if (_activeModal == ActiveHqModal.CustomizationShop) DrawCustomizationShopContent(x, y, mw, mh);
            else if (_activeModal == ActiveHqModal.YardFleetBoard) DrawYardBoardContent(x, y, mw, mh);
        }

        private void DrawDispatchDeskContent(float x, float y, float mw, float mh)
        {
            RegionalCorridorMap.ComputeRegionalTotals(out int sectors, out int signals, out int docks, out int stops);
            int cash = _jobSession != null && _jobSession.Economy != null ? _jobSession.Economy.PlayerCash : 0;

            GUI.Label(new Rect(x + 20f, y + 14f, mw - 160f, 34f), $"{_hqState.CompanyName.ToUpperInvariant()} — OFFICE DISPATCH CENTER", _titleStyle);
            GUI.Label(new Rect(x + 20f, y + 52f, mw - 40f, 26f),
                $"Company Cash: ${cash:N0}   |   Regional Corridor: {sectors} Streamed Sectors • {signals} Signalized Intersections • {docks} Docks • {stops} Diesel Stops",
                _labelStyle);

            GUI.Label(new Rect(x + 20f, y + 92f, mw - 40f, 24f), "ACTIVE DISPATCH CONTRACTS (SELECT LOAD):", _titleStyle);
            List<VocationalContract> contracts = ContractEconomyManager.CreateStarterContracts();
            float cy = y + 124f;
            for (int i = 0; i < contracts.Count && cy < y + mh - 110f; i++)
            {
                VocationalContract c = contracts[i];
                string duty = c.RecommendedDutyClass == TruckDutyClass.SevereVocational ? "[VOCATIONAL]" : "[HIGHWAY]";
                string line = $"{duty} {c.Title}  ({c.PickupZone} -> {c.DeliveryZone})  |  ${c.BasePayout:N0}";
                if (GUI.Button(new Rect(x + 20f, cy, mw - 40f, 42f), line, _btnStyle))
                {
                    _jobSession?.StartContractByIndex(i);
                    _jobSession?.ShowToast($"Dispatched: {c.Title}!", 4f);
                    CloseModal();
                }
                cy += 48f;
            }

            // Bottom quick link to Yard Fleet Board
            if (GUI.Button(new Rect(x + 20f, y + mh - 56f, 260f, 40f), "VIEW AUTOMATED FLEET STATUS", _greenBtnStyle))
            {
                OpenModal(ActiveHqModal.YardFleetBoard);
            }
        }

        private void DrawCustomizationShopContent(float x, float y, float mw, float mh)
        {
            if (_truck == null || _assembler == null) return;
            TruckBuildConfig cfg = _truck.BuildConfig;
            bool isVocational = cfg.DutyClass == TruckDutyClass.SevereVocational;

            GUI.Label(new Rect(x + 20f, y + 14f, mw - 160f, 34f),
                $"RIG SHOP BAY 1 — {(isVocational ? "SEVERE-DUTY VOCATIONAL" : "HIGHWAY ROAD")} CUSTOMIZATION", _titleStyle);
            GUI.Label(new Rect(x + 20f, y + 52f, mw - 40f, 26f),
                $"Active Rig: {cfg.PresetName}  |  Transmission: {cfg.Transmission}  |  Engine Sound: {cfg.EngineSoundFamily}",
                _labelStyle);

            float rowY = y + 96f;
            // Paint Swatches
            GUI.Label(new Rect(x + 20f, rowY, 160f, 34f), "CAB PAINT:", _labelStyle);
            string[] swatches = new string[] { "#8E0D17", "#8C9196", "#12428C", "#6A361E", "#244A32", "#C88A16", "#F3F4F6" };
            string[] names = new string[] { "Crimson", "Nardo Grey", "Show Blue", "Retro Brown", "Forest", "Quarry Gold", "Fleet White" };
            for (int i = 0; i < swatches.Length; i++)
            {
                if (GUI.Button(new Rect(x + 150f + i * 96f, rowY, 90f, 36f), names[i], _btnStyle))
                {
                    cfg.PrimaryColorHex = swatches[i];
                    _assembler.ApplyBuild(cfg, _truck);
                }
            }
            rowY += 50f;

            // Transmission Swap (Authentic DT12 Automated vs Eaton 10 / 13 / 18-Speed Manual!)
            GUI.Label(new Rect(x + 20f, rowY, 160f, 34f), "GEARBOX:", _labelStyle);
            TransmissionType[] gearboxes = new TransmissionType[]
            {
                TransmissionType.DetroitDT12Automated,
                TransmissionType.Eaton10SpeedManual,
                TransmissionType.Eaton13SpeedManual,
                TransmissionType.Eaton18SpeedHeavyManual
            };
            string[] gbLabels = new string[] { "DT12 Auto", "Eaton 10-Spd", "Eaton 13-Spd", "Eaton 18-Spd" };
            for (int i = 0; i < gearboxes.Length; i++)
            {
                GUIStyle st = cfg.Transmission == gearboxes[i] ? _greenBtnStyle : _btnStyle;
                if (GUI.Button(new Rect(x + 150f + i * 165f, rowY, 155f, 36f), gbLabels[i], st))
                {
                    cfg.Transmission = gearboxes[i];
                    _assembler.ApplyBuild(cfg, _truck);
                }
            }
            rowY += 50f;

            // Engine Sound Family Swap
            GUI.Label(new Rect(x + 20f, rowY, 160f, 34f), "DIESEL ENGINE:", _labelStyle);
            DieselEngineSoundFamily[] engines = new DieselEngineSoundFamily[]
            {
                DieselEngineSoundFamily.CatC15StraightPipe,
                DieselEngineSoundFamily.DetroitSeries60Whistle,
                DieselEngineSoundFamily.CumminsX15HeavyBark,
                DieselEngineSoundFamily.PaccarMx13Modern
            };
            string[] engLabels = new string[] { "CAT C15 Pipe", "Detroit S60", "Cummins X15", "PACCAR MX13" };
            for (int i = 0; i < engines.Length; i++)
            {
                GUIStyle st = cfg.EngineSoundFamily == engines[i] ? _greenBtnStyle : _btnStyle;
                if (GUI.Button(new Rect(x + 150f + i * 165f, rowY, 155f, 36f), engLabels[i], st))
                {
                    cfg.EngineSoundFamily = engines[i];
                    _assembler.ApplyBuild(cfg, _truck);
                }
            }
            rowY += 56f;

            // Class-Specific Realistic Customizations (Strict Road vs. Vocational Guardrails!)
            if (isVocational)
            {
                GUI.Label(new Rect(x + 20f, rowY, mw - 40f, 26f), "VOCATIONAL WORK-SPEC ADD-ONS (HIGH-CLEARANCE ONLY):", _titleStyle);
                rowY += 32f;

                if (GUI.Button(new Rect(x + 20f, rowY, 195f, 40f), cfg.HasHeadacheRack ? "HEADACHE RACK: ON" : "HEADACHE RACK: OFF", cfg.HasHeadacheRack ? _greenBtnStyle : _btnStyle))
                { cfg.HasHeadacheRack = !cfg.HasHeadacheRack; _assembler.ApplyBuild(cfg, _truck); }

                if (GUI.Button(new Rect(x + 225f, rowY, 195f, 40f), cfg.HasAmberStrobeBar ? "AMBER STROBES: ON" : "AMBER STROBES: OFF", cfg.HasAmberStrobeBar ? _greenBtnStyle : _btnStyle))
                { cfg.HasAmberStrobeBar = !cfg.HasAmberStrobeBar; _assembler.ApplyBuild(cfg, _truck); }

                if (GUI.Button(new Rect(x + 430f, rowY, 195f, 40f), cfg.HasForestryBrushCage ? "BRUSH CAGE: ON" : "BRUSH CAGE: OFF", cfg.HasForestryBrushCage ? _greenBtnStyle : _btnStyle))
                { cfg.HasForestryBrushCage = !cfg.HasForestryBrushCage; _assembler.ApplyBuild(cfg, _truck); }

                if (GUI.Button(new Rect(x + 635f, rowY, 195f, 40f), $"BUMPER: {cfg.BumperStyle}", _btnStyle))
                {
                    cfg.BumperStyle = cfg.BumperStyle == BumperStyle.HeavySteelTowPin ? BumperStyle.BrushGuardBullbar :
                                      cfg.BumperStyle == BumperStyle.BrushGuardBullbar ? BumperStyle.HeavyRecoveryWinch : BumperStyle.HeavySteelTowPin;
                    _assembler.ApplyBuild(cfg, _truck);
                }
            }
            else
            {
                GUI.Label(new Rect(x + 20f, rowY, mw - 40f, 26f), "HIGHWAY & SHOW-TRUCK CUSTOMIZATIONS:", _titleStyle);
                rowY += 32f;

                if (GUI.Button(new Rect(x + 20f, rowY, 195f, 40f), $"TRIM: {cfg.TrimPackage}", _btnStyle))
                {
                    cfg.TrimPackage = cfg.TrimPackage == TrimPackage.ShowChrome ? TrimPackage.MurderedOutStealth : TrimPackage.ShowChrome;
                    _assembler.ApplyBuild(cfg, _truck);
                }

                if (GUI.Button(new Rect(x + 225f, rowY, 195f, 40f), $"STACKS: {(cfg.HasStraightPipeAcoustics ? "8\" DUAL" : "WEEDBURNER")}", _btnStyle))
                {
                    cfg.ExhaustStyle = cfg.HasStraightPipeAcoustics ? ExhaustStyle.UnderFrameWeedBurner : ExhaustStyle.TallMiterDualStacks8Inch;
                    _assembler.ApplyBuild(cfg, _truck);
                }

                if (GUI.Button(new Rect(x + 430f, rowY, 195f, 40f), cfg.HasChromeHalfFenders ? "CHROME FENDERS: ON" : "CHROME FENDERS: OFF", cfg.HasChromeHalfFenders ? _greenBtnStyle : _btnStyle))
                { cfg.HasChromeHalfFenders = !cfg.HasChromeHalfFenders; _assembler.ApplyBuild(cfg, _truck); }

                if (GUI.Button(new Rect(x + 635f, rowY, 195f, 40f), $"STANCE: {cfg.SuspensionStance}", _btnStyle))
                {
                    cfg.SuspensionStance = cfg.SuspensionStance == SuspensionStance.ShowLowered ? SuspensionStance.HighwayStandard : SuspensionStance.ShowLowered;
                    _assembler.ApplyBuild(cfg, _truck);
                }
            }

            // Bottom Shop Actions: Switch Chassis Preset + Full Service Repair
            if (GUI.Button(new Rect(x + 20f, y + mh - 56f, 270f, 42f), "SWAP CHASSIS / NEXT PRESET", _accentBtnStyle))
            {
                _assembler.CyclePreset(_truck);
            }

            if (_damageCtrl != null)
            {
                int cost = _damageCtrl.Simulation.EstimateRepairCostUsd();
                string repLbl = cost > 0 ? $"FULL SHOP REPAIR (${cost:N0})" : "RIG HEALTH: 100% PRISTINE";
                if (GUI.Button(new Rect(x + 310f, y + mh - 56f, 280f, 42f), repLbl, cost > 0 ? _greenBtnStyle : _btnStyle) && cost > 0)
                {
                    if (_jobSession != null && _jobSession.Economy != null && _jobSession.Economy.TrySpendCash(cost))
                    {
                        _damageCtrl.RepairTruckAndTrailer();
                    }
                }
            }
        }

        private void DrawYardBoardContent(float x, float y, float mw, float mh)
        {
            GUI.Label(new Rect(x + 20f, y + 14f, mw - 160f, 34f), "COMPANY FLEET YARD & AUTOMATED DRIVERS", _titleStyle);
            GUI.Label(new Rect(x + 20f, y + 54f, mw - 40f, 28f),
                "• RIG-001 (You): Active Player Semi-Truck — Ready in Yard / Harbor City", _labelStyle);
            GUI.Label(new Rect(x + 20f, y + 88f, mw - 40f, 28f),
                "• RIG-002 (Driver Mike — Peterman 389 Heritage): AUTOMATED ON ROUTE (Port Pier 4 -> Cold Storage Reefer | Live in 3D World!)", _labelStyle);
            GUI.Label(new Rect(x + 20f, y + 122f, mw - 40f, 28f),
                "• Stall #2 Parked Rig: Kenway W990 Midnight Blue Show Rig — Walk outside to inspect up close!", _labelStyle);

            if (GUI.Button(new Rect(x + 20f, y + mh - 56f, 260f, 42f), "OPEN DISPATCH CONTRACTS", _greenBtnStyle))
            {
                OpenModal(ActiveHqModal.DispatchDesk);
            }
        }

        private void EnsureStyles()
        {
            if (_windowStyle != null) return;

            _windowStyle = new GUIStyle(GUI.skin.box);
            _windowStyle.normal.background = MakeTex(new Color(0.06f, 0.08f, 0.11f, 0.94f));
            _windowStyle.normal.textColor = Color.white;
            _windowStyle.fontSize = 14;
            _windowStyle.fontStyle = FontStyle.Bold;

            _btnStyle = new GUIStyle(GUI.skin.button);
            _btnStyle.normal.background = MakeTex(new Color(0.16f, 0.20f, 0.26f, 0.95f));
            _btnStyle.hover.background = MakeTex(new Color(0.24f, 0.30f, 0.38f, 0.98f));
            _btnStyle.normal.textColor = Color.white;
            _btnStyle.fontStyle = FontStyle.Bold;
            _btnStyle.fontSize = 13;

            _accentBtnStyle = new GUIStyle(_btnStyle);
            _accentBtnStyle.normal.background = MakeTex(new Color(0.84f, 0.45f, 0.08f, 0.96f));

            _greenBtnStyle = new GUIStyle(_btnStyle);
            _greenBtnStyle.normal.background = MakeTex(new Color(0.12f, 0.62f, 0.26f, 0.96f));

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = Color.white;
            _labelStyle.fontSize = 14;
            _labelStyle.fontStyle = FontStyle.Bold;

            _titleStyle = new GUIStyle(_labelStyle);
            _titleStyle.fontSize = 17;
        }

        private static Texture2D MakeTex(Color c)
        {
            Texture2D t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
