using System.Collections;
using CrowdGates.Controls;
using CrowdGates.Crowds;
using CrowdGates.Track;
using CrowdGates.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CrowdGates.Playable
{
    public sealed class PlayableFlow : MonoBehaviour
    {
        [SerializeField] private SwipeInput input;
        [SerializeField] private CrowdRunner runner;
        [SerializeField] private Crowd player;
        [SerializeField] private FinishBattle battle;
        [SerializeField] private TutorialHand tutorialHand;
        [SerializeField] private Button installButton;
        [SerializeField] private EndCardView endCard;
        [SerializeField] private float endCardDelay = 1f;

        private bool isOver;

        private void Start()
        {
            input.FirstTouch += StartRun;
            player.CountChanged += OnPlayerCountChanged;
            battle.Finished += Finish;
            installButton.onClick.AddListener(LunaPlayable.InstallGame);
            endCard.InstallClicked += LunaPlayable.InstallGame;
            tutorialHand.Show();
        }

        private void StartRun()
        {
            tutorialHand.Hide();
            runner.Run();
        }

        private void OnPlayerCountChanged(int count)
        {
            if (count > 0 || !runner.IsRunning)
                return;

            runner.Stop();
            Finish(false);
        }

        private void Finish(bool isVictory)
        {
            if (isOver)
                return;

            isOver = true;
            StartCoroutine(ShowEndCard(isVictory));
        }

        private IEnumerator ShowEndCard(bool isVictory)
        {
            yield return new WaitForSeconds(endCardDelay);

            LunaPlayable.EndGame();
            installButton.gameObject.SetActive(false);
            endCard.Show(isVictory);
        }
    }
}
