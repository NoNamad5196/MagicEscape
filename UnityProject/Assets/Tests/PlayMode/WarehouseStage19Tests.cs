using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MagicEscape;
using MagicEscape.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

public partial class WarehouseXriTests
{
    // Warehouse has a flat continuous floor. Sweep every edge of a 10 cm flood
    // from spawn, not just the destination (which could be inside a closed bay).
    sealed class WalkArea
    {
        readonly HashSet<Vector2Int> reached = new();
        readonly CharacterController pc = Scenario.Player.GetComponent<CharacterController>();
        static Vector3 Floor(Vector2Int cell) => new Vector3(cell.x, 0, cell.y) * .1f;
        static readonly Vector2Int[] Steps = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        bool Clear(Vector3 from, Vector3 to)
        {
            var delta = to - from;
            var middle = from + pc.center + Vector3.up * .005f; // separate floor contact
            var axis = Vector3.up * (pc.height * .5f - pc.radius);
            bool Solid(Collider c) => !c.transform.IsChildOf(pc.transform)
                && !Physics.GetIgnoreLayerCollision(pc.gameObject.layer, c.gameObject.layer);
            if (Physics.OverlapCapsule(middle-axis+delta, middle+axis+delta, pc.radius,
                ~0, QueryTriggerInteraction.Ignore).Any(Solid)) return false;
            return delta.sqrMagnitude < 1e-8f || !Physics.CapsuleCastAll(middle-axis, middle+axis,
                pc.radius, delta.normalized, delta.magnitude, ~0, QueryTriggerInteraction.Ignore).Any(hit => Solid(hit.collider));
        }

        public WalkArea(Vector3 spawn)
        {
            Physics.SyncTransforms();
            var start = Vector2Int.RoundToInt(new Vector2(spawn.x,spawn.z)*10);
            Assert.True(Clear(Floor(start), Floor(start)), "Spawn blocked");
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            reached.Add(start);
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                foreach (var step in Steps)
                {
                    var next = cell + step;
                    if (Mathf.Abs(next.x)>44 || Mathf.Abs(next.y)>34 || reached.Contains(next)) continue;
                    if (!Clear(Floor(cell), Floor(next))) continue;
                    reached.Add(next);
                    queue.Enqueue(next);
                }
            }
        }

        public bool Reach(Vector3 point)
        {
            var cell = Vector2Int.RoundToInt(new Vector2(point.x,point.z)*10);
            return reached.Contains(cell) && Clear(Floor(cell), point);
        }
    }

    [UnityTest]
    public IEnumerator Stage19FrontAccess()
    {
        var spawn = Scenario.Player.transform.position;
        var area = new WalkArea(spawn);
        var failures = new List<string>();
        var west = Vector3.right;
        var east = Vector3.left;
        var south = Vector3.forward;
        var north = Vector3.back;
        Transform T(string name) => GameObject.Find(name).transform;

        IEnumerator Check(Transform target, Vector3 front, Vector3? point = null, float limit = .8f)
        {
            var aim = point ?? target.position;
            front.y = 0;
            var center = new Vector3(aim.x,0,aim.z);
            string cause = "capsule";
            foreach (int angle in new[]{0, -10, 10, -20, 20, -25, 25})
            for (int cm = Mathf.RoundToInt(limit*100); cm >= 40; cm -= 5)
            {
                var stand = center + Quaternion.Euler(0,angle,0) * front.normalized * (cm*.01f);
                if (!area.Reach(stand)) continue;
                ArtTests.View(stand, aim);
                yield return null; yield return null;
                var actual = Scenario.Player.transform.position;
                actual.y = 0;
                if (Vector3.Distance(actual,center)>limit+.001f) continue;
                if (!Driver.ray.TryGetCurrent3DRaycastHit(out var hit) || !hit.collider.transform.IsChildOf(target))
                {
                    cause = hit.collider ? hit.collider.name : "miss";
                    continue;
                }
                Debug.Log($"ACCESS {target.name}: {actual:F2} {Vector3.Distance(actual,center):F3}m {angle}deg");
                yield break;
            }
            failures.Add(target.name+" ("+cause+")");
            Debug.Log("BLOCKED "+failures.Last());
        }

        foreach (var stone in Object.FindObjectsByType<RuneStone>(FindObjectsSortMode.None))
            yield return Check(stone.transform, stone.transform.position - T("Altar").position);
        yield return Check(T("Chalkboard"), north);
        yield return Check(T("RecipeBook"), north, null, .6f);
        yield return Check(T("DoorPanel"), north);
        foreach (string roman in new[]{"I","IV"}) yield return Check(T("ClearingCrate_"+roman),west);
        yield return Check(T("PaintingIIICloth"),west,T("HangingCloth").GetComponent<Collider>().bounds.center);
        yield return Check(T("MovableBookStack"),south);
        yield return Check(T("ScaleBookStack"),east);
        yield return Check(T("ToadstoolBarrelLid"),east,T("DampBarrelCover").position);
        yield return Check(T("ChestLidHinge"),south,T("ChestLid").position);
        yield return Slide("I");
        yield return Slide("IV");
        yield return Uncover("PaintingIIICloth",new Vector3(-2.9f,0,-1.75f));
        yield return Uncover("ChestLidHinge",new Vector3(-3.1f,0,-1.38f),T("ChestLid").position);
        area = new WalkArea(spawn);
        yield return Check(T("DustPackingRoll"),south);
        foreach (string roman in new[]{"I","II","III","IV"}) yield return Check(T("Painting_"+roman),west);
        yield return Stage10Actions.ClearNew();
        yield return Scenario.Rune();
        area = new WalkArea(spawn);
        foreach (var id in PotionPuzzleLogic.DefaultIngredients)
        {
            var item = Scenario.Pickup(id);
            yield return Check(item.transform, id==ItemIds.CrystalDust || id==ItemIds.Moonpetal ? south : east,
                item.GetComponent<Collider>().bounds.center);
        }
        yield return Check(T("CauldronSocket"),north);
        Assert.True(area.Reach(new Vector3(2.65f,0,0)), "Brew viewpoint unreachable");
        Assert.True(area.Reach(new Vector3(1.71f,0,-.11f)), "Reading viewpoint unreachable");
        yield return Check(T("Inscription"),north);
        yield return Check(T("Socket_Left"),north);
        yield return Check(T("Socket_Right"),north);
        yield return Check(T("SealCore"),north);
        Assert.IsEmpty(failures, string.Join(", ",failures));
    }

    [UnityTest]
    public IEnumerator Stage19RecipeAndRoom()
    {
        var book = GameObject.Find("RecipeBook").GetComponent<InspectableObject>();
        var ward = GameObject.Find("Barrier");
        var page = GameObject.Find("OpenPictureRecipe").GetComponent<Renderer>();
        var aim = page.bounds.center;
        var stand = new Vector3(aim.x,0,aim.z-.59f);
        Assert.That(aim.y,Is.InRange(1f,1.35f));
        Assert.True(ward.activeInHierarchy && ward.GetComponent<Renderer>().enabled);
        Assert.Less(Vector3.Distance(ward.transform.position,aim),.15f);
        Assert.True(Object.FindFirstObjectByType<WarehouseDarkening>().localLights
            .Any(l=>l.name=="Guide_Recipe" && l.enabled && Vector3.Distance(aim,l.transform.position)<l.range));

        IEnumerator View(string label, Vector3 feet, Vector3 look)
        {
            ArtTests.View(feet,look);
            yield return null; yield return null;
            // Re-center from the settled controller, as for ClickAt.
            ArtTests.View(Scenario.Player.transform.position,look);
            yield return CaptureClearing("stage19-"+label);
        }
        var spawn = Scenario.Player.transform.position;
        yield return View("review-entry",spawn,new Vector3(0,1.35f,2.5f));
        yield return View("review-west",new Vector3(-1.95f,0,.5f),new Vector3(-4.3f,1,.4f));
        yield return View("review-board",new Vector3(-2.3f,0,1.25f),GameObject.Find("Chalkboard").transform.position);
        yield return View("review-south",new Vector3(-1.9f,0,-1),new Vector3(-2.5f,1,-2.9f));
        yield return View("review-east",new Vector3(1,0,-1.3f),new Vector3(3.6f,1,-1.25f));
        yield return View("review-altar",new Vector3(-.8f,0,-1.65f),new Vector3(-.8f,.72f,-.3f));
        yield return View("review-ward",stand,aim);
        yield return ClickAt(book,stand,aim,true);
        Assert.False(UIManager.Instance.IsReading);
        Assert.True(ward.activeSelf);
        yield return new WaitForSecondsRealtime(3.2f);
        yield return Runes();
        Assert.False(ward.activeSelf);
        Assert.AreEqual(PuzzleState.Active,GameManager.Instance.Progression.GetState(PuzzleId.Potion));
        yield return View("lectern-far",new Vector3(.65f,0,-1.55f),new Vector3(2.25f,1,.8f));
        var brew = new Vector3(2.65f,0,0);
        yield return View("review-turn",brew,aim);
        Assert.True(Driver.ray.TryGetCurrent3DRaycastHit(out var hit));
        Assert.AreSame(book,hit.collider.GetComponentInParent<InspectableObject>());
        yield return View("lectern-close",stand,aim);
        var cam = Camera.main;
        var offset = Scenario.Player.transform.position-aim;
        offset.y = 0;
        Assert.LessOrEqual(offset.magnitude,.601f);
        var center = cam.WorldToViewportPoint(aim);
        Assert.Less(Vector2.Distance(center,new Vector2(.5f,.5f)),.02f);
        var half = Vector3.right * page.bounds.extents.x;
        Assert.Greater(cam.WorldToViewportPoint(aim+half).x-cam.WorldToViewportPoint(aim-half).x,.32f);
        yield return ClickAt(book,stand,aim,true);
        Assert.True(UIManager.Instance.IsReading);
        var picture = GameObject.Find("PictureClue").GetComponent<UnityEngine.UI.RawImage>();
        Assert.AreSame(page.sharedMaterial.mainTexture,picture.texture);
        Assert.AreEqual("PictureRecipe",picture.texture.name);
        yield return CaptureClearing("stage19-review-picture");
        yield return Tap(UnityEngine.InputSystem.Key.E);
        Assert.False(UIManager.Instance.IsReading);
        yield return View("review-seal",new Vector3(1,0,1.45f),GameObject.Find("Inscription").transform.position);
    }
}
