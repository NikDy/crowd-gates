using UnityEngine;

namespace CrowdGates.UI
{
    public sealed class Pulse : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.08f;
        [SerializeField] private float frequency = 1.6f;

        private Vector3 baseScale;

        private void Awake() => baseScale = transform.localScale;

        private void Update()
        {
            var wave = Mathf.Sin(Time.unscaledTime * frequency * Mathf.PI * 2f);
            transform.localScale = baseScale * (1f + wave * amplitude);
        }
    }
}
