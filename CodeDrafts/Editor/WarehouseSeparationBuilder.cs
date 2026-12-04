using System.Linq;
using UnityEngine;
using Object=UnityEngine.Object;
namespace MagicEscape.EditorTools
{
 public static partial class ClassroomBuilder
 {
  static void ConfigureWarehouseSeparation()
  {
   // Crates must occlude, not penetrate, their leaning frame. Move out into the bay by 28cm.
   foreach(var c in Object.FindObjectsByType<XriClearable>(FindObjectsSortMode.None).Where(c=>c.kind==ClearingKind.Slide))
   {c.transform.position+=Vector3.right*.28f;c.closedPosition=c.transform.position;c.minPosition+=Vector3.right*.28f;c.maxPosition+=Vector3.right*.28f;}
   // Remove obsolete loose books/scrolls on the floor of the crate rail, not any clue.
   foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r=>r.transform.position.x< -3.1f && r.transform.position.y<.3f && r.transform.position.z>1 && (r.name.StartsWith("Book_")||r.name.StartsWith("Book_Stack")||r.name.StartsWith("Scroll_"))).ToArray())Object.DestroyImmediate(r.transform.parent.parent.gameObject);
   // The workbench used to run through the bookcase footprint and its parked books.
   foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="ArtB_Fit_Bookcase_2" && t.position.z<1).ToArray())Object.DestroyImmediate(t.gameObject);
   foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name.Contains("Fit_BookGroup_Medium") && t.position.z<1 && t.position.x>3.7f).ToArray())Object.DestroyImmediate(t.gameObject);
   // Packing roll parks to the side, with an air gap from the chest side panel.
   var roll=Find("DustPackingRoll").GetComponent<XriLooseProp>();roll.parking+=Vector3.right*.12f;
   Find("DustPackingSideShelf").transform.position+=Vector3.right*.12f;Find("DustPackingShelfLeg").transform.position+=Vector3.right*.12f;
   // The seal lever's visible knob sits above the support, not sunk into its upper edge.
   Find("SealCore").transform.position+=new Vector3(0,.12f,-.20f);
  }
 }
}
