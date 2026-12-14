using UnityEngine;

namespace CrowdGates.UI
{
    public sealed class TutorialHand : MonoBehaviour
    {
        [SerializeField] private RectTransform hand;
        [SerializeField] private float swingDistance = 220f;
        [SerializeField] private float swingSpeed = 2.4f;

        private Vector2 center;

        private void Awake() => center = hand.anchoredPosition;

        private void Update()
        {
            hand.anchoredPosition = center + Vector2.right * (Mathf.Sin(Time.time * swingSpeed) * swingDistance);
        }

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);
    }
}
