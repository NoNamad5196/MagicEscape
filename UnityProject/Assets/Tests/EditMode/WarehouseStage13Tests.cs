using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public class WarehouseStage13Tests
{
 [Test] public void VisibleTabletHasDressedMeshAndLinenIsWovenNotCellular()
 {
  EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
  var tablet=GameObject.Find("ArtB_InscriptionStoneSurround");
  Assert.AreEqual("Assets/Art/Warehouse/UprightTablet.asset",AssetDatabase.GetAssetPath(tablet.GetComponent<MeshFilter>().sharedMesh));
  Assert.Greater(tablet.GetComponentsInChildren<Renderer>().Length,10);
  var runner=GameObject.Find("SealLinenRunner");Assert.IsNull(runner.GetComponent<Collider>());
  Assert.Greater(runner.GetComponent<MeshFilter>().sharedMesh.vertexCount,500);
  Assert.AreEqual("Assets/Art/Warehouse/WovenLinen.png",AssetDatabase.GetAssetPath(runner.GetComponent<Renderer>().sharedMaterial.mainTexture));
  Assert.False(GameObject.Find("ArtB_C_AcademyBanner_-1").GetComponent<Renderer>().enabled);
  Assert.True(GameObject.Find("ArtB_C_AcademyBanner_1").GetComponent<Renderer>().enabled);
 }
}
