using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrowdGates.Crowds
{
    public sealed class Crowd : MonoBehaviour
    {
        private const float GoldenAngle = 2.39996323f;

        [SerializeField] private CrowdUnit unitPrefab;
        [SerializeField, LunaPlaygroundField("Crowd size at start", 1, "Gameplay")] private int startCount = 5;
        [SerializeField] private int maxVisibleUnits = 150;
        [SerializeField] private float spacing = 0.34f;
        [SerializeField] private float regroupSharpness = 10f;

        private readonly List<CrowdUnit> units = new List<CrowdUnit>();
        private bool isRunning;

        public event Action<int> CountChanged;

        public int Count { get; private set; }
        public IReadOnlyList<CrowdUnit> Units => units;
        public float Radius => spacing * Mathf.Sqrt(units.Count);

        private void Start() => SetCount(startCount);

        private void Update()
        {
            var blend = 1f - Mathf.Exp(-regroupSharpness * Time.deltaTime);

            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i].transform;
                unit.localPosition = Vector3.Lerp(unit.localPosition, FormationSlot(i), blend);
            }
        }

        public void SetCount(int count)
        {
            Count = Mathf.Max(0, count);
            SyncVisibleUnits();
            CountChanged?.Invoke(Count);
        }

        public void Kill(CrowdUnit unit)
        {
            if (!units.Remove(unit))
                return;

            unit.Die();
            SetCount(Count - 1);
        }

        public void SetRunning(bool running)
        {
            isRunning = running;
            foreach (var unit in units)
                unit.IsRunning = running;
        }

        public static Vector3 FormationSlot(int index, float spacing)
        {
            var distance = spacing * Mathf.Sqrt(index);
            var angle = index * GoldenAngle;
            return new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
        }

        private Vector3 FormationSlot(int index) => FormationSlot(index, spacing);

        private void SyncVisibleUnits()
        {
            var visibleCount = Mathf.Min(Count, maxVisibleUnits);

            while (units.Count < visibleCount)
            {
                var unit = Instantiate(unitPrefab, transform.position, transform.rotation, transform);
                unit.IsRunning = isRunning;
                units.Add(unit);
            }

            while (units.Count > visibleCount)
            {
                var last = units[units.Count - 1];
                units.RemoveAt(units.Count - 1);
                last.Die();
            }
        }
    }
}
