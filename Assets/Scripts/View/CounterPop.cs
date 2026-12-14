using System.Collections;
using CrowdGates.Crowds;
using TMPro;
using UnityEngine;

namespace CrowdGates.View
{
    /// <summary>
    /// Crowd counter feedback: scale punch plus a green/red flash
    /// on gain/loss, settling back to the base look.
    /// </summary>
    public sealed class CounterPop : MonoBehaviour
    {
        [SerializeField] private Crowd crowd;
        [SerializeField] private TMP_Text label;
        [SerializeField] private float punchScale = 1.3f;
        [SerializeField] private float punchDuration = 0.25f;
        [SerializeField] private Color gainColor = new Color(0.35f, 0.9f, 0.5f);
        [SerializeField] private Color lossColor = new Color(1f, 0.4f, 0.4f);
        [SerializeField] private Color baseColor = Color.white;

        private int previousCount;
        private Coroutine routine;

        private void OnEnable()
        {
            previousCount = crowd.Count;
            crowd.CountChanged += OnCountChanged;
        }

        private void OnDisable()
        {
            crowd.CountChanged -= OnCountChanged;
            if (routine != null)
                StopCoroutine(routine);
            routine = null;
            transform.localScale = Vector3.one;
            label.color = baseColor;
        }

        private void OnCountChanged(int count)
        {
            if (count == previousCount)
                return;

            var flash = count > previousCount ? gainColor : lossColor;
            previousCount = count;

            if (routine != null)
                StopCoroutine(routine);
            routine = StartCoroutine(Punch(flash));
        }

        private IEnumerator Punch(Color flash)
        {
            for (var time = 0f; time < punchDuration; time += Time.deltaTime)
            {
                var progress = time / punchDuration;
                transform.localScale = Vector3.one * (1f + (punchScale - 1f) * Mathf.Sin(progress * Mathf.PI));
                label.color = Color.Lerp(flash, baseColor, progress);
                yield return null;
            }

            transform.localScale = Vector3.one;
            label.color = baseColor;
            routine = null;
        }
    }
}