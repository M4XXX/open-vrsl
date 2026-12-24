using UnityEngine;
using UnityEngine.UI;
using System.Threading;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
using VRC.SDKBase.Midi;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Collections.Generic;

#if UDONSHARP
using UdonSharpEditor;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;
#endif

#endif


namespace VRSL.EditorScripts
{
    #if UNITY_EDITOR && !COMPILER_UDONSHARP
    [CanEditMultipleObjects]
    public class VRSL_UdonEditor : Editor
    {
        public static Texture logo;
       // public static string ver = "VR Stage Lighting ver:" + " <b><color=#6a15ce> 2.4</color></b>";
        public void OnEnable() 
        {
            logo = Resources.Load("VRStageLighting-Logo") as Texture;
        }
        //Draws one property and only writes it after a change. Writing it every time would copy the values of the first
        //selected fixture to all other selected ones.
        protected void Field<T>(string name, GUIContent label, System.Func<Rect, GUIContent, SerializedProperty, T> draw, System.Action<SerializedProperty, T> apply)
        {
            SerializedProperty property = serializedObject.FindProperty(name);
            Rect rect = EditorGUILayout.GetControlRect();
            label = EditorGUI.BeginProperty(rect, label, property);
            EditorGUI.BeginChangeCheck();
            T value = draw(rect, label, property);
            if(EditorGUI.EndChangeCheck()){apply(property, value);}
            EditorGUI.EndProperty();
        }
        protected void Toggle(string name, GUIContent label)
        {
            Field(name, label, (r, g, p) => EditorGUI.Toggle(r, g, p.boolValue), (p, v) => p.boolValue = v);
        }
        protected void IntField(string name, GUIContent label)
        {
            Field(name, label, (r, g, p) => EditorGUI.IntField(r, g, p.intValue), (p, v) => p.intValue = v);
        }
        protected void IntSlider(string name, GUIContent label, int min, int max)
        {
            Field(name, label, (r, g, p) => EditorGUI.IntSlider(r, g, p.intValue, min, max), (p, v) => p.intValue = v);
        }
        protected void FloatField(string name, GUIContent label)
        {
            Field(name, label, (r, g, p) => EditorGUI.FloatField(r, g, p.floatValue), (p, v) => p.floatValue = v);
        }
        protected void Slider(string name, GUIContent label, float min, float max)
        {
            Field(name, label, (r, g, p) => EditorGUI.Slider(r, g, p.floatValue, min, max), (p, v) => p.floatValue = v);
        }
        public static string GetVersion()
        {
            return VRSL.VRSLPackageVersion.GetLabel();
        }
        public static void DrawLogo()
        {
            Vector2 contentOffset = new Vector2(0f, -2f);
            GUIStyle style = new GUIStyle(EditorStyles.label);
            style.fixedHeight = 150;
            //style.fixedWidth = 300;
            style.contentOffset = contentOffset;
            style.alignment = TextAnchor.MiddleCenter;
            var rect = GUILayoutUtility.GetRect(300f, 140f, style);
            GUI.Box(rect, logo,style);
        }
        private static Rect DrawShurikenCenteredTitle(string title, Vector2 contentOffset, int HeaderHeight)
        {
            var style = new GUIStyle("ShurikenModuleTitle");
            style.font = new GUIStyle(EditorStyles.boldLabel).font;
            style.border = new RectOffset(15, 7, 4, 4);
            style.fontSize = 14;
            style.fixedHeight = HeaderHeight;
            style.contentOffset = contentOffset;
            style.alignment = TextAnchor.MiddleCenter;
            var rect = GUILayoutUtility.GetRect(16f, HeaderHeight, style);

            GUI.Box(rect, title, style);
            return rect;
        }
        public static void ShurikenHeaderCentered(string title)
        {
            DrawShurikenCenteredTitle(title, new Vector2(0f, -2f), 22);
        }
    }
    #endif


    #if !COMPILER_UDONSHARP && UNITY_EDITOR
    [CustomEditor(typeof(VRStageLighting_DMX_Static))]
    [CanEditMultipleObjects]
    public class VRStageLighting_DMX_Static_Editor : VRSL_UdonEditor
    {
        GUIStyle l, I;
        GUIContent colorLabel;
        VRSL_LocalUIControlPanel panel;
        string[] fixDefinitionNames = new string[1];
    //  SerializedProperty _globalIntensity;
        public static GUIStyle InfoLabel()
        {
            GUIStyle g = new GUIStyle();
            g.fontSize = 13;
            g.fontStyle = FontStyle.Italic;
            g.normal.textColor = Color.white;
            return g;
        }

        public static GUIStyle SectionLabel()
        {
            GUIStyle g = new GUIStyle();
            g.fontSize = 15;
            g.fontStyle = FontStyle.Bold;
            g.normal.textColor = Color.white;
            return g;
        }
        public new void OnEnable() 
        {
            base.OnEnable();
            l = SectionLabel();
            I = InfoLabel();
            colorLabel = new GUIContent();
            colorLabel.text = "Emission Color";
        //  _globalIntensity = serializedObject.FindProperty("globalIntensity");
        EditorApplication.hierarchyChanged += HierarchyChanged;
        SceneView.duringSceneGui += this.OnSceneGUI;
        GetPanel();
        }
        void OnSceneGUI(SceneView sceneView)
        {

        }
        string[] GetFixtureOptions(string fixtureDefGUID)
        {
          VRSL_FixtureDefinitions fixDefAsset = (VRSL_FixtureDefinitions) AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(fixtureDefGUID), typeof(VRSL_FixtureDefinitions));
          return fixDefAsset != null ? fixDefAsset.GetNames() : new string[0];
        }
        public void GetPanel()
        {
            VRSL_LocalUIControlPanel[] panels = UnityEngine.Object.FindObjectsByType<VRSL_LocalUIControlPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            panel = panels.Length > 0 ? panels[0] : null;
            if(panel != null)
            {
                fixDefinitionNames = GetFixtureOptions(panel.fixtureDefGUID);
            }
        }
        void OnDisable( )
        {
            EditorApplication.hierarchyChanged -= HierarchyChanged;
            SceneView.duringSceneGui -= this.OnSceneGUI;
        }
        private void HierarchyChanged()
        {
            VRStageLighting_DMX_Static fixture = (VRStageLighting_DMX_Static)target;
            UpdateSettings(fixture);
        }
        void UpdateSettings(VRStageLighting_DMX_Static fixture)
        {
            try{
                if(fixture.objRenderers.Length > 0)
                {
                    bool isEmpty = false;
                    foreach(MeshRenderer rend in fixture.objRenderers)
                    {
                        if(rend == null)
                        {
                            isEmpty = true;
                            break;
                        }
                    }
                    if(!isEmpty)
                    {
                        fixture._SetProps();
                        if(Application.isPlaying)
                        {
                            fixture._UpdateInstancedProperties();
                        }
                        else
                        {
                            fixture._UpdateInstancedPropertiesSansDMX();
                        }
                    }
                }
            }
            catch(NullReferenceException e)
            {
                e.ToString();
            }
        }



        public override void OnInspectorGUI()
        {
            serializedObject.Update();
#if UDONSHARP
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
#endif
            DrawLogo();
            ShurikenHeaderCentered(GetVersion());
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            //EditorGUILayout.Space();
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            VRStageLighting_DMX_Static fixture = (VRStageLighting_DMX_Static)target;
            //EditorGUIUtility.LookLikeInspector();
            EditorGUI.BeginChangeCheck();
            //base.OnInspectorGUI();

            //DMX SETTINGS SECTION
            GUILayout.Label("DMX Settings", l);
            Toggle("enableDMXChannels", new GUIContent("Enable DMX", 
            "The industry standard DMX Channel this fixture begins on. Most standard VRSL fixtures are 13 channels"));
            if(serializedObject.FindProperty("enableDMXChannels").boolValue && panel != null)
            {
                EditorGUI.indentLevel++;
                Field("fixtureDefintion", new GUIContent("Fixture Type"), (r, g, p) => EditorGUI.Popup(r, g, p.intValue, System.Array.ConvertAll(fixDefinitionNames, n => new GUIContent(n))), (p, v) => p.intValue = v);
                EditorGUI.indentLevel--;
            }

            Toggle("nineUniverseMode", new GUIContent("Extended Universe Mode", 
            "Enables 9-Universe mode for this fixture. The grid will be split up by RGB channels with each section and color representing a universe." + 
            " Only available on the Vertical and Horizontal Grid nodes."));

            Toggle("enableFineChannels", new GUIContent("Enable Fine Channels (For Pan/Tilt)",
            "Enables the computation of fine channels for pan and tilt. This allows for smoother movement of movers when using DMX control if your stream is stable enough to support it"));
            
            IntField("fixtureID", new GUIContent("Fixture ID", 
            "The ID number for this fixture. This is mostly for organizational purposes and is entirely optional. Most DMX software have an ID attached to each fixture to run the fixtures through commands more easily, and it is recommended to have those IDs lined up here as well for the sake simplicity. This ID is public and can also be used for Udon scripting as well."));

            Toggle("useLegacySectorMode", new GUIContent("Enable Legacy Sector Mode", 
            "Enables the legacy 'Sector' based method of assigning DMX Channels. Keep this unchecked to use industry standard DMX Channels."));
            if(fixture.useLegacySectorMode)
            {
                IntField("sector", new GUIContent("Sector", 
                "Chooses the DMX Address to start this fixture at. A Sector in this context is every 13 Channels. I.E Sector 0 is channels 1-13, Sector 1 is channels 14-26, etc."));
                Toggle("singleChannelMode", new GUIContent("Enable Single Channel Mode",
                "Enables single channel DMX mode for this fixture. This is for single channeled fixtures instead of the standard 13-channeled ones. Currently, the 'Flasher' fixture is the only single-channeled fixture at the moment"));
                if(fixture.singleChannelMode)
                {
                    IntSlider("Channel", new GUIContent("Single Channel CH",
                    "Chooses the which of the 13 Channels of the current sector to sample from when single channel mode is enabled. Do not worry about this value if you are not using a single-channeled fixture."), 0, 12);
                    
                }
            }
            else
            {
                IntSlider("dmxChannel", new GUIContent("DMX Channel", 
                "The industry standard DMX Channel this fixture begins on. Most standard VRSL fixtures are 13 channels"), 1, 512);
                IntSlider("dmxUniverse", new GUIContent("Universe", 
                "The industry standard Artnet Universe. Use this to choose which universe to read the DMX Channel from."), 1, 9);
            }
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            GUILayout.Label(fixture._DMXChannelToString(), I);
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            Toggle("legacyGoboRange", new GUIContent("Enable Legacy Gobo Range", 
            "Use Only the first 6 gobos instead of all. This is for legacy content where only 6 gobos were originally supported and the channel range was different."));
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            //GENERAL SETTINGS
            GUILayout.Label("General Settings", l);
            Slider("globalIntensity", new GUIContent("Global Intensity",
            "Sets the overall intensity of the shader. Good for animating or scripting effects related to intensity. Its max value is controlled by Final Intensity."), 0.0f, 1.0f);
            EditorGUILayout.PropertyField( serializedObject.FindProperty("finalIntensityComponentMode"), new GUIContent("Control Component Intensities"));
            EditorGUI.indentLevel++;
            if(serializedObject.FindProperty("finalIntensityComponentMode").boolValue){

                Slider("finalIntensityVolumetric", new GUIContent("Volumetric Intensity",
                "Sets the maximum brightness value of Global Intensity for volumetric meshes only. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
                
                Slider("finalIntensityProjection", new GUIContent("Projection Intensity",
                "Sets the maximum brightness value of Global Intensity for projection meshes only. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);

                Slider("finalIntensityFixture", new GUIContent("Fixture/Other Intensity",
                "Sets the maximum brightness value of Global Intensity for everything else. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
            }
            else{
                Slider("finalIntensity", new GUIContent("Final Intensity",
                "Sets the maximum brightness value of Global Intensity. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
            }
            EditorGUI.indentLevel--;
            Field("lightColorTint", colorLabel, (r, g, p) => EditorGUI.ColorField(r, g, p.colorValue, true, true, true), (p, v) => p.colorValue = v);
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            //MOVEMENT SETTINGS
            GUILayout.Label("Movement Settings", l);
            Toggle("invertPan", new GUIContent("Invert Pan", 
            "Invert the tilt values (Up/Down Movement) for movers."));
            Toggle("invertTilt", new GUIContent("Invert Tilt", 
            "Enable this if the mover is hanging upside down."));
            Toggle("isUpsideDown", new GUIContent("Is Upside Down?",
            "Enable projection spinning (Udon Override Only)."));
            FloatField("maxMinPan", new GUIContent("Max/Min Pan Range",
            "Control the range of rotation for the pan channel of the fixture"));
            FloatField("maxMinTilt", new GUIContent("Max/Min Tilt Range",
            "Control the range of rotation for the tilt channel of the fixture"));
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            //FIXTURE SETTINGS
            GUILayout.Label("Fixture Settings", l);
            Toggle("enableAutoSpin", new GUIContent("Enable Projection Spin",
            "Enable projection spinning (Udon Override Only)."));
            Toggle("enableStrobe", new GUIContent("Enable Strobe Functionality",
            "Enable strobe effects (via DMX Only)."));
            Slider("tiltOffsetBlue", new GUIContent("Tilt Offset",
            "Tilt (Up/Down) offset/movement. Directly controls tilt when in Udon Mode; is an offset when in DMX mode."), 0.0f, 360.0f);
            Slider("panOffsetBlueGreen", new GUIContent("Pan Offset",
            "Pan (Left/Right) offset/movement. Directly controls pan when in Udon Mode; is an offset when in DMX mode."), 0.0f, 360.0f);
            IntSlider("selectGOBO", new GUIContent("Projection GOBO Selection",
            "The meshes used to make up the light. You need atleast 1 mesh in this group for the script to work properly."), 1, 8);
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            //MESH SETTINGS
            GUILayout.Label("Mesh Settings", l);
            Slider("coneWidth", new GUIContent("Fixture Cone Width",
            "Controls the radius of a mover/spot light."), 0.0f, 5.5f);
            Slider("coneLength", new GUIContent("Fixture Cone Length",
            "Controls the length of the cone of a mover/spot light."), 0.5f, 10.0f);
            Slider("maxConeLength", new GUIContent("Max Cone Length"), 0.275f, 10.0f);
            
            SerializedProperty meshRends = serializedObject.FindProperty("objRenderers");
            EditorGUILayout.PropertyField(meshRends, true);
            if(EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                foreach(UnityEngine.Object obj in targets)
                {
                    VRStageLighting_DMX_Static f = (VRStageLighting_DMX_Static)obj;
                    UpdateSettings(f);
                }
            //EditorGUIUtility.LookLikeControls();
            }
        }
    }
    #endif

    #if !COMPILER_UDONSHARP && UNITY_EDITOR
    [CustomEditor(typeof(VRStageLighting_AudioLink_Laser))]
    [CanEditMultipleObjects]
    public class VRStageLighting_AudioLink_Laser_Editor : VRSL_UdonEditor
    {

        void OnSceneGUI(SceneView sceneView)
        {

        }

        new void OnEnable( )
        {
            base.OnEnable();
            EditorApplication.hierarchyChanged += HierarchyChanged;
            SceneView.duringSceneGui += this.OnSceneGUI;
        }
    
        void OnDisable( )
        {
            EditorApplication.hierarchyChanged -= HierarchyChanged;
            SceneView.duringSceneGui -= this.OnSceneGUI;
        }

        private void HierarchyChanged( )
        {
            VRStageLighting_AudioLink_Laser fixture = (VRStageLighting_AudioLink_Laser)target;
            UpdateSettings(fixture);
        }



        void UpdateSettings(VRStageLighting_AudioLink_Laser fixture)
        {
            if(fixture.objRenderers.Length > 0)
            {
                bool isEmpty = false;
                foreach(MeshRenderer rend in fixture.objRenderers)
                {
                    if(rend == null)
                    {
                        isEmpty = true;
                        break;
                    }
                }
                if(!isEmpty)
                {
                    fixture._SetProps();
                    if(Application.isPlaying)
                    {
                        fixture._UpdateInstancedProperties();
                    }
                    else
                    {
                        fixture._UpdateInstancedPropertiesSansAudioLink();
                    }

                }
            }
        }
        public static GUIStyle SectionLabel()
        {
            GUIStyle g = new GUIStyle();
            g.fontSize = 15;
            g.fontStyle = FontStyle.Bold;
            g.normal.textColor = Color.white;
            return g;
        }

        public override void OnInspectorGUI()
        {
#if UDONSHARP
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
#endif
            DrawLogo();
            ShurikenHeaderCentered(GetVersion());
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            
            //EditorGUILayout.Space();
            VRStageLighting_AudioLink_Laser fixture = (VRStageLighting_AudioLink_Laser)target;
            EditorGUI.BeginChangeCheck();
            base.OnInspectorGUI();
            if(EditorGUI.EndChangeCheck())
            {
                foreach(UnityEngine.Object obj in targets)
                {
                    VRStageLighting_AudioLink_Laser f = (VRStageLighting_AudioLink_Laser)obj;
                    UpdateSettings(f);
                }
            }
        }
    }
    #endif

    #if !COMPILER_UDONSHARP && UNITY_EDITOR
    [InitializeOnLoad]
    [CustomEditor(typeof(VRStageLighting_AudioLink_Static))]
    [CanEditMultipleObjects]
    public class VRStageLighting_AudioLink_Static_Editor : VRSL_UdonEditor
    {


        void OnSceneGUI(SceneView sceneView)
        {

        }

        new void OnEnable( )
        {
            base.OnEnable();
            EditorApplication.hierarchyChanged += HierarchyChanged;
            SceneView.duringSceneGui += this.OnSceneGUI;
        }
    
        void OnDisable( )
        {
            EditorApplication.hierarchyChanged -= HierarchyChanged;
            SceneView.duringSceneGui -= this.OnSceneGUI;
        }

        void UpdateSettings(VRStageLighting_AudioLink_Static fixture)
        {
            try{
                if(fixture.objRenderers.Length > 0)
                {
                    bool isEmpty = false;
                    foreach(MeshRenderer rend in fixture.objRenderers)
                    {
                        if(rend == null)
                        {
                            isEmpty = true;
                            break;
                        }
                    }
                    if(!isEmpty)
                    {
                        fixture._SetProps();
                        if(Application.isPlaying)
                        {
                            fixture._UpdateInstancedProperties();
                        }
                        else
                        {
                            fixture._UpdateInstancedPropertiesSansAudioLink();
                            fixture._CheckConstraints(fixture);
                        }
                    }
                }
            }
            catch(NullReferenceException e)
            {
                e.ToString();
            }
        }
    
        private void HierarchyChanged( )
        {
            VRStageLighting_AudioLink_Static fixture = (VRStageLighting_AudioLink_Static)target;
            UpdateSettings(fixture);
        }
        public static GUIStyle SectionLabel()
        {
            GUIStyle g = new GUIStyle();
            g.fontSize = 14;
            g.fontStyle = FontStyle.Bold;
            g.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
            return g;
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

        public override void OnInspectorGUI()
        {
#if UDONSHARP
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
#endif
            DrawLogo();
            ShurikenHeaderCentered(GetVersion());
            EditorGUILayout.Space();
            EditorGUILayout.Space();

            VRStageLighting_AudioLink_Static fixture = (VRStageLighting_AudioLink_Static)target;
            EditorGUI.BeginChangeCheck();
            base.OnInspectorGUI();




            EditorGUILayout.Space();
            GuiLine();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Fine Intensity Controls", SectionLabel());
            serializedObject.Update();
            EditorGUILayout.PropertyField( serializedObject.FindProperty("finalIntensityComponentMode"), new GUIContent("Control Component Intensities"));
            EditorGUI.indentLevel++;
            if(serializedObject.FindProperty("finalIntensityComponentMode").boolValue){

                Slider("finalIntensityVolumetric", new GUIContent("Volumetric Intensity",
                "Sets the maximum brightness value of Global Intensity for volumetric meshes only. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
                
                Slider("finalIntensityProjection", new GUIContent("Projection Intensity",
                "Sets the maximum brightness value of Global Intensity for projection meshes only. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);

                Slider("finalIntensityFixture", new GUIContent("Fixture/Other Intensity",
                "Sets the maximum brightness value of Global Intensity for everything else. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
            }
            else{
                Slider("finalIntensity", new GUIContent("Final Intensity",
                "Sets the maximum brightness value of Global Intensity. Good for personalized settings of the max brightness of the shader by other users via UI."), 0.0f, 1.0f);
            }

            if(EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                foreach(UnityEngine.Object obj in targets)
                {
                    VRStageLighting_AudioLink_Static f = (VRStageLighting_AudioLink_Static)obj;
                    UpdateSettings(f);
                }
            //EditorGUIUtility.LookLikeControls();
            }

        }
    }
    #endif

    #if UNITY_EDITOR && !COMPILER_UDONSHARP
    // ensure class initializer is called whenever scripts recompile
    [InitializeOnLoad]
    public static class PlayModeStateChanged
    {
        // register an event handler when the class is initialized
        static PlayModeStateChanged()
        {
            EditorApplication.playModeStateChanged += LogPlayModeState;
            UnityEditor.SceneManagement.EditorSceneManager.sceneOpened += OnEditorSceneManagerSceneOpened;
            EditorApplication.update += RunOnce;
            //LoadFixtureSettings();
        }

        static void RunOnce()
        {
            LoadFixtureSettings();
        //  Debug.Log("Running Once... " + EditorApplication.update);
            EditorApplication.update -= RunOnce;
        }

        static void OnEditorSceneManagerSceneOpened(UnityEngine.SceneManagement.Scene scene, UnityEditor.SceneManagement.OpenSceneMode mode)
        {
            //Debug.LogFormat("SceneOpened: {0}", scene.name);
            LoadFixtureSettings();
        }

        private static void LogPlayModeState(PlayModeStateChange state)
        {
    //        Debug.Log(state);
            if(state == PlayModeStateChange.EnteredEditMode)
            {
                LoadFixtureSettings();
            }
        }

        [RuntimeInitializeOnLoadMethod]
        private static void LoadFixtureSettings()
        {
            GameObject[] objs;
            try
            {
                Scene scene = SceneManager.GetActiveScene();
                objs = scene.GetRootGameObjects();
            }
            catch(NullReferenceException e)
            {
                e.GetType();
                return;
            }
            try
            {  
                foreach(GameObject obj in objs)
                {
#if UDONSHARP
                    #pragma warning disable 0618 //suppressing obsoletion warnings
                    //VRStageLighting_RAW_Static[] staticLights = obj.GetUdonSharpComponentsInChildren<VRStageLighting_RAW_Static>();
                    VRStageLighting_AudioLink_Static[] audioLinkLights = obj.GetUdonSharpComponentsInChildren<VRStageLighting_AudioLink_Static>();
                    // VRStageLighting_Animated_Static[] animatedLights = obj.GetUdonSharpComponentsInChildren<VRStageLighting_Animated_Static>();
                    VRStageLighting_DMX_Static[] dmxLights = obj.GetUdonSharpComponentsInChildren<VRStageLighting_DMX_Static>();
                    //VRStageLighting_RAW_Laser[] rawLasers = obj.GetUdonSharpComponentsInChildren<VRStageLighting_RAW_Laser>();
                    VRStageLighting_AudioLink_Laser[] audioLinkLasers = obj.GetUdonSharpComponentsInChildren<VRStageLighting_AudioLink_Laser>();
                    // VRStageLighting_DMX_Static[] dmxLights = obj.GetUdonSharpComponentsInChildren<VRStageLighting_DMX_Static>();
                    VRSL_LocalUIControlPanel[] controlPanels = obj.GetUdonSharpComponentsInChildren<VRSL_LocalUIControlPanel>();
                    #pragma warning restore 0618 //suppressing obsoletion warnings
#else
                    //VRStageLighting_RAW_Static[] staticLights = obj.GetComponentsInChildren<VRStageLighting_RAW_Static>();
                    VRStageLighting_AudioLink_Static[] audioLinkLights = obj.GetComponentsInChildren<VRStageLighting_AudioLink_Static>();
                    // VRStageLighting_Animated_Static[] animatedLights = obj.GetComponentsInChildren<VRStageLighting_Animated_Static>();
                    VRStageLighting_DMX_Static[] dmxLights = obj.GetComponentsInChildren<VRStageLighting_DMX_Static>();
                    //VRStageLighting_RAW_Laser[] rawLasers = obj.GetComponentsInChildren<VRStageLighting_RAW_Laser>();
                    VRStageLighting_AudioLink_Laser[] audioLinkLasers = obj.GetComponentsInChildren<VRStageLighting_AudioLink_Laser>();
                    // VRStageLighting_DMX_Static[] dmxLights = obj.GetComponentsInChildren<VRStageLighting_DMX_Static>();
                    VRSL_LocalUIControlPanel[] controlPanels = obj.GetComponentsInChildren<VRSL_LocalUIControlPanel>();
#endif
                    if(dmxLights != null)
                    {
                        foreach(VRStageLighting_DMX_Static fixture in dmxLights)
                        {
                            fixture._SetProps();
                            if(Application.isPlaying)
                            {
                                fixture._UpdateInstancedProperties();
                            }
                            else
                            {
                                fixture._UpdateInstancedPropertiesSansDMX();
                            }
                        }
                    }

                    if(audioLinkLasers != null)
                    {
                        foreach(VRStageLighting_AudioLink_Laser fixture in audioLinkLasers)
                        {
                            if(fixture.objRenderers.Length > 0 && fixture.objRenderers[0] != null)
                            {
                                fixture._SetProps();
                                if(Application.isPlaying)
                                {
                                    fixture._UpdateInstancedProperties();
                                }
                                else
                                {
                                    fixture._UpdateInstancedPropertiesSansAudioLink();
                                }
                            }
                        }
                    }
                    if(audioLinkLights != null)
                    {
                        foreach(VRStageLighting_AudioLink_Static fixture in audioLinkLights)
                        {
                            if(fixture.objRenderers.Length > 0 && fixture.objRenderers[0] != null)
                            {
                                fixture._SetProps();
                                if(Application.isPlaying)
                                {
                                    fixture._UpdateInstancedProperties();
                                }
                                else
                                {
                                    fixture._UpdateInstancedPropertiesSansAudioLink();
                                }

                            }
                        }
                    }

                    if(controlPanels != null)
                    {
                        foreach(VRSL_LocalUIControlPanel panel in controlPanels)
                        {
                            panel._CheckDepthLightStatus();
                            //Debug.Log("AutoChecking Status");
                        }
                    }

                }
            }
            catch(NullReferenceException e)
            {
                e.GetType();
                return;
            }
        }
    }
    #endif
}
