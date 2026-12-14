using CrowdGates.Controls;
using UnityEngine;

namespace CrowdGates.Crowds
{
    /// <summary>Forward motion plus smoothed lateral steering inside the track bounds.</summary>
    [RequireComponent(typeof(Crowd))]
    public sealed class CrowdRunner : MonoBehaviour
    {
        [SerializeField] private SwipeInput input;
        [SerializeField, LunaPlaygroundField("Run speed", 0, "Gameplay")] private float runSpeed = 7f;
        [SerializeField] private float trackHalfWidth = 3.6f;
        [SerializeField] private float steeringRange = 9f;
        [SerializeField] private float steeringSharpness = 14f;
        [SerializeField] private float velocitySharpness = 10f;

        private Crowd crowd;
        private float targetX;

        public bool IsRunning { get; private set; }

        /// <summary>Smoothed sideways speed, used by the camera for steering roll.</summary>
        public float LateralVelocity { get; private set; }

        private void Awake() => crowd = GetComponent<Crowd>();

        private void Update()
        {
            if (!IsRunning)
            {
                LateralVelocity = Mathf.Lerp(LateralVelocity, 0f, 1f - Mathf.Exp(-velocitySharpness * Time.deltaTime));
                return;
            }

            var limit = Mathf.Max(0f, trackHalfWidth - crowd.Radius);
            targetX = Mathf.Clamp(targetX + input.HorizontalDelta * steeringRange, -limit, limit);

            var position = transform.position;
            var previousX = position.x;
            position.x = Mathf.Lerp(position.x, targetX, 1f - Mathf.Exp(-steeringSharpness * Time.deltaTime));
            position.z += runSpeed * Time.deltaTime;
            transform.position = position;

            var instant = (position.x - previousX) / Mathf.Max(Time.deltaTime, 1e-4f);
            LateralVelocity = Mathf.Lerp(LateralVelocity, instant, 1f - Mathf.Exp(-velocitySharpness * Time.deltaTime));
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