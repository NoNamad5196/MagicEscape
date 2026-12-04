using System.Collections;
using MagicEscape;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public class WarehouseStage14VisualTests
{
 [UnityTest] public IEnumerator CaptureActualDesktopAltarAtCloseAndTwoMetres()
 {
  yield return SceneManager.LoadSceneAsync("Warehouse");yield return null;
  Object.FindFirstObjectByType<RigSelector>().Apply(false);
  GameManager.Instance.StartGame();GameManager.Instance.SkipPresentation();yield return null;yield return null;
  var altar=Object.FindFirstObjectByType<RunePuzzle>().transform;
  var controller=Scenario.Player.GetComponent<PlayerController>();controller.enabled=false;
  ArtTests.View(altar.position+new Vector3(0,0,-1.05f),altar.position+Vector3.up*.72f);
  yield return WarehouseDarkeningTests.Capture("stage14-altar");
  ArtTests.View(altar.position+new Vector3(0,0,-1.75f),altar.position+Vector3.up*.72f);
  Assert.That(Vector3.Distance(Camera.main.transform.position,altar.position+Vector3.up*.72f),Is.InRange(1.75f,2f));
  yield return WarehouseDarkeningTests.Capture("stage14-altar-two-metres");
  controller.enabled=true;
 }
}
