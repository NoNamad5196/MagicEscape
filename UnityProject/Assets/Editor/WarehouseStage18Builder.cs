using System.Linq;
using MagicEscape.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MagicEscape.EditorTools
{
    public static partial class ClassroomBuilder
    {
        // Same changes as the full build, without renumbering the existing scene.
        public static void WarehouseStage18Apply()
        {
            var scene = EditorSceneManager.OpenScene(WarehousePath);
            ConfigureWarehouseTypography();
            var catalog = ItemKeys.Select(id => Object.FindObjectsByType<ItemPickup>(FindObjectsInactive.Include,
                FindObjectsSortMode.None).First(p => p.ItemId == id).Item);
            Set(SceneComponent<InventoryManager>(), "itemCatalog", catalog.Append(NotebookData()).ToArray());
            ConfigureStage18();
            EditorSceneManager.SaveScene(scene);
            WriteWarehouseManifest();
            AssetDatabase.SaveAssets();
        }

        static ItemData NotebookData()
        {
            const string path = "Assets/Data/Warehouse_practice_notebook.asset";
            var data = AssetDatabase.LoadAssetAtPath<ItemData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<ItemData>();
                AssetDatabase.CreateAsset(data, path);
            }
            data.itemId = ItemIds.Notebook;
            data.displayName = "실습 수첩";
            var model = new GameObject("NotebookIcon").transform;
            void Part(string mat, Vector3 pos, Vector3 size, float angle = 0)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Settings/Art_WarehouseIngredient_" + mat + ".mat");
                var part = IngredientPrimitive(mat, model, PrimitiveType.Cube, pos, size, material);
                part.transform.localRotation = Quaternion.Euler(0, 0, angle);
            }
            try
            {
                Part("Ivory", Vector3.zero, new Vector3(.21f,.29f,.046f));
                foreach (float z in new[]{-.029f,.029f})
                    Part("Leaf", new Vector3(0,0,z), new Vector3(.23f,.31f,.012f));
                Part("Scale", new Vector3(-.104f,0,0), new Vector3(.033f,.31f,.073f));
                foreach (float y in new[]{-.104f,.104f})
                    Part("Pollen", new Vector3(-.104f,y,0), new Vector3(.036f,.012f,.077f));
                Part("Pollen", new Vector3(.01f,0,-.036f), new Vector3(.093f,.093f,.004f),45);
                Part("Leaf", new Vector3(.01f,0,-.039f), new Vector3(.072f,.072f,.004f),45);
                Part("Ivory", new Vector3(.01f,0,-.042f), new Vector3(.036f,.036f,.004f),45);
                Part("Scale", new Vector3(.06f,-.151f,0), new Vector3(.032f,.07f,.006f));
                model.rotation = Quaternion.Euler(12,-16,-12);
                data.icon = BakeWarehouseIngredientIcon(model, data.itemId);
            }
            finally { Object.DestroyImmediate(model.gameObject); }
            EditorUtility.SetDirty(data);
            return data;
        }

        static void ConfigureStage18()
        {
            // Face the whole shell toward the aisle (+Z), keeping its back and hinge together.
            Find("IngredientChest").transform.rotation = Quaternion.Euler(0,180,0);
            // Lift the top 22 cm of the front with the cover so the rim cannot hide the jar.
            var front = Find("ChestFront").transform;
            front.localPosition = new Vector3(0,.22f,-.315f);
            front.localScale = new Vector3(.91f,.28f,.07f);
            var hinge = Find("ChestLidHinge").GetComponent<XriClearable>();
            hinge.transform.Find("ChestLid").localPosition = new Vector3(0,0,-.315f);
            if (hinge.transform.Find("ChestLidApron") == null)
            {
                var apron = Box("ChestLidApron", hinge.transform, new Vector3(0,-.14f,-.63f), new Vector3(.91f,.22f,.07f));
                apron.GetComponent<Renderer>().sharedMaterial = front.GetComponent<Renderer>().sharedMaterial;
                hinge.colliders.Add(apron.GetComponent<Collider>());
            }
            hinge.transform.Find("ChestLidApron").gameObject.isStatic = false;
            var body = Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Single(t => t.name == "ReadBody");
            body.rectTransform.sizeDelta = new Vector2(1350,400);

            AudioClip Soft(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Art/Warehouse/Soft" + name + ".wav");
            var audio = new SerializedObject(SceneComponent<AudioManager>());
            var clips = audio.FindProperty("clips");
            for (int i = 0; i < clips.arraySize; i++)
            {
                var entry = clips.GetArrayElementAtIndex(i);
                var id = (SfxId)entry.FindPropertyRelative("id").intValue;
                string sound = id switch
                {
                    SfxId.Interact or SfxId.UiClick => "Timber",
                    SfxId.Pickup or SfxId.CauldronAccept or SfxId.PotionSolved => "Glass",
                    SfxId.RunePress or SfxId.SocketPlace or SfxId.RuneSolved => "Stone",
                    _ => null
                };
                if (sound == null) continue;
                entry.FindPropertyRelative("clip").objectReferenceValue = Soft(sound);
                entry.FindPropertyRelative("volume").floatValue = id == SfxId.UiClick ? .12f : .2f;
            }
            audio.ApplyModifiedPropertiesWithoutUndo();
            foreach (var feedback in Object.FindObjectsByType<ClearingFeedback>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var clear = feedback.GetComponent<XriClearable>();
                bool fabric = (clear != null && clear.kind == ClearingKind.Cloth) || feedback.name == "DustPackingRoll";
                feedback.softImpact = Soft(fabric ? "Linen" : "Timber");
                feedback.softDrag = fabric ? Soft("Linen") : null;
            }
        }
    }
}
