#if !COMPILER_UDONSHARP && UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

[InitializeOnLoad]
public static class VRSLPipelineDetector
{
    static VRSLPipelineDetector()
    {
        DetectPackages();
#if UNITY_2021_1_OR_NEWER
        RenderPipelineManager.activeRenderPipelineTypeChanged -= DetectPackages;
        RenderPipelineManager.activeRenderPipelineTypeChanged += DetectPackages;
#endif
    }

    // [MenuItem("Tools/VRSL/Check Pipeline")]
    private static void DetectPackages()
    {
        // Check for URP
        bool hasURP = DoesPackageExist("com.unity.render-pipelines.universal");
        if (hasURP) Shader.EnableKeyword("UNIVERSAL_RENDER_PIPELINE");
        else Shader.DisableKeyword("UNIVERSAL_RENDER_PIPELINE");

        // Check for other packages as needed
        // bool hasHDRP = DoesPackageExist("com.unity.render-pipelines.");
        bool hasHDRP = DoesPackageExist("com.unity.render-pipelines.high-definition");
        if (hasHDRP) Shader.EnableKeyword("HIGH_DEFINITION_RENDER_PIPELINE");
        else Shader.DisableKeyword("HIGH_DEFINITION_RENDER_PIPELINE");
    }

    private static bool DoesPackageExist(string packageName)
    {
        return UnityEditor.PackageManager.PackageInfo.FindForAssetPath($"Packages/{packageName}/package.json") != null;
    }
}
#endif