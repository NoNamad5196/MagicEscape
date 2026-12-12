using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
namespace MagicEscape
{
    [DefaultExecutionOrder(-50)]
    public sealed class VrXriDriver : MonoBehaviour
    {
        public PlayerInputReader input;
        public XRRayInteractor left, right, teleport;
        public SnapTurnProvider turn;
        void Awake()
        {
            // VR carries at the tracked hand; only the desktop rig uses the camera-front offset.
            left.attachTransform.localPosition = Vector3.zero;
            right.attachTransform.localPosition = Vector3.zero;
        }
        bool selectHeld, suppressSelect;
        void Update()
        {
            var gm = GameManager.Instance; var p = FindFirstObjectByType<RoomPresentation>();
            bool allowed = gm != null && gm.IsPlaying && (UIManager.Instance == null || !UIManager.Instance.IsReading) && (p == null || !p.InputBlocked);
            var ui = UIManager.Instance;
            var inv = InventoryManager.Instance;
            bool down = input.LeftSelect || input.RightSelect;
            bool pressed = down && !selectHeld;
            selectHeld = down;
            if (!down) suppressSelect = false;
            if (allowed && input.NotebookPressed && inv != null && inv.Contains(Core.ItemIds.Notebook))
                inv.Select(0);
            if (pressed && gm != null && gm.IsPlaying && ui != null &&
                (p == null || (!p.InputBlocked && !p.SkippedThisFrame)) &&
                (ui.IsReading || (inv != null && inv.NotebookSelected)))
            {
                if (ui.IsReading) ui.CloseRead(); else ui.ReadNotebook();
                suppressSelect = true; // Never send this same press through to a rune.
            }
            allowed &= !suppressSelect;
            bool uiAllowed = !suppressSelect && (p == null || !p.InputBlocked);
            left.uiPressInput.QueueManualState(uiAllowed && input.LeftSelect, uiAllowed && input.LeftSelect ? 1 : 0);
            right.uiPressInput.QueueManualState(uiAllowed && input.RightSelect, uiAllowed && input.RightSelect ? 1 : 0);
            left.selectInput.QueueManualState(allowed && input.LeftSelect, allowed && input.LeftSelect ? 1 : 0);
            right.selectInput.QueueManualState(allowed && input.RightSelect, allowed && input.RightSelect ? 1 : 0);
            teleport.selectInput.QueueManualState(allowed && input.TeleportHeld, allowed && input.TeleportHeld ? 1 : 0);
            turn.rightHandTurnInput.manualValue = allowed ? input.SnapTurn : Vector2.zero;
        }
    }
}
