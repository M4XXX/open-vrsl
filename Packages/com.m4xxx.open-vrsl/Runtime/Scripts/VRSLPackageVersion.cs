#if UNITY_EDITOR && !COMPILER_UDONSHARP
namespace VRSL
{
    // Reads the version from package.json, so there is only one place to update it.
    public static class VRSLPackageVersion
    {
        public static string GetLabel()
        {
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(VRSLPackageVersion).Assembly);
            string version = info != null ? info.version : "unknown";
            return "Open VRSL ver: <b><color=#b33cff>" + version + "</color></b>";
        }
    }
}
#endif
