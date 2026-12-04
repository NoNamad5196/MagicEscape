using System.Linq;
using MagicEscape.Core;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object = UnityEngine.Object;
namespace MagicEscape.EditorTools
{
 public static partial class ClassroomBuilder
 {
  public static void WarehouseStage14Apply()
  {
   UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WarehousePath);
   ConfigureWarehouseStage14();
   UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),WarehousePath);
   System.IO.File.WriteAllLines("../docs/validation/warehouse/scene-manifest.txt",Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Select(t=>Hierarchy(t)+"|"+t.position.ToString("F3")).OrderBy(x=>x));
  }
  static void ConfigureWarehouseStage14()
  {
   // World-space scatter, not a regular hexagon. Keep the central reward lid clear.
   foreach(var stone in Object.FindObjectsByType<RuneStone>(FindObjectsSortMode.None))
   {
    Vector2 offset; float yaw;
    switch(stone.Rune)
    {
     case RuneId.Light: offset=new Vector2(-.02f,.43f);yaw=-7;break;
     case RuneId.Shadow: offset=new Vector2(.36f,.25f);yaw=9;break;
     case RuneId.Earth: offset=new Vector2(.40f,-.18f);yaw=-11;break;
     case RuneId.Wind: offset=new Vector2(.01f,-.45f);yaw=4;break;
     case RuneId.Water: offset=new Vector2(-.36f,-.27f);yaw=-8;break;
     default: offset=new Vector2(-.42f,.16f);yaw=12;break;
    }
    var t=stone.transform;
    // Preserve thickness, surface height, incision clearance and original image assets.
    // Absolute authoring scale makes the small Apply path safe to rerun.
    t.localScale=new Vector3(.22f*.68f,t.localScale.y,.22f*.68f);
    var centre=stone.GetComponentInParent<RunePuzzle>().transform.position;
    t.position=new Vector3(centre.x+offset.x,t.position.y,centre.z+offset.y);
    t.rotation=Quaternion.Euler(0,yaw,0);
    // The old cylinder hitbox was smaller than its visible slab. Fit the one shared
    // desktop/VR press collider to the new slab, without invisible overlapping halos.
    var slab=t.Find("AlchemicalSlab");var mesh=slab.GetComponent<MeshFilter>().sharedMesh.bounds;
    var box=stone.GetComponent<BoxCollider>();
    box.center=t.InverseTransformPoint(slab.TransformPoint(mesh.center));
    box.size=new Vector3(mesh.size.x*slab.localScale.x,mesh.size.y*slab.localScale.y,mesh.size.z*slab.localScale.z);
    var press=stone.GetComponent<XRSimpleInteractable>();press.colliders.Clear();press.colliders.Add(box);
   }
  }
 }
}
