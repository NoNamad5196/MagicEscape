using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MagicEscape;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
namespace MagicEscape.EditorTools
{
 public static class WarehouseOverlapAudit
 {
  public const float ContactTolerance=.025f;
  static Transform Owner(Transform t)
  {
   for(var p=t;p!=null;p=p.parent)
    if((p.GetComponent<XRBaseInteractable>()!=null && p.name!="Floor" && p.name!="CorridorFloor")||p.GetComponent<ItemPickup>()!=null||p.GetComponent<CrystalSocket>()!=null||p.GetComponents<MonoBehaviour>().Any(m=>m is IInteractable))return p;
   return null;
  }
  static string Path(Transform t)=>t.parent==null?t.name:Path(t.parent)+"/"+t.name;
  static bool Intentional(Transform owner,Renderer r)
  {
   // Mechanical assemblies: their hinge/cover is attached to this specific support.
   if(owner.name=="ChestLidHinge" && r.name=="ChestBack")return true;
   if(owner.name=="ToadstoolBarrelLid" && ((r.name=="BarrelStave" && r.bounds.max.x>3.85f)||r.name.EndsWith("BarrelCoverHinge")))return true;
   // Fabric lies ON its frame; the folded final strip remains attached to the top.
   if(owner.name=="PaintingIIICloth"&&r.transform.IsChildOf(GameObject.Find("Painting_III").transform))return true;
   return false;
  }
  public static List<string> Scan()=>ScanGeometry(false);
  public static List<string> ScanSweptRails()=>ScanGeometry(true);
  static List<string> ScanGeometry(bool sweepRails)
  {
   Physics.SyncTransforms();
   var all=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include,FindObjectsSortMode.None)
    .Where(r=>r.enabled&&!r.name.Contains("MoonShaft")&&r.name!="Barrier"&&r.GetComponent<MeshFilter>()!=null && r.GetComponent<TMPro.TMP_Text>()==null).Cast<Renderer>().ToArray();
   var issues=new SortedSet<string>();
   var owners=all.ToDictionary(r=>r,r=>Owner(r.transform));
   var bounds=all.ToDictionary(r=>r,r=>r.bounds);
   if(sweepRails)foreach(var r in all)
   {
    var owner=owners[r];var rail=owner==null?null:owner.GetComponent<XriClearable>();
    if(rail==null||rail.kind!=ClearingKind.Slide)continue;
    // Slides have fixed orientation and one world-Z rail. The union is their exact
    // swept renderer AABB, covering release at ANY point, not a few sampled stops.
    var b=r.bounds;var atMin=b;atMin.center+=rail.minPosition-owner.position;
    var atMax=b;atMax.center+=rail.maxPosition-owner.position;
    atMin.Encapsulate(atMax);bounds[r]=atMin;
   }
   foreach(var a in all)
   {
    var owner=owners[a];if(owner==null)continue;
    foreach(var b in all)
    {
     if(a==b)continue;
     var lo=Vector3.Max(bounds[a].min,bounds[b].min);var hi=Vector3.Min(bounds[a].max,bounds[b].max);var depth=hi-lo;
     if(depth.x<=ContactTolerance||depth.y<=ContactTolerance||depth.z<=ContactTolerance)continue;
     var other=owners[b];if(other==owner||b.transform.IsChildOf(owner)||Intentional(owner,b))continue;
     if(other!=null&&Intentional(other,a))continue;
     string left=Path(owner),right=other==null?Path(b.transform):Path(other);
     if(string.CompareOrdinal(left,right)>0){var tmp=left;left=right;right=tmp;}
     issues.Add(left+" <> "+right);
    }
   }
   return issues.ToList();
  }
  public static List<string> ScanAllStates()
  {
   var result=new SortedSet<string>(Scan().Select(x=>"HOME | "+x));
   foreach(var line in ScanSweptRails())result.Add("RAIL_SWEEP_HOME | "+line);
   var clears=Object.FindObjectsByType<XriClearable>(FindObjectsSortMode.None);
   var loose=Object.FindObjectsByType<XriLooseProp>(FindObjectsSortMode.None);
   var saved=clears.Select(c=>c.transform).Concat(loose.Select(l=>l.transform)).Distinct().ToDictionary(t=>t,t=>(t.localPosition,t.localRotation,t.localScale));
   try
   {
    // Check each independently cleared endpoint against still-uncleared neighbours as well.
    foreach(var c in clears)
    {
     if(c.kind==ClearingKind.Slide)c.transform.position=c.name.EndsWith("IV")?c.minPosition:c.maxPosition;
     else if(c.kind==ClearingKind.Hinge)c.transform.localRotation=Quaternion.Euler(c.openEuler);
     else {c.transform.localPosition=c.openPosition;c.transform.localScale=new Vector3(1,.12f,1);}
     foreach(var line in Scan())result.Add("SINGLE "+c.name+" | "+line);
     var pose=saved[c.transform];c.transform.localPosition=pose.Item1;c.transform.localRotation=pose.Item2;c.transform.localScale=pose.Item3;
    }
    foreach(var l in loose)
    {
     l.transform.position=l.parking;l.transform.rotation=Quaternion.Euler(l.parkingEuler);
     foreach(var line in Scan())result.Add("SINGLE "+l.name+" | "+line);
     var pose=saved[l.transform];l.transform.localPosition=pose.Item1;l.transform.localRotation=pose.Item2;l.transform.localScale=pose.Item3;
    }
    foreach(var c in clears)
    {
     if(c.kind==ClearingKind.Slide)c.transform.position=c.name.EndsWith("IV")?c.minPosition:c.maxPosition;
     else if(c.kind==ClearingKind.Hinge)c.transform.localRotation=Quaternion.Euler(c.openEuler);
     else {c.transform.localPosition=c.openPosition;c.transform.localScale=new Vector3(1,.12f,1);}
    }
    foreach(var l in loose){l.transform.position=l.parking;l.transform.rotation=Quaternion.Euler(l.parkingEuler);}
    foreach(var line in Scan())result.Add("CLEARED | "+line);
    foreach(var line in ScanSweptRails())result.Add("RAIL_SWEEP_CLEARED | "+line);
   }
   finally{foreach(var e in saved){e.Key.localPosition=e.Value.Item1;e.Key.localRotation=e.Value.Item2;e.Key.localScale=e.Value.Item3;}Physics.SyncTransforms();}
   return result.ToList();
  }
  public static void Run()
  {
   EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
   var lines=ScanAllStates();
   string suffix=Environment.GetEnvironmentVariable("STAGE15_AUDIT_SUFFIX")??"before";
   File.WriteAllLines("../docs/validation/warehouse/"+(Environment.GetEnvironmentVariable("WAREHOUSE_CAPTURE_PREFIX")??"stage15-")+"overlaps-"+suffix+".txt",new[]{"Mesh renderer AABB penetration > 25mm on all axes; home, individually cleared and all-cleared endpoints; exact Z-rail swept bounds", "Issues: "+lines.Count}.Concat(lines));
   Debug.Log("STAGE15_OVERLAPS "+suffix+"="+lines.Count);
  }
 }
}

