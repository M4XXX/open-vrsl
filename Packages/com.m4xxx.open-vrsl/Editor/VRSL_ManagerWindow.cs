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

///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
public partial class VRSL_ManagerWindow : EditorWindow {
    private static VRSL_ManagerWindowSettings settings;
    static float panRangeOff = 180f;
    static float tiltRangeOff = -180f;
    public static Texture logo, github, twitter, discord;
    public bool legacyFixtures;
    //public static string ver = "VR Stage Lighting ver:" + " <b><color=#6a15ce> 2.4.1</color></b>";
    public static bool useGIPrefabs;

    public static bool hasLocalPanel, hasDepthLight;
    private static VRSL_LocalUIControlPanel panel;
    private static Light depthLight;
    //private static Texture2D redTex, greenTex, lightRedTex, lightGreenTex;

    //private static List<VRStageLighting_DMX_Static> dmxLights = new List<VRStageLighting_DMX_Static>();
    //private static List<VRStageLighting_AudioLink_Static> audioLinkLights = new List<VRStageLighting_AudioLink_Static>();
    //private static List<VRStageLighting_AudioLink_Laser> audioLinkLasers = new List<VRStageLighting_AudioLink_Laser>();
    private static List<DMXListItem> dmxLights = new List<DMXListItem>();
    private static List<AudioLinkListItem> audioLinkLights = new List<AudioLinkListItem>();
    //private static List<AudioLinkLaserListItem> audioLinkLasers = new List<AudioLinkLaserListItem>();
    private static List<DMXListItem>[] universes =  new List<DMXListItem>[9];
    private static bool[] universeFold = new bool[9];
    private static bool universeFourFold;
    private static bool[] bandFold = new bool[4];
    static GUIContent colorLabel;
    private string[] dmxModes = new string[]{"Horizontal", "Vertical", "Legacy"};
    private string[] materialChooserList = new string[]{"Off","Intensity+Color", "Movement", "Spin", "Strobe Timing", "Strobe Output", "AudioLink Interpolation"};
    private string [] dmxGizmoInfo = new string[]{"None", "Channel Only", "Universe + Channel"};
    private static UnityEngine.Object controlPanelUiPrefab, directionalLightPrefab, uDesktopHorizontalPrefab, uDesktopVerticalPrefab, uDesktopLegacyPrefab, uVidHorizontalPrefab, uVidVerticalPrefab, uVidLegacyPrefab,
    audioLinkPrefab, audioLinkControllerPrefab, standardAudioLinkControllerPrefab, oscGridReaderHorizontalPrefab, oscGridReaderVerticalPrefab, audioLinkVRSLPrefab, cubeMask, cylinderMask, capsuleMask, sphereMask,
    proTVVertical, proTVHorizontal, videoTXLVertical, videoTXLHorizontal;
    private static bool dmxSpawnsFoldout, audioLinkSpawnsFoldout, mainOptionsFoldout, stencilFoldout;
    Vector2 dmxScrollPos, audioLinkScrollPos, mainScrollPos;
    private static bool dmxHover, audioLinkHover;
    private static bool last9UniverseStatus;
    private static bool lastDepthLightRequirement, lastVolumetricNoiseToggle;

    private static UnityEngine.Object spotlight_h, spotlight_v, spotlight_l, spotlight_a;
    private static UnityEngine.Object gi_spotlight_h, gi_spotlight_v, gi_spotlight_a;
    private static UnityEngine.Object washlight_h, washlight_v, washlight_l, washlight_a;
    private static UnityEngine.Object gi_washlight_h, gi_washlight_v, gi_washlight_a;
    private static UnityEngine.Object blinder_h, blinder_v, blinder_l, blinder_a;
    private static UnityEngine.Object gi_blinder_h, gi_blinder_v, gi_blinder_a;
    private static UnityEngine.Object flasher_h, flasher_v, flasher_l, flasher_a;
    private static UnityEngine.Object gi_flasher_h, gi_flasher_v, gi_flasher_a;   
    private static UnityEngine.Object parlight_h, parlight_v, parlight_l, parlight_a;
    private static UnityEngine.Object gi_parlight_h, gi_parlight_v, gi_parlight_a;
    private static UnityEngine.Object lightbar_h, lightbar_v, lightbar_l, lightbar_a;
    private static UnityEngine.Object gi_lightbar_h, gi_lightbar_v, gi_lightbar_a;    
    private static UnityEngine.Object discoball_h, discoball_v, discoball_l, discoball_a; 
    private static UnityEngine.Object laser_h, laser_v, laser_l, laser_a;
    private static UnityEngine.Object sixFour_h, sixFour_v, sixFour_l, sixFour_a;
    private static UnityEngine.Object multiLightbar_h, multiLightbar_v, multiLightbar_l, multiLightbar_a;
    private Material dmx_H_CRT_Color_Mat, dmx_V_CRT_Color_Mat, dmx_L_CRT_Color_Mat,
    dmx_H_CRT_Mvmt_Mat, dmx_V_CRT_Mvmt_Mat, dmx_L_CRT_Mvmt_Mat,
    dmx_H_CRT_Spin_Mat,dmx_V_CRT_Spin_Mat,dmx_L_CRT_Spin_Mat,
    dmx_H_CRT_StrobeTime_Mat, dmx_V_CRT_StrobeTime_Mat, dmx_L_CRT_StrobeTime_Mat,
    dmx_H_CRT_StrobeOut_Mat, dmx_V_CRT_StrobeOut_Mat, dmx_L_CRT_StrobeOut_Mat,
    audiolink_CRT_InterpolationMat;
    string[] volumetricMeshQualityNames = new string[] {"High", "Medium", "Low"};
    int[] volumetricMeshQualityValues = {0, 1, 2};

    private MaterialEditor _materialEditor; 
    private bool showMaterialEditor;

    private static DMXListItem copyDMXListProx;
    private static AudioLinkListItem copyAudioLinkListProx;

    private static Shader GIDMXLightTextureShader;
    private static bool hasDMXGI;

    private static bool hasUsharpVideo, hasDesktop, hasProTV, hasVideoTXL;

    private int materialChooser;
    // private float panRangeTarget = 90f; 
    // private float tiltRangeTarget = -90f;


    [MenuItem("VRSL/Control Panel", priority = 250)]
    static void ShowWindow() {
        EditorWindow window = GetWindow<VRSL_ManagerWindow>();
        window.titleContent = new GUIContent("VRSL Control Panel");
        if(!Application.isPlaying)
        {
            CheckForLocalPanel();
            CheckForDepthLight();
            if(hasLocalPanel)
            {
                if(panel.isUsingDMX)
                    GetDMXLights(true);
                if(panel.isUsingAudioLink)
                    GetAudioLinkLights(true);

                last9UniverseStatus = panel.useExtendedUniverses;
                ReadDepthSettings();
                MassHideShowProjections();
                panel._CheckDepthLightStatus();   
            }   
            CheckDesktopDuplication();
            CheckUSharpVideo();
            CheckVideoTXL(); 
            CheckProTV();

            LoadPrefabs();
            GetManagerSettings();
            //Debug.Log("VRSL Control Panel: Initializing!");
            ApplyChangesToFixtures(true, true, false);
        }

        hasDMXGI = CheckIfDMXGIAvailable();


        window.minSize = new Vector2(925f, 700f);
       // window.position = Rect.zero;
        Extensions.CenterOnMainWin(window);
        window.Show();
        //EditorApplication.playModeStateChanged += LogPlayModeState;
        

    }


    static void GetManagerSettings()
    {
        if(settings == null)
        {
            settings = (VRSL_ManagerWindowSettings) AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("9d76acca48d75144d934f63fba1b5adf"), typeof(VRSL_ManagerWindowSettings));
        }
    }

    public static string GetVersion()
    {
        return VRSL.VRSLPackageVersion.GetLabel();
    }

    static bool CheckIfDMXGIAvailable()
    {
        string path = "Packages/com.acchosen.vrsl-dmx-gi/Runtime/Shaders/VRSL_GI_LightTexture.shader";
        
        bool wasSuccessful = false;
        try{
            GIDMXLightTextureShader = (Shader)AssetDatabase.LoadAssetAtPath(path, typeof(Shader));
            wasSuccessful = true;
        }
        catch(Exception e)
        {
            e.GetType();
            wasSuccessful = false;
            return wasSuccessful;
        }

        wasSuccessful = File.Exists(Path.GetFullPath("Packages/com.acchosen.vrsl-dmx-gi/Runtime/Scripts/VRSL_GI_VenueStateController.cs"));
        return wasSuccessful;
    }


    // static VRSL_ManagerWindow()
    // {
    //     base.
       
    // }

    static void CheckUSharpVideo()
    {
        string path = Application.dataPath;
        path += "/VRSL Addons/VRSL-USharpVideo Package/VERSION.txt";
        hasUsharpVideo = File.Exists(path);
    }
    static void CheckDesktopDuplication()
    {
        string path = Application.dataPath;
        path += "/VRSL Addons/VRSL-DesktopDuplication Package/VERSION.txt";
        hasDesktop = File.Exists(path);
    }

    static void CheckProTV()
    {
        string path = Application.dataPath;
        path += "/VRSL Addons/VRSL-ProTV Package/VERSION.txt";
        hasProTV = File.Exists(path);
    }

    static void CheckVideoTXL()
    {
        string path = Application.dataPath;
        path += "/VRSL Addons/VRSL-VideoTXL Package/VERSION.txt";
        hasVideoTXL = File.Exists(path);
    }
    static bool LoadPrefabs()
    {
        bool result = true;

        controlPanelUiPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("dedfba01424b93148b3d9a42e95ed2f7"), typeof(GameObject));
        directionalLightPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("dc2b8d13712a0f3488413e49afae73ef"), typeof(GameObject));
        oscGridReaderHorizontalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("f37d8aba2d9398d4aa2fc86f7d8c0cd4"), typeof(GameObject));
        oscGridReaderVerticalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("2ed7323806c632f4294ff51d8af9a2b2"), typeof(GameObject));
        uDesktopHorizontalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("d8bedad6090068740a8d3d9de3c84ea4"), typeof(GameObject));
        uDesktopVerticalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("b55309c416955b044a48bbced977331d"), typeof(GameObject));
        uDesktopLegacyPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("a6013d8268c98274386159517c50aa09"), typeof(GameObject));
        uVidHorizontalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("e62fe963d8da32147bbd2f1caa73a0de"), typeof(GameObject));
        uVidVerticalPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("91a099dcf3cff864a9bc08584904554a"), typeof(GameObject));
        uVidLegacyPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("dd476adc52e8f374da7dd7e4e9274f71"), typeof(GameObject));
        audioLinkPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("8c1f201f848804f42aa401d0647f8902"), typeof(GameObject));
        audioLinkVRSLPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("c341366b553ad354198357faa3169627"), typeof(GameObject));
        audioLinkControllerPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("7156b82dc87d72144bdec0dc4f32a78a"), typeof(GameObject));
        standardAudioLinkControllerPrefab = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("385ac04e8d2b6f84ea93cb8392fad970"), typeof(GameObject));
        cubeMask = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("14fd9d71e91903d4eb44d5289d78eba4"), typeof(GameObject));
        cylinderMask = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("de5b252ed1e43b14a9f655ac98144fff"), typeof(GameObject));
        capsuleMask = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("29158ac9808b32541ba787435bdfa109"), typeof(GameObject));
        sphereMask = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("fa0972d9c823bcf4293febe61ff79da6"), typeof(GameObject));
        proTVVertical = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("e4fe596a841f2d449aab8a480115a03d"), typeof(GameObject));
        proTVHorizontal = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("d58eb5975ef68b8448ae81cd41c1b615"), typeof(GameObject));
        videoTXLVertical = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("30c965f2294a39b4c83772e8aa63f69d"), typeof(GameObject));
        videoTXLHorizontal = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("b815c24c9fa26f04e9d441922ce84968"), typeof(GameObject));

        if(controlPanelUiPrefab == null)
        {
            Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("dedfba01424b93148b3d9a42e95ed2f7"));
            result = false;
        }
        if(directionalLightPrefab == null)
        {
            Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("dc2b8d13712a0f3488413e49afae73ef"));
            result = false;
        }
        if(oscGridReaderHorizontalPrefab == null)
        {
            Debug.LogError("VRSL Control Panel: Failed to load  " + AssetDatabase.GUIDToAssetPath("f37d8aba2d9398d4aa2fc86f7d8c0cd4"));
            result = false;
        }
        if(oscGridReaderVerticalPrefab == null)
        {
            Debug.LogError("VRSL Control Panel: Failed to load  " + AssetDatabase.GUIDToAssetPath("2ed7323806c632f4294ff51d8af9a2b2"));
            result = false;
        }
        // if(uDesktopHorizontalPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load  " + AssetDatabase.GUIDToAssetPath("d8bedad6090068740a8d3d9de3c84ea4"));
        //     result = false;
        // }
        // if(uDesktopVerticalPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("b55309c416955b044a48bbced977331d"));
        //     result = false;
        // }
        // if(uDesktopLegacyPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("a6013d8268c98274386159517c50aa09"));
        //     result = false;
        // }
        // if(uVidHorizontalPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("e62fe963d8da32147bbd2f1caa73a0de"));
        //     result = false;
        // }
        // if(uVidVerticalPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("91a099dcf3cff864a9bc08584904554a"));
        //     result = false;
        // }
        // if(uVidLegacyPrefab == null)
        // {
        //     Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("dd476adc52e8f374da7dd7e4e9274f71"));
        //     result = false;
        // }
        if(audioLinkPrefab == null)
        {
            // audioLinkPrefab = AssetDatabase.LoadAssetAtPath(audioLinkPathAlt, typeof(GameObject));
            // if(audioLinkPrefab == null)
            // {
                Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("8c1f201f848804f42aa401d0647f8902"));
                result = false;
            // }
        }
        if(audioLinkVRSLPrefab == null)
        {
            // audioLinkPrefab = AssetDatabase.LoadAssetAtPath(audioLinkPathAlt, typeof(GameObject));
            // if(audioLinkPrefab == null)
            // {
                Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("c341366b553ad354198357faa3169627"));
                result = false;
            // }
        }
        if(audioLinkControllerPrefab == null)
        {
            Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("7156b82dc87d72144bdec0dc4f32a78a"));
            result = false;
        }
        if(standardAudioLinkControllerPrefab == null)
        {
            // standardAudioLinkControllerPrefab = AssetDatabase.LoadAssetAtPath(standardAudioLinkControllerPathAlt, typeof(GameObject));
            // if(standardAudioLinkControllerPrefab == null)
            // {
                Debug.LogError("VRSL Control Panel: Failed to load " + AssetDatabase.GUIDToAssetPath("385ac04e8d2b6f84ea93cb8392fad970"));
                result = false;
            // }
        }
        return result;
    }

    
    private static void CheckForLocalPanel()
    {
        VRSL_LocalUIControlPanel[] panels = UnityEngine.Object.FindObjectsByType<VRSL_LocalUIControlPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        panel = panels.Length > 0 ? panels[0] : null;
        hasLocalPanel = panel != null;
        colorLabel = new GUIContent();
        colorLabel.text = "Emission Color";
        return;
    }
    

    //Reads the saved values: the panel's properties return different values on mobile build targets.
    private static void ReadDepthSettings()
    {
        var so = new SerializedObject(panel);
        lastDepthLightRequirement = so.FindProperty("_requireDepthLight").boolValue;
        lastVolumetricNoiseToggle = so.FindProperty("_volumetricNoise").boolValue;
    }
    private static void CheckForDepthLight()
    {
        hasDepthLight = false;
        depthLight = null;
        foreach (Light sceneLight in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if(sceneLight.type == LightType.Directional && sceneLight.shadows != LightShadows.None)
            {
                depthLight = sceneLight;
                hasDepthLight = true;
                break;
            }
        }

    }

    private static void GetDMXLights(bool updateBools)
    {
        if(updateBools)
        {
            dmxLights.Clear();
            foreach(VRStageLighting_DMX_Static lightScript in UnityEngine.Object.FindObjectsByType<VRStageLighting_DMX_Static>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                dmxLights.Add(new DMXListItem(lightScript, lightScript.foldout));
            }
            dmxLights.Sort((x, y) => x.light._GetDMXChannel().CompareTo(y.light._GetDMXChannel()));
        }
        else
        {
            dmxLights.Sort((x, y) => x.light._GetDMXChannel().CompareTo(y.light._GetDMXChannel()));
        }
        for(int i = 0; i < universes.Length; i++)
        {
            universes[i] = new List<DMXListItem>();
            foreach(DMXListItem fixture in dmxLights)
            {
                if(panel != null)
                {
                    if(fixture.light.nineUniverseMode != panel.useExtendedUniverses)
                    {
                        fixture.P_nineUniverseMode = panel.useExtendedUniverses;
                        //fixture.light.nineUniverseMode = last9UniverseStatus;
                        fixture.ApplyChanges();

                    }
                }
                if(fixture.light._GetUniverse() == i+1)
                {
                    universes[i].Add(fixture);
                }
            }
        }
    }
    static string ItemName(AudioLinkListItem item)
    {
        return item.isLaser ? item.laser.name : item.light.name;
    }
    private static void GetAudioLinkLights(bool updateBools)
    {
        if(updateBools)
        {
            audioLinkLights.Clear();
            foreach(VRStageLighting_AudioLink_Static audioScript in UnityEngine.Object.FindObjectsByType<VRStageLighting_AudioLink_Static>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                audioLinkLights.Add(new AudioLinkListItem(audioScript, audioScript.foldout));
            }
            foreach(VRStageLighting_AudioLink_Laser laserScript in UnityEngine.Object.FindObjectsByType<VRStageLighting_AudioLink_Laser>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                audioLinkLights.Add(new AudioLinkListItem(laserScript, laserScript.foldout));
            }
            audioLinkLights.Sort((x, y) => string.CompareOrdinal(ItemName(x), ItemName(y))); //The search has no fixed order.
        }
        //GetAudioLinkLasers(updateBools);
    }
    static void SetRangeButton(float range, bool isPan)
    {
        if(GUILayout.Button(Label(range.ToString(), "Set the field to " + range.ToString() + "°!"), GUILayout.MaxWidth(50f)))
        {
            if(isPan)
            {
                panRangeOff = range;
            }
            else
            {
                tiltRangeOff = range;
            }
        }
    }

    static int GetFixtureCount()
    {
        int fixtureCount = 0;
            for(int i = 0; i < universes.Length; i++)
            {
                if(universes[i] == null)
                {
                    continue;
                }
                foreach(DMXListItem fixture in universes[i])
                {
                    fixtureCount++;
                }
            }
        return fixtureCount;
    }
    static int GetAudioLinkFixtureCount()
    {
        int fixtureCount = 0;
        foreach(AudioLinkListItem fixture in audioLinkLights)
        {
            fixtureCount++;
        }
        return fixtureCount;
    }
    void OnEnable() 
    {
     //EditorApplication.playModeStateChanged += LogPlayModeState;
     EditorApplication.hierarchyChanged += HierarchyChanged;
   //  EditorApplication.playModeStateChanged += LogPlayModeState;
     SceneView.duringSceneGui -= OnSceneGUI;
     SceneView.duringSceneGui += OnSceneGUI;
     LoadMaterials();
     GetManagerSettings();
     hasDMXGI = CheckIfDMXGIAvailable();
    }
    void OnDisable( )
    {
        //EditorApplication.playModeStateChanged -= LogPlayModeState;
        EditorApplication.hierarchyChanged -= HierarchyChanged;
        //EditorApplication.playModeStateChanged -= LogPlayModeState;
        if(panel == null || panel.fixtureGizmos == 0)
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }
                if (_materialEditor != null) 
                {
            // Free the memory used by default MaterialEditor
                DestroyImmediate (_materialEditor);
        }
    }
    private void HierarchyChanged()
    {
        ResetItems(true);
    }
     static void ResetItems(bool updateBools)
     {
        CheckForLocalPanel();
        CheckForDepthLight();
        if(hasLocalPanel)
        {
            if(panel.isUsingDMX)
                GetDMXLights(updateBools);
            if(panel.isUsingAudioLink)
                GetAudioLinkLights(updateBools);
        }

     }

    private const string PrefabFolder = "Packages/com.m4xxx.open-vrsl/Runtime/Prefabs/";
    //File name, name on the button and number of DMX channels
    private static readonly string[,] stageEffects =
    {
        { "PixelTube", "Pixel Tube", "19CH" }, { "HybridStrobe", "Hybrid Strobe", "13CH" },
        { "BeamBar", "Beam Bar", "13CH" }, { "BeamMover", "Beam Mover", "13CH" },
        { "MatrixPanel", "Matrix Panel", "8CH" }, { "KineticBall", "Kinetic Ball", "6CH" },
        { "KineticTube", "Kinetic Tube", "6CH" }, { "CO2Jet", "CO2 Jet", "5CH" },
        { "SparkMachine", "Spark Machine", "5CH" }, { "FlameMachine", "Flame Machine", "5CH" },
        { "ConfettiBlower", "Confetti Blower", "5CH" }
    };
    //mode: 0 = horizontal, 1 = vertical, 2 = legacy, 3 = AudioLink
    private static string StageEffectPath(int effect, int mode)
    {
        if(mode == 3)
        {
            return PrefabFolder + "AudioLink/Stage Effects/VRSL-AudioLink-" + stageEffects[effect, 0] + ".prefab";
        }
        string modeName = mode == 0 ? "Horizontal" : (mode == 1 ? "Vertical" : "Legacy");
        return PrefabFolder + "DMX/" + modeName + " Mode/Stage Effects/VRSL-DMX-" + stageEffects[effect, 0] + "-" + modeName.Substring(0, 1) + "-" + stageEffects[effect, 2] + ".prefab";
    }
    private static void StageEffectButtons(int mode)
    {
        int count = stageEffects.GetLength(0);
        for(int i = 0; i < count; i++)
        {
            if(i % 2 == 0) { EditorGUILayout.BeginHorizontal(); }
            string buttonName = mode == 3 ? stageEffects[i, 1] : stageEffects[i, 1] + " (" + stageEffects[i, 2] + ")";
            if(GUILayout.Button(Label(buttonName, "Spawn the " + (mode == 3 ? "AudioLink" : "DMX") + " version of the " + stageEffects[i, 1] + " prefab!"), HalfButton()))
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(StageEffectPath(i, mode));
                if(prefab == null)
                {
                    Debug.LogError("VRSL Control Panel: Prefab not found: " + StageEffectPath(i, mode));
                }
                SpawnPrefabWithUndo(prefab, "Spawn " + stageEffects[i, 1], true, mode == 3);
            }
            if(i % 2 == 1 || i == count - 1) { EditorGUILayout.EndHorizontal(); }
        }
    }

    private static void SpawnPrefabWithUndo(UnityEngine.Object obj, string undoMessage, bool isFixture, bool isAudioLinkFixture)
    {
        if(obj != null)
        {
            GameObject instance = (GameObject) PrefabUtility.InstantiatePrefab(obj as GameObject);
            Undo.RegisterCreatedObjectUndo (instance, undoMessage);
            Selection.SetActiveObjectWithContext(instance, null);
            //MassHideShowProjections();
        }
    }

     private static void ApplyChangesToFixtures(bool acceptChanges, bool initialize, bool closeMenus)
     {
        if(hasLocalPanel)
        {
            foreach(DMXListItem fixture in dmxLights)
            {
                if(!initialize)
                {
                    if(acceptChanges)
                    {
                        fixture.ApplyChanges();
                    
                    }
                    else
                    {
                        fixture.ResetChanges(closeMenus);
                    }
                }
                fixture.light._SetProps();
                if(Application.isPlaying)
                {
                    fixture.light._UpdateInstancedProperties();
                }
                else
                {
                    fixture.light._UpdateInstancedPropertiesSansDMX();
                }
            }
            foreach(AudioLinkListItem fixture in audioLinkLights)
            {
                if(fixture.isLaser)
                {
                    if(!initialize)
                    {
                        if(acceptChanges)
                        {
                            fixture.ApplyChanges(fixture.laser);
                        
                        }
                        else
                        {
                            fixture.ResetChanges(fixture.laser, closeMenus);
                        }
                    }   
                    fixture.laser._SetProps();
                    if(Application.isPlaying)
                    {
                        fixture.laser._UpdateInstancedProperties();
                    }
                    else
                    {
                        fixture.laser._UpdateInstancedPropertiesSansAudioLink();
                    }
                }
                else
                {
                    if(!initialize)
                    {
                        if(acceptChanges)
                        {
                            fixture.ApplyChanges(fixture.light);
                        
                        }
                        else
                        {
                            fixture.ResetChanges(fixture.light, closeMenus);
                        }
                    }   
                    fixture.light._SetProps();
                    if(Application.isPlaying)
                    {
                        fixture.light._UpdateInstancedProperties();
                    }
                    else
                    {
                        fixture.light._UpdateInstancedPropertiesSansAudioLink();
                    }
                }
            }
            // foreach(AudioLinkLaserListItem fixture in audioLinkLasers)
            // {
            //     fixture.laser._SetProps();
            //     if(Application.isPlaying)
            //     {
            //         fixture.laser._UpdateInstancedProperties();
            //     }
            //     else
            //     {
            //         fixture.laser._UpdateInstancedPropertiesSansAudioLink();
            //     }
            // }
        }
     }

     static GUIContent Label(string label, string tooltip)
     {
         return new GUIContent(label, tooltip);
     }
     
    static String ToggleText(bool enable, string text)
    {
        if(enable)
        {
            return text + ": <b><i>ENABLED</i></b>"; 
        }
        else
        {
            return text + ": <b><i>DISABLED</i></b>"; 
        }
    }
    void GuiLine( int i_height = 1 )

   {
        try{
       //GUIStyle g = GUIStyle.none;
       //g.fixedHeight = 6;
       Rect rect = EditorGUILayout.GetControlRect(false, i_height);

       rect.height = i_height;

       EditorGUI.DrawRect(rect, new Color ( 0.5f,0.5f,0.5f, 1 ) );
        }
        catch(Exception e)
        {
            e.GetType();
        }

   }

   
    private void DrawProperties(SerializedProperty prop, bool drawChildren )
    {
        string lastPropPath = string.Empty;
        foreach(SerializedProperty p in prop)
        {
            if(p.isArray && p.propertyType == SerializedPropertyType.Generic)
            {
                EditorGUI.indentLevel++;
                DrawProperties(p, drawChildren);
                EditorGUI.indentLevel--;
            }
            else
            {
                if( !string.IsNullOrEmpty(lastPropPath) && p.propertyPath.Contains(lastPropPath))
                {
                    continue;
                } 
                lastPropPath = p.propertyPath;
                EditorGUILayout.PropertyField(p, drawChildren);
            }
        }
    } 
    public void CreateMaterialGUI(Material _material)
    {
        //_material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material.mat");
        // if(_material == null)
        // {
        //     Debug.Log("Material is empty!");
        // }
        // else
        // {
        //     Debug.Log("Material found!");
        // }
        if (_materialEditor != null) 
        {
            DestroyImmediate(_materialEditor);
        }
        _materialEditor = (MaterialEditor)Editor.CreateEditor(_material);
        // if(_materialEditor != e)
        // {
        //   //  DestroyImmediate (_materialEditor);
        //     _materialEditor = e;
        // }
        // else
        // {
        //     DestroyImmediate (e);
        // }
        if (_materialEditor != null) 
        {
            // _container = new IMGUIContainer(() =>
            // {
                _materialEditor.DrawHeader();

                // bool isDefaultMaterial = false;

                // if(_material != null)
                // {
                //     isDefaultMaterial = !AssetDatabase.GetAssetPath (_material).StartsWith ("Assets");
                // }


                EditorGUILayout.BeginVertical();
                // using (new EditorGUI.DisabledGroupScope(isDefaultMaterial)) 
                // {
                    _materialEditor.OnInspectorGUI();
                // }
                EditorGUILayout.EndVertical();
            // });
            // rootVisualElement.Add(_container);
        }
    }
    GUIStyle LongLabel(int m)
    {
       GUIStyle output = new GUIStyle("Label");
    //    output.margin.left += m;
    //    output.margin.right += m;
    //    output.padding.left += m;
    //    output.padding.right += m;
        output.clipping = TextClipping.Overflow;
       return output;

    }

    void OnGUI() {
        DrawLogo();
        ShurikenHeaderCentered(GetVersion());
        GUILayout.Label("Control Panel",Title1());

        if(Application.isPlaying)
        {
            //CheckForDesktopScreen();
            GUILayout.Label("Control Panel Disabled while Editor is playing!", WarningLabel());
            GUILayout.Space(10f);
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.EndVertical();
            return;
        }



        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        
        EditorGUI.BeginDisabledGroup(true);
        if(hasLocalPanel)
        {
            EditorGUILayout.ObjectField(Label("Current Local UI Panel", "The Current VRSL Control Panel in the scene. This is where most of the settings for your VRSL enabled scene will be stored."),panel, panel.GetType(), true);
        }
        EditorGUI.EndDisabledGroup();
        if(hasLocalPanel && panel != null)
        {
            var so = new SerializedObject(panel);
            EditorGUI.indentLevel++;
            so.FindProperty("_requireDepthLight").boolValue = EditorGUILayout.ToggleLeft(Label("Use Depth Texture (Projections, disco balls and soft beam edges)", "Require The Depth Texture to be used in this scene. This will remove the requirement for a directional light in the scene to generate a depth texture for the shaders. WARNING: This will remove the ability to use projections and make volumetrics clip through objects more aggressively. Disabling this is required for VRSL to work on Quest."),panel.RequireDepthLight);
            so.FindProperty("_volumetricNoise").boolValue = EditorGUILayout.ToggleLeft(Label("Use Volumetric Noise (Recommended: Enable on PC and Disable on Quest)", "Disables both 3D and 2D noise effects on all volumetric VRSL shaders in this scene at the shader level. Disable this for more performance if you do not care for the noise effect. Disabling this is highly recommend for quest."),panel.VolumetricNoise);
            EditorGUI.BeginDisabledGroup(!so.FindProperty("_requireDepthLight").boolValue);
            SerializedProperty mobileDepth = so.FindProperty("enableDepthOnMobile");
            mobileDepth.boolValue = EditorGUILayout.ToggleLeft(Label("Use Depth Texture On Android And iOS", mobileDepth.tooltip), mobileDepth.boolValue);
            EditorGUI.EndDisabledGroup();
            EditorGUI.indentLevel--;
            so.ApplyModifiedProperties();
            if((so.FindProperty("_requireDepthLight").boolValue != lastDepthLightRequirement) || (so.FindProperty("_volumetricNoise").boolValue != lastVolumetricNoiseToggle))
            {
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.UpdateProxy();
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                panel.RequireDepthLight = so.FindProperty("_requireDepthLight").boolValue;
                panel.VolumetricNoise = so.FindProperty("_volumetricNoise").boolValue;
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.ApplyProxyModifications();
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                #pragma warning restore 0618 //suppressing obsoletion warnings
                ReadDepthSettings();
                MassHideShowProjections();
            }
        }
        EditorGUI.BeginDisabledGroup(true);
        if(hasDepthLight && panel != null)
        {
            if(panel.RequireDepthLight)
            {
                EditorGUILayout.ObjectField(Label("Current Depth Light", "The main depth enabled directioanl light in the scene. This ensures that the PC quality lighting effects are working properly."),depthLight, depthLight.GetType(), true);
            }
        }
        EditorGUI.EndDisabledGroup();
        mainScrollPos = EditorGUILayout.BeginScrollView(mainScrollPos, false, false);
        if(!hasDepthLight && panel != null)
        {
            if(panel.RequireDepthLight)
            {
                EditorGUILayout.BeginVertical();
#if VRSL_CAMERA_DEPTH
                GUILayout.Label("No depth light in this scene. Lights still work for players, because the control panel requests depth from their camera. Add one if projections should also show in PC mirrors.", WarningLabel());
#else
                GUILayout.Label("Please ensure the ''Directional Light (For Depth)'' object is in your scene to ensure your lights work properly!", WarningLabel());
#endif
                if(GUILayout.Button(Label("Spawn Depth Light Prefab!", "Spawn the VRSL depth light prefab! A directional light that emits no light/shadows, but still enables the camera's depth texture for the scene.")))
                {
                        Debug.Log("VRSL Control Panel: Spawning Depth Light Prefab...");
                        if(LoadPrefabs())
                            SpawnPrefabWithUndo(directionalLightPrefab, "Spawn Directional Light", false, false);
                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(directionalLightPrefab as GameObject) ,null);
                        Repaint();
                }
                EditorGUILayout.EndVertical();
            }
        }
        if(panel != null)
        {
#if !VRSL_CAMERA_DEPTH
            if(panel.RequireDepthLight && !hasDepthLight)
            {
                EditorGUILayout.EndScrollView();
                return;
            }
#endif
            if(!panel.RequireDepthLight)
            {
                GUILayout.Label("WARNING: Depth Light Requirement Disabled. All projection based shaders (such as spot lights, disco balls, par lights) will no longer work properly! Use at your own risk!", WarningLabel());
            }
        }
        if(hasLocalPanel && panel != null)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUI.BeginDisabledGroup(!panel.isUsingDMX);
            var so = new SerializedObject(panel);
            so.FindProperty("DMXMode").intValue = EditorGUILayout.Popup(Label("DMX Grid Mode", "Choose what grid type textures should be enabled for DMX mode. Unused textures will be disabled to save editor performance!"),panel.DMXMode, dmxModes);

            so.FindProperty("fixtureGizmos").intValue = EditorGUILayout.Popup(Label("Show DMX Info In Scene", "Display DMX Channel and/or Universe information above each fixture in the scene view!"), panel.fixtureGizmos, dmxGizmoInfo);
            so.FindProperty("useExtendedUniverses").boolValue = EditorGUILayout.ToggleLeft(Label("Use RGB Extended Universes (9-Universe Mode)", "Enable Extended Universe Mode. This will convert all fixtures to read an RGB grid that contains 9 universes of information instead a grayscale grid with 3 universes." + 
            "This only applies to the Vertical and Horizontal grid modes."),panel.useExtendedUniverses);

            so.ApplyModifiedProperties();
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndVertical();
            legacyFixtures = so.FindProperty("useLegacyStaticLights").boolValue;

            string o = mainOptionsFoldout ? "Hide Options" : "Show Options";
            mainOptionsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(mainOptionsFoldout,Label(o, "Show/Hide Global VRSL Settings and Prefab Spawners."));
            EditorGUILayout.EndFoldoutHeaderGroup();
#if UDONSHARP
            #pragma warning disable 0618 //suppressing obsoletion warnings
            panel.UpdateProxy();
            #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
            panel.DMXMode = so.FindProperty("DMXMode").intValue;
            panel.fixtureGizmos = so.FindProperty("fixtureGizmos").intValue;
            panel.useExtendedUniverses = so.FindProperty("useExtendedUniverses").boolValue;
#if UDONSHARP
            #pragma warning disable 0618 //suppressing obsoletion warnings
            panel.ApplyProxyModifications();
            #pragma warning restore 0618 //suppressing obsoletion warnings
#endif


            if((panel.useExtendedUniverses != last9UniverseStatus) && (EditorApplication.isPlayingOrWillChangePlaymode == false))
            {
                panel._CheckkExtendedUniverses();
                last9UniverseStatus = panel.useExtendedUniverses;
                MassApplyExtendedUniverseStatus();
                if(last9UniverseStatus)
                {
                    Debug.Log("VRSL Control Panel: Updating all fixtures to Extended 9 Universe Mode!");
                }
                else
                {
                    Debug.Log("VRSL Control Panel: Updating all fixtures to Standard 3 Universe Mode!");
                }
                ApplyChangesToFixtures(true, false, false);
                ResetItems(false);
                Repaint();  
            }



            if(mainOptionsFoldout)
            {
                EditorGUILayout.BeginVertical("box");
                EditorGUI.BeginDisabledGroup(!panel.isUsingDMX);

                
                EditorGUILayout.BeginHorizontal("box");
                var soptr = new SerializedObject(panel);
                soptr.FindProperty("panRangeTarget").floatValue = panRangeOff = EditorGUILayout.FloatField(Label("DMX Target Pan Range", "Field to enter in the pan range to apply to all fixtures"), panRangeOff, GUILayout.MaxWidth(200f));
                SetRangeButton(-90f, true);
                SetRangeButton(90f, true);
                SetRangeButton(180f, true);
                SetRangeButton(360f, true);
                SetRangeButton(540f, true);
                if(GUILayout.Button(Label("Apply To All Fixtures (Pan)", "Click to apply the displayed pan range to all fixtures in the scene!"), GUILayout.MaxWidth(170f)))
                {
                    MassApplyPTRange(true);
                    Debug.Log("VRSL Control Panel: Updating Tilt Range of All Fixtures and Applying Changes!");
                    ApplyChangesToFixtures(true, false, false);
                    ResetItems(false);
                    Repaint();   
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal("box");
                soptr.FindProperty("tiltRangeTarget").floatValue = tiltRangeOff = EditorGUILayout.FloatField(Label("DMX Target Tilt Range", "Field to enter in the tilt range to apply to all fixtures"), tiltRangeOff, GUILayout.MaxWidth(200f));
                SetRangeButton(90f, false);
                SetRangeButton(-90f, false);
                SetRangeButton(-180f, false);
                SetRangeButton(-250f, false);
                SetRangeButton(-270f, false);
                if(GUILayout.Button(Label("Apply To All Fixtures (Tilt)", "Click to apply the displayed tilt range to all fixtures in the scene!"), GUILayout.MaxWidth(170f)))
                {
                    MassApplyPTRange(false);
                    Debug.Log("VRSL Control Panel: Updating Tilt Range of All Fixtures and Applying Changes!");
                    ApplyChangesToFixtures(true, false, false);
                    ResetItems(false);
                    Repaint();   
                }
                
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal("box");
                EditorGUILayout.LabelField(Label("Fine Channel Support", "Fine channel support allows your fixtures to read additional fine channels for pan and tilt, which can increase the precision of the movement of your fixtures. This is especially useful for fixtures with a large pan/tilt range, such as moving heads with a 540 degree pan range. However, enabling this can cause jitter if your input data is not stable enough, so use with caution!"), LongLabel(0), GUILayout.MaxWidth(400f));
                if (GUILayout.Button(Label("Enable on all Fixtures", "Enables the use of fine channels for pan and tilt on all fixtures in the scene. Can increase jitter if your input data is not stable enough."), GUILayout.MaxWidth(230f)))
                {
                    MassApplyFineChannels(true);
                    Debug.Log("VRSL Control Panel: Enabling Fine Channel Support on All Fixtures!");
                    ApplyChangesToFixtures(true, false, false);
                    ResetItems(false);
                    Repaint();   
                }
                if (GUILayout.Button(Label("Disable on all Fixtures", "Disables the use of fine channels for pan and tilt on all fixtures in the scene. Can reduce jitter if your input data is not stable enough."), GUILayout.MaxWidth(230f)))
                {
                    MassApplyFineChannels(false);
                    Debug.Log("VRSL Control Panel: Disabling Fine Channel Support on All Fixtures!");
                    ApplyChangesToFixtures(true, false, false);
                    ResetItems(false);
                    Repaint();   
                }
                EditorGUILayout.EndHorizontal();


                EditorGUI.EndDisabledGroup();
                EditorGUI.BeginDisabledGroup(!panel.isUsingDMX);      
                EditorGUILayout.BeginHorizontal("box");
                if(GUILayout.Button(Label("Auto Assign Fixture IDs.", "Automatically assigns fixture IDs to all fixtures in the scene based on what prefab they're linked to. If they are not linked to a prefab, their fixture ID will starts with a 0 in the hundreds place."), GUILayout.MaxWidth(170f)))
                {
                    MassApplyIDs();
                    Debug.Log("VRSL Control Panel: Auto assigning Fixture IDs!");
                    ApplyChangesToFixtures(true, false, false);
                    ResetItems(false);
                    Repaint();   
                }
                
                EditorGUI.EndDisabledGroup();
                EditorGUILayout.LabelField("", GUILayout.Width(50f));
                soptr.FindProperty("volumetricMeshQuality").intValue = EditorGUILayout.IntPopup(panel.volumetricMeshQuality, volumetricMeshQualityNames, volumetricMeshQualityValues, GUILayout.MaxWidth(100f));
                if(GUILayout.Button(Label("Set Volumetric Mesh Quality", "Changes out the volumetric mesh for each fixture in the scene to a either a high, medium, or low poly mesh."), GUILayout.MaxWidth(170f)))
                {
                    if(settings)
                    {
                        Debug.Log("Setting all volumetric meshes to: " + volumetricMeshQualityNames[panel.volumetricMeshQuality]);
                        SetVolumetricMeshes(settings.GetSpotLightMesh(panel.volumetricMeshQuality), settings.GetWashLightMesh(panel.volumetricMeshQuality), settings.GetAudioLinkSpotLightMesh(panel.volumetricMeshQuality), settings.GetAudioLinkWashLightMesh(panel.volumetricMeshQuality));
                    }
                    else
                    {
                        GetManagerSettings();
                    }
                }

                EditorGUILayout.EndHorizontal();
                EditorGUI.BeginDisabledGroup(!panel.isUsingDMX); 
                EditorGUILayout.BeginVertical("box"); 
                string fixtureDefGUID = so.FindProperty("fixtureDefGUID").stringValue;
                VRSL_FixtureDefinitions fixDefAsset = (VRSL_FixtureDefinitions) EditorGUILayout.ObjectField("DMX Fixture Definitions", AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(fixtureDefGUID), typeof(VRSL_FixtureDefinitions)), typeof(VRSL_FixtureDefinitions), false, GUILayout.Width(400f));
                so.FindProperty("fixtureDefGUID").stringValue = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(fixDefAsset));

                so.ApplyModifiedProperties();
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.UpdateProxy();
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                panel.fixtureDefGUID = so.FindProperty("fixtureDefGUID").stringValue;
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.ApplyProxyModifications();
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                EditorGUI.EndDisabledGroup();
                EditorGUILayout.EndVertical();

                if(fixtureDefGUID != so.FindProperty("fixtureDefGUID").stringValue)
                {
                    
                    VRStageLighting_DMX_Static_Editor[] editors = (VRStageLighting_DMX_Static_Editor[])Resources.FindObjectsOfTypeAll(typeof(VRStageLighting_DMX_Static_Editor));
                    if (editors.Length > 0)
                    {
                       // Debug.Log("Changed Fixture Definitions!");
                        editors[0].GetPanel();
                        editors[0].Repaint();
                    }
                }



                EditorGUI.BeginDisabledGroup(!panel.isUsingAudioLink);   
                Rect alr = EditorGUILayout.BeginHorizontal("box");
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField(Label("VRSL AudioLink Target Sample Texture", "Use this field to set the texture that all AudioLink VRSL fixtures will sample from when texture sampling is enabled on them."));
                if (GUILayout.Button(new GUIContent("Force Update Target Sample Texture", "Updates all AudioLink VRSL Fixtures to sample from the selected target texture when texture sampling is enabled on the fixture."), GUILayout.MaxWidth(230f), GUILayout.MinHeight(20f))) { panel._ForceUpdateVideoSampleTexture(); }
                EditorGUILayout.EndVertical();
                Rect texPropRect = alr;
                texPropRect.width = 40f;
                texPropRect.height = 40f;
                texPropRect.x += 250f;
                texPropRect.y += 5f;
                soptr.FindProperty("videoSampleTargetTexture").objectReferenceValue = (Texture)EditorGUI.ObjectField(texPropRect, panel.videoSampleTargetTexture, typeof(Texture), true);
                
                EditorGUILayout.EndHorizontal();
                EditorGUI.EndDisabledGroup();
                //GUILayout.Label("VRSL Stencil Masks",Title4());
                string stencilDef = "Spawn stencil masks that block out any transparent VRSL materials. Good for preventing VRSL lights from leaking into adjacent rooms and hallways.";
                //EditorGUILayout.LabelField(Label("VRSL Stencil Masks", stencilDef));
                string stencil = stencilFoldout ? "Hide Stencil Masks" : "Show Stencil Masks";
                stencilFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(stencilFoldout,Label(stencil, "Show/Hide VRSL Stencil Mask Prefab Spawners. " + stencilDef));
                EditorGUILayout.EndFoldoutHeaderGroup();
                if(stencilFoldout)
                {
                    
                    EditorGUILayout.BeginHorizontal("box");
                    float stencilMaxWidth = 100f;

                    if(GUILayout.Button(Label("Cube", "Spawn a cube stencil mask. " + stencilDef), GUILayout.MaxWidth(stencilMaxWidth)))
                    {
                            Debug.Log("VRSL Control Panel: Spawning Cube Stencil Mask");
                            if(LoadPrefabs())
                                SpawnPrefabWithUndo(cubeMask, "Spawn VRSL Cube Stencil Mask", false, false);
                            Repaint();
                    }
                    if(GUILayout.Button(Label("Sphere", "Spawn a sphere stencil mask. " + stencilDef), GUILayout.MaxWidth(stencilMaxWidth)))
                    {
                            Debug.Log("VRSL Control Panel: Spawning Sphere Stencil Mask");
                            if(LoadPrefabs())
                                SpawnPrefabWithUndo(sphereMask, "Spawn VRSL Sphere Stencil Mask", false, false);
                            Repaint();
                    }
                    if(GUILayout.Button(Label("Cylinder", "Spawn a cylinder stencil mask. " + stencilDef), GUILayout.MaxWidth(stencilMaxWidth)))
                    {
                            Debug.Log("VRSL Control Panel: Spawning Cylinder Stencil Mask");
                            if(LoadPrefabs())
                                SpawnPrefabWithUndo(cylinderMask, "Spawn VRSL Cylinder Stencil Mask", false, false);
                            Repaint();
                    }
                    if(GUILayout.Button(Label("Capusle", "Spawn a capsule stencil mask. " + stencilDef), GUILayout.MaxWidth(stencilMaxWidth)))
                    {
                            Debug.Log("VRSL Control Panel: Spawning Capsule Stencil Mask");
                            if(LoadPrefabs())
                                SpawnPrefabWithUndo(capsuleMask, "Spawn VRSL Capsule Stencil Mask", false, false);
                            Repaint();
                    }

                    EditorGUILayout.EndHorizontal();
                }
                

            EditorGUILayout.Space(4);
            string matEditorPrefix = showMaterialEditor ? "Hide " : "Show ";
            showMaterialEditor = EditorGUILayout.BeginFoldoutHeaderGroup(showMaterialEditor,Label(matEditorPrefix + "CRT Material Editor", "Show/Hide VRSL CRT Material Editors. "));
            EditorGUILayout.EndFoldoutHeaderGroup();
            if(showMaterialEditor)
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.BeginVertical("box");
                EditorGUI.indentLevel++;
                EditorGUILayout.PrefixLabel("Select A Custom Render Texture",followingStyle: "Popup", labelStyle: LongLabel(-10));
                materialChooser = EditorGUILayout.Popup(materialChooser,materialChooserList, GUILayout.MaxWidth(350f));
                switch(so.FindProperty("DMXMode").intValue)
                {
                    default:
                            switch(materialChooser)
                            {
                                default:
                                    break;
                                case 1:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_H_CRT_Color_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 2:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_H_CRT_Mvmt_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 3:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_H_CRT_Spin_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 4:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_H_CRT_StrobeTime_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 5:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_H_CRT_StrobeOut_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;      
                                case 6:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(audiolink_CRT_InterpolationMat);
                                    EditorGUILayout.EndVertical();
                                    break;                                                           
                            }
                        break;
                    case 1:
                            switch(materialChooser)
                            {
                                default:
                                    break;
                                case 1:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_V_CRT_Color_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 2:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_V_CRT_Mvmt_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 3:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_V_CRT_Spin_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 4:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_V_CRT_StrobeTime_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 5:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_V_CRT_StrobeOut_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;      
                                case 6:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(audiolink_CRT_InterpolationMat);
                                    EditorGUILayout.EndVertical();
                                    break;                                                           
                            }
                        break;
                    case 2:
                            switch(materialChooser)
                            {
                                default:
                                    break;
                                case 1:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_L_CRT_Color_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 2:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_L_CRT_Mvmt_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 3:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_L_CRT_Spin_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 4:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_L_CRT_StrobeTime_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;
                                case 5:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(dmx_L_CRT_StrobeOut_Mat);
                                    EditorGUILayout.EndVertical();
                                    break;      
                                case 6:
                                    EditorGUILayout.BeginVertical();
                                    CreateMaterialGUI(audiolink_CRT_InterpolationMat);
                                    EditorGUILayout.EndVertical();
                                    break;                                                           
                            }
                        break;
                }
                EditorGUI.indentLevel--;
                EditorGUILayout.EndVertical();
            }
                
                EditorGUILayout.EndVertical();
                //EditorGUILayout.Space();
                
                //GuiLine();
                //GUILayout.Label("Prefab Spawn List", Title2());

                EditorGUILayout.BeginHorizontal("box");


                //EditorGUILayout.Space();
                string t = "Show DMX Prefab Spawn Buttons";
                if(dmxSpawnsFoldout)
                    t = "Hide DMX Prefab Spawn Buttons";
                EditorGUILayout.BeginVertical("box", GUILayout.MaxWidth(((position.width/2f)-30f)));
                dmxSpawnsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(dmxSpawnsFoldout,Label(t, "Show/Hide DMX Prefab Spawn Buttons!"), Title2Foldout());
                //EditorGUILayout.BeginVertical("box");
                if(dmxSpawnsFoldout)
                {
                        {
                            EditorGUILayout.BeginVertical("box", GUILayout.MaxWidth(((position.width/2f)-32f)));
                            GUILayout.Label("DMX Screens & Readers", Title4());

                            GUILayout.Label("TekOSC To Editor", Title3());
                            EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                            if(GUILayout.Button(Label("Horizontal", "Spawn the horizontal version of the TekOSC DMX Reader! Use this to send DMX to the Unity Editor through OSC without OBS!"), HalfButton()))
                            {
                                Debug.Log("VRSL Control Panel: Spawning Horizontal OSC Grid Reader...");
                                if(LoadPrefabs())
                                    SpawnPrefabWithUndo(oscGridReaderHorizontalPrefab, "Spawn OSC Grid Reader", false, false);
                                Repaint();
                            }
                            if(GUILayout.Button(Label("Vertical", "Spawn the vertical version of the TekOSC DMX Reader! Use this to send DMX to the Unity Editor through OSC without OBS!"), HalfButton()))
                            {
                                Debug.Log("VRSL Control Panel: Spawning Vertical OSC Grid Reader...");
                                if(LoadPrefabs())
                                    SpawnPrefabWithUndo(oscGridReaderVerticalPrefab, "Spawn OSC Grid Reader", false, false);
                                Repaint();
                            }
                            EditorGUILayout.EndHorizontal();
                            
                            // GUILayout.Label("DMX Reader Screens", Title2());
                            if(hasDesktop)
                            {
                                GUILayout.Label("uDesktopDuplication (Desktop To Editor)", Title3());
                                
                                EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                                    if(GUILayout.Button(Label("Horizontal", "Spawn the horizontal version of the uDesktop DMX Reader screen! Use this send your DMX stream directly to the Unity Editor by copying your screen!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Horizontal Desktop to Editor DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uDesktopHorizontalPrefab, "Spawn Desktop To Editor Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uDesktopHorizontalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Vertical", "Spawn the vertical version of the uDesktop DMX Reader screen! Use send your DMX stream directly to the Unity Editor by copying your screen!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Vertical Desktop to Editor DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uDesktopVerticalPrefab, "Spawn Desktop To Editor Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uDesktopVerticalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Legacy", "Spawn the legacy version of the uDesktop DMX Reader screen! Use send your DMX stream directly to the Unity Editor by copying your screen!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Legacy Desktop to Editor DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uDesktopLegacyPrefab, "Spawn Desktop To Editor Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uDesktopLegacyPrefab as GameObject), null);
                                        Repaint();
                                    }
                                EditorGUILayout.EndHorizontal();
                            }
                            // EditorGUILayout.EndVertical();
                            if(hasUsharpVideo)
                            {
                                GUILayout.Label("USharpVideo Player", Title3());
                                //EditorGUILayout.BeginVertical("box");
                                
                                EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                                    if(GUILayout.Button(Label("Horizontal", "Spawn the horizontal version of the USharpVideo Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Horizontal USharpVideo DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uVidHorizontalPrefab, "Spawn USharpVideo DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidHorizontalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Vertical", "Spawn the vertical version of the USharpVideo Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Vertical USharp Video DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uVidVerticalPrefab, "Spawn USharp Video DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidVerticalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Legacy", "Spawn the legacy version of the USharpVideo Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Legacy USharpVideo DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(uVidLegacyPrefab, "Spawn USharpVideo DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidLegacyPrefab as GameObject), null);
                                        Repaint();
                                    }
                                EditorGUILayout.EndHorizontal();
                            }
                            if(hasVideoTXL)
                            {
                                GUILayout.Label("VideoTXL Player", Title3());
                                //EditorGUILayout.BeginVertical("box");
                                
                                EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                                    if(GUILayout.Button(Label("Horizontal", "Spawn the horizontal version of the VideoTXL Video Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Horizontal VideoTXL Video DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(videoTXLHorizontal, "Spawn VideoTXL Video DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidHorizontalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Vertical", "Spawn the vertical version of the VideoTXL Video Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Vertical VideoTXL Video DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(videoTXLVertical, "Spawn VideoTXL Video DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidVerticalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                EditorGUILayout.EndHorizontal();
                            }
                            if(hasVideoTXL)
                            {
                                GUILayout.Label("ProTV Player", Title3());
                                //EditorGUILayout.BeginVertical("box");
                                
                                EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                                    if(GUILayout.Button(Label("Horizontal", "Spawn the horizontal version of the ProTV Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Horizontal ProTV DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(proTVHorizontal, "Spawn ProTV DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidHorizontalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                    if(GUILayout.Button(Label("Vertical", "Spawn the vertical version of the ProTV Player DMX Reader Screen. Use this video player prefab to stream DMX data to VRChat via Twitch/VRCDN! You can replace the video player in this prefab with any other video player you want as long as the screen gets duplicated to the larger plane!"), HalfButton()))
                                    {
                                        Debug.Log("VRSL Control Panel: Spawning Vertical ProTV DMX Screen...");
                                        if(LoadPrefabs())
                                            SpawnPrefabWithUndo(proTVVertical, "Spawn ProTV DMX Screen", false, false);
                                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(uVidVerticalPrefab as GameObject), null);
                                        Repaint();
                                    }
                                EditorGUILayout.EndHorizontal();
                            }
                            EditorGUILayout.EndVertical();
                        }
                   // EditorGUILayout.EndVertical();
                    string fp = "";
                    switch(panel.DMXMode)
                    {
                        case 0:
                            fp = "Horizontal";
                            break;
                        case 1:
                            fp = "Vertical";
                            break;
                        case 2:
                            fp = "Legacy";
                            break;
                        default:
                            break;
                    }  
                    //EditorGUILayout.BeginHorizontal(); 
                    GuiLine();
                    GUILayout.Label("Fixture Prefabs: " + fp, Title4());
                    //EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    int mode = panel.DMXMode;

                    string legacyfixString = legacyFixtures || mode == 2 ? "(13CH)" : "(5CH)";
                    string giSuffix = (hasDMXGI && useGIPrefabs) ? "+GI" : ""; 
                    //legacyfixString = legacyfixString + giSuffix;


                    if(GUILayout.Button(Label("SpotLight (13CH)", "Spawn the " + fp + " version of the DMX Spotlight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Spotlight Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(spotlight_h, "Spawn Horizontal Spotlight", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(spotlight_v, "Spawn Vertical Spotlight", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(spotlight_l, "Spawn Legacy Spotlight", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("WashLight (13CH)", "Spawn the " + fp + " version of the DMX Moving Washlight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Washlight Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(washlight_h, "Spawn Horizontal Washlight", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(washlight_v, "Spawn Vertical Washlight", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(washlight_l, "Spawn Legacy Washlight", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Blinder " + legacyfixString, "Spawn the " + fp + " version of the DMX Blinder prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Blinder Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(blinder_h, "Spawn Horizontal Blinder", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(blinder_v, "Spawn Vertical Blinder", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(blinder_l, "Spawn Legacy Blinder", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Flasher (1CH)", "Spawn the " + fp + " version of the DMX Flasher prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Flasher Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(flasher_h, "Spawn Horizontal Flasher", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(flasher_v, "Spawn Vertical Flasher", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(flasher_l, "Spawn Legacy Flasher", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("ParLight " + legacyfixString, "Spawn the " + fp + " version of the DMX Parlight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Parlight Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(parlight_h, "Spawn Horizontal Parlight", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(parlight_v, "Spawn Vertical Parlight", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(parlight_l, "Spawn Legacy Parlight", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("LightBar " + legacyfixString, "Spawn the " + fp + " version of the DMX LightBar prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " LightBar Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(lightbar_h, "Spawn Horizontal LightBar", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(lightbar_v, "Spawn Vertical LightBar", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(lightbar_l, "Spawn Legacy LightBar", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Discoball (1CH)", "Spawn the " + fp + " version of the DMX Discoball prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Discoball Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(discoball_h, "Spawn Horizontal Discoball", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(discoball_v, "Spawn Vertical Discoball", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(discoball_l, "Spawn Legacy Discoball", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Laser (13CH)", "Spawn the " + fp + " version of the DMX Basic Laser prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Laser Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(laser_h, "Spawn Horizontal Laser", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(laser_v, "Spawn Vertical Laser", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(laser_l, "Spawn Legacy Laser", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                    if(GUILayout.Button(Label("6x4 Light (5CH)", "Spawn the " + fp + " version of the DMX 6x4 Light prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " 6x4 Light Prefab Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(sixFour_h, "Spawn Horizontal 6x4 Light", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(sixFour_v, "Spawn Vertical 6x4 Light", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(sixFour_l, "Spawn Legacy 6x4 Light", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Multi-Lightbar (5CH)", "Spawn the " + fp + " version of the DMX Multi-Lightbar prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning DMX " + fp + " Multi-Lightbar Prefab Prefab...");
                        if(LoadFixturePrefabs(mode))
                        {
                            try{
                                switch(mode)
                                {
                                    case 0:
                                        SpawnPrefabWithUndo(multiLightbar_h, "Spawn Horizontal Multi-Lightbar", true, false);
                                        break;
                                    case 1:
                                        SpawnPrefabWithUndo(multiLightbar_v, "Spawn Vertical Multi-Lightbar", true, false);
                                        break;
                                    case 2:
                                        SpawnPrefabWithUndo(multiLightbar_l, "Spawn Legacy Multi-Lightbar", true, false);
                                        break; 
                                    default:
                                        break;                                    
                                }
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }

                    EditorGUILayout.EndHorizontal();
                    StageEffectButtons(mode);
                  //  panel.useLegacyStaticLights = so.FindProperty("useLegacyStaticLights").boolValue;
                 //   panel.useLegacyStaticLights = EditorGUILayout.Toggle("Use Legacy Static Lights", panel.useLegacyStaticLights);
                    EditorGUILayout.BeginHorizontal();
                    soptr.FindProperty("useLegacyStaticLights").boolValue = EditorGUILayout.ToggleLeft("Use Old 13 Channel Static Lights (Not Recommended)", panel.useLegacyStaticLights);

                    if(hasDMXGI)
                    {
                        useGIPrefabs = EditorGUILayout.ToggleLeft("Use VRSL GI Prefabs", useGIPrefabs);
                    }
                    // if(hasDMXGI)
                    // {
                    //     soptr.FindProperty("useDMXGI").boolValue = EditorGUILayout.ToggleLeft("Enable DMX GI Prefabs", panel.useDMXGI);
                    // }
                    EditorGUILayout.EndHorizontal();


                    
                }  
     
                EditorGUILayout.EndFoldoutHeaderGroup();
                EditorGUILayout.EndVertical();
               //EditorGUILayout.Space();
                string a = "Show AudioLink Prefab Spawn Buttons";
                if(audioLinkSpawnsFoldout)
                    a = "Hide AudioLink Prefab Spawn Buttons";
                EditorGUILayout.BeginVertical("box", GUILayout.MaxWidth((position.width/2)));
                audioLinkSpawnsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(audioLinkSpawnsFoldout,Label(a, "Show/Hide AudioLink Prefab Spawn Buttons!"), Title2Foldout());
                if(audioLinkSpawnsFoldout)
                {
                    GUILayout.Label("AudioLink Prefabs", Title3());
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("Spawn Standard AudioLink Prefab", "Spawn the standard AudioLink prefab that comes with AudioLink."), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning Standard AudioLink Prefab...");
                        if(LoadPrefabs())
                            SpawnPrefabWithUndo(audioLinkPrefab, "Spawn AudioLink Prefab", false, false);
                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(audioLinkPrefab as GameObject), null);
                        Repaint();
                    }
                    if(GUILayout.Button(Label("Spawn VRSL AudioLink Prefab", "Spawn the slight modified version of the AudioLink Prefab. Use this one to have the smoothing sliders work"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning VRSL AudioLink Prefab...");
                        if(LoadPrefabs())
                            SpawnPrefabWithUndo(audioLinkVRSLPrefab, "Spawn VRSL AudioLink Prefab", false, false);
                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(audioLinkPrefab as GameObject), null);
                        Repaint();
                    }

                    EditorGUILayout.EndHorizontal();

                    GUILayout.Label("Controller Prefabs", Title3());
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("Spawn Standard AudioLink Controller", "Spawn the standard AudioLink Controller Prefab that comes with AudioLink."), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning VRSL AudioLink Controller Prefab...");
                        if(LoadPrefabs())
                            SpawnPrefabWithUndo(standardAudioLinkControllerPrefab, "Spawn AudioLink Controller", false, false);
                        Repaint();
                    }

                    if(GUILayout.Button(Label("Spawn VRSL AudioLink Controller", "Spawn the VRS version of the AudioLink Controller Prefab. This version has extra smoothing sliders to smooth out the pulsing from AudioLink for the lights."), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning VRSL AudioLink Controller Prefab...");
                        if(LoadPrefabs())
                            SpawnPrefabWithUndo(audioLinkControllerPrefab, "Spawn VRSL AudioLink Controller", false, false);
                            //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(audioLinkControllerPrefab as GameObject), null);
                        Repaint();
                    }

                    EditorGUILayout.EndHorizontal();
                    GUILayout.Label("Fixture Prefabs: ", Title3());
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("SpotLight", "Spawn the AudioLink version of the VRSL Spotlight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Spolight Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(spotlight_a, "Spawn AudioLink Spotlight", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("WashLight", "Spawn the AudioLink version of the VRSL WashLight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Washlight Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(washlight_a, "Spawn AudioLink Washlight", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Blinder", "Spawn the AudioLink version of the VRSL Blinder prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Blinder Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(blinder_a, "Spawn AudioLink Blinder", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Flasher", "Spawn the AudioLink version of the VRSL Flasher prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Flasher Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(flasher_a, "Spawn AudioLink Flasher", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("ParLight", "Spawn the AudioLink version of the VRSL ParLight prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Parlight Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(parlight_a, "Spawn AudioLink Parlight", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("LightBar", "Spawn the AudioLink version of the VRSL LightBar prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink LightBar Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(lightbar_a, "Spawn AudioLink LightBar", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Discoball" ,"Spawn the AudioLink version of the VRSL Discoball prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Discoball Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(discoball_a, "Spawn AudioLink Discoball", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Laser", "Spawn the AudioLink version of the VRSL Basic Laser prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Laser Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(laser_a, "Spawn AudioLink Laser", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal(GUILayout.MaxWidth((position.width/2f)));
                    if(GUILayout.Button(Label("6x4 Light", "Spawn the AudioLink version of the VRSL 6x4 Light prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink 6x4 Light Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(sixFour_a, "Spawn AudioLink 6x4 Light", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    if(GUILayout.Button(Label("Multi-Lightbar", "Spawn the AudioLink version of the VRSL Multi-Lightbar prefab!"), HalfButton()))
                    {
                        Debug.Log("VRSL Control Panel: Spawning AudioLink Multi-Lightbar Prefab...");
                        if(LoadFixturePrefabs(3))
                        {
                            try
                            {
                                SpawnPrefabWithUndo(multiLightbar_a, "Spawn AudioLink Multi-Lightbar", true, true);
                            }
                            catch(Exception e)
                            {
                                Debug.Log("VRSL Control Panel: DMX Fixture Prefab Spawn Failed!");
                                e.ToString();
                            }
                            Repaint();
                        }
                    }
                    EditorGUILayout.EndHorizontal();
                    StageEffectButtons(3);

                    if(hasDMXGI)
                    {
                        useGIPrefabs = EditorGUILayout.ToggleLeft("Use VRSL GI Prefabs", useGIPrefabs);
                    }                   
                }


                EditorGUILayout.EndFoldoutHeaderGroup();
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space();


              //  EditorGUI.BeginDisabledGroup(!panel.isUsingDMX);

                //EditorGUI.EndDisabledGroup();



                

                //EditorGUILayout
                soptr.ApplyModifiedProperties();
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.UpdateProxy();
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                panel.panRangeTarget = soptr.FindProperty("panRangeTarget").floatValue;
                panel.tiltRangeTarget = soptr.FindProperty("tiltRangeTarget").floatValue;
                panel.useLegacyStaticLights = soptr.FindProperty("useLegacyStaticLights").boolValue;
                panel.videoSampleTargetTexture = (Texture)soptr.FindProperty("videoSampleTargetTexture").objectReferenceValue;
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                panel.ApplyProxyModifications(); 
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                
            }
            GuiLine();
            GUILayout.Label("Fixture List", Title2());
            EditorGUILayout.Space(5f);
           // EditorGUILayout.BeginHorizontal();
           // GUILayout.Label("DMX Fixture Count: " + GetFixtureCount());
          //  GUILayout.Label("Audiolink Fixture Count: " + GetAudioLinkFixtureCount());
           // EditorGUILayout.EndHorizontal();
           int dmxCount = GetFixtureCount();
           int audioLinkCount = GetAudioLinkFixtureCount();
            EditorGUILayout.Space(5f);
            if(GUILayout.Button(Label("Update Fixtures", "Apply all changes in the fixture list to all affected fixtures in the scene! Also ensures all fixtures are updated with the current global statuses of the control panel."), BigButton()))
            {
                if(panel.isUsingDMX)
                {
                    MassApplyExtendedUniverseStatus();
                }
                Debug.Log("VRSL Control Panel: Applying Changes!");
                ApplyChangesToFixtures(true, false, false);
                ResetItems(false);
                Repaint();
            }
            if(GUILayout.Button(Label("Discard Changes", "Discard all changes in the fixture list to all affected fixtures in the scene!"), NormalButton()))
            {
                Debug.Log("VRSL Control Panel: Discarding Changes!");
                ApplyChangesToFixtures(false, false, false);
                ResetItems(false);
                Repaint();
            }
            GUILayout.BeginHorizontal();

            so = new SerializedObject(panel);

            ////////////////////////////////////////////////////////////////////////
            Color bg = GUI.backgroundColor;
            GUIContent dmxRectText = new GUIContent(ToggleText(panel.isUsingDMX,"DMX (" + dmxCount +")"), "Enable/Disable DMX mode from this scene. This will disable all corresponding DMX render textures and prevent them from updating at runtime.");
            Rect dmxRect = GUILayoutUtility.GetRect(dmxRectText, NormalButtonToggle(panel.isUsingDMX, dmxHover));
            if (Event.current.type == EventType.Repaint && dmxRect.Contains(Event.current.mousePosition))
            {
                dmxHover = true;
            }
            else
            {
                dmxHover = false;
            }
            so.FindProperty("isUsingDMX").boolValue = GUI.Toggle(dmxRect, panel.isUsingDMX, dmxRectText, NormalButtonToggle(panel.isUsingDMX, dmxHover));
            //so.FindProperty("isUsingDMX").boolValue = GUILayout.Toggle(panel.isUsingDMX, ToggleText(panel.isUsingDMX,"DMX"), NormalButtonToggle(panel.isUsingDMX, dmxHover));
            
            GUIContent audioRectText = new GUIContent(ToggleText(panel.isUsingAudioLink,"AUDIOLINK (" + audioLinkCount + ")"), "Enable/Disable AudioLink mode from this scene. This will diable all corresponding AudioLink render textures and prevent them from updating at runtime.");
            Rect audioRect = GUILayoutUtility.GetRect(audioRectText, NormalButtonToggle(panel.isUsingAudioLink, audioLinkHover));
            if (Event.current.type == EventType.Repaint && audioRect.Contains(Event.current.mousePosition))
            {
                audioLinkHover = true;
            }
            else
            {
                audioLinkHover = false;
            }
            so.FindProperty("isUsingAudioLink").boolValue = GUI.Toggle(audioRect, panel.isUsingAudioLink, audioRectText, NormalButtonToggle(panel.isUsingAudioLink, audioLinkHover));
            //so.FindProperty("isUsingAudioLink").boolValue = GUILayout.Toggle(panel.isUsingAudioLink, ToggleText(panel.isUsingAudioLink,"AUDIOLINK"), NormalButtonToggle(panel.isUsingAudioLink, audioLinkHover));

            GUI.backgroundColor = bg;
            /////////////////////////////////////////////////////////////////////////////////



            so.ApplyModifiedProperties();
#if UDONSHARP
            #pragma warning disable 0618 //suppressing obsoletion warnings
            panel.UpdateProxy();
            #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
            panel.isUsingDMX = so.FindProperty("isUsingDMX").boolValue;
            panel.isUsingAudioLink = so.FindProperty("isUsingAudioLink").boolValue;
#if UDONSHARP
            #pragma warning disable 0618 //suppressing obsoletion warnings
            panel.ApplyProxyModifications();
            #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            float sectionWidth = position.width /2;
            dmxScrollPos = EditorGUILayout.BeginScrollView(dmxScrollPos, true, true, GUILayout.MaxWidth((sectionWidth)));
            if(panel.isUsingDMX)
            {

                for(int i = 0; i < universes.Length; i++)
                {

                    if(!last9UniverseStatus && i >=3)
                    {
                        continue;
                    }

                    universeFold[i] = EditorGUILayout.BeginFoldoutHeaderGroup(universeFold[i], Label("Universe " + (i + 1), "Show/Hide all fixtures in in DMX Universe " + (i+1)), Title1Foldout());
                    EditorGUILayout.EndFoldoutHeaderGroup();
                    GuiLine();

                    if(universeFold[i])
                    {

                        if(universes[i] == null)
                        {
                            continue;
                        }
                        foreach(DMXListItem fixture in universes[i])
                        {
                            //bool showPosition = false;
                            
                            //GUILayout.Space(2.0f);
                            EditorGUILayout.BeginHorizontal();
                            GUILayout.Space(15f);
                            fixture.foldout = EditorGUILayout.BeginFoldoutHeaderGroup(fixture.foldout,"<b><i>Channel: " + fixture.light._GetDMXChannel() + "</i></b> \n" + fixture.light.name, SelectionFoldout());
                            if(GUILayout.Button("Copy", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                            {
                                //Debug.Log("Test Copy Button!~");
                                try{
                                copyDMXListProx = new DMXListItem(fixture.light,false);
                                Debug.Log("Copying properties from fixture: " + fixture.light.name);
                                }
                                catch(MissingReferenceException e)
                                {
                                    e.GetType();
                                    Debug.Log("Failed to copy properties over! Was the fixture deleted recently?");
                                }

                            }
                            if(GUILayout.Button("Paste", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                            {
                                try{
                                    if(copyDMXListProx != null)
                                    {
                                        CopyPasteFunction(fixture, copyDMXListProx);
                                        Debug.Log("Pasting properties from fixture: " + copyDMXListProx.light.name);
                                    }
                                    else
                                    {
                                        Debug.Log("Copy from a fixture first before using this!");
                                    }
                                }
                                catch(MissingReferenceException e)
                                {
                                    e.GetType();
                                    Debug.Log("Failed to past properties over! Was the fixture deleted recently?");
                                }
                            }
                            EditorGUILayout.EndHorizontal();
                        // EditorGUILayout.Foldout(dmxBoolList[dmxLights.IndexOf(light)],"U: " + light._GetUniverse() + " CH: " + light._GetDMXChannel() + " " + light.name, FoldOutStyle());
                            if(fixture.foldout)
                            {
                                EditorGUILayout.BeginVertical("box");
                                GUILayout.Space(8.0f);
                                EditorGUI.BeginDisabledGroup(true);
                                EditorGUILayout.ObjectField("Selected Fixture",fixture.light, fixture.light.GetType(), true, GUILayout.MaxWidth(sectionWidth -10));
                                EditorGUI.EndDisabledGroup();


                                GUILayout.Space(15.0f);
                                GUILayout.Label("DMX Settings", SecLabel());
                                GUILayout.Space(8.0f);
                                fixture.P_enableDMXChannels = EditorGUILayout.Toggle("Enable DMX", fixture.P_enableDMXChannels);
                                fixture.P_enableFineChannels = EditorGUILayout.Toggle("Enable Fine Channels", fixture.P_enableFineChannels);
                                fixture.P_nineUniverseMode = EditorGUILayout.Toggle("Extended Universe Mode", fixture.P_nineUniverseMode);
                                fixture.P_fixtureID = EditorGUILayout.IntField("Fixture ID", fixture.P_fixtureID, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_useLegacySectorMode = EditorGUILayout.Toggle("Legacy Sector Mode",fixture.P_useLegacySectorMode);
                                if(fixture.P_useLegacySectorMode)
                                {
                                    fixture.P_sector = EditorGUILayout.IntField("Sector", fixture.P_sector, GUILayout.MaxWidth(sectionWidth - 10));
                                    fixture.P_singleChannelMode = EditorGUILayout.Toggle("Single Channel Mode",fixture.P_singleChannelMode);
                                    if(fixture.P_singleChannelMode)
                                    {
                                        fixture.P_Channel = EditorGUILayout.IntSlider("Single Channel CH",fixture.P_Channel, 0, 12, GUILayout.MaxWidth(sectionWidth - 10));
                                    }
                                }
                                else
                                {
                                    fixture.P_dmxChannel = EditorGUILayout.IntSlider("DMX Channel",fixture.P_dmxChannel, 1, 512, GUILayout.MaxWidth(sectionWidth - 10));
                                    fixture.P_dmxUniverse = EditorGUILayout.IntSlider("Universe",fixture.P_dmxUniverse, 1, panel.useExtendedUniverses ? 9 : Mathf.Max(3, fixture.P_dmxUniverse), GUILayout.MaxWidth(sectionWidth - 10));
                                }
                                fixture.P_legacyGoboRange = EditorGUILayout.Toggle("Legacy Gobo Range",fixture.P_legacyGoboRange);
                                GUILayout.Space(4.0f);

                                GUILayout.Space(4.0f);
                                GUILayout.Label("General Settings", SecLabel());
                                GUILayout.Space(8.0f);
                                fixture.P_globalIntensity = EditorGUILayout.Slider("Global Intensity",fixture.P_globalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_finalIntensity = EditorGUILayout.Slider("Final Intensity",fixture.P_finalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_lightColorTint = EditorGUILayout.ColorField(colorLabel,fixture.P_lightColorTint, true,true,true, GUILayout.MaxWidth(sectionWidth - 10));
                                GUILayout.Space(4.0f);
                                GUILayout.Label("Movement Settings", SecLabel());
                                GUILayout.Space(8.0f);
                                fixture.P_invertPan = EditorGUILayout.Toggle("Invert Pan", fixture.P_invertPan);
                                fixture.P_invertTilt = EditorGUILayout.Toggle("Invert Tilt", fixture.P_invertTilt);
                                fixture.P_isUpsideDown = EditorGUILayout.Toggle("Is Upside Down?", fixture.P_isUpsideDown);
                                fixture.P_maxMinPan = EditorGUILayout.FloatField("Max/Min Pan Range", fixture.P_maxMinPan);
                                fixture.P_maxMinTilt = EditorGUILayout.FloatField("Max/Min Tilt Range", fixture.P_maxMinTilt);
                                GUILayout.Space(4.0f);
                                GUILayout.Space(4.0f);
                                GUILayout.Label("Fixture Settings", SecLabel());
                                GUILayout.Space(8.0f);
                                fixture.P_enableAutoSpin = EditorGUILayout.Toggle("Projection Spin", fixture.P_enableAutoSpin);
                                fixture.P_enableStrobe = EditorGUILayout.Toggle("Strobe Function", fixture.P_enableStrobe);
                                fixture.P_tiltOffsetBlue = EditorGUILayout.Slider("Tilt Offset",fixture.P_tiltOffsetBlue, 0f, 360f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_panOffsetBlueGreen = EditorGUILayout.Slider("Pan Offset",fixture.P_panOffsetBlueGreen, 0f, 360f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_selectGOBO = EditorGUILayout.IntSlider("GOBO Selection",fixture.P_selectGOBO, 1, 8, GUILayout.MaxWidth(sectionWidth - 10));
                                GUILayout.Space(4.0f);
                                GUILayout.Space(4.0f);
                                GUILayout.Label("Mesh Settings", SecLabel());
                                GUILayout.Space(8.0f);
                                fixture.P_coneWidth = EditorGUILayout.Slider("Cone Width",fixture.P_coneWidth, 0f, 5.5f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_coneLength = EditorGUILayout.Slider("Cone Length",fixture.P_coneLength, 0.5f, 10.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                fixture.P_maxConeLength = EditorGUILayout.Slider("Max Cone Length",fixture.P_maxConeLength, 0.275f, 10.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                GUILayout.Space(15.0f);

                                EditorGUILayout.EndVertical();
                            }

                            GuiLine();
                            EditorGUILayout.EndFoldoutHeaderGroup();

                            //GUILayout.Space(2.0f);
                            if(PrefabUtility.IsPartOfAnyPrefab(fixture.light))
                            {
                                PrefabUtility.RecordPrefabInstancePropertyModifications(fixture.light);
                            }
                        }
                            // EditorGUILayout.EndVertical();
                            // EditorGUILayout.EndHorizontal();

                    }
                   // EditorGUILayout.EndVertical();
                   // EditorGUILayout.EndHorizontal();
                }
                //universeFourFold = EditorGUILayout.BeginFoldoutHeaderGroup(universeFourFold, Label("Universe 10 (Experimental)", "DMX Universe 10 is an experimental universe used for testing out the new DMX via Audio Amplitude feature. Any Audio Amplitude based scripts will appear here."), Title1Foldout());
               // GuiLine();
                //EditorGUILayout.EndFoldoutHeaderGroup();
            }
            EditorGUILayout.EndScrollView();
            audioLinkScrollPos = EditorGUILayout.BeginScrollView(audioLinkScrollPos, true, true,GUILayout.MaxWidth((position.width / 2)));
                if(panel.isUsingAudioLink)
                {

                    for(int i = 0; i < 4 ; i++)
                    {
                        string b = "";
                        switch(i)
                        {
                            case 0:
                                b = "(Bass)";
                                break;
                            case 1:
                                b = "(Low Mids)";
                                break;
                            case 2:
                                b = "(High Mids)";
                                break;
                            case 3:
                                b = "(Treble)";
                                break;
                            default:
                                break;
                        }
                        bandFold[i] = EditorGUILayout.BeginFoldoutHeaderGroup(bandFold[i], Label("Band " + (i) + " " + b, "Show/Hide all fixtures on AudioLink Band " + i), Title1Foldout());
                        EditorGUILayout.EndFoldoutHeaderGroup();
                        GuiLine();
                        if(bandFold[i]){
                            foreach(AudioLinkListItem fixture in audioLinkLights)
                            {
                                
                                if(fixture.isLaser)
                                {
                                    if((int) fixture.laser.Band == i)
                                    {
                                        EditorGUILayout.BeginHorizontal();
                                        GUILayout.Space(15f);
                                        fixture.foldout = EditorGUILayout.BeginFoldoutHeaderGroup(fixture.foldout, fixture.laser.name, SelectionFoldout());
                                        if(GUILayout.Button("Copy", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                            copyAudioLinkListProx = new AudioLinkListItem(fixture.laser,false);
                                            Debug.Log("Copying properties from laser: " + fixture.laser.name);
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to copy properties over! Was the fixture deleted recently?");
                                            }
                                        }
                                        if(GUILayout.Button("Paste", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                                if(copyAudioLinkListProx != null)
                                                {
                                                    
                                                    if(copyAudioLinkListProx.light != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.light.name);
                                                        CopyPasteFunctionAudioLinkNoBandFixture(fixture, copyAudioLinkListProx);
                                                    }
                                                    else if(copyAudioLinkListProx.laser != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.laser.name);
                                                        CopyPasteFunctionAudioLinkNoBandLaser(fixture, copyAudioLinkListProx);
                                                    }
                                                }
                                                else
                                                {
                                                    Debug.Log("Copy from a fixture first before using this!");
                                                }
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to past properties over! Was the fixture deleted recently?");
                                            }
                                        }
                                        if(GUILayout.Button("Paste w/ Bands", GUILayout.MinWidth(105f), GUILayout.MaxWidth(105f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                                if(copyAudioLinkListProx != null)
                                                {
                                                    
                                                    if(copyAudioLinkListProx.light != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.light.name);
                                                        CopyPasteFunctionAudioLinkFixture(fixture, copyAudioLinkListProx);
                                                    }
                                                    else if(copyAudioLinkListProx.laser != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.laser.name);
                                                        CopyPasteFunctionAudioLinkLaser(fixture, copyAudioLinkListProx);
                                                    }
                                                }
                                                else
                                                {
                                                    Debug.Log("Copy from a fixture first before using this!");
                                                }
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to past properties over! Was the fixture deleted recently?");
                                            }
                                        }
                                        EditorGUILayout.EndHorizontal();
                                        if(fixture.foldout)
                                        {
                                            EditorGUILayout.BeginHorizontal("box");
                                            GUILayout.Space(30f);
                                            
                                            EditorGUILayout.BeginVertical();
                                            EditorGUI.BeginDisabledGroup(true);
                                            EditorGUILayout.ObjectField("Band: " + fixture.laser.Band + " Delay: " + fixture.laser.Delay,fixture.laser, fixture.laser.GetType(), true, GUILayout.MaxWidth(sectionWidth - 10));
                                            EditorGUI.EndDisabledGroup();                                            
                                            GUILayout.Space(15.0f);
                                            GUILayout.Label("AudioLink Settings", SecLabel());
                                            GUILayout.Space(8.0f);
                                            fixture.P_enableAudioLink = EditorGUILayout.Toggle("Enable AudioLink", fixture.P_enableAudioLink);
                                            //fixture.P_band = EditorGUILayout.IntField("Band", fixture.P_band, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_band = (AudioLinkBandState) EditorGUILayout.EnumPopup("Band", fixture.P_band, GUILayout.MaxWidth(sectionWidth - 10));

                                            fixture.P_delay = EditorGUILayout.IntSlider("Delay",fixture.P_delay, 0, 31, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_bandMultiplier = EditorGUILayout.Slider("Band Multiplier",fixture.P_bandMultiplier, 1f, 15f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableColorChord = EditorGUILayout.Toggle("Enable Color Chord", fixture.P_enableColorChord);
                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("General Settings", SecLabel());
                                            GUILayout.Space(8.0f);

                                            fixture.P_globalIntensity = EditorGUILayout.Slider("Global Intensity",fixture.P_globalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_finalIntensity = EditorGUILayout.Slider("Final Intensity",fixture.P_finalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_lightColorTint = EditorGUILayout.ColorField(colorLabel,fixture.P_lightColorTint, true,true,true, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableColorTextureSampling = EditorGUILayout.Toggle("Enable Texture Sampling", fixture.P_enableColorTextureSampling);
                                            fixture.P_textureSamplingCoordinates = EditorGUILayout.Vector2Field("Texture Sampling Coordinates", fixture.P_textureSamplingCoordinates, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableThemeColorSampling = EditorGUILayout.Toggle("Enable Theme Color Sampling", fixture.P_enableThemeColorSampling);
                                            fixture.P_themeColorTarget = EditorGUILayout.IntSlider("Theme Color Target", fixture.P_themeColorTarget, 1, 4, GUILayout.MaxWidth(sectionWidth - 10));
                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("Mesh Settings", SecLabel());
                                            GUILayout.Space(8.0f);

                                            fixture.P_coneWidth = EditorGUILayout.Slider("Cone Width",fixture.P_coneWidth, -3.75f, 20.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneLength = EditorGUILayout.Slider("Cone Length",fixture.P_coneLength,-0.5f, 5.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneFlatness = EditorGUILayout.Slider("Cone Flatness",fixture.P_coneFlatness, 0.0f, 1.999f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneXRotation = EditorGUILayout.Slider("Cone X Rotation",fixture.P_coneXRotation, -90.0f, 90.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneYRotation = EditorGUILayout.Slider("Cone Y Rotation",fixture.P_coneYRotation, -90.0f, 90.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneZRotation = EditorGUILayout.Slider("Cone Z Rotation",fixture.P_coneZRotation, -90.0f, 90.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_laserCount = EditorGUILayout.IntSlider("Laser Count",fixture.P_laserCount, 4, 68, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_laserThickness = EditorGUILayout.Slider("Laser Thickness",fixture.P_laserThickness, 0.003f, 0.25f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_laserScroll = EditorGUILayout.Slider("Laser Scroll",fixture.P_laserScroll, -1.0f, 1.0f, GUILayout.MaxWidth(sectionWidth - 10));



                                            GUILayout.Space(15.0f);
                                            EditorGUILayout.EndVertical();
                                            EditorGUILayout.EndHorizontal();
                                        }
                                        GuiLine();
                                        EditorGUILayout.EndFoldoutHeaderGroup();
                                    }
                                }
                                else
                                {
                                    if((int) fixture.light.Band == i)
                                    {
                                        EditorGUILayout.BeginHorizontal();
                                        GUILayout.Space(15f);
                                        fixture.foldout = EditorGUILayout.BeginFoldoutHeaderGroup(fixture.foldout, fixture.light.name, SelectionFoldout());
                                        if(GUILayout.Button("Copy", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                            copyAudioLinkListProx = new AudioLinkListItem(fixture.light,false);
                                            Debug.Log("Copying properties from laser: " + fixture.light.name);
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to copy properties over! Was the fixture deleted recently?");
                                            }
                                        }
                                        if(GUILayout.Button("Paste", GUILayout.MinWidth(45f), GUILayout.MaxWidth(45f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                                if(copyAudioLinkListProx != null)
                                                {
                                                    //CopyPasteFunctionAudioLinkNoBand(fixture, copyAudioLinkListProx);
                                                    if(copyAudioLinkListProx.light != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.light.name);
                                                        CopyPasteFunctionAudioLinkNoBandFixture(fixture, copyAudioLinkListProx);
                                                    }
                                                    else if(copyAudioLinkListProx.laser != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.laser.name);
                                                        CopyPasteFunctionAudioLinkNoBandLaser(fixture, copyAudioLinkListProx);
                                                    }
                                                }
                                                else
                                                {
                                                    Debug.Log("Copy from a fixture first before using this!");
                                                }
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to past properties over! Was the fixture deleted recently?");
                                            }                                            
                                        }
                                        if(GUILayout.Button("Paste w/ Bands", GUILayout.MinWidth(105f), GUILayout.MaxWidth(105f),GUILayout.MinHeight(28f)))
                                        {
                                            try{
                                                if(copyAudioLinkListProx != null)
                                                {
                                                   // CopyPasteFunctionAudioLink(fixture, copyAudioLinkListProx);
                                                    if(copyAudioLinkListProx.light != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.light.name);
                                                        CopyPasteFunctionAudioLinkFixture(fixture, copyAudioLinkListProx);
                                                    }
                                                    else if(copyAudioLinkListProx.laser != null)
                                                    {
                                                        Debug.Log("Pasting properties from fixture: " + copyAudioLinkListProx.laser.name);
                                                        CopyPasteFunctionAudioLinkLaser(fixture, copyAudioLinkListProx);
                                                    }
                                                }
                                                else
                                                {
                                                    Debug.Log("Copy from a fixture first before using this!");
                                                }
                                            }
                                            catch(MissingReferenceException e)
                                            {
                                                e.GetType();
                                                Debug.Log("Failed to past properties over! Was the fixture deleted recently?");
                                            }
                                        }
                                        EditorGUILayout.EndHorizontal();
                                        if(fixture.foldout)
                                        {
                                            EditorGUILayout.BeginHorizontal();
                                            GUILayout.Space(30f);
                                            
                                            EditorGUILayout.BeginVertical("box");
                                            EditorGUI.BeginDisabledGroup(true);
                                            EditorGUILayout.ObjectField("Band: " + fixture.light.Band + " Delay: " + fixture.light.Delay,fixture.light, fixture.light.GetType(), true, GUILayout.MaxWidth(sectionWidth - 10));
                                            EditorGUI.EndDisabledGroup();

                                            GUILayout.Space(15.0f);
                                            GUILayout.Label("AudioLink Settings", SecLabel());
                                            GUILayout.Space(8.0f);
                                            fixture.P_enableAudioLink = EditorGUILayout.Toggle("Enable AudioLink", fixture.P_enableAudioLink);
                                           // fixture.P_band = EditorGUILayout.IntField("Band", fixture.P_band, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_band = (AudioLinkBandState) EditorGUILayout.EnumPopup("Band", fixture.P_band, GUILayout.MaxWidth(sectionWidth - 10));

                                            fixture.P_delay = EditorGUILayout.IntSlider("Delay",fixture.P_delay, 0, 31, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_bandMultiplier = EditorGUILayout.Slider("Band Multiplier",fixture.P_bandMultiplier, 1f, 15f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableColorChord = EditorGUILayout.Toggle("Enable Color Chord", fixture.P_enableColorChord);
                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("General Settings", SecLabel());
                                            GUILayout.Space(8.0f);

                                            fixture.P_globalIntensity = EditorGUILayout.Slider("Global Intensity",fixture.P_globalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_finalIntensity = EditorGUILayout.Slider("Final Intensity",fixture.P_finalIntensity, 0f, 1f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_lightColorTint = EditorGUILayout.ColorField(colorLabel,fixture.P_lightColorTint, true,true,true, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableColorTextureSampling = EditorGUILayout.Toggle("Enable Texture Sampling", fixture.P_enableColorTextureSampling);
                                            fixture.P_textureSamplingCoordinates = EditorGUILayout.Vector2Field("Texture Sampling Coordinates", fixture.P_textureSamplingCoordinates, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableThemeColorSampling = EditorGUILayout.Toggle("Enable Theme Color Sampling", fixture.P_enableThemeColorSampling);
                                            fixture.P_themeColorTarget = EditorGUILayout.IntSlider("Theme Color Target", fixture.P_themeColorTarget, 1, 4, GUILayout.MaxWidth(sectionWidth - 10));
                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("Movement Settings", SecLabel());
                                            GUILayout.Space(8.0f);
                                            fixture.P_targetToFollow = EditorGUILayout.ObjectField("Target To Follow", fixture.P_targetToFollow, typeof(Transform), true, GUILayout.MaxWidth(sectionWidth - 10)) as Transform;
                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("Fixture Settings", SecLabel());
                                            GUILayout.Space(8.0f);
                                            fixture.P_spinSpeed = EditorGUILayout.Slider("Spin Speed",fixture.P_spinSpeed, -10f, 10f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_enableAutoSpin = EditorGUILayout.Toggle("Enable Auto Spin", fixture.P_enableAutoSpin);
                                            fixture.P_selectGOBO = EditorGUILayout.IntSlider("Select GOBO",fixture.P_selectGOBO, 1, 8, GUILayout.MaxWidth(sectionWidth - 10));

                                            GUILayout.Space(8.0f);
                                            GUILayout.Label("Mesh Settings", SecLabel());
                                            GUILayout.Space(8.0f);

                                            fixture.P_coneWidth = EditorGUILayout.Slider("Cone Width",fixture.P_coneWidth, 0f, 5.5f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_coneLength = EditorGUILayout.Slider("Cone Length",fixture.P_coneLength, 0.5f, 10.0f, GUILayout.MaxWidth(sectionWidth - 10));
                                            fixture.P_maxConeLength = EditorGUILayout.Slider("Max Cone Length",fixture.P_maxConeLength, 0.275f, 10.0f, GUILayout.MaxWidth(sectionWidth - 10));


                                            GUILayout.Space(15.0f);
                                            EditorGUILayout.EndVertical();
                                            EditorGUILayout.EndHorizontal();
                                        }
                                        GuiLine();
                                        EditorGUILayout.EndFoldoutHeaderGroup();
                                    }
                                }
                                if(fixture.isLaser && PrefabUtility.IsPartOfAnyPrefab(fixture.laser))
                                {
                                    PrefabUtility.RecordPrefabInstancePropertyModifications(fixture.laser);
                                } else
                                if(PrefabUtility.IsPartOfAnyPrefab(fixture.light))
                                {
                                    PrefabUtility.RecordPrefabInstancePropertyModifications(fixture.light);
                                }
                                
                            }
                        }
                        
                    }
                }                
            EditorGUILayout.EndScrollView();
            GUILayout.EndHorizontal();


        }
        else
        {
            EditorGUILayout.BeginVertical();
            GUILayout.Label("Please ensure the ''VRSL-LocalUIControlPanel'' prefab is in your scene!", WarningLabel());
            if(GUILayout.Button("Spawn VRSL Local UI Control Panel Prefab!"))
            {   
                if(controlPanelUiPrefab != null)
                {
                    Debug.Log("VRSL Control Panel: Spawning Control Panel Prefab...");
                    if(LoadPrefabs())
                        SpawnPrefabWithUndo(controlPanelUiPrefab, "Spawn VRSL Control Panel", false, false);
                        //Selection.SetActiveObjectWithContext(PrefabUtility.InstantiatePrefab(controlPanelUiPrefab as GameObject), null);
                    Repaint();
                }
                // else
                // {
                //     Debug.Log("Failed to spawn control panel, please try again...");
                //     LoadPrefabs();
                //     Repaint();
                // }
                //Instantiate(controlPanelUiPrefab);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

    }
    public void OnInspectorUpdate()
    {
        this.Repaint();
    }

    void OnDestroy() 
    {
        if(hasLocalPanel && panel != null)
        {

               // Debug.Log("VRSL Control Panel: Discarding any unsaved changes!");
                ApplyChangesToFixtures(false, false, true);
                ResetItems(false);
        }
    }

    private static GUIStyle SceneLabel()
    {
        GUIStyle g = new GUIStyle(EditorStyles.whiteLargeLabel);
        g.fontStyle = FontStyle.Bold;
        return g;
    }


     static void OnSceneGUI(SceneView sceneView) 
     {
     // Do your drawing here using Handles.
     Handles.BeginGUI();
        if(hasLocalPanel && panel != null)
        {
            if(panel.fixtureGizmos == 1)
            {
                foreach(DMXListItem fixture in dmxLights)
                {
                    try{
                        if(fixture != null)
                        {
                            Vector3 pos = fixture.light.transform.position;
                            pos.y+= 0.1f;
                            pos.x -= 0.05f;
                            Handles.Label(pos, "CH: " + fixture.light._GetDMXChannel() +"\n" + "ID: " + fixture.light.fixtureID, SceneLabel());
                        }
                    }
                    catch(MissingReferenceException e)
                    {
                        e.ToString();
                        continue;
                    }
                }
            }
            else if(panel.fixtureGizmos == 2)
            {
                foreach(DMXListItem fixture in dmxLights)
                {
                    try{
                        if(fixture != null)
                        {
                            Vector3 pos = fixture.light.transform.position;
                            pos.y+= 0.1f;
                            pos.x -= 0.05f;
                            Handles.Label(pos, "U: " + fixture.light._GetUniverse() +"\n" + "CH: " + fixture.light._GetDMXChannel() +"\n" + "ID: " + fixture.light.fixtureID, SceneLabel());
                        }
                    }
                    catch(MissingReferenceException e)
                    {
                        e.ToString();
                        continue;
                    }
                }

            }
        }
     // Do your drawing here using GUI.
     Handles.EndGUI();    
    }
}
}
#endif
