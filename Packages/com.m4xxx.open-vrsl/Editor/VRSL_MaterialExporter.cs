#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VRSL.EditorScripts
{
    public class VRSL_MaterialExporter : Editor
    {
        const string UndoName = "Generate Unique VRSL Materials";

        [MenuItem("VRSL/Utilities/Generate Unique VRSL Materials", priority = 251)]
        public static void GenerateUniqueVRSLMaterials()
        {
            string folderPath = EditorUtility.OpenFolderPanel("Select Folder To Save Materials In", "Assets", "");
            if(string.IsNullOrEmpty(folderPath)){return;} //Cancelled
            if(folderPath != Application.dataPath && !folderPath.StartsWith(Application.dataPath + "/"))
            {
                Debug.LogError("VRSL Material Exporter: Please select a folder inside the Assets folder of this project.");
                return;
            }
            GenerateUniqueVRSLMaterials("Assets" + folderPath.Substring(Application.dataPath.Length));
        }

        /// <summary>Copies all VRSL materials of the open scene to a new folder and uses the copies in the scene.</summary>
        public static void GenerateUniqueVRSLMaterials(string folderPath)
        {
            string sceneName = SceneManager.GetActiveScene().name;
            Renderer[] renderers = FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            List<Material> originals = renderers.SelectMany(r => r.sharedMaterials)
                .Where(m => m != null && m.name.StartsWith("VRSL")).Distinct().ToList();
            if(originals.Count == 0)
            {
                Debug.LogWarning("VRSL Material Exporter: No VRSL materials found in this scene.");
                return;
            }

            //Make copies of materials and save them to folder
            string newFolder = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder(folderPath, "VRSLMaterials-" + sceneName));
            Dictionary<Material, Material> copies = new Dictionary<Material, Material>();
            foreach(Material original in originals)
            {
                Material copy = new Material(original);
                AssetDatabase.CreateAsset(copy, AssetDatabase.GenerateUniqueAssetPath(newFolder + "/" + sceneName + "-" + original.name + ".mat"));
                copies[original] = copy;
            }

            //Apply new materials to objects.
            foreach(Renderer rend in renderers)
            {
                Material[] materials = rend.sharedMaterials;
                if(!Replace(materials, copies)){continue;}
                Undo.RecordObject(rend, UndoName);
                rend.sharedMaterials = materials;
                PrefabUtility.RecordPrefabInstancePropertyModifications(rend);
            }

            VRSL_LocalUIControlPanel controlPanel = FindFirstObjectByType<VRSL_LocalUIControlPanel>(FindObjectsInactive.Include);
            if(controlPanel != null)
            {
                Undo.RecordObject(controlPanel, UndoName);
                Replace(controlPanel.laserMaterials, copies);
                Replace(controlPanel.fixtureMaterials, copies);
                Replace(controlPanel.discoBallMaterials, copies);
                Replace(controlPanel.projectionMaterials, copies);
                Replace(controlPanel.volumetricMaterials, copies);
                PrefabUtility.RecordPrefabInstancePropertyModifications(controlPanel);
            }
        }

        static bool Replace(Material[] materials, Dictionary<Material, Material> copies)
        {
            bool changed = false;
            for(int i = 0; materials != null && i < materials.Length; i++)
            {
                if(materials[i] != null && copies.TryGetValue(materials[i], out Material copy))
                {
                    materials[i] = copy;
                    changed = true;
                }
            }
            return changed;
        }
    }
}
#endif
