
using UnityEngine;
#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;

#if UNITY_EDITOR && !COMPILER_UDONSHARP 
using UdonSharpEditor;
#endif
#endif

namespace VRSL
{
#if UDONSHARP
    public class TargetFollower : UdonSharpBehaviour
#else
    public class TargetFollower : MonoBehaviour
#endif
    {
        [Tooltip ("Enable this to follow whoever owns this object. Change the owner of this object to change who this object follows.")]
        public bool followOwner;

#if UDONSHARP
        void Update() 
        {
            if (!followOwner) { return; }
            VRCPlayerApi owner = Networking.GetOwner(this.gameObject);
            if (Utilities.IsValid(owner))
            {
                this.transform.position = owner.GetPosition();
            }
        }
#endif
#if UNITY_EDITOR && !COMPILER_UDONSHARP
            private void OnDrawGizmos()
            {
#if UDONSHARP
                #pragma warning disable 0618 //suppressing obsoletion warnings
                this.UpdateProxy(ProxySerializationPolicy.RootOnly);
                #pragma warning restore 0618 //suppressing obsoletion warnings
#endif
                Gizmos.color = Color.white;
                Gizmos.DrawWireSphere(transform.position, 0.25f);
            }
#endif
    }
}


