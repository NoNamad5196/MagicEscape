#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using MagicEscape.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
namespace MagicEscape
{
 // Explicit opt-in development-player validation, never attached to normal gameplay.
 // Uses real puzzle adapters / XRI clearing gates, not Core progression mutation or test assemblies.
 public sealed class WarehousePlayerSmoke : MonoBehaviour
 {
  string output;int errors;bool complete;
  PlayerInteraction Player=>Object.FindFirstObjectByType<PlayerInteraction>();
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install()
  {
   var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"--warehouse-smoke");
   if(index<0)return;
   var go=new GameObject("Opt-in player smoke validation");var smoke=go.AddComponent<WarehousePlayerSmoke>();
   smoke.output=index+1<args.Length?args[index+1]:Path.Combine(Application.persistentDataPath,"smoke");
   Directory.CreateDirectory(smoke.output);
  }
  void OnEnable(){Application.logMessageReceived+=Log;}
  void OnDisable(){Application.logMessageReceived-=Log;}
  void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors++;}
  void Require(bool condition,string message){if(!condition)throw new InvalidOperationException("PLAYER_SMOKE: "+message);}
  void Checkpoint(string name){Debug.Log("PLAYER_SMOKE "+name);File.AppendAllText(Path.Combine(output,"checkpoints.txt"),name+"\n");}
  void Select(string id)
  {int index=InventoryManager.Instance.Model.Items.ToList().IndexOf(id);Require(index>=0,"missing "+id);InventoryManager.Instance.Select(index);}
  ItemPickup Pickup(string id)=>Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(p=>p.ItemId==id);
  void Collect(string id){var item=Pickup(id);Require(item.IsAvailable,"gated "+id);item.Interact(Player);Require(InventoryManager.Instance.Contains(id),"not collected "+id);}
  void View(Vector3 position,Vector3 target)
  {
   var control=Player.GetComponent<PlayerController>();var cc=control.GetComponent<CharacterController>();
   cc.enabled=false;control.transform.position=position;cc.enabled=true;
   var d=target-control.CameraPivot.position;
   control.transform.rotation=Quaternion.Euler(0,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,0);
   float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;
   typeof(PlayerController).GetField("_pitch",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(control,pitch);
   control.CameraPivot.localRotation=Quaternion.Euler(pitch,0,0);Physics.SyncTransforms();
  }
  IEnumerator Capture(string name)
  {
   yield return null; yield return null;
   string path=Path.Combine(output,"s11-"+name+".png");
   var camera=Camera.main;
   var canvases=Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)
    .Where(c=>c.isRootCanvas&&c.renderMode==RenderMode.ScreenSpaceOverlay).ToArray();
   var target=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32);
   var previousTarget=camera.targetTexture;var previousActive=RenderTexture.active;
   var picture=new Texture2D(1280,720,TextureFormat.RGB24,false);
   try
   {
    foreach(var c in canvases){c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=camera;c.planeDistance=.1f;}
    Canvas.ForceUpdateCanvases();camera.targetTexture=target;camera.Render();RenderTexture.active=target;
    picture.ReadPixels(new Rect(0,0,1280,720),0,0);picture.Apply();File.WriteAllBytes(path,picture.EncodeToPNG());
   }
   finally
   {
    camera.targetTexture=previousTarget;RenderTexture.active=previousActive;
    foreach(var c in canvases){c.renderMode=RenderMode.ScreenSpaceOverlay;c.worldCamera=null;}
    RenderTexture.ReleaseTemporary(target);Object.Destroy(picture);
   }
   Require(File.Exists(path),"capture "+name);Checkpoint(name);
  }

  IEnumerator Start()
  {
   yield return new WaitForSecondsRealtime(2);
   Require(SceneManager.GetActiveScene().name=="Warehouse"&&SceneManager.sceneCountInBuildSettings==1,"only Warehouse packaged");
   var rig=Object.FindFirstObjectByType<RigSelector>();
   float deadline=Time.realtimeSinceStartup+20;
   while(!rig.InitializationComplete&&Time.realtimeSinceStartup<deadline)yield return null;
   Require(rig.InitializationComplete&&!rig.IsVR,"automatic desktop startup without headset");
   Require(Camera.main!=null&&Camera.main.isActiveAndEnabled,"active desktop camera");
   Require(GameManager.Instance.Progression.Flow==GameFlowState.Title,"title state");
   yield return Capture("title");GameManager.Instance.StartGame();
   yield return new WaitForSecondsRealtime(3);yield return Capture("opening");
   yield return new WaitForSecondsRealtime(10);
   Require(!Object.FindFirstObjectByType<RoomPresentation>().InputBlocked,"natural opening completion");
   View(new Vector3(0,0,-1.8f),Object.FindFirstObjectByType<RunePuzzle>().transform.position);
   yield return Capture("p1-entry");
   // Validate gates before clearing. SelectEnter/Exit is the common manager-owned desktop/VR path.
   Require(!Pickup(ItemIds.CrystalDust).IsAvailable,"dust must be gated before clearing");
   var ray=Object.FindFirstObjectByType<DesktopXriDriver>().ray;
   foreach(var clear in Object.FindObjectsByType<XriClearable>(FindObjectsSortMode.None))
   {
    if(clear.kind==ClearingKind.Slide)clear.MoveWithinRails(clear.name.EndsWith("IV")?clear.minPosition:clear.maxPosition);
    else{clear.interactionManager.SelectEnter((IXRSelectInteractor)ray,clear);clear.interactionManager.SelectExit((IXRSelectInteractor)ray,clear);}
   }
   foreach(var prop in Object.FindObjectsByType<XriLooseProp>(FindObjectsSortMode.None))
   {var grab=prop.GetComponent<XRGrabInteractable>();grab.interactionManager.SelectEnter((IXRSelectInteractor)ray,grab);grab.interactionManager.SelectExit((IXRSelectInteractor)ray,grab);}
   yield return new WaitForSeconds(1.5f);
   foreach(var rune in RunePuzzleLogic.DefaultAnswer)Object.FindObjectsByType<RuneStone>(FindObjectsSortMode.None).Single(s=>s.Rune==rune).Interact(Player);
   yield return new WaitForSeconds(2.3f);Require(Object.FindFirstObjectByType<RunePuzzle>().IsSolved,"P1 solved");Collect(ItemIds.CrystalSapphire);
   yield return Capture("p1-solved");
   View(new Vector3(2.6f,0,-.65f),GameObject.Find("Liquid").transform.position);
   foreach(string id in PotionPuzzleLogic.DefaultRecipe){Collect(id);Select(id);Object.FindFirstObjectByType<PotionPuzzle>().Interact(Player);yield return new WaitForSeconds(.2f);}
   yield return new WaitForSeconds(2);Require(GameManager.Instance.Progression.GetState(PuzzleId.Potion)==PuzzleState.Solved,"P2 solved");yield return Capture("p2-solved");
   Select(ItemIds.PotionRevelation);Object.FindFirstObjectByType<SealInscription>().Interact(Player);
   View(new Vector3(2.1f,0,1),new Vector3(2.1f,1.3f,2.65f));yield return Capture("p3-revealed");
   foreach(var socket in Object.FindObjectsByType<CrystalSocket>(FindObjectsSortMode.None))
   {Select(socket.Side==SocketSide.Left?ItemIds.CrystalSapphire:ItemIds.CrystalRuby);socket.Interact(Player);}
   Object.FindFirstObjectByType<SealCore>().Interact(Player);yield return new WaitForSeconds(4);
   Require(Object.FindFirstObjectByType<DoorController>().PassageReady,"door physically open");
   View(new Vector3(0,0,2.3f),new Vector3(0,1.6f,5.5f));yield return Capture("exit-open");
   // Walk through the actual trigger with CharacterController.Move, not NotifyPlayerEscaped().
   var controller=Player.GetComponent<CharacterController>();
   float walkDeadline=Time.realtimeSinceStartup+10;
   while(Time.realtimeSinceStartup<walkDeadline&&GameManager.Instance.Progression.Flow!=GameFlowState.Cleared)
   {controller.Move(Vector3.forward*Time.deltaTime*2);yield return null;}
   Require(GameManager.Instance.Progression.Flow==GameFlowState.Cleared,"actual exit trigger entered");
   yield return new WaitForSecondsRealtime(3);yield return Capture("ending");
   Require(Object.FindFirstObjectByType<RoomPresentation>().clearGroup.alpha>.9f,"ending visible");
   Require(errors==0,"managed Error/Exception/Assert count="+errors);
   complete=true;Checkpoint("PASS desktop/title/opening/P1/P2/P3/door/trigger/ending errors=0");
   File.WriteAllText(Path.Combine(output,"result.json"),"{\"passed\":true,\"scene\":\"Warehouse\",\"rig\":\"Desktop\",\"managedErrors\":0,\"exitTrigger\":true,\"ending\":true}");
   Application.Quit(0);
  }
  void Update(){if(!complete&&Time.realtimeSinceStartup>100){Debug.LogError("PLAYER_SMOKE timeout");Application.Quit(1);}}
 }
}
#endif
