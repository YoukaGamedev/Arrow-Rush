using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushFirstLoader : MonoBehaviour
    {
        private AsyncOperation _async;
        private float _startTime = 0.0f;

        private void Awake()
        {
#if _FINALVER && !UNITY_EDITOR
            Debug.unityLogger.logEnabled = false;
#endif //_FINALVE
        }

        private void Start()
        {
            _startTime = Time.time;
            StartCoroutine(Load());
        }

        IEnumerator Load()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            _async = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("IngameScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
            _async.allowSceneActivation = false;

            while (_async.progress <= 0.8f)
            {
                yield return null;
            }
            _async.allowSceneActivation = true;
            _async = null;
        }
    }
}