using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrowdGates.UI
{
    /// <summary>
    /// End card overlay: fade plus an overshoot scale-in of the panel,
    /// any tap installs the full game.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class EndCardView : MonoBehaviour
    {
        private const float Overshoot = 1.70158f;

        [SerializeField] private TMP_Text title;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Button installButton;
        [SerializeField] private Button backgroundButton;
        [SerializeField] private string victoryTitle = "VICTORY!";
        [SerializeField] private string defeatTitle = "SO CLOSE!";
        [SerializeField] private float fadeDuration = 0.35f;
        [SerializeField] private float scaleDuration = 0.3f;

        private CanvasGroup group;

        public event Action InstallClicked;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            installButton.onClick.AddListener(OnInstallClicked);
            backgroundButton.onClick.AddListener(OnInstallClicked);
            SetVisible(false);
        }

        public void Show(bool isVictory)
        {
            title.text = isVictory ? victoryTitle : defeatTitle;
            SetVisible(true);
            StartCoroutine(FadeIn());
            StartCoroutine(ScaleIn());
        }

        private void OnInstallClicked() => InstallClicked?.Invoke();

        private void SetVisible(bool visible)
        {
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }

        private IEnumerator FadeIn()
        {
            for (var time = 0f; time < fadeDuration; time += Time.deltaTime)
            {
                group.alpha = time / fadeDuration;
                yield return null;
            }

            group.alpha = 1f;
        }

        private IEnumerator ScaleIn()
        {
            for (var time = 0f; time < scaleDuration; time += Time.deltaTime)
            {
                panel.localScale = Vector3.one * EaseOutBack(time / scaleDuration);
                yield return null;
            }

            panel.localScale = Vector3.one;
        }

        private static float EaseOutBack(float t)
        {
            var shifted = t - 1f;
            return 1f + (Overshoot + 1f) * shifted * shifted * shifted + Overshoot * shifted * shifted;
        }
    }
}