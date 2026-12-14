using System;
using CrowdGates.Crowds;
using UnityEngine;

namespace CrowdGates.Track
{
    /// <summary>A pair of gates; applies the chosen one when the crowd crosses the row line.</summary>
    public sealed class GateRow : MonoBehaviour
    {
        [SerializeField] private Crowd crowd;
        [SerializeField] private Gate leftGate;
        [SerializeField] private Gate rightGate;

        private bool isPassed;

        /// <summary>Fires once per row with the chosen gate and its applied effect.</summary>
        public event Action<Gate, GateEffect> Passed;

        private void Update()
        {
            if (isPassed || crowd.transform.position.z < transform.position.z)
                return;

            isPassed = true;

            var choseLeft = crowd.transform.position.x < transform.position.x;
            var chosen = choseLeft ? leftGate : rightGate;
            var skipped = choseLeft ? rightGate : leftGate;

            crowd.SetCount(chosen.Effect.ApplyTo(crowd.Count));
            chosen.Close(true);
            skipped.Close(false);
            Passed?.Invoke(chosen, chosen.Effect);
        }
    }
}