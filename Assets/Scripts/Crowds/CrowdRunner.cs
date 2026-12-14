using CrowdGates.Controls;
using UnityEngine;

namespace CrowdGates.Crowds
{
    [RequireComponent(typeof(Crowd))]
    public sealed class CrowdRunner : MonoBehaviour
    {
        [SerializeField] private SwipeInput input;
        [SerializeField, LunaPlaygroundField("Run speed", 0, "Gameplay")] private float runSpeed = 7f;
        [SerializeField] private float trackHalfWidth = 3.6f;
        [SerializeField] private float steeringRange = 9f;
        [SerializeField] private float steeringSharpness = 14f;

        private Crowd crowd;
        private float targetX;

        public bool IsRunning { get; private set; }

        private void Awake() => crowd = GetComponent<Crowd>();

        private void Update()
        {
            if (!IsRunning)
                return;

            var limit = Mathf.Max(0f, trackHalfWidth - crowd.Radius);
            targetX = Mathf.Clamp(targetX + input.HorizontalDelta * steeringRange, -limit, limit);

            var position = transform.position;
            position.x = Mathf.Lerp(position.x, targetX, 1f - Mathf.Exp(-steeringSharpness * Time.deltaTime));
            position.z += runSpeed * Time.deltaTime;
            transform.position = position;
        }

        public void Run()
        {
            targetX = transform.position.x;
            IsRunning = true;
            crowd.SetRunning(true);
        }

        public void Stop()
        {
            IsRunning = false;
        }
    }
}
