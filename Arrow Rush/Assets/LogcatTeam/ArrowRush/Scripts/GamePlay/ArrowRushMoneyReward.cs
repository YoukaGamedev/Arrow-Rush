using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Logcat.ArrowRush
{
    public class ArrowRushMoneyReward : MonoBehaviour
    {
        public Rigidbody rgBoby;

        public void Add(Vector3 wp)
        {
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            transform.position = wp;
            rgBoby.linearVelocity = new Vector3((Random.value - 0.5f) * 0.15f, 0.5f + Random.value * 0.5f * 0.5f, (Random.value - 1.2f) * 0.05f).normalized * (7.0f + 3.0f * Random.value);
            rgBoby.angularVelocity = Random.insideUnitCircle * 360.0f * 1.5f;
            transform.localScale = Vector3.one * (1.5f + Random.value * 0.5f);

            StartCoroutine(OnAdd());
        }

        private IEnumerator OnAdd()
        {
            yield return new WaitForSeconds(2.5f);
            Destroy(gameObject);
        }

        public void ChestAdd(Vector3 wp)
        {
            Add(wp);

            transform.position = wp + Vector3.right * (Random.value - 0.5f) * 0.2f;
            //m_rgBoby.velocity = Vector3.back * 5.0f * (1.0f + Random.value * 0.5f) + Vector3.up * 15.0f * (0.5f + Random.value * 0.25f);
            rgBoby.linearVelocity = new Vector3(Random.value - 0.5f, 0.5f + Random.value * 0.5f, Random.value - 0.5f).normalized * (10.0f + 3.0f * Random.value);
            rgBoby.angularVelocity = Random.insideUnitCircle * 360.0f * 1.75f;
        }
    }
}