using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushCollectCurrencyHandler : MonoBehaviour
    {
        public delegate void OnValueChanged(float number = 1, uint currencyIndex = 0);

        public Transform marker;
        public GameObject collectObj;
        [Range(0.1f, 10.0f)]
        public float gravityFactor = 0.65f;
        [Range(0.1f, 10.0f)]
        public float timeFactor = 1.35f;
        public uint currencyIndex = 0;

        private List<ArrowRushCollectCurrencyObj> list = new List<ArrowRushCollectCurrencyObj>();
        private List<ArrowRushCollectCurrencyObj> poolList = new List<ArrowRushCollectCurrencyObj>();
        private OnValueChanged onValueChanged;

        public void SetCallBack(OnValueChanged callBack)
        {
            onValueChanged = callBack;
        }

        private void Awake()
        {
            ResetMe();
        }

        public void ResetMe()
        {
            collectObj.SetActive(false);
            list.Clear();
        }

        public void SetIcon(Sprite icon)
        {
            UnityEngine.UI.Image image = collectObj.GetComponent<UnityEngine.UI.Image>();
            if (image != null)
            {
                image.sprite = icon;
                image.SetNativeSize();
            }
        }

        public bool IsShowing()
        {
            return list.Count != 0;
        }

        public ArrowRushCollectCurrencyObj AddObj(Vector3 screenPos, Vector3 scale, float delayTimer = -1.0f)
        {
            ArrowRushCollectCurrencyObj obj = GetObj();

            list.Add(obj);
            obj.transform.localScale = scale;
            obj.transform.position = screenPos;
            obj.gameObject.SetActive(true);
            //StartCoroutine(OnAddObj(obj, delayTimer));
            obj.Add(this, delayTimer);

            return obj;
        }

        const int MAX_OBJ = 150;
        const int MIN_OBJ = 3;

        public bool AddObjs(float amount, Vector3 screenPos, Vector3 scale = default(Vector3))
        {
            if (amount <= 0)
                return false;

            if (scale == default(Vector3))
                scale = Vector3.one;
            int count = Mathf.Clamp((int)amount, MIN_OBJ, MAX_OBJ) + (Random.value < 0.5f ? 0 : 1);
            float deltaCoins = amount / count;

            for (int q = 0; q < count; q++)
            {
                Vector3 sp = screenPos + new Vector3(Screen.width * 0.05f * Random.Range(-1.0f, 1.0f), Screen.width * 0.05f * Random.Range(-1.0f, 1.0f), 0.0f);
                ArrowRushCollectCurrencyObj obj = AddObj(sp, scale, Random.value * 0.2f);
                obj.SetAmount(deltaCoins);
            }

            return true;
        }

        public bool AddObjs(int amount, Vector3 screenPos, Vector3 scale = default(Vector3))
        {
            if (amount <= 0)
                return false;

            if (scale == default(Vector3))
                scale = Vector3.one;

            int count = Mathf.Min((int)amount, MAX_OBJ);
            int deltaCoins = Mathf.FloorToInt(amount / count);
            int coinAdded = 0;
            if (deltaCoins < 1)
                deltaCoins = 1;

            for (int q = 0; q < count; q++)
            {
                Vector3 sp = screenPos + new Vector3(Screen.width * 0.05f * Random.Range(-1.0f, 1.0f), Screen.width * 0.05f * Random.Range(-1.0f, 1.0f), 0.0f);
                ArrowRushCollectCurrencyObj obj = AddObj(sp, scale, Random.value * 0.2f);

                if (q == count - 1)
                    obj.SetAmount(amount - coinAdded);
                else
                    obj.SetAmount(deltaCoins);

                coinAdded += deltaCoins;
            }

            return true;
        }

        private IEnumerator OnAddObj(ArrowRushCollectCurrencyObj movingObj, float delayTimer)
        {
            if (delayTimer > 0.0f)
            {
                movingObj.gameObject.SetActive(false);
                yield return new WaitForSeconds(delayTimer);
                movingObj.gameObject.SetActive(true);
            }
            Vector3 lp = movingObj.transform.localPosition;
            Vector3 orgScale = movingObj.transform.localScale;

            float time = 0.0f;
            float timeFactor = 1.0f + Random.value * 0.1f;
            time = Random.value * 0.1f;
            Vector3 vel = new Vector3(Random.Range(-1.0f, 1.0f) * 1500.0f, Random.Range(0.35f, 1.0f) * 2000.0f, 0.0f) * 0.4f;
            float rotDir = Mathf.Sign(Random.value - 0.5f);
            float gravityRandom = Random.value * 0.35f;

            while (time < 0.5f)
            {
                vel += Vector3.down * 20.0f * 150.0f * 2.0f * Time.deltaTime * (gravityFactor + gravityRandom);
                lp += vel * Time.deltaTime;

                movingObj.transform.localPosition = lp;
                movingObj.transform.localEulerAngles += Vector3.forward * vel.magnitude * Time.deltaTime * 2.0f * timeFactor * rotDir;

                time += Time.deltaTime * this.timeFactor;
                yield return null;
            }
            time = 0.0f;

            while (movingObj.transform.localPosition.magnitude >= 5.0f)
            {
                movingObj.transform.localPosition = Vector3.SmoothDamp(movingObj.transform.localPosition, Vector3.zero, ref vel, (1.0f - Mathf.Clamp01(time)) * 0.75f + 0.11f);
                movingObj.transform.localScale = orgScale * Mathf.Clamp(movingObj.transform.localPosition.magnitude / 250.0f, 0.65f, 1.0f);

                time += Time.deltaTime * 3.0f;
                yield return null;
            }

            list.Remove(movingObj);

            if (onValueChanged != null)
                onValueChanged(movingObj.GetAmount(), currencyIndex);

            Destroy(movingObj.gameObject);
        }

        public void OnObjMoveEnd(ArrowRushCollectCurrencyObj obj)
        {
            if (onValueChanged != null)
                onValueChanged(obj.GetAmount(), currencyIndex);

            ReturnObj(obj);
        }

        private ArrowRushCollectCurrencyObj GetObj(int amount = 1)
        {
            ArrowRushCollectCurrencyObj amountObj = null;

            if (poolList.Count != 0)
            {
                amountObj = poolList[0];
                poolList.RemoveAt(0);
            }
            else
            {

                GameObject obj = Instantiate<GameObject>(collectObj, marker);
                amountObj = obj.GetComponent<ArrowRushCollectCurrencyObj>();
                if (amountObj == null)
                {
                    amountObj = obj.AddComponent<ArrowRushCollectCurrencyObj>();
                }
            }

            amountObj.SetAmount(amount);

            return amountObj;
        }

        public void ClearAll()
        {
            StopAllCoroutines();
            while (list.Count != 0)
            {
                ReturnObj(list[0]);
                //Destroy(m_list[0].gameObject);
                //m_list.RemoveAt(0);
            }
        }

        private void ReturnObj(ArrowRushCollectCurrencyObj obj)
        {
            if (obj == null)
                return;

            list.Remove(obj);
            if (!poolList.Contains(obj))
                poolList.Add(obj);

            obj.gameObject.SetActive(false);
        }

        public void TestVerClicked()
        {
            //if (LCBELLYGeneralHelper.SkipForTest())
            //{
            //    LCBELLYGPlayerAmountManager.AddGameCurrency(100, m_currency);
            //}
        }
    }
}