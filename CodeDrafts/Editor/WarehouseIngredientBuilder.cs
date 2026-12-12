using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using MagicEscape.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Object=UnityEngine.Object;
namespace MagicEscape.EditorTools
{
 public static partial class ClassroomBuilder
 {
  public static void WarehouseIngredientsApply()
  {
   UnityEditor.SceneManagement.EditorSceneManager.OpenScene(WarehousePath);
   ConfigureWarehouseIngredients();
   if(SceneComponent<PotionPuzzle>().GetComponent<WarehouseIngredientDrop>()==null)SceneComponent<PotionPuzzle>().gameObject.AddComponent<WarehouseIngredientDrop>();
   AssetDatabase.SaveAssets();UnityEditor.SceneManagement.EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),WarehousePath);
  }
  static Material IngredientMaterial(string name,Color color,float smooth=.15f)
  {var m=ArtMaterial("WarehouseIngredient_"+name,color);m.SetFloat("_Smoothness",smooth);m.SetFloat("_SpecularHighlights",0);m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");EditorUtility.SetDirty(m);return m;}
  static Mesh IngredientMesh(string name,List<Vector3> v,List<int> t)
  {
   if(v.Any(p=>float.IsNaN(p.x)||float.IsNaN(p.y)||float.IsNaN(p.z)))throw new InvalidOperationException("Nonfinite ingredient mesh: "+name);
   var m=new Mesh{name=name};m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();
   string path="Assets/Art/Warehouse/"+name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(old==null){AssetDatabase.CreateAsset(m,path);return m;}old.Clear();old.SetVertices(v);old.SetTriangles(t,0);old.RecalculateNormals();old.RecalculateBounds();Object.DestroyImmediate(m);EditorUtility.SetDirty(old);return old;
  }
  static Mesh TurnedIngredient(string name,Vector2[] profile)
  {
   var v=new List<Vector3>();var t=new List<int>();const int n=32;
   for(int j=0;j<profile.Length;j++)for(int i=0;i<=n;i++)
   {float a=i*2*Mathf.PI/n;v.Add(new Vector3(profile[j].x*Mathf.Cos(a),profile[j].y,profile[j].x*Mathf.Sin(a)));if(j>0&&i<n){int k=j*(n+1)+i;t.AddRange(new[]{k,k+1,k-n-1,k+1,k-n,k-n-1});}}
   return IngredientMesh(name,v,t);
  }
  static GameObject IngredientPart(string name,Transform parent,Mesh mesh,Material mat,Vector3 pos,Quaternion rot)
  {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localRotation=rot;g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=mat;return g;}
  static GameObject IngredientPrimitive(string name,Transform parent,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
  {var g=GameObject.CreatePrimitive(type);g.name=name;Object.DestroyImmediate(g.GetComponent<Collider>());g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
  static Mesh LilyPetal()
  {
   var v=new List<Vector3>();var t=new List<int>();const int rows=16,cols=8;
   for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++)
   {
    float u=j/(float)rows,x=(i/(float)cols-.5f)*2;
    float width=Mathf.Pow(Mathf.Max(0,Mathf.Sin(u*Mathf.PI)),.8f)*.062f;
    v.Add(new Vector3(x*width,.08f*Mathf.Sin(u*Mathf.PI*.9f)-.04f*u*u+Mathf.Abs(x)*.018f,u*.19f));
    if(j<rows&&i<cols){int k=j*(cols+1)+i;t.AddRange(new[]{k,k+cols+1,k+1,k+1,k+cols+1,k+cols+2});}
   }
   return IngredientMesh("WarehouseLilyPetal",v,t);
  }
  // A continuous convex shell, not a leaf fan or a tessellated sheet. The outline
  // has a broad rounded toe, tucked shoulders and a narrow attachment end.
  static Mesh RoundedHornScale(string name,float inset)
  {
   var v=new List<Vector3>{new Vector3(0,.012f,0)};var t=new List<int>();
   const int segments=40;
   for(int i=0;i<segments;i++)
   {
    float a=i*2*Mathf.PI/segments;
    float z=Mathf.Cos(a)*.047f;
    float width=.033f*(.82f+.18f*Mathf.Cos(a));
    v.Add(new Vector3(Mathf.Sin(a)*width*inset,(.002f+.003f*Mathf.Cos(a))*inset,z*inset));
   }
   // Closed underside gives each shed scale thickness even when viewed edge-on.
   v.Add(new Vector3(0,-.002f,0));int bottom=v.Count-1;
   for(int i=1;i<=segments;i++){int next=i==segments?1:i+1;t.AddRange(new[]{0,i,next,bottom,next,i});}
   return IngredientMesh(name,v,t);
  }
  static void ConfigureWarehouseIngredients()
  {
   var ivory=IngredientMaterial("Ivory",new Color(.78f,.76f,.64f));
   var white=IngredientMaterial("LilyWhite",new Color(.87f,.86f,.77f),.18f);
   var green=IngredientMaterial("Leaf",new Color(.12f,.19f,.085f));
   white.SetFloat("_Cull",0);green.SetFloat("_Cull",0);EditorUtility.SetDirty(white);EditorUtility.SetDirty(green);
   var gold=IngredientMaterial("Pollen",new Color(.40f,.29f,.10f));
   var red=IngredientMaterial("Cap",new Color(.40f,.065f,.035f));
   var amber=IngredientMaterial("Scale",new Color(.49f,.205f,.065f),.32f);
   var scaleRim=IngredientMaterial("ScaleEdge",new Color(.72f,.40f,.16f),.3f);
   var glass=IngredientMaterial("Glass",new Color(.40f,.55f,.56f,.23f),.88f);
   glass.SetFloat("_Surface",1);glass.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);glass.EnableKeyword("_ALPHAPREMULTIPLY_ON");glass.SetFloat("_DstBlend",10);glass.SetFloat("_ZWrite",0);glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");glass.renderQueue=3000;EditorUtility.SetDirty(glass);
   var dust=IngredientMaterial("StarDust",new Color(.38f,.47f,.56f),.35f);
   var star=IngredientMaterial("Star",new Color(.85f,.82f,.63f),.45f);star.EnableKeyword("_EMISSION");star.SetColor("_EmissionColor",new Color(.5f,.48f,.35f));star.globalIlluminationFlags=MaterialGlobalIlluminationFlags.BakedEmissive;EditorUtility.SetDirty(star);
   Mesh petal=LilyPetal();
   var scaleMesh=RoundedHornScale("WarehouseHornScale",1f);
   var scaleInset=RoundedHornScale("WarehouseHornScaleInset",.87f);
   var jar=TurnedIngredient("WarehouseDustJar",new[]{new Vector2(0,-.19f),new Vector2(.067f,-.19f),new Vector2(.078f,-.17f),new Vector2(.078f,-.055f),new Vector2(.042f,-.02f),new Vector2(.039f,.035f),new Vector2(.050f,.04f),new Vector2(.050f,.052f),new Vector2(.036f,.052f),new Vector2(.032f,.035f),new Vector2(.034f,-.02f),new Vector2(.068f,-.06f),new Vector2(.067f,-.17f),new Vector2(0,-.18f)});
   var cap=TurnedIngredient("WarehouseToadstoolCap",new[]{new Vector2(0,.067f),new Vector2(.025f,.067f),new Vector2(.08f,.055f),new Vector2(.13f,.018f),new Vector2(.14f,.004f),new Vector2(.125f,-.004f),new Vector2(.065f,.005f),new Vector2(0,.018f)});
   for(int index=0;index<4;index++)
   {
    var item=Item(ItemKeys[index]);var root=item.transform;
    // Remove the old flattened toy and its embers; no legacy silhouette remains in held copies.
    foreach(var child in root.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);
    root.SetParent(null,true);root.localScale=Vector3.one;root.rotation=Quaternion.identity;
    foreach(var r in root.GetComponents<Renderer>())r.enabled=false;
    var model=new GameObject("WarehouseIngredientModel").transform;model.SetParent(root,false);
    if(index==0)
    {
     IngredientPrimitive("LilyStem",model,PrimitiveType.Cylinder,new Vector3(0,.09f,0),new Vector3(.012f,.18f,.012f),green);
     for(int i=0;i<6;i++)IngredientPart("LilyPetal_"+i,model,petal,white,new Vector3(0,.29f,0),Quaternion.Euler(i%2==0?0:-12,i*60,0));
     for(int i=0;i<3;i++)
     {
      var leaf=IngredientPart("LilyLeaf_"+i,model,petal,green,new Vector3(0,.055f+i*.045f,0),Quaternion.Euler(-24,35+i*137,0));leaf.transform.localScale=new Vector3(.70f,.5f,1.05f);
     }
     for(int i=0;i<6;i++){float a=i*Mathf.PI/3;var p=new Vector3(Mathf.Cos(a)*.028f,.335f,Mathf.Sin(a)*.028f);IngredientPrimitive("Stamen",model,PrimitiveType.Cylinder,p-Vector3.up*.018f,new Vector3(.0025f,.027f,.0025f),ivory);IngredientPrimitive("PollenAnther",model,PrimitiveType.Sphere,p+Vector3.up*.01f,new Vector3(.009f,.017f,.006f),gold);}
    }
    else if(index==1)
    {
     for(int j=0;j<4;j++)
     {
      var plate=new GameObject("ShedScale_"+j).transform;plate.SetParent(model,false);
      plate.localPosition=new Vector3((j%2-.5f)*.045f,-.065f+j*.009f,(j/2-.5f)*.042f);
      plate.localRotation=Quaternion.Euler(-8+j*4,-22+j*24,4-j*3);
      IngredientPart("BrightHornRim",plate,scaleMesh,scaleRim,Vector3.zero,Quaternion.identity);
      IngredientPart("ConvexAmberFace",plate,scaleInset,amber,Vector3.up*.0018f,Quaternion.identity);
     }
    }
    else if(index==2)
    {
     IngredientPart("GlassJar",model,jar,glass,Vector3.zero,Quaternion.identity);
     IngredientPrimitive("Cork",model,PrimitiveType.Cylinder,new Vector3(0,.045f,0),new Vector3(.068f,.014f,.068f),gold);
     IngredientPrimitive("DustMound",model,PrimitiveType.Sphere,new Vector3(0,-.143f,0),new Vector3(.126f,.073f,.125f),dust);
     for(int i=0;i<28;i++)
     {float a=i*2.39996f,r=.016f+.043f*((i*7)%19)/19f;var p=new Vector3(Mathf.Cos(a)*r,-.114f+(i%5)*.015f,Mathf.Sin(a)*r);var s=IngredientPrimitive("StarGrain",model,PrimitiveType.Cube,p,new Vector3(.008f,.008f,.008f),star);s.transform.localRotation=Quaternion.Euler(i*31,i*47,45);}
     for(int i=0;i<5;i++)
     {var p=new Vector3((i-2)*.020f,-.10f+(i%3)*.027f,-.062f);var s=IngredientPrimitive("StarSpark",model,PrimitiveType.Cube,p,new Vector3(.004f,.027f,.004f),star);IngredientPrimitive("StarCross",model,PrimitiveType.Cube,p,new Vector3(.022f,.004f,.004f),star);}
    }
    else
    {
     IngredientPrimitive("MushroomStem",model,PrimitiveType.Cylinder,new Vector3(0,-.025f,0),new Vector3(.045f,.048f,.045f),ivory);
     IngredientPart("RedSpottedCap",model,cap,red,new Vector3(0,.008f,0),Quaternion.identity);
     for(int i=0;i<15;i++)
     {float a=i*2.39996f,r=.025f+.09f*(i%5)/5f;float y=.075f-.048f*(r/.13f)*(r/.13f);IngredientPrimitive("IvoryWart",model,PrimitiveType.Sphere,new Vector3(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r),new Vector3(.017f+(i%3)*.004f,.008f,.014f),ivory);}
    }
    // Keep item origins (especially the window flower) fixed. Every presentation
    // clones this scaled model; never resize only the world pickup or held mesh.
    if(index==0)model.localScale=Vector3.one*.55f;
    if(index==3)model.localScale=Vector3.one*.45f;
    // Tight, shared desktop/VR grab volume authored from all visible model parts.
    var rs=model.GetComponentsInChildren<Renderer>();var bounds=rs[0].bounds;foreach(var r in rs)bounds.Encapsulate(r.bounds);
    foreach(var c in root.GetComponents<Collider>())Object.DestroyImmediate(c);
    var box=root.gameObject.AddComponent<BoxCollider>();box.center=root.InverseTransformPoint(bounds.center);box.size=bounds.size+Vector3.one*.012f;
    var grab=root.GetComponent<XRGrabInteractable>();grab.colliders.Clear();grab.colliders.Add(box);
    foreach(var t in root.GetComponentsInChildren<Transform>())t.gameObject.isStatic=false;
    // Warehouse-only catalog: do not alter historical Classroom data/icons.
    string dataPath="Assets/Data/Warehouse_"+item.ItemId+".asset";var data=AssetDatabase.LoadAssetAtPath<ItemData>(dataPath);
    if(data==null){data=Object.Instantiate(item.Item);AssetDatabase.CreateAsset(data,dataPath);}else if(data!=item.Item)EditorUtility.CopySerialized(item.Item,data);
    data.icon=BakeWarehouseIngredientIcon(model,item.ItemId);EditorUtility.SetDirty(data);Set(item,"item",data);
   }
   // Preserve the original icon bake above, then restore premultiplied glass for the scene.
   glass.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.One);EditorUtility.SetDirty(glass);
   var catalog=ItemKeys.Select(id=>Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None).First(p=>p.ItemId==id).Item).ToArray();
   Set(SceneComponent<InventoryManager>(),"itemCatalog",catalog.Append(NotebookData()).ToArray());
  }
  static Sprite BakeWarehouseIngredientIcon(Transform model,string id)
  {
   string path="Assets/Art/Warehouse/Icon_"+id+".png";
   var copy=Object.Instantiate(model.gameObject);copy.transform.position+=new Vector3(100,100,100);foreach(var t in copy.GetComponentsInChildren<Transform>())t.gameObject.layer=30;
   var cam=new GameObject("WarehouseIconCamera").AddComponent<Camera>();cam.enabled=false;cam.orthographic=true;cam.orthographicSize=.25f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.clear;cam.cullingMask=1<<30;
   var cr=copy.GetComponentsInChildren<Renderer>();var cb=cr[0].bounds;foreach(var r in cr)cb.Encapsulate(r.bounds);var centre=cb.center;cam.nearClipPlane=.01f;cam.farClipPlane=10;cam.aspect=1;cam.transform.position=centre+new Vector3(.7f,.6f,-1);cam.transform.LookAt(centre);
   var key=new GameObject("WarehouseIconKey").AddComponent<Light>();key.type=LightType.Directional;key.intensity=2.2f;key.transform.rotation=Quaternion.Euler(35,-35,0);key.cullingMask=1<<30;
   var rt=RenderTexture.GetTemporary(256,256,24,RenderTextureFormat.ARGB32);var previous=RenderTexture.active;bool fog=RenderSettings.fog;RenderSettings.fog=false;
   try{cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(256,256,TextureFormat.RGBA32,false);tex.ReadPixels(new Rect(0,0,256,256),0,0);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);}
   finally{RenderTexture.active=previous;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);RenderSettings.fog=fog;Object.DestroyImmediate(copy);Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(key.gameObject);}
   AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Sprite;imp.alphaIsTransparency=true;imp.mipmapEnabled=false;imp.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
  }
 }
}
