using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    //Just marker want to show on debug mode
    public class ArrowRushMarker : MonoBehaviour
    {
        public virtual void Start()
        {
#if !_DEBUG || _FINALVER
            Renderer r = GetComponent<Renderer>();
            if (r)
                r.enabled = false;
#endif //_FINALVER
        }
    }
}