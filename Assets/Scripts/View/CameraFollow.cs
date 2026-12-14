using CrowdGates.Crowds;
using UnityEngine;

namespace CrowdGates.View
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Crowd target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 9f, -8f);
        [SerializeField, Range(0f, 1f)] private float sideFollow = 0.5f;
        [SerializeField] private float zoomOutPerSqrtUnit = 0.08f;
        [SerializeField] private float maxZoomOut = 1.8f;
        [SerializeField] private float sharpness = 4f;

        private void LateUpdate()
        {
            var zoom = Mathf.Min(maxZoomOut, 1f + Mathf.Sqrt(target.Count) * zoomOutPerSqrtUnit);
            var anchor = target.transform.position;
            anchor.x *= sideFollow;

            var desired = anchor + offset * zoom;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-sharpness * Time.deltaTime));
        }
    }
}
