#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace VRSL.EditorScripts
{
    /// <summary>
    /// The control panel always turns volumetric noise off on Android and iOS. This leaves the noise and HQ variants
    /// of the beam shaders out of mobile builds, which is 31 of every 32 variants.
    /// </summary>
    class VRSL_MobileShaderStripper : IPreprocessShaders
    {
        static readonly string[] Unused = { "_HQ_MODE", "_MAGIC_NOISE_ON_HIGH", "_MAGIC_NOISE_ON_MED", "_2D_NOISE_ON" };

        public int callbackOrder => 0;

        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            if(target != BuildTarget.Android && target != BuildTarget.iOS) { return; }
            if(!shader.name.StartsWith("VRSL/") || !shader.name.EndsWith("Mover/Volumetric")) { return; }

            var noNoise = new LocalKeyword(shader, "_POTATO_MODE_ON");
            LocalKeyword[] unused = Unused.Select(k => new LocalKeyword(shader, k)).ToArray();
            for(int i = data.Count - 1; i >= 0; i--)
            {
                ShaderKeywordSet keywords = data[i].shaderKeywordSet;
                if(!keywords.IsEnabled(noNoise) || unused.Any(k => keywords.IsEnabled(k))) { data.RemoveAt(i); }
            }
        }
    }
}
#endif
