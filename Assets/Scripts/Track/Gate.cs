using System.Collections;
using TMPro;
using UnityEngine;

namespace CrowdGates.Track
{
    public sealed class Gate : MonoBehaviour
    {
        [SerializeField] private GateEffect effect = new GateEffect(GateOperation.Add, 10);
        [SerializeField] private Renderer panel;
        [SerializeField] private Material helpfulMaterial;
        [SerializeField] private Material harmfulMaterial;
        [SerializeField] private TMP_Text label;
        [SerializeField] private float closeDuration = 0.3f;

        public GateEffect Effect => effect;

        private void Awake()
        {
            label.text = effect.Label;
            panel.sharedMaterial = effect.IsHelpful ? helpfulMaterial : harmfulMaterial;
        }

        public void Close(bool wasChosen) => StartCoroutine(Collapse(wasChosen ? 1.25f : 1f));

        private IEnumerator Collapse(float punchScale)
        {
            var startScale = transform.localScale;

            for (var time = 0f; time < closeDuration; time += Time.deltaTime)
            {
                var progress = time / closeDuration;
                var punch = Mathf.Lerp(punchScale, 1f, progress);
                transform.localScale = new Vector3(startScale.x * punch, startScale.y * (1f - progress), startScale.z);
                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
