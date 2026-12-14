using System.Collections;
using UnityEngine;

namespace CrowdGates.Crowds
{
    public sealed class CrowdUnit : MonoBehaviour
    {
        [SerializeField] private Transform model;
        [SerializeField] private float stepFrequency = 10f;
        [SerializeField] private float stepHeight = 0.12f;
        [SerializeField] private float swayAngle = 10f;
        [SerializeField] private float dieDuration = 0.25f;

        private float stepPhase;
        private bool isDying;

        public bool IsRunning { get; set; }

        private void Awake() => stepPhase = Random.value * Mathf.PI * 2f;

        private void Update()
        {
            if (isDying)
                return;

            if (!IsRunning)
            {
                model.localPosition = Vector3.zero;
                model.localRotation = Quaternion.identity;
                return;
            }

            var step = Time.time * stepFrequency + stepPhase;
            model.localPosition = Vector3.up * (Mathf.Abs(Mathf.Sin(step)) * stepHeight);
            model.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(step) * swayAngle);
        }

        public void Die()
        {
            if (isDying)
                return;

            isDying = true;
            transform.SetParent(null, true);
            StartCoroutine(PopAndDestroy());
        }

        private IEnumerator PopAndDestroy()
        {
            var startScale = transform.localScale;

            for (var time = 0f; time < dieDuration; time += Time.deltaTime)
            {
                var progress = time / dieDuration;
                transform.localScale = startScale * (1f - progress);
                transform.position += Vector3.up * (Time.deltaTime * 3f);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
