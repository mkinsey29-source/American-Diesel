using System.Collections.Generic;
using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Character
{
    /// <summary>
    /// Interactable hotspot placed on the Office Dispatch Desk, Drive-In Shop Terminal,
    /// Outdoor Fleet Yard Status Board, and Truck Cab Doors for on-foot driver interaction.
    /// Registers itself in a static active list to avoid per-frame scene scans.
    /// </summary>
    public class HqInteractableTerminal : MonoBehaviour
    {
        private static readonly List<HqInteractableTerminal> _activeTerminals = new List<HqInteractableTerminal>();

        [SerializeField] private HqTerminalType terminalType = HqTerminalType.DispatchDesk;
        [SerializeField] private string promptLabel = "Open Office Dispatch Desk";
        [SerializeField] private string linkedFleetId = string.Empty;

        public static IReadOnlyList<HqInteractableTerminal> ActiveTerminals => _activeTerminals;

        public HqTerminalType TerminalType => terminalType;
        public string PromptLabel => promptLabel;
        public string LinkedFleetId => linkedFleetId;

        private void OnEnable()
        {
            if (!_activeTerminals.Contains(this))
            {
                _activeTerminals.Add(this);
            }
        }

        private void OnDisable()
        {
            _activeTerminals.Remove(this);
        }

        public void Configure(HqTerminalType type, string prompt, string fleetId = "")
        {
            terminalType = type;
            promptLabel = prompt;
            linkedFleetId = fleetId;
        }
    }
}
