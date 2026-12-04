using System.Linq;
using MagicEscape;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class WarehouseStage14Tests
{
 [Test] public void SmallerStonesHaveSeparateFittedSharedPressVolumes()
 {
  EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
  var stones=Object.FindObjectsByType<RuneStone>(FindObjectsSortMode.None);
  Assert.AreEqual(6,stones.Length);
  foreach(var stone in stones)
  {
   var slab=stone.transform.Find("AlchemicalSlab");
   var bounds=slab.GetComponent<Renderer>().bounds;
   Assert.AreEqual(.41f*.68f,slab.TransformVector(Vector3.right).magnitude,.002f);
   Assert.AreEqual(.49f*.68f,slab.TransformVector(Vector3.forward).magnitude,.002f);
   var box=stone.GetComponent<BoxCollider>();
   Assert.Less(Vector3.Distance(bounds.center,box.bounds.center),.001f);
   // PhysX removes shear inherited from the historical non-uniform room root.
   Assert.Less(Vector3.Distance(bounds.size,box.bounds.size),.012f,"Collider size stays within sub-centimetre edge tolerance");
   var press=stone.GetComponent<XRSimpleInteractable>();
   Assert.AreEqual(1,press.colliders.Count);Assert.AreSame(box,press.colliders[0]);
   Assert.IsNull(stone.GetComponent<XRGrabInteractable>(),"P1 is a fixed press, not a socketable pickup");
   foreach(var other in stones.Where(s=>s!=stone))
   {
    var b=other.transform.Find("AlchemicalSlab").GetComponent<Renderer>().bounds;
    float dx=Mathf.Max(0,Mathf.Abs(bounds.center.x-b.center.x)-bounds.extents.x-b.extents.x);
    float dz=Mathf.Max(0,Mathf.Abs(bounds.center.z-b.center.z)-bounds.extents.z-b.extents.z);
    Assert.Greater(Mathf.Sqrt(dx*dx+dz*dz),.035f,stone.Rune+" / "+other.Rune+" visible gap");
    Assert.False(box.bounds.Intersects(other.GetComponent<Collider>().bounds));
   }
  }
 }
}
