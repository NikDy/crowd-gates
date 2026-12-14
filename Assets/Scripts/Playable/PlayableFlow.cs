using System.Collections;
using CrowdGates.Controls;
using CrowdGates.Crowds;
using CrowdGates.Track;
using CrowdGates.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CrowdGates.Playable
{
    /// <summary>
    /// Playable lifecycle: tutorial → run → end card.
    /// Owns subscriptions and the single transition guard for game over.
    /// </summary>
    public sealed class PlayableFlow : MonoBehaviour
    {
        private enum State
        {
            Tutorial,
            Running,
            Over
        }

        [SerializeField] private SwipeInput input;
        [SerializeField] private CrowdRunner runner;
        [SerializeField] private Crowd player;
        [SerializeField] private FinishBattle battle;
        [SerializeField] private TutorialHand tutorialHand;
        [SerializeField] private Button installButton;
        [SerializeField] private EndCardView endCard;
        [SerializeField] private float endCardDelay = 1f;

        private State state = State.Tutorial;

        private void Start()
        {
            input.FirstTouch += StartRun;
            player.CountChanged += OnPlayerCountChanged;
            battle.Finished += Finish;
            installButton.onClick.AddListener(LunaPlayable.InstallGame);
            endCard.InstallClicked += LunaPlayable.InstallGame;
            tutorialHand.Show();
        }

        private void OnDestroy()
        {
            input.FirstTouch -= StartRun;
            player.CountChanged -= OnPlayerCountChanged;
            battle.Finished -= Finish;
            installButton.onClick.RemoveListener(LunaPlayable.InstallGame);
            endCard.InstallClicked -= LunaPlayable.InstallGame;
        }

        private void StartRun()
        {
            if (state != State.Tutorial)
                return;

            state = State.Running;
            tutorialHand.Hide();
            runner.Run();
        }

        private void OnPlayerCountChanged(int count)
        {
            if (count > 0 || state != State.Running)
                return;

            runner.Stop();
            Finish(false);
        }

        private void Finish(bool isVictory)
        {
            if (state == State.Over)
                return;

            state = State.Over;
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