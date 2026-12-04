using System.Linq;
using MagicEscape;
using MagicEscape.Core;
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
public class WarehouseStage15Tests
{
 static List<string> Scan(string method) => (List<string>)Type.GetType("MagicEscape.EditorTools.WarehouseOverlapAudit, Assembly-CSharp-Editor",true).GetMethod(method).Invoke(null,null);
 [SetUp] public void Load()=>EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
 [Test] public void NoInteractivePenetrationsAtHomeOrClearedEndpoints()
 {var issues=Scan("ScanAllStates");Assert.IsEmpty(issues,string.Join("\n",issues));}
 [Test] public void AuditActuallyDetectsAnIntroducedOverlap()
 {
  var item=Object.FindObjectsByType<ItemPickup>(FindObjectsSortMode.None).First(p=>p.ItemId==ItemIds.Moonpetal);
  var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="Injected audit regression";blocker.transform.position=item.transform.position+Vector3.up*.12f;blocker.transform.localScale=Vector3.one*.3f;
  try{Assert.That(Scan("Scan").Any(x=>x.Contains(blocker.name)),Is.True,"Audit must not silently omit ingredient meshes");}finally{Object.DestroyImmediate(blocker);}
 }
 [Test] public void AuditDetectsAnObstructionBetweenRailEndpoints()
 {
  var rail=GameObject.Find("ClearingCrate_I").GetComponent<XriClearable>();
  var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.name="Injected midpoint obstruction";blocker.transform.position=(rail.minPosition+rail.maxPosition)*.5f;blocker.transform.localScale=Vector3.one*.04f;
  try{Assert.That(Scan("ScanSweptRails").Any(x=>x.Contains(blocker.name)),Is.True,"Release anywhere along the rail must be checked");}finally{Object.DestroyImmediate(blocker);}
 }
 [Test] public void IngredientsUseWarehouseModelsIconsAndOneFittedSharedGrabVolume()
 {
  foreach(var item in Object.FindObjectsByType<ItemPickup>(FindObjectsSortMode.None).Where(p=>p.ItemId.StartsWith("ing_")))
  {
   var model=item.transform.Find("WarehouseIngredientModel");Assert.NotNull(model,item.ItemId);
   var rs=model.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
   foreach(var mf in model.GetComponentsInChildren<MeshFilter>())Assert.Greater(mf.sharedMesh.vertexCount,2,mf.name+" must have real geometry");
   var pixels=new Texture2D(2,2);pixels.LoadImage(System.IO.File.ReadAllBytes(AssetDatabase.GetAssetPath(item.Item.icon)));
   Assert.Greater(pixels.GetPixels32().Count(c=>c.a>16),1500,item.ItemId+" icon must show the actual model");Object.DestroyImmediate(pixels);
   Assert.Greater(b.size.magnitude,.24f,item.ItemId+" visible silhouette");
   var grab=item.GetComponent<XRGrabInteractable>();Assert.AreEqual(1,grab.colliders.Count);var col=(BoxCollider)grab.colliders[0];
   Assert.That(Vector3.Distance(col.bounds.center,b.center),Is.LessThan(.002f));Assert.That(Vector3.Distance(col.bounds.size,b.size),Is.LessThan(.025f));
   Assert.That(AssetDatabase.GetAssetPath(item.Item),Does.Contain("Warehouse_"));Assert.That(AssetDatabase.GetAssetPath(item.Item.icon),Does.Contain("Art/Warehouse/Icon_"));
   Assert.That(model.GetComponentsInChildren<Transform>().All(t=>!t.gameObject.isStatic),Is.True);
  }
  var moon=Object.FindObjectsByType<ItemPickup>(FindObjectsSortMode.None).Single(p=>p.ItemId==ItemIds.Moonpetal);Assert.That(Vector3.Distance(moon.transform.position,new Vector3(3.75f,.78f,-2.94f)),Is.LessThan(.001f));
  Assert.NotNull(Object.FindFirstObjectByType<PotionPuzzle>().GetComponent<WarehouseIngredientDrop>());
 }
}
