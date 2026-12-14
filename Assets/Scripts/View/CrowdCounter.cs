using CrowdGates.Crowds;
using TMPro;
using UnityEngine;

namespace CrowdGates.View
{
    public sealed class CrowdCounter : MonoBehaviour
    {
        [SerializeField] private Crowd crowd;
        [SerializeField] private Transform viewCamera;
        [SerializeField] private TMP_Text label;
        [SerializeField] private float heightAboveCrowd = 2.4f;

        private void Awake() => crowd.CountChanged += ShowCount;

        private void OnDestroy() => crowd.CountChanged -= ShowCount;

        private void LateUpdate()
        {
            transform.position = crowd.transform.position + Vector3.up * heightAboveCrowd;
            transform.rotation = viewCamera.rotation;
        }

        private void ShowCount(int count)
        {
            label.text = count.ToString();
            gameObject.SetActive(count > 0);
        }
    }
}
