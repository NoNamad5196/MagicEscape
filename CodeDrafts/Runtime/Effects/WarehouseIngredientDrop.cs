using System.Collections;
using System.Linq;
using UnityEngine;
namespace MagicEscape
{
 // Warehouse presentation only. Both inventory/E and physical XRI insertion use this same model.
 public sealed class WarehouseIngredientDrop : MonoBehaviour
 {
  public void Present(string id)
  {
   var pickup=Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(p=>p.ItemId==id);
   var source=pickup==null?null:pickup.transform.Find("WarehouseIngredientModel");
   if(source!=null)StartCoroutine(Drop(source));
  }
  IEnumerator Drop(Transform source)
  {
   var visual=Instantiate(source.gameObject);visual.name="Ingredient falling into cauldron";
   var renderers=visual.GetComponentsInChildren<Renderer>();var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);
   var offset=visual.transform.position-b.center;
   Vector3 end=transform.position+Vector3.up*.67f,start=end+Vector3.up*.63f;
   for(float t=0;t<1;t+=Time.deltaTime/ .65f){visual.transform.position=Vector3.Lerp(start,end,t*t)+offset;yield return null;}
   Destroy(visual);
  }
 }
}
