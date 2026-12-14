using System;
using System.Collections;
using UnityEngine;

namespace CrowdGates.Crowds
{
    /// <summary>
    /// One runner visual: procedural run bob, spawn pop-in and death pop-out.
    /// Lifecycle is owned by <see cref="Crowd"/>; death reports completion so the
    /// unit can return to the pool instead of being destroyed.
    /// </summary>
    public sealed class CrowdUnit : MonoBehaviour
    {
        private const float Overshoot = 1.70158f;

        [SerializeField] private Transform model;
        [SerializeField] private float stepFrequency = 10f;
        [SerializeField] private float stepHeight = 0.12f;
        [SerializeField] private float swayAngle = 10f;
        [SerializeField] private float runLean = 8f;
        [SerializeField] private float spawnDuration = 0.22f;
        [SerializeField] private float dieDuration = 0.25f;

        private float stepPhase;
        private Coroutine routine;
        private bool isDying;

        public bool IsRunning { get; set; }

        private void Awake() => stepPhase = UnityEngine.Random.value * Mathf.PI * 2f;

        private void OnDisable()
        {
            if (routine != null)
                StopCoroutine(routine);

            routine = null;
            isDying = false;
            transform.localScale = Vector3.one;
            model.localPosition = Vector3.zero;
            model.localRotation = Quaternion.identity;
        }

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
            model.localRotation = Quaternion.Euler(runLean, 0f, Mathf.Sin(step) * swayAngle);
        }

        public void PlaySpawn()
        {
            isDying = false;
            routine = StartCoroutine(SpawnIn());
        }

        public void PlayDeath(Action onComplete)
        {
            if (isDying)
                return;

            isDying = true;
            transform.SetParent(null, true);
            routine = StartCoroutine(PopAndRecycle(onComplete));
        }

        private IEnumerator SpawnIn()
        {
            for (var time = 0f; time < spawnDuration; time += Time.deltaTime)
            {
                transform.localScale = Vector3.one * EaseOutBack(time / spawnDuration);
                yield return null;
            }

            transform.localScale = Vector3.one;
            routine = null;
        }

        private IEnumerator PopAndRecycle(Action onComplete)
        {
            var startScale = transform.localScale;

            for (var time = 0f; time < dieDuration; time += Time.deltaTime)
            {
                var progress = time / dieDuration;
                transform.localScale = startScale * (1f - progress);
                transform.position += Vector3.up * (Time.deltaTime * 3f);
                yield return null;
            }

            routine = null;
            onComplete?.Invoke();
        }

        private static float EaseOutBack(float t)
        {
            var shifted = t - 1f;
            return 1f + (Overshoot + 1f) * shifted * shifted * shifted + Overshoot * shifted * shifted;
        }
    }
}