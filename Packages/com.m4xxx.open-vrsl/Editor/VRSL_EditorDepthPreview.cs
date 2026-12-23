#if !COMPILER_UDONSHARP && UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace VRSL.EditorScripts
{
    /// <summary>Gives edit mode cameras a depth texture, so projections are visible without a depth light in the scene.</summary>
    [InitializeOnLoad]
    static class VRSL_EditorDepthPreview
    {
        static VRSL_EditorDepthPreview()
        {
            Camera.onPreCull += cam =>
            {
                if(!Application.isPlaying) { cam.depthTextureMode |= DepthTextureMode.Depth; }
            };
        }
    }
}
#endif
