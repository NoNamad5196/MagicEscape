using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MagicEscape.EditorTools
{
    public static partial class ClassroomBuilder
    {
        public static void WarehouseStage19Apply()
        {
            var scene = EditorSceneManager.OpenScene(WarehousePath);
            ConfigureStage19();
            EditorSceneManager.SaveScene(scene);
            WriteWarehouseManifest();
        }

        static void ConfigureStage19()
        {
            // Classroom art, hit target, picture and ward originally have separate parents.
            // Group at the foot before undoing the room's child-sized scaling.
            if (!Find("RecipeLectern"))
            {
                var root = new GameObject("RecipeLectern").transform;
                var book = Find("RecipeBook").transform;
                root.position = new Vector3(book.position.x,0,book.position.z);
                foreach (string part in new[]{"ArtB_Fit_BookStand","RecipeBook","OpenPictureRecipe","Barrier"})
                    Find(part).transform.SetParent(root,true);
                var page = Find("OpenPictureRecipe").transform;
                page.position = Vector3.up * (Find("Book_5").GetComponent<Renderer>().bounds.max.y + .002f)
                    + root.position;
                root.localScale = Vector3.one * 1.45f;
                root.position = new Vector3(1.71f,0,.48f);
                var support = root.gameObject.AddComponent<BoxCollider>();
                support.center = Vector3.up*.35f;
                support.size = new Vector3(.42f,.70f,.28f);
                root.gameObject.AddComponent<HandlingProfile>();

                var dark = SceneComponent<WarehouseDarkening>();
                var light = new GameObject("Guide_Recipe").AddComponent<Light>();
                light.transform.SetParent(root,true);
                light.transform.position = page.position + new Vector3(0,.78f,-.12f);
                light.color = dark.profile.localColor;
                light.range = 1.45f;
                light.intensity = .18f;
                dark.localLights = dark.localLights.Append(light).ToArray();
            }

            // Leave a capsule-wide lane behind the unchanged reward crate.
            var seal = SceneComponent<SealPuzzle>().transform;
            var shift = Vector3.forward * (3.06f - seal.position.z);
            var presentation = SceneComponent<RoomPresentation>();
            foreach (var t in new[]{seal, SceneComponent<VisualClues>().socketElements.transform,
                presentation.sealSignal.transform, presentation.coreShards.transform, Find("Guide_Inscription").transform})
                t.position += shift;

            // Keep the board accessible regardless of both west-wall slider positions.
            var board = Find("Chalkboard").transform;
            if (board.position.z < 0)
            {
                var mount = new GameObject("ChalkMount").transform;
                mount.position = board.position;
                board.SetParent(mount,true);
                Find("ChalkSequence").transform.SetParent(mount,true);
                Find("ArtC_Chalkboard").transform.SetParent(mount,true);
                var label = Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                    .Single(t=>t.name=="ChalkboardLabel").transform;
                label.position = new Vector3(label.position.x,board.position.y,label.position.z);
                label.SetParent(mount,true);
                mount.SetPositionAndRotation(new Vector3(-2.45f,1.87f,3.38f), Quaternion.Euler(0,90,0));
            }
        }
    }
}
