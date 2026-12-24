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
    private static void LoadLogo()
    {
        if(logo != null && github != null && discord != null && twitter != null) { return; }
        logo = Resources.Load("VRStageLighting-Logo") as Texture;
        github = Resources.Load("github-logo") as Texture;
        discord = Resources.Load("discord-logo") as Texture;
        twitter = Resources.Load("twitter-logo") as Texture;
        // redTex = Resources.Load("redTex") as Texture2D;
        // lightRedTex = Resources.Load("light_redTex") as Texture2D;
        // greenTex = Resources.Load("greenTex") as Texture2D;
        // lightGreenTex = Resources.Load("light_greenTex") as Texture2D;
    }
    public static void DrawLogo()
    {
        ///GUILayout.BeginArea(new Rect(0,0, Screen.width, Screen.height));
        // GUILayout.FlexibleSpace();
        //GUI.DrawTexture(pos,logo,ScaleMode.ScaleToFit);
        //EditorGUI.DrawPreviewTexture(new Rect(0,0,400,150), logo);.
        float size = 30f;
        float space = 15f;
        float outx = 10f;
      //  EditorGUILayout.Space(10f);
      //  Color oldColor = GUI.backgroundColor;
        LoadLogo();
       // GUI.backgroundColor = Color.black;
        // Vector2 contentOffset = new Vector2(0f, -2f);
        // GUIStyle style = new GUIStyle();
        // style.fixedHeight = 100;

        // style.contentOffset = contentOffset;
        // style.alignment = TextAnchor.MiddleCenter;

        // var rect = GUILayoutUtility.GetRect(300f, 90f, style);
        // GUILayout.BeginArea(rect, logo);
        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(outx);
        EditorGUILayout.BeginVertical();
       // GUILayout.FlexibleSpace();
       GUILayout.Space(space);
        if(GUILayout.Button(new GUIContent(discord, "Join the VRSL Discord!"), GUILayout.MaxWidth(size), GUILayout.MaxHeight(size)))
        {
            Application.OpenURL("http://vrsl.dev");
        }
        //GUILayout.FlexibleSpace();
        EditorGUILayout.EndVertical();
        EditorGUILayout.BeginVertical();
        GUILayout.Space(space);
        if(GUILayout.Button(new GUIContent(twitter, "Follow AcChosen on Twitter for all the latest VRSL updates!"), GUILayout.MaxWidth(size), GUILayout.MaxHeight(size)))
        {
            Application.OpenURL("https://twitter.com/ac_chosen");
        }
        EditorGUILayout.EndVertical();
        EditorGUILayout.BeginVertical();
        GUILayout.Space(space);
        if(GUILayout.Button(new GUIContent(github, "Visit the official VRSL GitHub Repository"), GUILayout.MaxWidth(size), GUILayout.MaxHeight(size)))
        {
            Application.OpenURL("https://github.com/AcChosen/VR-Stage-Lighting");
        }
        EditorGUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        //GUILayout.Space(200f);
        Color oldColor = GUI.backgroundColor;
        LoadLogo();
        GUI.backgroundColor = Color.black;
        Vector2 contentOffset = new Vector2(0f, -2f);
        GUIStyle style = new GUIStyle();
        style.fixedHeight = 100;

        style.contentOffset = contentOffset;
        //style.alignment = TextAnchor.MiddleCenter;

        var rect = GUILayoutUtility.GetRect(200f, 90f, style);
        
        GUI.Box(rect, logo,style);
        GUI.backgroundColor = oldColor;
        GUILayout.Space(45f + outx);
        GUILayout.FlexibleSpace();
        //GUILayout.EndArea();
        EditorGUILayout.EndHorizontal();

        // Color oldColor = GUI.backgroundColor;
        // LoadLogo();
        // GUI.backgroundColor = Color.black;
        // Vector2 contentOffset = new Vector2(0f, -2f);
        // GUIStyle style = new GUIStyle();
        // style.fixedHeight = 100;

        // style.contentOffset = contentOffset;
        // style.alignment = TextAnchor.MiddleCenter;

        // var rect = GUILayoutUtility.GetRect(300f, 90f, style);
        
        // GUI.Box(rect, logo,style);
        // GUI.backgroundColor = oldColor;
        
        //GUILayout.Label(logo);
        // GUILayout.FlexibleSpace();
        //GUILayout.EndArea();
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
        public static GUIStyle SectionLabel()
    {
        GUIStyle g = new GUIStyle();
        g.fontSize = 15;
        g.fontStyle = FontStyle.Bold;
        g.normal.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        return g;
    }
        static GUIStyle SecLabel()
        {
            GUIStyle g = new GUIStyle();
            g.fontSize = 15;
            g.fontStyle = FontStyle.Italic;
            g.normal.textColor = Color.white;
            g.alignment = TextAnchor.MiddleCenter;
            return g; 
        }
        public static GUIStyle WarningLabel()
    {
        GUIStyle g = new GUIStyle();
        g.fontSize = 16;
        g.fontStyle = FontStyle.Italic;
        g.normal.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        g.wordWrap = true;
        return g;
    }
        public static GUIStyle BigButton()
        {
            GUIStyle g = new GUIStyle("Button");
            g.fixedHeight = 26;
            g.fontSize = 17;
            return g;
        }
        public static GUIStyle HalfButton()
        {
            GUIStyle g = new GUIStyle("Button");
            g.fixedHeight = 20;
            g.fontSize = 12;
            return g;
        }
        public static GUIStyle NormalButton()
        {
            GUIStyle g = new GUIStyle("Button");
            g.fixedHeight = 21;
            g.fontSize = 14;
            g.richText = true;
            return g;
        }
        public static GUIStyle NormalButtonToggle(bool enabled, bool isHover)
        {
            GUIStyle g = new GUIStyle("Button");
            g.fixedHeight = 21;
            g.fontSize = 14;
            g.richText = true;
            //bool isHover = false;

            
            if(enabled)
            {
                if(isHover){
                    GUI.backgroundColor = new Color(0.55f, 0.25f, 1f, 1f);
                }
                else{
                    GUI.backgroundColor = new Color(0.45f, 0.25f, 0.75f, 1f);
                }
                // g.normal.background = greenTex;
                // g.hover.background = lightGreenTex;
            }
            else
            {
                if(isHover){
                    GUI.backgroundColor = new Color(0.75f, 0.25f, 0.3f, 1f);
                }
                else{
                    GUI.backgroundColor = new Color(0.5f, 0.25f, 0.2f, 1f);
                }
                // g.normal.background = redTex;
                // g.hover.background = lightRedTex;
            }
            return g;
        }

    public static GUIStyle Title1()
    {
        GUIStyle g = new GUIStyle();
        g.fontSize = 26;
        g.fixedHeight = 45;
        //g.fontStyle = FontStyle.Bold;
        g.normal.textColor = Color.white;
        g.hover.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        return g;
    }
    public static GUIStyle Title2()
    {
        GUIStyle g = new GUIStyle();
        g.fontSize = 24;
        g.fixedHeight = 35;
        //g.fontStyle = FontStyle.Bold;
        g.normal.textColor = Color.white;
        g.hover.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        return g;
    }
    public static GUIStyle Title3()
    {
        GUIStyle g = new GUIStyle(EditorStyles.label);
        g.fontSize = 12;
       // g.fixedHeight = 35;
      //  g.fontStyle = FontStyle.Italic;
        g.normal.textColor = Color.white;
        g.hover.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        return g;
    }
        public static GUIStyle Title4()
    {
        GUIStyle g = new GUIStyle(EditorStyles.label);
        g.fontSize = 14;
       // g.fixedHeight = 35;
      //  g.fontStyle = FontStyle.Italic;
        g.normal.textColor = Color.white;
        g.hover.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        return g;
    }
    public static GUIStyle Title1Foldout()
    {
        GUIStyle g = new GUIStyle(EditorStyles.foldoutHeader);
         g.fontSize = 20;
        // g.fontStyle = FontStyle.Bold;
        // g.normal.textColor = Color.white;
         g.alignment = TextAnchor.MiddleCenter;
         g.fixedHeight = 45;
         g.fontStyle = FontStyle.Bold;
        g.stretchWidth = true;
        
        return g;
    }
    public static GUIStyle Title2Foldout()
    {
        GUIStyle g = new GUIStyle(EditorStyles.foldoutHeader);
         g.fontSize = 14;
         //g.fontStyle = FontStyle.Italic;
         //g.normal.textColor = Color.white;
        g.alignment = TextAnchor.MiddleCenter;
        g.fixedHeight = 20;
         //g.fontStyle = FontStyle.Bold;
        g.stretchWidth = true;
        
        return g;
    }
    public static GUIStyle SelectionFoldout()
    {
        GUIStyle g = new GUIStyle(EditorStyles.foldoutHeader);
        g.fontSize = 13;
        g.fixedHeight = 30;
        g.alignment = TextAnchor.MiddleLeft;
        g.fontStyle = FontStyle.Normal;
        g.richText = true;
        g.stretchWidth = true;
        return g;
    }
}
}
#endif
