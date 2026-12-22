using UnityEngine;
using AmericanDiesel.Simulation;

namespace AmericanDiesel.Runtime.Character
{
    /// <summary>
    /// Interactable hotspot placed on the Office Dispatch Desk, Drive-In Shop Terminal,
    /// Outdoor Fleet Yard Status Board, and Truck Cab Doors for on-foot driver interaction.
    /// </summary>
    public class HqInteractableTerminal : MonoBehaviour
    {
        [SerializeField] private HqTerminalType terminalType = HqTerminalType.DispatchDesk;
        [SerializeField] private string promptLabel = "Open Office Dispatch Desk";
        [SerializeField] private string linkedFleetId = string.Empty;

        public HqTerminalType TerminalType => terminalType;
        public string PromptLabel => promptLabel;
        public string LinkedFleetId => linkedFleetId;

        public void Configure(HqTerminalType type, string prompt, string fleetId = "")
        {
            terminalType = type;
            promptLabel = prompt;
            linkedFleetId = fleetId;
        }
    }
}
