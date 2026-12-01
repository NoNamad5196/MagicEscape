using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
namespace MagicEscape.EditorTools
{
 public static partial class ClassroomBuilder
 {
  public static void WarehouseStage13Audit()
  {
   EditorSceneManager.OpenScene(WarehousePath);
   foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
    if(r.name.Contains("Inscription")||r.name.Contains("Pedestal")||r.bounds.center.z>2.3f&&r.bounds.center.x>1.3f&&r.bounds.center.x<2.9f)
     Debug.Log("SURFACE "+Hierarchy(r.transform)+" | "+r.bounds+" | "+string.Join(",",r.sharedMaterials.Select(m=>m==null?"null":m.name)));
   File.WriteAllLines("../Builds/stage13-colliders-before.txt",ColliderContract());
  }
  static string[] ColliderContract() => Object.FindObjectsByType<Collider>(FindObjectsInactive.Include,FindObjectsSortMode.None)
   .Select(c=>Hierarchy(c.transform)+"|"+c.GetType().Name+"|"+EditorJsonUtility.ToJson(c)+"|"+c.transform.position.ToString("F4")+"|"+c.transform.lossyScale.ToString("F4")).OrderBy(s=>s).ToArray();
  static Texture2D WovenLinen()
  {
   // Tiny warp/weft contrast only; no low-frequency cellular noise resembling a sponge.
   const string path="Assets/Art/Warehouse/WovenLinen.png";
   var texture=new Texture2D(256,256,TextureFormat.RGB24,false);
   var pixels=new Color[256*256];
   for(int y=0;y<256;y++)for(int x=0;x<256;x++)
   {
    float warp=Mathf.Cos(x*Mathf.PI/2),weft=Mathf.Cos(y*Mathf.PI/2);
    float thread=.93f+.025f*warp+.025f*weft+.012f*warp*weft;
    pixels[y*256+x]=new Color(thread,thread*.975f,thread*.91f);
   }
   texture.SetPixels(pixels);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);
   AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
   return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
  }
  static void ConfigureWarehouseStage13()
  {
   foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(t=>t.name.StartsWith("ArtB_Tablet")||t.name=="SealLinenRunner"||t.name.StartsWith("ArtB_SealRunner")).ToArray())Object.DestroyImmediate(t.gameObject);
   var stone=WarehouseStone();var mesh=Object.Instantiate(WarehouseBevelMesh());mesh.name="Worn upright tablet";
   var rotation=Quaternion.Euler(90,0,0);mesh.vertices=mesh.vertices.Select(v=>rotation*v).ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();
   const string path="Assets/Art/Warehouse/UprightTablet.asset";
   var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(existing==null){AssetDatabase.CreateAsset(mesh,path);existing=mesh;}else{EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);}
   // The visible surface is the child surround, not the invisible Inscription parent/slab.
   var tablet=Find("ArtB_InscriptionStoneSurround");tablet.GetComponent<MeshFilter>().sharedMesh=existing;
   tablet.GetComponent<Renderer>().sharedMaterial=stone;
   var b=tablet.GetComponent<Renderer>().bounds;
   var rim=ArtMaterial("WarehouseTabletRim",new Color(.16f,.19f,.18f));rim.SetFloat("_Smoothness",.08f);EditorUtility.SetDirty(rim);
   foreach(int side in new[]{-1,1})
   {
    WorldVisual("TabletBorderHorizontal",tablet.transform,new Vector3(b.center.x,b.center.y+side*(b.extents.y-.045f),b.min.z-.002f),new Vector3(b.size.x-.11f,.018f,.012f),rim);
    WorldVisual("TabletBorderVertical",tablet.transform,new Vector3(b.center.x+side*(b.extents.x-.048f),b.center.y,b.min.z-.002f),new Vector3(.018f,b.size.y-.11f,.012f),rim);
   }
   // Short uneven chisel scars interrupt the rim, avoiding a machined rectangular plate.
   for(int i=0;i<7;i++)
   {
    float x=b.min.x+.13f+(b.size.x-.26f)*i/6;
    var scar=WorldVisual("TabletEdgeWear",tablet.transform,new Vector3(x,b.max.y-.025f-(i%3)*.006f,b.min.z-.003f),new Vector3(.021f+(i%2)*.012f,.007f,.004f),stone);
    scar.transform.Rotate(0,0,i%2==0?19:-13);
   }
   var texture=WovenLinen();var linen=ArtMaterial("WarehouseWovenCloth",new Color(.43f,.40f,.29f));
   linen.mainTexture=texture;linen.mainTextureScale=new Vector2(3,3);linen.SetFloat("_Smoothness",.025f);linen.SetFloat("_Cull",0);EditorUtility.SetDirty(linen);
   foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
    if(r.name=="FoldedLinen"||r.name=="ClothTopReturn"||r.name.StartsWith("PackingLinen_"))r.sharedMaterial=linen;
   // A real hanging runner: gravity-aligned broad folds, top return and a stitched hem.
   // The old yellow-looking surface was actually noisy stone; retain that solid support below.
   var support=Find("Pedestal");var pb=support.GetComponent<Renderer>().bounds;
   var vertices=new System.Collections.Generic.List<Vector3>();var uvs=new System.Collections.Generic.List<Vector2>();var triangles=new System.Collections.Generic.List<int>();
   const int columns=48,rows=14;
   for(int y=0;y<=rows;y++)for(int x=0;x<=columns;x++)
   {
    float u=x/(float)columns,v=y/(float)rows;
    float fold=Mathf.Sin(u*31+.4f)*.025f+Mathf.Sin(u*57)*.006f;
    vertices.Add(new Vector3(pb.min.x+.09f+u*(pb.size.x-.18f),pb.max.y+.008f-v*(pb.size.y-.07f),pb.min.z-.050f-fold*v));
    uvs.Add(new Vector2(u,v));
    if(x<columns&&y<rows){int k=y*(columns+1)+x;triangles.AddRange(new[]{k,k+1,k+columns+1,k+1,k+columns+2,k+columns+1});}
   }
   var drape=new Mesh{name="Gravity folded linen runner"};drape.SetVertices(vertices);drape.SetUVs(0,uvs);drape.SetTriangles(triangles,0);drape.RecalculateNormals();drape.RecalculateBounds();
   const string drapePath="Assets/Art/Warehouse/SealRunner.asset";var oldDrape=AssetDatabase.LoadAssetAtPath<Mesh>(drapePath);
   if(oldDrape==null){AssetDatabase.CreateAsset(drape,drapePath);oldDrape=drape;}else{EditorUtility.CopySerialized(drape,oldDrape);Object.DestroyImmediate(drape);}
   var cloth=new GameObject("SealLinenRunner");cloth.AddComponent<MeshFilter>().sharedMesh=oldDrape;cloth.AddComponent<MeshRenderer>().sharedMaterial=linen;cloth.transform.SetParent(support.transform,true);
   WorldVisual("SealRunnerTop",support.transform,new Vector3(pb.center.x,pb.max.y+.006f,pb.center.z),new Vector3(pb.size.x-.18f,.008f,pb.size.z+.015f),linen);
   var hem=ArtMaterial("WarehouseLinenHem",new Color(.32f,.31f,.24f));
   WorldVisual("SealRunnerHem",support.transform,new Vector3(pb.center.x,pb.min.y+.082f,pb.min.z-.039f),new Vector3(pb.size.x-.18f,.012f,.008f),hem);
   // Keep only one heraldic banner and its rod; no puzzle content or colliders are removed.
   Find("ArtB_C_AcademyBanner_-1").GetComponent<Renderer>().enabled=false;
   Find("ArtB_C_BannerRod_-1").GetComponent<Renderer>().enabled=false;
  }
  public static void WarehouseStage13Apply()
  {
   EditorSceneManager.OpenScene(WarehousePath);
   var before=ColliderContract();ConfigureWarehouseStage13();
   if(!before.SequenceEqual(ColliderContract()))throw new System.InvalidOperationException("Stage13 changed collision contract");
   EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),WarehousePath);AssetDatabase.SaveAssets();
   Debug.Log("STAGE13: collider contract unchanged ("+before.Length+")");
  }
 }
}
