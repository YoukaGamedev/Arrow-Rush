using UnityEngine;
using System.Collections;

namespace Logcat.ArrowRush
{
    public class ArrowRushSingleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected static T _i = null;

        public static bool installed = false;
        public static bool initializedData = false;

        private static object _lock = new object();

        public static T I
        {
            get
            {
                if (applicationIsQuitting)
                {
                    Debug.LogWarning("[Singleton] Instance '" + typeof(T) +
                        "' already destroyed on application quit." +
                        " Won't create again - returning null.");
                    return null;
                }

                lock (_lock)
                {
                    if (_i == null)
                    {
                        _i = (T)FindObjectOfType(typeof(T));

                        if (FindObjectsOfType(typeof(T)).Length > 1)
                        {
                            Debug.LogError("[Singleton] Something went really wrong " +
                                " - there should never be more than 1 singleton!" +
                                " Reopening the scene might fix it.");
                            return _i;
                        }

                        if (_i == null)
                        {
                            GameObject singleton = new GameObject();
                            _i = singleton.AddComponent<T>();
                            singleton.name = typeof(T).ToString() + "(Singleton)";

                            DontDestroyOnLoad(singleton);

                            Debug.Log("[Singleton] An instance of " + typeof(T) +
                                " is needed in the scene, so '" + singleton +
                                "' was created with DontDestroyOnLoad.");
                        }
                        else
                        {
                            Debug.Log("[Singleton] Using instance already created: " +
                                _i.gameObject.name);
                        }
                    }

                    installed = true;
                    return _i;
                }
            }
        }

        public static bool applicationIsQuitting = false;
        /// <summary>
        /// When Unity quits, it destroys objects in a random order.
        /// In principle, a Singleton is only destroyed when application quits.
        /// If any script calls Instance after it have been destroyed, 
        ///   it will create a buggy ghost object that will stay on the JewelEditor scene
        ///   even after stopping playing the Application. Really bad!
        /// So, this was made to be sure we're not creating that buggy ghost object.
        /// </summary>
        public virtual void OnDestroy()
        {
            applicationIsQuitting = true;
        }

        public static void Initialize()
        {
            if (I != null)
            {
            }
        }
    }
}