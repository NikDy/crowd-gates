using System.Collections.Generic;
using CrowdGates.Track;
using UnityEngine;

namespace CrowdGates.View
{
    /// <summary>
    /// Gate-pass feedback: a pooled shard burst plus an expanding ground ring,
    /// tinted by the gate kind. All meshes, materials and the ring object are
    /// authored at edit time (see PortfolioSetup); runtime only pools and fades.
    /// </summary>
    public sealed class GateBurst : MonoBehaviour
    {
        [SerializeField] private GateRow[] rows;
        [SerializeField] private Transform ring;
        [SerializeField] private MeshRenderer ringRenderer;
        [SerializeField] private Material helpfulRingMaterial;
        [SerializeField] private Material harmfulRingMaterial;
        [SerializeField] private GameObject shardPrefab;
        [SerializeField] private Material helpfulMaterial;
        [SerializeField] private Material harmfulMaterial;
        [SerializeField] private int shardCount = 10;
        [SerializeField] private float shardSize = 0.18f;
        [SerializeField] private float shardSpeed = 6f;
        [SerializeField] private float shardLife = 0.45f;
        [SerializeField] private float ringLife = 0.35f;
        [SerializeField] private float ringRadius = 2.4f;

        private readonly List<Shard> active = new List<Shard>();
        private readonly Queue<Transform> shardPool = new Queue<Transform>();
        private MaterialPropertyBlock block;
        private float ringAge = -1f;

        private sealed class Shard
        {
            public Transform Transform;
            public MeshRenderer Renderer;
            public Vector3 Velocity;
            public Color Color;
            public float Age;
        }

        private void Awake()
        {
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            foreach (var row in rows)
                row.Passed += OnPassed;
        }

        private void OnDisable()
        {
            foreach (var row in rows)
                row.Passed -= OnPassed;
        }

        private void OnPassed(Gate gate, GateEffect effect)
        {
            var origin = gate.transform.position;
            var helpful = effect.IsHelpful;
            var color = helpful ? helpfulMaterial.color : harmfulMaterial.color;

            for (var i = 0; i < shardCount; i++)
                SpawnShard(origin + Vector3.up * 0.6f, color, helpful);

            ringRenderer.sharedMaterial = helpful ? helpfulRingMaterial : harmfulRingMaterial;
            ring.position = origin + Vector3.up * 0.06f;
            ring.localScale = Vector3.one * 0.4f;
            ring.gameObject.SetActive(true);
            ringAge = 0f;
        }

        private void Update()
        {
            for (var i = active.Count - 1; i >= 0; i--)
            {
                var shard = active[i];
                shard.Age += Time.deltaTime;
                var progress = shard.Age / shardLife;

                if (progress >= 1f)
                {
                    shard.Transform.gameObject.SetActive(false);
                    shardPool.Enqueue(shard.Transform);
                    active.RemoveAt(i);
                    continue;
                }

                shard.Velocity += Vector3.down * (20f * Time.deltaTime);
                shard.Transform.position += shard.Velocity * Time.deltaTime;
                shard.Transform.localScale = Vector3.one * (shardSize * (1f - progress));
                block.SetColor("_Color", new Color(shard.Color.r, shard.Color.g, shard.Color.b, 1f - progress));
                shard.Renderer.SetPropertyBlock(block);
            }

            if (ringAge < 0f)
                return;

            ringAge += Time.deltaTime;
            var ringProgress = ringAge / ringLife;

            if (ringProgress >= 1f)
            {
                ring.gameObject.SetActive(false);
                ringAge = -1f;
                return;
            }

            var eased = 1f - Mathf.Pow(1f - ringProgress, 3f);
            ring.localScale = Vector3.one * Mathf.Lerp(0.4f, ringRadius, eased);
            var c = ringRenderer.sharedMaterial.color;
            block.SetColor("_Color", new Color(c.r, c.g, c.b, 0.85f * (1f - ringProgress)));
            ringRenderer.SetPropertyBlock(block);
        }

        private void SpawnShard(Vector3 position, Color color, bool helpful)
        {
            var transform = shardPool.Count > 0 ? shardPool.Dequeue() : Instantiate(shardPrefab).transform;
            transform.gameObject.SetActive(true);
            transform.position = position;
            transform.localScale = Vector3.one * shardSize;
            transform.rotation = Random.rotation;

            var renderer = transform.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = helpful ? helpfulMaterial : harmfulMaterial;

            var angle = Random.value * Mathf.PI * 2f;
            var speed = shardSpeed * (0.6f + Random.value * 0.6f);
            active.Add(new Shard
            {
                Transform = transform,
                Renderer = renderer,
                Velocity = new Vector3(Mathf.Cos(angle) * speed, 3f + Random.value * 3f, Mathf.Sin(angle) * speed),
                Color = color,
                Age = 0f
            });
        }
    }
}