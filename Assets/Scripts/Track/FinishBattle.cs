using System;
using System.Collections;
using CrowdGates.Crowds;
using UnityEngine;

namespace CrowdGates.Track
{
    /// <summary>
    /// Finish-line battle: both crowds close in and trade equal casualties
    /// until one side is gone. Outcome is purely count-driven.
    /// </summary>
    public sealed class FinishBattle : MonoBehaviour
    {
        private const float ContactTolerance = 0.05f;

        [SerializeField] private CrowdRunner runner;
        [SerializeField] private Crowd player;
        [SerializeField] private Crowd enemies;
        [SerializeField] private float engageDistance = 8f;
        [SerializeField] private float approachSpeed = 4f;
        [SerializeField] private float contactGap = 0.6f;
        [SerializeField] private float exchangeInterval = 0.06f;
        [SerializeField] private int exchangesForWholeFight = 40;

        private bool isEngaged;

        public event Action<bool> Finished;

        /// <summary>Casualties per side per exchange; at least one so fights always terminate.</summary>
        public static int CasualtiesPerExchange(int playerCount, int enemyCount, int exchanges)
        {
            return Mathf.Max(1, Mathf.Min(playerCount, enemyCount) / Mathf.Max(1, exchanges));
        }

        private void Update()
        {
            if (isEngaged || !runner.IsRunning)
                return;

            if (enemies.transform.position.z - player.transform.position.z <= engageDistance)
                StartCoroutine(Fight());
        }

        private IEnumerator Fight()
        {
            isEngaged = true;
            runner.Stop();
            enemies.SetRunning(true);

            var casualtiesPerExchange = CasualtiesPerExchange(player.Count, enemies.Count, exchangesForWholeFight);
            var untilExchange = 0f;

            while (player.Count > 0 && enemies.Count > 0)
            {
                var gap = enemies.transform.position.z - player.transform.position.z - player.Radius - enemies.Radius;

                if (gap > contactGap + ContactTolerance)
                {
                    var step = Mathf.Min(approachSpeed * Time.deltaTime, (gap - contactGap) / 2f);
                    player.transform.position += Vector3.forward * step;
                    enemies.transform.position += Vector3.back * step;
                }
                else
                {
                    untilExchange -= Time.deltaTime;
                    if (untilExchange <= 0f)
                    {
                        var casualties = Mathf.Min(casualtiesPerExchange, Mathf.Min(player.Count, enemies.Count));
                        player.SetCount(player.Count - casualties);
                        enemies.SetCount(enemies.Count - casualties);
                        untilExchange = exchangeInterval;
                    }
                }

                yield return null;
            }

            player.SetRunning(false);
            enemies.SetRunning(false);
            Finished?.Invoke(player.Count > 0);
        }
    }
}