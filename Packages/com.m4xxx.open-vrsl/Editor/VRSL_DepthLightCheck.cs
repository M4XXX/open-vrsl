#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System.Linq;
using UnityEditor.Callbacks;
using UnityEngine;

namespace VRSL.EditorScripts
{
    /// <summary>
    /// Tells the control panel in play mode and in builds if the scene has a depth light. Without one, PC mirrors have
    /// no depth texture, so the shaders hide projections there.
    /// </summary>
    static class VRSL_DepthLightCheck
    {
        [PostProcessScene(-100)] //Before UdonSharp copies the values into the Udon programs.
        static void OnPostProcessScene()
        {
            var panels = Object.FindObjectsOfType<VRSL_LocalUIControlPanel>(true);
            if(panels.Length == 0) { return; }
            bool hasDepthLight = Object.FindObjectsOfType<Light>().Any(l => l.enabled && l.type == LightType.Directional && l.shadows != LightShadows.None);
            foreach(VRSL_LocalUIControlPanel panel in panels) { panel.hasDepthLight = hasDepthLight; }
        }
    }
}
#endif
