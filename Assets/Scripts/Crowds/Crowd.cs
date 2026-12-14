using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrowdGates.Crowds
{
    /// <summary>
    /// Logical crowd size plus a pooled visual representation of it.
    /// Units are recycled instead of instantiated/destroyed so gate swings
    /// of dozens of units never allocate during gameplay.
    /// </summary>
    public sealed class Crowd : MonoBehaviour
    {
        [SerializeField] private CrowdUnit unitPrefab;
        [SerializeField, LunaPlaygroundField("Crowd size at start", 1, "Gameplay")] private int startCount = 5;
        [SerializeField] private int maxVisibleUnits = 150;
        [SerializeField] private float spacing = 0.34f;
        [SerializeField] private float regroupSharpness = 10f;

        private readonly List<CrowdUnit> units = new List<CrowdUnit>();
        private readonly Queue<CrowdUnit> pool = new Queue<CrowdUnit>();
        private bool isRunning;

        /// <summary>Fires after every logical count change, including deaths.</summary>
        public event Action<int> CountChanged;

        public int Count { get; private set; }
        public IReadOnlyList<CrowdUnit> Units => units;
        public float Radius => CrowdFormation.Radius(units.Count, spacing);

        private void Start() => SetCount(startCount);

        private void Update()
        {
            var blend = 1f - Mathf.Exp(-regroupSharpness * Time.deltaTime);

            for (var i = 0; i < units.Count; i++)
            {
                var unit = units[i].transform;
                unit.localPosition = Vector3.Lerp(unit.localPosition, CrowdFormation.Slot(i, spacing), blend);
            }
        }

        public void SetCount(int count)
        {
            Count = Mathf.Max(0, count);
            SyncVisibleUnits();
            CountChanged?.Invoke(Count);
        }

        /// <summary>Removes a unit with its death animation; the visual is recycled afterwards.</summary>
        public void Kill(CrowdUnit unit)
        {
            if (!units.Remove(unit))
                return;

            unit.PlayDeath(() => Recycle(unit));
            SetCount(Count - 1);
        }

        public void SetRunning(bool running)
        {
            isRunning = running;
            foreach (var unit in units)
                unit.IsRunning = running;
        }

        private void SyncVisibleUnits()
        {
            var visibleCount = Mathf.Min(Count, maxVisibleUnits);

            while (units.Count < visibleCount)
                units.Add(Spawn());

            while (units.Count > visibleCount)
            {
                var last = units[units.Count - 1];
                units.RemoveAt(units.Count - 1);
                Recycle(last);
            }
        }

        private CrowdUnit Spawn()
        {
            var unit = pool.Count > 0 ? pool.Dequeue() : Instantiate(unitPrefab, transform);
            unit.gameObject.SetActive(true);
            unit.transform.SetParent(transform, false);
            unit.transform.localPosition = CrowdFormation.Slot(units.Count, spacing);
            unit.IsRunning = isRunning;
            unit.PlaySpawn();
            return unit;
        }

        private void Recycle(CrowdUnit unit)
        {
            unit.gameObject.SetActive(false);
            pool.Enqueue(unit);
        }
    }
}