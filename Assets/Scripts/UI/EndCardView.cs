using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CrowdGates.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class EndCardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button installButton;
        [SerializeField] private Button backgroundButton;
        [SerializeField] private string victoryTitle = "VICTORY!";
        [SerializeField] private string defeatTitle = "SO CLOSE!";
        [SerializeField] private float fadeDuration = 0.35f;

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
    }
}
