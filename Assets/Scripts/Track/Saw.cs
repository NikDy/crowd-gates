using System.Collections.Generic;
using CrowdGates.Crowds;
using UnityEngine;

namespace CrowdGates.Track
{
    public sealed class Saw : MonoBehaviour
    {
        [SerializeField] private Crowd crowd;
        [SerializeField] private Transform blade;
        [SerializeField] private float killRadius = 0.8f;
        [SerializeField] private float spinSpeed = 540f;
        [SerializeField] private float sweepWidth = 2.4f;
        [SerializeField] private float sweepSpeed = 1.4f;

        private readonly List<CrowdUnit> victims = new List<CrowdUnit>();
        private Vector3 origin;

        private void Awake() => origin = transform.position;

        private void Update()
        {
            blade.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            transform.position = origin + Vector3.right * (Mathf.Sin(Time.time * sweepSpeed) * sweepWidth);
            KillUnitsInReach();
        }

        private void KillUnitsInReach()
        {
            victims.Clear();

            foreach (var unit in crowd.Units)
            {
                var offset = unit.transform.position - transform.position;
                offset.y = 0f;
                if (offset.sqrMagnitude < killRadius * killRadius)
                    victims.Add(unit);
            }

            foreach (var victim in victims)
                crowd.Kill(victim);
        }
    }
}
