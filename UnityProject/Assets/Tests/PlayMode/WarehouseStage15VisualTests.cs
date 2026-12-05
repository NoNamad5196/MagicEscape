using System.Collections;
using System.Linq;
using MagicEscape;
using MagicEscape.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
public class WarehouseStage15VisualTests
{
 static string CaptureName(string name)=>name.Replace("stage15-",System.Environment.GetEnvironmentVariable("WAREHOUSE_CAPTURE_PREFIX")??"stage15-");
 static IEnumerator Load()
 {
  yield return SceneManager.LoadSceneAsync("Warehouse");yield return null;
  Object.FindFirstObjectByType<RigSelector>().Apply(false);
  GameManager.Instance.StartGame();GameManager.Instance.SkipPresentation();yield return null;yield return null;
  Scenario.Player.GetComponent<PlayerController>().enabled=false;
 }
 [UnityTest] public IEnumerator CaptureOverlapBefore(){if(System.Environment.GetEnvironmentVariable("STAGE15_BASELINE_CAPTURE")!="1")
 {foreach(string area in new[]{"west","workbench","chest"})Assert.True(System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath,"../../docs/validation/warehouse/stage15-overlap-"+area+"-before.png")),"Preserved baseline evidence "+area);yield break;}yield return Load();yield return OverlapViews("before");}
 [UnityTest] public IEnumerator CaptureOverlapAfter(){yield return Load();yield return OverlapViews("after");}
 static IEnumerator OverlapViews(string suffix)
 {
  ArtTests.View(new Vector3(-2.6f,0,1.25f),new Vector3(-3.9f,.8f,2.2f));yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-overlap-west-"+suffix));
  ArtTests.View(new Vector3(2.25f,0,-.65f),new Vector3(3.65f,1.32f,.05f));yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-overlap-workbench-"+suffix));
  ArtTests.View(new Vector3(-2.15f,0,-1.65f),new Vector3(-3.25f,1,-2.3f));yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-overlap-chest-"+suffix));
 }
 [UnityTest] public IEnumerator CaptureChalkFrontAndTwoMetres()
 {
  yield return Load();
  var board=GameObject.Find("Chalkboard").transform.position;
  float fov=Camera.main.fieldOfView;Camera.main.fieldOfView=38;
  ArtTests.View(new Vector3(board.x+2f,0,board.z),board);
  yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-chalk"));Camera.main.fieldOfView=fov;
  float vertical=Scenario.Player.GetComponent<PlayerController>().CameraPivot.position.y-board.y;
  float horizontal=Mathf.Sqrt(4f-vertical*vertical);
  ArtTests.View(new Vector3(board.x+horizontal,0,board.z),board);
  Assert.That(Vector3.Distance(Camera.main.transform.position,board),Is.EqualTo(2f).Within(.02f));
  yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-chalk-two-metres"));
 }
 [UnityTest] public IEnumerator CaptureIngredientsHomeHeldAndDropped()
 {
  yield return Load();yield return Stage10Actions.ClearNew();
  var ray=Object.FindFirstObjectByType<DesktopXriDriver>().ray;
  var lid=GameObject.Find("ChestLidHinge").GetComponent<XriClearable>();
  lid.interactionManager.SelectEnter((IXRSelectInteractor)ray,lid);lid.interactionManager.SelectExit((IXRSelectInteractor)ray,lid);yield return new WaitForSeconds(1.3f);
  var panel=new GameObject("Recipe comparison reference",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
  var canvas=panel.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=200;
  var raw=new GameObject("Original PictureRecipe",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();raw.transform.SetParent(panel.transform,false);
  raw.texture=GameObject.Find("OpenPictureRecipe").GetComponent<Renderer>().sharedMaterial.mainTexture;
  raw.rectTransform.anchorMin=raw.rectTransform.anchorMax=new Vector2(1,1);raw.rectTransform.pivot=Vector2.one;raw.rectTransform.anchoredPosition=new Vector2(-12,-12);raw.rectTransform.sizeDelta=new Vector2(420,262.5f);
  string[] ids={ItemIds.Moonpetal,ItemIds.SalamanderScale,ItemIds.CrystalDust,ItemIds.Toadstool};
  Vector3[] stands={new Vector3(2.65f,0,-2.1f),new Vector3(2.25f,0,-.35f),new Vector3(-2.45f,0,-2.3f),new Vector3(2.2f,0,-1.45f)};
  for(int i=0;i<ids.Length;i++)
  {
   var item=Scenario.Pickup(ids[i]);Assert.True(item.IsAvailable,ids[i]);var home=item.transform.position;
   ArtTests.View(stands[i],home+Vector3.up*(i==0?.16f:0));
   yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-item-"+ids[i]+"-home"));
   var grab=item.GetComponent<XRGrabInteractable>();
   grab.interactionManager.SelectEnter((IXRSelectInteractor)ray,(IXRSelectInteractable)grab);
   // A carried jar must not be photographed behind its chest front wall. Keep a
   // normal eye-height, common clear-aisle carry view for all four real XRI grabs.
   ArtTests.View(new Vector3(1.6f,0,-.8f),new Vector3(1.6f,1.5f,.8f));
   yield return new WaitForSeconds(.3f);
   Assert.True(grab.isSelected);Assert.True(InventoryManager.Instance.Contains(ids[i]));
   yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-item-"+ids[i]+"-held"));
   grab.interactionManager.SelectExit((IXRSelectInteractor)ray,(IXRSelectInteractable)grab);InventoryManager.Instance.Remove(ids[i]);item.Respawn();yield return null;
   Assert.Less(Vector3.Distance(item.transform.position,home),.001f);
  }
  yield return Scenario.Rune();
  ArtTests.View(new Vector3(2.1f,0,-.45f),new Vector3(2.65f,1,.8f));
  foreach(string id in new[]{ItemIds.Toadstool}.Concat(ids.Take(3)))
  {
   Scenario.Pickup(id).Interact(Scenario.Player);Scenario.Select(id);Object.FindFirstObjectByType<PotionPuzzle>().Interact(Scenario.Player);
   yield return new WaitForSeconds(.12f);Assert.NotNull(GameObject.Find("Ingredient falling into cauldron"));
   var falling=GameObject.Find("Ingredient falling into cauldron").transform;
   Assert.That(falling.localScale,Is.EqualTo(Scenario.Pickup(id).transform.Find("WarehouseIngredientModel").localScale),"Drop retains authored size");
   yield return WarehouseDarkeningTests.Capture(CaptureName("stage15-item-"+id+"-cauldron"));yield return new WaitForSeconds(.8f);
  }
  Object.Destroy(panel);
 }
}
