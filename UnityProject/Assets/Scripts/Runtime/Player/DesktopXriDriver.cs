using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
namespace MagicEscape
{
    // Only the rig knows about PC input. Items use the very same XRI components as VR.
    [DefaultExecutionOrder(10)] // Resolve hotbar input before a same-frame click.
    public sealed class DesktopXriDriver : MonoBehaviour
    {
        public XRRayInteractor ray;
        public PlayerInputReader input;
        readonly List<IXRInteractable> targets = new List<IXRInteractable>();
        public XriItem Held => ray != null && ray.interactablesSelected.Count > 0 ? ray.interactablesSelected[0].transform.GetComponent<XriItem>() : null;
        void Update()
        {
            if (ray == null || input == null) return;
            var gm = GameManager.Instance; var ui = UIManager.Instance;
            var p = FindFirstObjectByType<RoomPresentation>();
            bool allowed = gm != null && gm.IsPlaying && (ui == null || !ui.IsReading) && (p == null || (!p.InputBlocked && !p.SkippedThisFrame));
            if (!allowed) { Drop(); return; }
            if (ray.hasSelection && ray.interactablesSelected[0] is XriClearable moving && moving.kind == ClearingKind.Slide && !input.PrimaryHeld) Drop();
            // InputReader owns hardware sampling; click toggles a manager-owned XRI selection.
            if (input.PrimaryPressed) Click();
            if (input.DropPressed) { Drop(); InventoryManager.Instance?.PutAwayNotebook(); }
        }
        // Only explicit hotbar input equips. Inventory Changed also fires during
        // socket commits and list compaction, when re-entering XRI would be unsafe.
        readonly Dictionary<string, XriItem> stowed = new Dictionary<string, XriItem>();
        void Stow(XriItem item)
        {
            Drop();
            stowed[item.ItemId] = item;
            item.gameObject.SetActive(false);
        }
        public void EquipSelected()
        {
            string id = InventoryManager.Instance.SelectedItemId;
            var held = Held;
            if (held != null && held.ItemId == id) return;
            if (held != null) Stow(held);
            if (id == null) return;

            if (stowed.TryGetValue(id, out var item))
            {
                stowed.Remove(id);
                item.gameObject.SetActive(true);
            }
            else
            {
                // Right-click drops and P2 rewards are already in the world.
                foreach (var candidate in FindObjectsByType<XriItem>(FindObjectsSortMode.None))
                    if (candidate.ItemId == id) { item = candidate; break; }
            }
            if (item == null || !item.Grab.isActiveAndEnabled || item.Grab.isSelected || !ClearingGate.Allows(item)) return;
            Drop();
            ray.StartManualInteraction((IXRSelectInteractable)item.Grab);
        }
        public void Click()
        {
            if (InventoryManager.Instance.NotebookSelected) { UIManager.Instance.ReadNotebook(); return; }
            if (!ray.TryGetCurrent3DRaycastHit(out var hit)) return;
            if (ray.hasSelection && Held == null) { Drop(); return; }
            var socket = hit.collider.GetComponentInParent<XriPuzzleSocket>();
            // After consumption the next slot can be selected but not yet in hand.
            if (socket != null && Held == null) EquipSelected();
            var held = Held;
            if (held != null)
            {
                var next = hit.collider.GetComponentInParent<XriItem>();
                if (next != null && next != held && next.Pickup.IsAvailable && !next.Grab.isSelected)
                {
                    Stow(held);
                    ray.StartManualInteraction((IXRSelectInteractable)next.Grab);
                    return;
                }
                if (socket != null && socket.Accepts(held))
                {
                    ray.EndManualInteraction();
                    ray.interactionManager.SelectEnter((IXRSelectInteractor)socket, (IXRSelectInteractable)held.Grab);
                }
                var press = hit.collider.GetComponentInParent<XRSimpleInteractable>();
                if (press != null)
                {
                    held.SelectInventory(); ray.EndManualInteraction();
                    ray.StartManualInteraction((IXRSelectInteractable)press); ray.EndManualInteraction();
                    if (!InventoryManager.Instance.Contains(held.ItemId)) held.gameObject.SetActive(false);
                }
                return;
            }
            ray.GetValidTargets(targets);
            foreach (var target in targets)
            {
                if (target is XRGrabInteractable grab) { ray.StartManualInteraction((IXRSelectInteractable)grab); return; }
                if (target is XriClearable clearing)
                {
                    ray.StartManualInteraction((IXRSelectInteractable)clearing);
                    if (clearing.kind != ClearingKind.Slide) ray.EndManualInteraction();
                    return;
                }
                if (target is XRSimpleInteractable press)
                {
                    ray.StartManualInteraction((IXRSelectInteractable)press); ray.EndManualInteraction(); return;
                }
            }
        }
        public void Drop() { if (ray.hasSelection) ray.EndManualInteraction(); }
        void OnDisable()
        {
            if (ray != null) Drop();
            // Switching to VR must not strand physical items in a desktop-only hotbar.
            foreach (var item in stowed.Values)
                if (item != null && InventoryManager.Instance != null && InventoryManager.Instance.Contains(item.ItemId))
                    item.Pickup.Respawn();
            stowed.Clear();
        }
    }
}
