using System.Linq;
using MagicEscape;
using MagicEscape.Core;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
public class WarehouseStage16Tests
{
 [SetUp] public void Load()=>EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
 [TestCase(ItemIds.Moonpetal,.55f,.18f,.25f)]
 [TestCase(ItemIds.Toadstool,.45f,.125f,.128f)]
 [TestCase(ItemIds.SalamanderScale,1f,.10f,.18f)]
 public void HandSizedModelsAndSharedFocusVolume(string id,float scale,float minWidth,float maxWidth)
 {
  var item=Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single(p=>p.ItemId==id);
  var model=item.transform.Find("WarehouseIngredientModel");Assert.AreEqual(Vector3.one*scale,model.localScale);
  var rs=model.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
  Debug.Log("STAGE16_SIZE "+id+"="+b.size.ToString("F4"));
  Assert.That(b.size.x,Is.InRange(minWidth,maxWidth));
  if(id==ItemIds.Moonpetal){Assert.That(b.size.y,Is.InRange(.25f,.30f));Assert.That(Vector3.Distance(new Vector3(3.75f,.78f,-2.94f),item.transform.position),Is.LessThan(.001f));}
  if(id==ItemIds.SalamanderScale)
  {
   Assert.AreEqual(4,model.childCount,"Exactly four shed scales, not sixty small flakes");
   Assert.That(b.size.y,Is.LessThan(.065f));
   foreach(Transform plate in model){Assert.AreEqual(2,plate.childCount);var mesh=plate.GetChild(0).GetComponent<MeshFilter>().sharedMesh;Assert.Greater(mesh.bounds.size.y,.01f,"Curved shell with closed underside");}
  }
  var box=item.GetComponent<BoxCollider>();Assert.AreEqual(1,item.GetComponentsInChildren<Collider>().Length);
  Assert.AreSame(box,item.GetComponent<XRGrabInteractable>().colliders.Single());
  Assert.That(Vector3.Distance(box.bounds.center,b.center),Is.LessThan(.001f));
  Assert.That(Vector3.Distance(box.size,b.size+Vector3.one*.012f),Is.LessThan(.001f));
  // The desktop focus ray and VR selection both query this fitted collider.
  Assert.True(box.Raycast(new Ray(b.center+Vector3.back,b.center-(b.center+Vector3.back)),out _,2));
  Assert.False(box.Raycast(new Ray(new Vector3(b.max.x+.025f,b.center.y,b.center.z-1),Vector3.forward),out _,2),"No old oversized pickup halo");
 }
}
