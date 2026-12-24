using UnityEngine;
using UnityEngine.UI;
using System.Threading;
using VRSL;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine.UIElements;
using System.IO;

#if UDONSHARP
using UdonSharpEditor;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;
#endif

#endif


#if UNITY_EDITOR && !COMPILER_UDONSHARP
namespace VRSL.EditorScripts
{
public partial class VRSL_ManagerWindow
{
    static void MassApplyFineChannels(bool state)
    {
        for(int i = 0; i < universes.Length; i++)
        {
            if(universes[i] == null)
            {
                continue;
            }
            foreach(DMXListItem fixture in universes[i])
            {
                if(fixture == null)
                {
                    continue;
                }
                if(fixture.light == null)
                {
                    continue;
                }
                fixture.P_enableFineChannels = state;
            }
        }
    }

    static void MassApplyPTRange(bool isPan)
    {
        for(int i = 0; i < universes.Length; i++)
        {
            if(universes[i] == null)
            {
                continue;
            }
            foreach(DMXListItem fixture in universes[i])
            {
                if(fixture == null)
                {
                    continue;
                }
                if(fixture.light == null)
                {
                    continue;
                }
                if(isPan)
                {
                    fixture.P_maxMinPan = panRangeOff;
                }
                else
                {
                    fixture.P_maxMinTilt = tiltRangeOff;
                }

            }
        }

    }
    static void MassApplyExtendedUniverseStatus()
    {
        if(panel == null)
        {
            Debug.Log("Panel not found!");
            return;
        }
        for(int i = 0; i < universes.Length; i++)
        {
            if(universes[i] == null)
            {
                continue;
            }
            foreach(DMXListItem fixture in universes[i])
            {
                if(fixture == null)
                {
                    continue;
                }
                if(fixture.light == null)
                {
                    continue;
                }
                if(fixture.P_nineUniverseMode != last9UniverseStatus)
                {
                    fixture.P_nineUniverseMode = last9UniverseStatus;
                }
            }
        }
        Debug.Log("Finished Updating Extended Universe Status!");
    }
    static void MassHideShowProjections()
    {
        if(panel == null)
        {
            Debug.Log("Panel not found!");
            return;
        }
        if(panel.isUsingDMX)
        {
            for(int i = 0; i < universes.Length; i++)
            {
                if(universes[i] == null)
                {
                    continue;
                }
                foreach(DMXListItem fixture in universes[i])
                {
                    if(fixture == null)
                    {
                        continue;
                    }
                    if(fixture.light == null)
                    {
                        continue;
                    }
                    foreach(MeshRenderer rend in fixture.light.objRenderers)
                    {
                        if(rend == null){continue;}
                        if(rend.gameObject.name.Contains("Projection"))
                        {
                            if(rend.gameObject.name.Contains("Fixture"))
                            {
                                continue;
                            }
                            rend.gameObject.SetActive(lastDepthLightRequirement);
                            continue;
                        }
                        if(rend.gameObject.name.Contains("Disco"))
                        {
                            rend.gameObject.SetActive(lastDepthLightRequirement);
                            continue;                        
                        }
                    }
                }
            }
        }
        if(panel.isUsingAudioLink)
        {
            foreach(AudioLinkListItem fixture in audioLinkLights)
            {
                if(!fixture.isLaser)
                {
                    if(fixture.light!=null)
                    {
                        foreach(MeshRenderer rend in fixture.light.objRenderers)
                        {
                            if(rend == null){continue;}
                            if(rend.gameObject.name.Contains("Projection"))
                            {
                                if(rend.gameObject.name.Contains("Fixture"))
                                {
                                    continue;
                                }
                                rend.gameObject.SetActive(lastDepthLightRequirement);
                                continue;
                            }
                            if(rend.gameObject.name.Contains("Disco"))
                            {
                                rend.gameObject.SetActive(lastDepthLightRequirement);
                                continue;                        
                            }
                        }
                    }
                }
            }
        }
        if(hasDepthLight && depthLight != null)
        {
            depthLight.gameObject.SetActive(lastDepthLightRequirement);
        }
    }
    public class FixturePrefabID
    {
        public int prefabID;
        public List<DMXListItem> fixtures = new List<DMXListItem>();
        public FixturePrefabID(int p_ID)
        {
            prefabID = p_ID;
        }
        public void AssignIDs()
        {
            int id = 0;
            foreach(DMXListItem fixture in fixtures)
            {
                if(fixture == null)
                {
                    continue;
                }
                if(fixture.light == null)
                {
                    continue;
                }
                fixture.P_fixtureID = prefabID + id;
                id++;
            }
        }
    }

    static void SetVolumetricMeshes(Mesh spotMesh, Mesh washMesh, Mesh audioSpotMesh, Mesh audioWashMesh)
    {
        if(settings != null)
        {
            for(int i = 0; i < universes.Length; i++)
            {
                if(universes[i] == null)
                {
                    continue;
                }
                foreach(DMXListItem fixture in universes[i])
                {
                    if(fixture == null)
                    {
                        continue;
                    }
                    if(fixture.light == null)
                    {
                        continue;
                    }
                    foreach(MeshRenderer rend in fixture.light.objRenderers)
                    {
                        if(rend == null){continue;}
                        int type = fixture.light.gameObject.name.Contains("Spot") ? 1 : 0;
                        type = fixture.light.gameObject.name.Contains("Wash") ? 2 : type;
                        if(type > 0)
                        {
                            if(rend.gameObject.name.Contains("Volumetric"))
                            {
                                MeshFilter mf = rend.gameObject.GetComponent<MeshFilter>();
                                if(mf)
                                {
                                    Undo.RecordObject(mf, "Set Volumetric Mesh Quality");
                                    mf.sharedMesh = type == 1 ? spotMesh : washMesh;
                                    PrefabUtility.RecordPrefabInstancePropertyModifications(mf);
                                }
                            }
                        }
                    }
                }
            }

            foreach(AudioLinkListItem fixture in audioLinkLights)
            {
                if(fixture == null)
                {
                    continue;
                }
                if(fixture.light == null)
                {
                    continue;
                }
                foreach(MeshRenderer rend in fixture.light.objRenderers)
                {
                    if(rend == null){continue;}
                    int type = fixture.light.gameObject.name.Contains("Spot") ? 1 : 0;
                    type = fixture.light.gameObject.name.Contains("Wash") ? 2 : type;
                    if(type > 0)
                    {
                        if(rend.gameObject.name.Contains("Volumetric"))
                        {
                            MeshFilter mf = rend.gameObject.GetComponent<MeshFilter>();
                            if(mf)
                            {
                                Undo.RecordObject(mf, "Set Volumetric Mesh Quality");
                                mf.sharedMesh = type == 1 ? audioSpotMesh : audioWashMesh;
                                PrefabUtility.RecordPrefabInstancePropertyModifications(mf);
                            }
                        }
                    }
                }
            }

        }
    }
    static void MassApplyIDs()
    {
        int prefabID = 100;
        FixturePrefabID unlinked = new FixturePrefabID(0); //Fixtures without a prefab start at 0.
        Dictionary<UnityEngine.Object, FixturePrefabID> prefabDict = new Dictionary<UnityEngine.Object, FixturePrefabID>();
        for(int i = 0; i < universes.Length; i++)
        {
            if(universes[i] == null)
            {
                continue;
            }
            foreach(DMXListItem fixture in universes[i])
            {
                //Find the prefab this fixture is connected to
                if(fixture == null || fixture.light == null){continue;}
                UnityEngine.Object prefab = PrefabUtility.GetCorrespondingObjectFromOriginalSource(fixture.light.gameObject);
                //If the prefab is in the dictionary...
                if(prefab == null)
                {
                    unlinked.fixtures.Add(fixture);
                }
                else if(prefabDict.ContainsKey(prefab))
                {
                    //add the current fixture to the list in the struct key of the dictionary
                    prefabDict[prefab].fixtures.Add(fixture);
                }
                //otherwise...
                else
                {
                    
                    ///Create a new dictionary entry with the prefab origin as the key, and a new struct with the a new base prefab ID
                    prefabDict.Add(prefab, new FixturePrefabID(prefabID));
                    //increment the base ID by 100
                    prefabID += 100;
                    //then add the fixture to the list in the struct key of the dictionary
                    prefabDict[prefab].fixtures.Add(fixture);

                }
            }
        }
        unlinked.AssignIDs();
        foreach(var prefabEntry in prefabDict)
        {
            prefabEntry.Value.AssignIDs();
        }
    }
}
}
#endif
