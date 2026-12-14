using CrowdGates.Crowds;
using UnityEngine;

namespace CrowdGates.Track
{
    public sealed class GateRow : MonoBehaviour
    {
        [SerializeField] private Crowd crowd;
        [SerializeField] private Gate leftGate;
        [SerializeField] private Gate rightGate;

        private bool isPassed;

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
        }
    }
}
